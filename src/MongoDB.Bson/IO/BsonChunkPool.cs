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
using System.Threading;

namespace MongoDB.Bson.IO;

/// <summary>
/// Represents a pool of chunks.
/// </summary>
public sealed class BsonChunkPool : IBsonChunkSource
{
    #region static
    /// <summary>
    /// Gets or sets the default chunk pool.
    /// </summary>
    /// <value>
    /// The default chunk pool.
    /// </value>
    public static BsonChunkPool Default
    {
        get;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            field = value;
        }
    } = new BsonChunkPool(8192, 64 * 1024); // 512MiB of 64KiB chunks
    #endregion

    private Stack<ReferenceCountedChunk> _chunks = new Stack<ReferenceCountedChunk>();
    private bool _disposed;
    private readonly object _lock = new object();

    /// <summary>
    /// Initializes a new instance of the <see cref="BsonChunkPool"/> class.
    /// </summary>
    /// <param name="maxChunkCount">The maximum number of chunks to keep in the pool.</param>
    /// <param name="chunkSize">The size of each chunk.</param>
    public BsonChunkPool(int maxChunkCount, int chunkSize)
    {
        if (maxChunkCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxChunkCount));
        }
        if (chunkSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(chunkSize));
        }

        MaxChunkCount = maxChunkCount;
        ChunkSize = chunkSize;
    }

    /// <summary>
    /// Gets the chunk size.
    /// </summary>
    /// <value>
    /// The chunk size.
    /// </value>
    public int ChunkSize { get; }

    /// <summary>
    /// Gets the maximum size of the pool.
    /// </summary>
    /// <value>
    /// The maximum size of the pool.
    /// </value>
    public int MaxChunkCount { get; }

    /// <summary>
    /// Gets the size of the pool.
    /// </summary>
    /// <value>
    /// The size of the pool.
    /// </value>
    public int ChunkCount
    {
        get
        {
            lock (_lock)
            {
                return _chunks.Count;
            }
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            _chunks = null;
        }
    }

    /// <inheritdoc/>
    public IBsonChunk GetChunk(int requestedSize)
    {
        ThrowIfDisposed();

        ReferenceCountedChunk referenceCountedChunk = null;
        lock (_lock)
        {
            if (_chunks.Count > 0)
            {
                referenceCountedChunk = _chunks.Pop();
            }
        }

        if (referenceCountedChunk == null)
        {
            var chunk = new byte[ChunkSize];
            referenceCountedChunk = new ReferenceCountedChunk(chunk, this);
        }

        return new DisposableChunk(referenceCountedChunk);
    }

    private void ReleaseChunk(ReferenceCountedChunk chunk)
    {
        if (!_disposed)
        {
            lock (_lock)
            {
                if (_chunks.Count < MaxChunkCount)
                {
                    _chunks.Push(chunk);
                }
                // otherwise just let it get garbage collected
            }
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(GetType().Name);
        }
    }

    private sealed class DisposableChunk : IBsonChunk
    {
        private bool _disposed;
        private readonly ReferenceCountedChunk _referenceCountedChunk;

        public DisposableChunk(ReferenceCountedChunk referenceCountedChunk)
        {
            _referenceCountedChunk = referenceCountedChunk;
            _referenceCountedChunk.IncrementReferenceCount();
        }

        public ArraySegment<byte> Bytes
        {
            get
            {
                ThrowIfDisposed();
                return new ArraySegment<byte>(_referenceCountedChunk.Chunk);
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                _referenceCountedChunk.DecrementReferenceCount();
            }
        }

        public IBsonChunk Fork()
        {
            ThrowIfDisposed();
            return new DisposableChunk(_referenceCountedChunk);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(GetType().Name);
            }
        }
    }

    private sealed class ReferenceCountedChunk
    {
        private readonly BsonChunkPool _pool;
        private int _referenceCount;

        public ReferenceCountedChunk(byte[] chunk, BsonChunkPool pool)
        {
            Chunk = chunk;
            _pool = pool;
        }

        public byte[] Chunk { get; }

        public void DecrementReferenceCount()
        {
            if (Interlocked.Decrement(ref _referenceCount) == 0)
            {
                _pool.ReleaseChunk(this);
            }
        }

        public void IncrementReferenceCount()
        {
            Interlocked.Increment(ref _referenceCount);
        }
    }
}
