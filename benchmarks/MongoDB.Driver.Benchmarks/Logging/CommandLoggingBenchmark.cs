/* Copyright 2010-present MongoDB Inc.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Core.Clusters;
using MongoDB.Driver.Core.Connections;
using MongoDB.Driver.Core.Events;
using MongoDB.Driver.Core.Logging;
using MongoDB.Driver.Core.Servers;

namespace MongoDB.Benchmarks.Logging;

// One arm per shape the command log templates render: a command under the truncation limit, a
// batched write, a large reply, and failures with a small or a large server reply. Documents are
// RawBsonDocuments because that is what CommandEventHelper hands the templates.
[MemoryDiagnoser]
[BenchmarkCategory(DriverBenchmarkCategory.LoggingBench)]
public class CommandLoggingBenchmark
{
    private const string CollectionName = "corpus";
    private const string DatabaseName = "perftest";

    // Large enough that the extended JSON is far above MaxDocumentSize (1000 characters by default).
    private const int BulkInsertDocumentCount = 1000;
    private const int ReplyDocumentCount = 1000;

    private EventLogger<LogCategories.Command> _eventLogger;
    private readonly List<RawBsonDocument> _rawDocuments = new();

    private CommandStartedEvent _smallCommandStartedEvent;
    private CommandStartedEvent _bulkInsertCommandStartedEvent;
    private CommandSucceededEvent _largeReplyCommandSucceededEvent;
    private CommandFailedEvent _smallServerReplyCommandFailedEvent;
    private CommandFailedEvent _largeServerReplyCommandFailedEvent;

    [GlobalSetup]
    public void Setup()
    {
        _eventLogger = new EventLogger<LogCategories.Command>(
            eventSubscriber: null,
            logger: new DiscardingLogger(),
            new EventLogFormattingOptions(MongoInternalDefaults.Logging.MaxDocumentSize));

        var databaseNamespace = new DatabaseNamespace(DatabaseName);
        var connectionId = new ConnectionId(new ServerId(new ClusterId(1), new DnsEndPoint("localhost", 27017)), 1).WithServerValue(2);
        var duration = TimeSpan.FromMilliseconds(5);

        var smallCommand = ToRawDocument(CreateSmallFindCommand());
        var bulkInsertCommand = CreateBulkInsertCommand();
        var largeReply = ToRawDocument(CreateLargeFindReply());

        _smallCommandStartedEvent = new CommandStartedEvent("find", smallCommand, databaseNamespace, operationId: 1, requestId: 1, connectionId);
        _bulkInsertCommandStartedEvent = new CommandStartedEvent("insert", bulkInsertCommand, databaseNamespace, operationId: 2, requestId: 2, connectionId);
        _largeReplyCommandSucceededEvent = new CommandSucceededEvent("find", largeReply, databaseNamespace, operationId: 3, requestId: 3, connectionId, duration);

        var smallErrorReply = ToRawDocument(CreateSmallErrorReply());
        var smallServerReplyException = new MongoCommandException(connectionId, "Command find failed.", smallCommand, smallErrorReply);
        _smallServerReplyCommandFailedEvent = new CommandFailedEvent("find", databaseNamespace, smallServerReplyException, operationId: 4, requestId: 4, connectionId, duration);

        var largeServerReplyException = new MongoCommandException(connectionId, "Command find failed.", smallCommand, largeReply);
        _largeServerReplyCommandFailedEvent = new CommandFailedEvent("find", databaseNamespace, largeServerReplyException, operationId: 5, requestId: 5, connectionId, duration);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        foreach (var document in _rawDocuments)
        {
            document.Dispose();
        }
    }

    [Benchmark]
    public void LogCommandStartedSmallCommand() => _eventLogger.LogAndPublish(_smallCommandStartedEvent);

    [Benchmark]
    public void LogCommandStartedLargeBulkInsert() => _eventLogger.LogAndPublish(_bulkInsertCommandStartedEvent);

    [Benchmark]
    public void LogCommandSucceededLargeReply() => _eventLogger.LogAndPublish(_largeReplyCommandSucceededEvent);

    [Benchmark]
    public void LogCommandFailedSmallServerReply() => _eventLogger.LogAndPublish(_smallServerReplyCommandFailedEvent);

    [Benchmark]
    public void LogCommandFailedLargeServerReply() => _eventLogger.LogAndPublish(_largeServerReplyCommandFailedEvent);

    private static BsonDocument CreateSmallFindCommand() =>
        new()
        {
            { "find", CollectionName },
            { "filter", new BsonDocument("_id", new BsonDocument("$gt", 100)) },
            { "limit", 10 },
            { "$db", DatabaseName }
        };

    // Mirrors what CommandEventHelper assembles for a batched write: the top level is materialized
    // so the batch items can be attached, and the items themselves stay raw.
    private BsonDocument CreateBulkInsertCommand()
    {
        var documents = Enumerable.Range(0, BulkInsertDocumentCount)
            .Select(i => ToRawDocument(CreateCorpusDocument(i)))
            .ToArray();

        return new BsonDocument
        {
            { "insert", CollectionName },
            { "documents", new BsonArray(documents) },
            { "ordered", true },
            { "$db", DatabaseName }
        };
    }

    private static BsonDocument CreateSmallErrorReply() =>
        new()
        {
            { "ok", 0.0 },
            { "errmsg", $"Collection {DatabaseName}.{CollectionName} does not exist." },
            { "code", 26 },
            { "codeName", "NamespaceNotFound" }
        };

    private static BsonDocument CreateLargeFindReply() =>
        new()
        {
            { "cursor", new BsonDocument
                {
                    { "firstBatch", new BsonArray(Enumerable.Range(0, ReplyDocumentCount).Select(CreateCorpusDocument)) },
                    { "id", 0L },
                    { "ns", $"{DatabaseName}.{CollectionName}" }
                }
            },
            { "ok", 1.0 }
        };

    private static BsonDocument CreateCorpusDocument(int id) =>
        new()
        {
            { "_id", id },
            { "name", $"customer {id}" },
            { "status", "Active" },
            { "tags", new BsonArray { "alpha", "beta", "gamma" } },
            { "payload", new string('x', 128) }
        };

    private RawBsonDocument ToRawDocument(BsonDocument document)
    {
        var rawDocument = new RawBsonDocument(document.ToBson());
        _rawDocuments.Add(rawDocument);

        return rawDocument;
    }

    // Accepts every level, formats the message and discards it, so only the driver's work is measured.
    private sealed class DiscardingLogger : ILogger<LogCategories.Command>
    {
        public IDisposable BeginScope<TState>(TState state) => NullLogger.Instance.BeginScope(state);

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) =>
            formatter(state, exception);
    }
}
