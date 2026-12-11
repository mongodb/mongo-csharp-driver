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
using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Driver;
using static MongoDB.Benchmarks.BenchmarkHelper;

namespace MongoDB.Benchmarks.Logging;

// A large-reply find with command logging disabled and enabled: the difference between the two is
// the driver's cost of producing log records. The sink discards them, so consuming a record is out
// of scope. Read the pair together; see the README.
[MemoryDiagnoser]
[BenchmarkCategory(DriverBenchmarkCategory.LoggingBench)]
public class CommandLoggingEndToEndBenchmark
{
    private const string CollectionName = "corpus";
    private const string DatabaseName = "loggingbench";

    // The category name the driver reports to the logger factory for command monitoring.
    private const string CommandLogCategory = "MongoDB.Command";

    // Replies far larger than MaxDocumentSize, while the find command itself stays small.
    private const int SeedCount = 1000;
    private const int PayloadSize = 128;

    private IMongoClient _client;
    private IMongoClient _loggingClient;
    private IMongoCollection<BsonDocument> _collection;
    private IMongoCollection<BsonDocument> _loggingCollection;

    [GlobalSetup]
    public void Setup()
    {
        _client = MongoConfiguration.CreateClient(DatabaseName);
        _loggingClient = MongoConfiguration.CreateClient(DatabaseName, new DiscardingLoggerFactory());

        _collection = _client.GetDatabase(DatabaseName).GetCollection<BsonDocument>(CollectionName);
        _loggingCollection = _loggingClient.GetDatabase(DatabaseName).GetCollection<BsonDocument>(CollectionName);

        _collection.InsertMany(CreateSeedDocuments(), new());
    }

    [GlobalCleanup]
    public void Teardown()
    {
        _client.DropDatabase(DatabaseName);
        _client.Dispose();
        _loggingClient.Dispose();
    }

    [Benchmark]
    public List<BsonDocument> FindLargeReplyLoggingDisabled() => _collection.Find(new BsonDocument()).ToList();

    [Benchmark]
    public List<BsonDocument> FindLargeReplyLoggingEnabled() => _loggingCollection.Find(new BsonDocument()).ToList();

    private static BsonDocument[] CreateSeedDocuments() =>
        Enumerable.Range(0, SeedCount)
            .Select(i => new BsonDocument
            {
                { "name", $"customer {i}" },
                { "status", "Active" },
                { "tags", new BsonArray { "alpha", "beta", "gamma" } },
                { "payload", new string('x', PayloadSize) }
            })
            .ToArray();

    // Debug for the command category only; other categories stay at Information so heartbeat and
    // pool logs are excluded.
    private sealed class DiscardingLoggerFactory : ILoggerFactory
    {
        public void AddProvider(ILoggerProvider provider)
        {
        }

        public ILogger CreateLogger(string categoryName) => new DiscardingLogger(categoryName == CommandLogCategory);

        public void Dispose()
        {
        }
    }

    // Formats the message and drops it, so the sink contributes no cost of its own.
    private sealed class DiscardingLogger : ILogger
    {
        private readonly LogLevel _minimumLevel;

        public DiscardingLogger(bool isCommandCategory)
        {
            _minimumLevel = isCommandCategory ? LogLevel.Debug : LogLevel.Information;
        }

        public IDisposable BeginScope<TState>(TState state) => NullLogger.Instance.BeginScope(state);

        public bool IsEnabled(LogLevel logLevel) => logLevel >= _minimumLevel;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) =>
            formatter(state, exception);
    }
}
