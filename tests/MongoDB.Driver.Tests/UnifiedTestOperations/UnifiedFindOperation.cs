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
using System.Threading;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace MongoDB.Driver.Tests.UnifiedTestOperations
{
    public class UnifiedFindOperation : IUnifiedEntityTestOperation
    {
        private readonly IMongoCollection<BsonDocument> _collection;
        private readonly FilterDefinition<BsonDocument> _filter;
        private readonly FindOptions<BsonDocument> _options;
        private readonly IClientSessionHandle _session;

        public UnifiedFindOperation(
            IMongoCollection<BsonDocument> collection,
            FilterDefinition<BsonDocument> filter,
            IClientSessionHandle session,
            FindOptions<BsonDocument> options)
        {
            _collection = collection;
            _filter = filter;
            _options = options;
            _session = session;
        }

        public OperationResult Execute(CancellationToken cancellationToken)
        {
            try
            {
                using var cursor = _session == null
                    ? _collection.FindSync(_filter, _options, cancellationToken)
                    : _collection.FindSync(_session, _filter, _options, cancellationToken);

                var result = cursor.ToList(cancellationToken);

                return OperationResult.FromResult(new BsonArray(result));
            }
            catch (Exception exception)
            {
                return OperationResult.FromException(exception);
            }
        }

        public async Task<OperationResult> ExecuteAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var cursor = _session == null
                    ? await _collection.FindAsync(_filter, _options, cancellationToken)
                    : await _collection.FindAsync(_session, _filter, _options, cancellationToken);

                var result = await cursor.ToListAsync(cancellationToken);

                return OperationResult.FromResult(new BsonArray(result));
            }
            catch (Exception exception)
            {
                return OperationResult.FromException(exception);
            }
        }
    }

    public class UnifiedFindOperationBuilder
    {
        private readonly UnifiedEntityMap _entityMap;

        public UnifiedFindOperationBuilder(UnifiedEntityMap entityMap)
        {
            _entityMap = entityMap;
        }

        public UnifiedFindOperation Build(string targetCollectionId, BsonDocument arguments)
        {
            var collection = _entityMap.Collections[targetCollectionId];

            FilterDefinition<BsonDocument> filter = null;
            FindOptions<BsonDocument> options = null;
            IClientSessionHandle session = null;

            foreach (var argument in arguments)
            {
                switch (argument.Name)
                {
                    case "allowDiskUse":
                        options ??= new FindOptions<BsonDocument>();
                        options.AllowDiskUse = argument.Value.AsBoolean;
                        break;
                    case "batchSize":
                        options ??= new FindOptions<BsonDocument>();
                        options.BatchSize = argument.Value.AsInt32;
                        break;
                    case "collation":
                        options ??= new FindOptions<BsonDocument>();
                        options.Collation = Collation.FromBsonDocument(argument.Value.AsBsonDocument);
                        break;
                    case "comment":
                        options ??= new FindOptions<BsonDocument>();
                        options.Comment = argument.Value;
                        break;
                    case "filter":
                        filter = new BsonDocumentFilterDefinition<BsonDocument>(argument.Value.AsBsonDocument);
                        break;
                    case "hint":
                        options ??= new FindOptions<BsonDocument>();
                        options.Hint = argument.Value.AsBsonDocument;
                        break;
                    case "let":
                        options ??= new FindOptions<BsonDocument>();
                        options.Let = argument.Value.AsBsonDocument;
                        break;
                    case "limit":
                        options ??= new FindOptions<BsonDocument>();
                        options.Limit = argument.Value.AsInt32;
                        break;
                    case "max":
                        options ??= new FindOptions<BsonDocument>();
                        options.Max = argument.Value.AsBsonDocument;
                        break;
                    case "maxTimeMS":
                        options ??= new FindOptions<BsonDocument>();
                        options.MaxTime = TimeSpan.FromMilliseconds(argument.Value.AsInt32);
                        break;
                    case "min":
                        options ??= new FindOptions<BsonDocument>();
                        options.Min = argument.Value.AsBsonDocument;
                        break;
                    case "projection":
                        options ??= new FindOptions<BsonDocument>();
                        options.Projection = argument.Value.AsBsonDocument;
                        break;
                    case "querySettings":
                        options ??= new FindOptions<BsonDocument>();
                        options.QuerySettings = argument.Value.AsBsonDocument;
                        break;
                    case "returnKey":
                        options ??= new FindOptions<BsonDocument>();
                        options.ReturnKey = argument.Value.AsBoolean;
                        break;
                    case "session":
                        session = _entityMap.Sessions[argument.Value.AsString];
                        break;
                    case "showRecordId":
                        options ??= new FindOptions<BsonDocument>();
                        options.ShowRecordId = argument.Value.AsBoolean;
                        break;
                    case "skip":
                        options ??= new FindOptions<BsonDocument>();
                        options.Skip = argument.Value.AsInt32;
                        break;
                    case "sort":
                        options ??= new FindOptions<BsonDocument>();
                        options.Sort = new BsonDocumentSortDefinition<BsonDocument>(argument.Value.AsBsonDocument);
                        break;
                    case "timeoutMS":
                        options ??= new FindOptions<BsonDocument>();
                        options.Timeout = UnifiedEntityMap.ParseTimeout(argument.Value);
                        break;
                    default:
                        throw new FormatException($"Invalid FindOperation argument name: '{argument.Name}'.");
                }
            }

            return new UnifiedFindOperation(collection, filter, session, options);
        }
    }
}
