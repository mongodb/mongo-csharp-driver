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

namespace MongoDB.Bson.IO;

/// <summary>
/// Represents a source of chunks optimized for input buffers.
/// </summary>
public sealed class InputBufferChunkSource : IBsonChunkSource
{
    private const int DefaultMaxChunkSize = 1 * 1024 * 1024;
    private const int DefaultMaxUnpooledChunkSize = 4 * 1024;
    private const int DefaultMinChunkSize = 16 * 1024;

    private readonly IBsonChunkSource _baseSource;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="InputBufferChunkSource"/> class.
    /// </summary>
    /// <param name="baseSource">The chunk source.</param>
    /// <param name="maxUnpooledChunkSize">The maximum size of an unpooled chunk.</param>
    /// <param name="minChunkSize">The minimum size of a chunk.</param>
    /// <param name="maxChunkSize">The maximum size of a chunk.</param>
    public InputBufferChunkSource(
        IBsonChunkSource baseSource,
        int maxUnpooledChunkSize = DefaultMaxUnpooledChunkSize,
        int minChunkSize = DefaultMinChunkSize,
        int maxChunkSize = DefaultMaxChunkSize)
    {
        if (baseSource == null)
        {
            throw new ArgumentNullException(nameof(baseSource));
        }
        if (maxUnpooledChunkSize < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxUnpooledChunkSize));
        }
        if (minChunkSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minChunkSize));
        }
        if (maxChunkSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxChunkSize));
        }
        if (!PowerOf2.IsPowerOf2(minChunkSize))
        {
            throw new ArgumentException($"{nameof(minChunkSize)} is not a power of 2.", nameof(minChunkSize));
        }
        if (!PowerOf2.IsPowerOf2(maxChunkSize))
        {
            throw new ArgumentException($"{nameof(maxChunkSize)} is not a power of 2.", nameof(maxChunkSize));
        }
        if (maxChunkSize < minChunkSize)
        {
            throw new ArgumentException($"{nameof(maxChunkSize)} is less than {nameof(minChunkSize)}", nameof(maxChunkSize));
        }

        _baseSource = baseSource;
        MaxUnpooledChunkSize = maxUnpooledChunkSize;
        MinChunkSize = minChunkSize;
        MaxChunkSize = maxChunkSize;
    }

    /// <summary>
    /// Gets the base source.
    /// </summary>
    /// <value>
    /// The base source.
    /// </value>
    public IBsonChunkSource BaseSource
    {
        get
        {
            ThrowIfDisposed();
            return _baseSource;
        }
    }

    /// <summary>
    /// Gets the maximum size of a chunk.
    /// </summary>
    /// <value>
    /// The maximum size of a chunk.
    /// </value>
    public int MaxChunkSize { get; }

    /// <summary>
    /// Gets the minimum size of a chunk.
    /// </summary>
    /// <value>
    /// The minimum size of a chunk.
    /// </value>
    public int MinChunkSize { get; }

    /// <summary>
    /// Gets the maximum size of an unpooled chunk.
    /// </summary>
    /// <value>
    /// The maximum size of an unpooled chunk.
    /// </value>
    public int MaxUnpooledChunkSize { get; }

    /// <inheritdoc/>
    public void Dispose()
    {
        _disposed = true;
    }

    /// <inheritdoc/>
    public IBsonChunk GetChunk(int requestedSize)
    {
        if (requestedSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(requestedSize));
        }
        ThrowIfDisposed();

        if (requestedSize <= MaxUnpooledChunkSize)
        {
            return new ByteArrayChunk(requestedSize);
        }

        var powerOf2Size = PowerOf2.RoundUpToPowerOf2(requestedSize);
        if (powerOf2Size - requestedSize > MinChunkSize)
        {
            powerOf2Size = powerOf2Size / 2;
        }
        var chunkSize = Math.Max(Math.Min(powerOf2Size, MaxChunkSize), MinChunkSize);

        return _baseSource.GetChunk(chunkSize);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(GetType().Name);
        }
    }
}
