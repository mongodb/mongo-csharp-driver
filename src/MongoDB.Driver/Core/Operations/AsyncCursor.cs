/* Copyright 2013-present MongoDB Inc.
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
using System.Threading;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver.Core.Bindings;
using MongoDB.Driver.Core.Connections;
using MongoDB.Driver.Core.Events;
using MongoDB.Driver.Core.Misc;
using MongoDB.Driver.Core.WireProtocol;
using MongoDB.Driver.Core.WireProtocol.Messages.Encoders;

namespace MongoDB.Driver.Core.Operations
{
    internal class AsyncCursor<TDocument> : IAsyncCursor<TDocument>, ICursorBatchInfo
    {
        #region static

        private static IBsonSerializer<BsonDocument> __getMoreCommandResultSerializer = new PartiallyRawBsonDocumentSerializer(
            "cursor", new PartiallyRawBsonDocumentSerializer(
                "nextBatch", new RawBsonArraySerializer()));

        public static IBsonSerializer<BsonDocument> CommandResultSerializer { get; } = new PartiallyRawBsonDocumentSerializer(
            "cursor", new PartiallyRawBsonDocumentSerializer(
                "firstBatch", new RawBsonArraySerializer()));

        public static AsyncCursor<TDocument> FromServerResponse(
            IChannelSourceHandle channelSource,
            IChannelHandle channel,
            BsonDocument commandResult,
            BsonValue comment,
            int? batchSize,
            int? limit,
            IBsonSerializer<TDocument> serializer,
            MessageEncoderSettings messageEncoderSettings,
            TimeSpan? maxTime,
            bool retryRequested,
            int maxAdaptiveRetries,
            bool enableOverloadRetargeting)
        {
            var (cursor, firstBatch, atClusterTime) = CreateWithoutFirstBatch(channelSource, channel, commandResult, comment, batchSize, limit, serializer, messageEncoderSettings, maxTime, retryRequested, maxAdaptiveRetries, enableOverloadRetargeting);
            try
            {
                cursor.SetFirstBatch(cursor.DeserializeBatch(firstBatch));
                channelSource.Session.SetSnapshotTimeIfNeeded(atClusterTime);
                return cursor;
            }
            catch
            {
                cursor.CloseAfterFirstBatchFailure(channel);
                throw;
            }
        }

        public static async Task<AsyncCursor<TDocument>> FromServerResponseAsync(
            IChannelSourceHandle channelSource,
            IChannelHandle channel,
            BsonDocument commandResult,
            BsonValue comment,
            int? batchSize,
            int? limit,
            IBsonSerializer<TDocument> serializer,
            MessageEncoderSettings messageEncoderSettings,
            TimeSpan? maxTime,
            bool retryRequested,
            int maxAdaptiveRetries,
            bool enableOverloadRetargeting)
        {
            var (cursor, firstBatch, atClusterTime) = CreateWithoutFirstBatch(channelSource, channel, commandResult, comment, batchSize, limit, serializer, messageEncoderSettings, maxTime, retryRequested, maxAdaptiveRetries, enableOverloadRetargeting);
            try
            {
                cursor.SetFirstBatch(cursor.DeserializeBatch(firstBatch));
                channelSource.Session.SetSnapshotTimeIfNeeded(atClusterTime);
                return cursor;
            }
            catch
            {
                await cursor.CloseAfterFirstBatchFailureAsync(channel).ConfigureAwait(false);
                throw;
            }
        }

        private static (AsyncCursor<TDocument> Cursor, RawBsonArray FirstBatch, BsonTimestamp AtClusterTime) CreateWithoutFirstBatch(
            IChannelSourceHandle channelSource,
            IChannelHandle channel,
            BsonDocument commandResult,
            BsonValue comment,
            int? batchSize,
            int? limit,
            IBsonSerializer<TDocument> serializer,
            MessageEncoderSettings messageEncoderSettings,
            TimeSpan? maxTime,
            bool retryRequested,
            int maxAdaptiveRetries,
            bool enableOverloadRetargeting)
        {
            var cursorDocument = commandResult["cursor"].AsBsonDocument;
            var cursorId = cursorDocument["id"].ToInt64();
            var collectionNamespace = CollectionNamespace.FromFullName(cursorDocument["ns"].AsString);
            var postBatchResumeToken = (BsonDocument)cursorDocument.GetValue("postBatchResumeToken", null);
            var firstBatch = (RawBsonArray)cursorDocument["firstBatch"];
            var atClusterTime = (BsonTimestamp)cursorDocument.GetValue("atClusterTime", null);

            var cursor = new AsyncCursor<TDocument>(
                ChannelPinningHelper.CreateGetMoreChannelSource(channelSource, channel, cursorId),
                collectionNamespace,
                comment,
                [],
                cursorId,
                postBatchResumeToken,
                batchSize,
                limit,
                serializer,
                messageEncoderSettings,
                maxTime,
                retryRequested,
                maxAdaptiveRetries,
                enableOverloadRetargeting);

            return (cursor, firstBatch, atClusterTime);
        }
        #endregion

        private readonly int? _batchSize;
        private readonly CollectionNamespace _collectionNamespace;
        private IChannelSource _channelSource;
        private bool _closed;
        private readonly BsonValue _comment;
        private int _count;
        private IReadOnlyList<TDocument> _currentBatch;
        private long _cursorId;
        private bool _disposed;
        private IReadOnlyList<TDocument> _firstBatch;
        private readonly int? _limit;
        private readonly TimeSpan? _maxTime;
        private readonly MessageEncoderSettings _messageEncoderSettings;
        private readonly long? _operationId;
        private BsonDocument _postBatchResumeToken;
        private readonly IBsonSerializer<TDocument> _serializer;
        private bool _wasFirstBatchEmpty;
        private readonly bool _retryRequested;
        private readonly int _maxAdaptiveRetries;
        private readonly bool _enableOverloadRetargeting;

        public AsyncCursor(
            IChannelSource channelSource,
            CollectionNamespace collectionNamespace,
            BsonValue comment,
            IReadOnlyList<TDocument> firstBatch,
            long cursorId,
            int? batchSize,
            int? limit,
            IBsonSerializer<TDocument> serializer,
            MessageEncoderSettings messageEncoderSettings,
            TimeSpan? maxTime,
            bool retryRequested,
            int maxAdaptiveRetries,
            bool enableOverloadRetargeting)
            : this(
                channelSource,
                collectionNamespace,
                comment,
                firstBatch,
                cursorId,
                null, // postBatchResumeToken
                batchSize,
                limit,
                serializer,
                messageEncoderSettings,
                maxTime,
                retryRequested,
                maxAdaptiveRetries,
                enableOverloadRetargeting)
        {
        }

        public AsyncCursor(
            IChannelSource channelSource,
            CollectionNamespace collectionNamespace,
            BsonValue comment,
            IReadOnlyList<TDocument> firstBatch,
            long cursorId,
            BsonDocument postBatchResumeToken,
            int? batchSize,
            int? limit,
            IBsonSerializer<TDocument> serializer,
            MessageEncoderSettings messageEncoderSettings,
            TimeSpan? maxTime,
            bool retryRequested,
            int maxAdaptiveRetries,
            bool enableOverloadRetargeting)
        {
            _operationId = EventContext.OperationId;
            _channelSource = channelSource;
            _comment = comment;
            _collectionNamespace = Ensure.IsNotNull(collectionNamespace, nameof(collectionNamespace));
            Ensure.IsNotNull(firstBatch, nameof(firstBatch));
            _cursorId = cursorId;
            _postBatchResumeToken = postBatchResumeToken;
            _batchSize = Ensure.IsNullOrGreaterThanOrEqualToZero(batchSize, nameof(batchSize));
            _limit = Ensure.IsNullOrGreaterThanOrEqualToZero(limit, nameof(limit));
            _serializer = Ensure.IsNotNull(serializer, nameof(serializer));
            _messageEncoderSettings = messageEncoderSettings;
            _maxTime = maxTime;
            _retryRequested = retryRequested;
            _maxAdaptiveRetries = maxAdaptiveRetries;
            _enableOverloadRetargeting = enableOverloadRetargeting;

            SetFirstBatch(firstBatch);

            DisposeChannelSourceIfNoLongerNeeded();
        }

        public IEnumerable<TDocument> Current
        {
            get
            {
                ThrowIfDisposed();
                return _currentBatch;
            }
        }

        public bool WasFirstBatchEmpty => _wasFirstBatchEmpty;

        public BsonDocument PostBatchResumeToken
        {
            get { return _postBatchResumeToken; }
        }

        private int CalculateGetMoreNumberToReturn()
        {
            var numberToReturn = _batchSize ?? 0;
            if (_limit > 0)
            {
                var remaining = _limit.Value - _count;
                if (numberToReturn == 0 || numberToReturn > remaining)
                {
                    numberToReturn = remaining;
                }
            }
            return numberToReturn;
        }

        public void Close(CancellationToken cancellationToken = default)
        {
            try
            {
                CloseIfNotAlreadyClosed(cancellationToken: cancellationToken);
            }
            finally
            {
                Dispose();
            }
        }

        public async Task CloseAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await CloseIfNotAlreadyClosedAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                Dispose();
            }
        }

        private CursorBatch<TDocument> CreateCursorBatch(BsonDocument result)
        {
            var cursorDocument = result["cursor"].AsBsonDocument;
            var cursorId = cursorDocument["id"].ToInt64();
            var batch = (RawBsonArray)cursorDocument["nextBatch"];
            var postBatchResumeToken = (BsonDocument)cursorDocument.GetValue("postBatchResumeToken", null);

            return new CursorBatch<TDocument>(cursorId, postBatchResumeToken, DeserializeBatch(batch));
        }

        private BsonDocument CreateGetMoreCommand(ConnectionDescription connectionDescription)
        {
            var command = new BsonDocument
            {
                { "getMore", _cursorId },
                { "collection", _collectionNamespace.CollectionName },
                { "batchSize", () => CalculateGetMoreNumberToReturn(), _batchSize > 0 || _limit > 0 },
                { "maxTimeMS", () => MaxTimeHelper.ToMaxTimeMS(_maxTime.Value), _maxTime.HasValue },
                { "comment", _comment, _comment != null && Feature.GetMoreComment.IsSupported(connectionDescription.MaxWireVersion) },
            };

            return command;
        }

        private BsonDocument CreateKillCursorsCommand()
        {
            var command = new BsonDocument
            {
                { "killCursors", _collectionNamespace.CollectionName },
                { "cursors", new BsonArray { _cursorId } }
            };

            return command;
        }

        private List<TDocument> DeserializeBatch(RawBsonArray batch)
        {
            using (batch)
            {
                return CursorBatchDeserializationHelper.DeserializeBatch(batch, _serializer, _messageEncoderSettings);
            }
        }

        private CursorBatch<TDocument> ExecuteGetMoreCommand(IChannelHandle channel, CancellationToken cancellationToken)
        {
            var command = CreateGetMoreCommand(channel.ConnectionDescription);
            BsonDocument result;
            try
            {
                // TODO: CSOT: Implement operation context support for Cursors
                var operationContext = new OperationContext(null, cancellationToken);

                var operation = new ReadCommandOperation<BsonDocument>(
                    _collectionNamespace.DatabaseNamespace,
                    command,
                    __getMoreCommandResultSerializer,
                    _messageEncoderSettings)
                {
                    EnableOverloadRetargeting = _enableOverloadRetargeting,
                    MaxAdaptiveRetries = _maxAdaptiveRetries,
                    RetryRequested = _retryRequested,
                    IsOperationRetryable = false // getMore is not a retryable read operation
                };

                using var channelBinding = new ChannelReadWriteBinding(
                    _channelSource.Server,
                    channel,
                    _channelSource.Session.Fork());
                result = operation.Execute(operationContext, channelBinding);
            }
            catch (MongoCommandException ex) when (IsMongoCursorNotFoundException(ex))
            {
                throw new MongoCursorNotFoundException(channel.ConnectionDescription.ConnectionId, _cursorId, command);
            }

            return CreateCursorBatch(result);
        }

        private async Task<CursorBatch<TDocument>> ExecuteGetMoreCommandAsync(IChannelHandle channel, CancellationToken cancellationToken)
        {
            var command = CreateGetMoreCommand(channel.ConnectionDescription);
            BsonDocument result;
            try
            {
                // TODO: CSOT: Implement operation context support for Cursors
                var operationContext = new OperationContext(null, cancellationToken);

                var operation = new ReadCommandOperation<BsonDocument>(
                    _collectionNamespace.DatabaseNamespace,
                    command,
                    __getMoreCommandResultSerializer,
                    _messageEncoderSettings)
                {
                    EnableOverloadRetargeting = _enableOverloadRetargeting,
                    MaxAdaptiveRetries = _maxAdaptiveRetries,
                    RetryRequested = _retryRequested,
                    IsOperationRetryable = false // getMore is not a retryable read operation
                };

                using var channelBinding = new ChannelReadWriteBinding(
                    _channelSource.Server,
                    channel,
                    _channelSource.Session.Fork());
                result = await operation.ExecuteAsync(operationContext, channelBinding).ConfigureAwait(false);
            }
            catch (MongoCommandException ex) when (IsMongoCursorNotFoundException(ex))
            {
                throw new MongoCursorNotFoundException(channel.ConnectionDescription.ConnectionId, _cursorId, command);
            }

            return CreateCursorBatch(result);
        }

        private void ExecuteKillCursorsCommand(OperationContext operationContext, IChannelHandle channel)
        {
            var command = CreateKillCursorsCommand();
            var result = channel.Command(
                operationContext,
                _channelSource.Session,
                null, // readPreference
                _collectionNamespace.DatabaseNamespace,
                command,
                null, // commandPayloads
                NoOpElementNameValidator.Instance,
                null, // additionalOptions
                null, // postWriteAction
                CommandResponseHandling.Return,
                BsonDocumentSerializer.Instance,
                _messageEncoderSettings);

            ThrowIfKillCursorsCommandFailed(result, channel.ConnectionDescription.ConnectionId);
        }

        private async Task ExecuteKillCursorsCommandAsync(OperationContext operationContext, IChannelHandle channel)
        {
            var command = CreateKillCursorsCommand();
            var result = await channel.CommandAsync(
                operationContext,
                _channelSource.Session,
                null, // readPreference
                _collectionNamespace.DatabaseNamespace,
                command,
                null, // commandPayloads
                NoOpElementNameValidator.Instance,
                null, // additionalOptions
                null, // postWriteAction
                CommandResponseHandling.Return,
                BsonDocumentSerializer.Instance,
                _messageEncoderSettings)
                .ConfigureAwait(false);

            ThrowIfKillCursorsCommandFailed(result, channel.ConnectionDescription.ConnectionId);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (!_disposed)
                {
                    CloseIfNotAlreadyClosedFromDispose();

                    if (_channelSource != null)
                    {
                        _channelSource.Dispose();
                    }
                    _disposed = true;
                }
            }
        }

        private void CloseAfterFirstBatchFailure(IChannelHandle heldChannel)
        {
            try
            {
                CloseIfNotAlreadyClosed(heldChannel: heldChannel);
            }
            finally
            {
                Dispose();
            }
        }

        private async Task CloseAfterFirstBatchFailureAsync(IChannelHandle heldChannel)
        {
            try
            {
                await CloseIfNotAlreadyClosedAsync(heldChannel: heldChannel).ConfigureAwait(false);
            }
            finally
            {
                Dispose();
            }
        }

        private void CloseIfNotAlreadyClosed(IChannelHandle heldChannel = null, CancellationToken cancellationToken = default)
        {
            if (!_closed)
            {
                try
                {
                    if (_cursorId != 0)
                    {
                        try
                        {
                            KillCursors(heldChannel, cancellationToken);
                        }
                        catch
                        {
                            // ignore exceptions
                        }
                    }
                }
                finally
                {
                    _closed = true;
                }
            }
        }

        private async Task CloseIfNotAlreadyClosedAsync(IChannelHandle heldChannel = null, CancellationToken cancellationToken = default)
        {
            if (!_closed)
            {
                try
                {
                    if (_cursorId != 0)
                    {
                        try
                        {
                            await KillCursorsAsync(heldChannel, cancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            // ignore exceptions
                        }
                    }
                }
                finally
                {
                    _closed = true;
                }
            }
        }

        private void CloseIfNotAlreadyClosedFromDispose()
        {
            try
            {
                CloseIfNotAlreadyClosed(cancellationToken: CancellationToken.None);
            }
            catch
            {
                // ignore any exceptions from CloseIfNotAlreadyClosed when called from Dispose
            }
        }

        private void DisposeChannelSourceIfNoLongerNeeded()
        {
            if (_channelSource != null && _cursorId == 0)
            {
                _channelSource.Dispose();
                _channelSource = null;
            }
        }

        private CursorBatch<TDocument> GetNextBatch(CancellationToken cancellationToken)
        {
            // TODO: CSOT implement proper way to obtain the operationContext
            var operationContext = new OperationContext(null, cancellationToken);
            using (EventContext.BeginOperation(_operationId))
            using (var channel = _channelSource.GetChannel(operationContext))
            {
                return ExecuteGetMoreCommand(channel, cancellationToken);
            }
        }

        private async Task<CursorBatch<TDocument>> GetNextBatchAsync(CancellationToken cancellationToken)
        {
            // TODO: CSOT implement proper way to obtain the operationContext
            var operationContext = new OperationContext(null, cancellationToken);
            using (EventContext.BeginOperation(_operationId))
            using (var channel = await _channelSource.GetChannelAsync(operationContext).ConfigureAwait(false))
            {
                return await ExecuteGetMoreCommandAsync(channel, cancellationToken).ConfigureAwait(false);
            }
        }

        private bool IsMongoCursorNotFoundException(MongoCommandException exception)
        {
            return exception.Code == (int)ServerErrorCode.CursorNotFound;
        }

        private void KillCursors(IChannelHandle heldChannel, CancellationToken cancellationToken)
        {
            // TODO: CSOT implement proper way to obtain the operationContext
            var operationContext = new OperationContext(null, cancellationToken);
            using (EventContext.BeginOperation(_operationId))
            using (EventContext.BeginKillCursors(_collectionNamespace))
            using (var killCursorOperationContext = operationContext.WithTimeout(TimeSpan.FromSeconds(10)))
            {
                if (heldChannel != null)
                {
                    if (!heldChannel.Connection.IsExpired)
                    {
                        ExecuteKillCursorsCommand(killCursorOperationContext, heldChannel);
                    }
                    return;
                }

                using (var channel = _channelSource.GetChannel(killCursorOperationContext))
                {
                    if (!channel.Connection.IsExpired)
                    {
                        ExecuteKillCursorsCommand(killCursorOperationContext, channel);
                    }
                }
            }
        }

        private async Task KillCursorsAsync(IChannelHandle heldChannel, CancellationToken cancellationToken)
        {
            // TODO: CSOT implement proper way to obtain the operationContext
            var operationContext = new OperationContext(null, cancellationToken);
            using (EventContext.BeginOperation(_operationId))
            using (EventContext.BeginKillCursors(_collectionNamespace))
            using (var killCursorOperationContext = operationContext.WithTimeout(TimeSpan.FromSeconds(10)))
            {
                if (heldChannel != null)
                {
                    if (!heldChannel.Connection.IsExpired)
                    {
                        await ExecuteKillCursorsCommandAsync(killCursorOperationContext, heldChannel).ConfigureAwait(false);
                    }
                    return;
                }

                using (var channel = await _channelSource.GetChannelAsync(killCursorOperationContext).ConfigureAwait(false))
                {
                    if (!channel.Connection.IsExpired)
                    {
                        await ExecuteKillCursorsCommandAsync(killCursorOperationContext, channel).ConfigureAwait(false);
                    }
                }
            }
        }

        public bool MoveNext(CancellationToken cancellationToken)
        {
            ThrowIfDisposed();
            cancellationToken.ThrowIfCancellationRequested();

            bool hasMore;
            if (TryMoveNext(out hasMore))
            {
                return hasMore;
            }

            var batch = GetNextBatch(cancellationToken);
            SaveBatch(batch);
            return true;
        }

        public async Task<bool> MoveNextAsync(CancellationToken cancellationToken)
        {
            ThrowIfDisposed();
            cancellationToken.ThrowIfCancellationRequested();

            bool hasMore;
            if (TryMoveNext(out hasMore))
            {
                return hasMore;
            }

            var batch = await GetNextBatchAsync(cancellationToken).ConfigureAwait(false);
            SaveBatch(batch);
            return true;
        }

        private void SaveBatch(CursorBatch<TDocument> batch)
        {
            var documents = batch.Documents;

            _count += documents.Count;
            if (_limit > 0 && _count > _limit.Value)
            {
                var remove = _count - _limit.Value;
                var take = documents.Count - remove;
                documents = documents.Take(take).ToList();
                _count = _limit.Value;
            }

            _currentBatch = documents;
            _cursorId = batch.CursorId;
            _postBatchResumeToken = batch.PostBatchResumeToken;

            DisposeChannelSourceIfNoLongerNeeded();
        }

        private void SetFirstBatch(IReadOnlyList<TDocument> firstBatch)
        {
            _firstBatch = firstBatch;
            if (_limit > 0 && _firstBatch.Count > _limit)
            {
                _firstBatch = _firstBatch.Take(_limit.Value).ToList();
            }
            _count = _firstBatch.Count;
            _wasFirstBatchEmpty = firstBatch.Count == 0;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(GetType().Name);
            }
        }

        private void ThrowIfKillCursorsCommandFailed(BsonDocument commandResult, ConnectionId connectionId)
        {
            if (!commandResult.GetValue("ok", false).ToBoolean())
            {
                throw new MongoCommandException(connectionId, "Kill cursors command returned an error.", commandResult);
            }
            else
            {
                var notFoundCursors = commandResult["cursorsNotFound"].AsBsonArray;
                if (notFoundCursors.Count > 0)
                {
                    throw new MongoCursorNotFoundException(connectionId, _cursorId, commandResult);
                }

                var killedCursors = commandResult["cursorsKilled"].AsBsonArray.Select(c => c.ToInt64());
                if (!killedCursors.Contains(_cursorId))
                {
                    throw new MongoCommandException(connectionId, "Kill cursors command failed.", commandResult);
                }
            }
        }

        private bool TryMoveNext(out bool hasMore)
        {
            hasMore = false;

            if (_firstBatch != null)
            {
                _currentBatch = _firstBatch;
                _firstBatch = null;
                hasMore = true;
                return true;
            }

            if (_currentBatch == null)
            {
                return true;
            }

            if (_cursorId == 0 || (_limit > 0 && _count == _limit.Value))
            {
                _currentBatch = null;
                return true;
            }

            return false;
        }
    }
}
