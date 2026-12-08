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
using System.Net.Sockets;
using System.Threading;
using MongoDB.Driver.Core.Configuration;
using MongoDB.Driver.Core.Connections;
using MongoDB.Driver.Core.Misc;

namespace MongoDB.Driver.Configuration;

/// <summary>
/// Configures the socket level settings and wire compression a <see cref="MongoClient"/> uses to reach
/// the servers.
/// </summary>
public sealed class NetworkBuilder
{
    internal NetworkBuilder()
    {
        Compressors = new();
        ConnectTimeout = MongoDefaults.ConnectTimeout;
        SocketTimeout = MongoDefaults.SocketTimeout != TimeSpan.Zero ? MongoDefaults.SocketTimeout : Timeout.InfiniteTimeSpan;
    }

    /// <summary>
    /// Gets the compressors offered to the server, in preference order. The connection uses the
    /// first one the server also supports, or no compression if there is no overlap.
    /// </summary>
    public List<CompressorConfiguration> Compressors
    {
        get;
    }

    /// <summary>
    /// Gets or sets how long to wait for a socket to connect. Must be infinite or greater than zero;
    /// a zero timeout would fail every connection attempt that does not complete immediately.
    /// Defaults to <see cref="MongoDefaults.ConnectTimeout"/> (30 seconds).
    /// </summary>
    public TimeSpan ConnectTimeout
    {
        get;
        set => field = Ensure.IsInfiniteOrGreaterThanZero(value, nameof(ConnectTimeout));
    }

    /// <summary>
    /// Gets or sets a value indicating whether IPv6 addresses are tried before IPv4 addresses when a server
    /// host name resolves to both. Every resolved address is still tried, so the other address family is used
    /// as a fallback. Has no effect on servers given as an IP address. The default value is <c>false</c>,
    /// which tries IPv4 addresses first.
    /// </summary>
    public bool IPv6
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets a delegate that is called with every socket once it is connected, after the driver has
    /// applied its own socket settings, so that it can set additional socket options (for example buffer sizes,
    /// keep-alive or linger). The default value is <c>null</c>.
    /// </summary>
    public Action<Socket> SocketConfigurator
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the socket read and write timeout. Must be infinite or greater than zero.
    /// <see cref="Timeout.InfiniteTimeSpan"/>, the default, means that the driver applies no socket timeout:
    /// a read waits until data arrives, the operation's own timeout or cancellation ends it, or the operating
    /// system's TCP keep-alive detects that the connection is dead.
    /// </summary>
    public TimeSpan SocketTimeout
    {
        get;
        set => field = Ensure.IsInfiniteOrGreaterThanZero(value, nameof(SocketTimeout));
    }

    /// <summary>
    /// Gets or sets the SOCKS5 proxy the client connects through. The default value is <c>null</c>,
    /// which connects directly.
    /// </summary>
    public Socks5ProxySettings Socks5Proxy
    {
        get;
        set;
    }

    internal void ApplyConnectionString(ConnectionString connectionString)
    {
        Compressors.AddRange(connectionString.Compressors);
        if (connectionString.ConnectTimeout.HasValue)
        {
            ConnectTimeout = ZeroToInfinite(connectionString.ConnectTimeout.Value);
        }
        if (connectionString.Ipv6.HasValue)
        {
            IPv6 = connectionString.Ipv6.Value;
        }
        if (connectionString.SocketTimeout.HasValue)
        {
            SocketTimeout = ZeroToInfinite(connectionString.SocketTimeout.Value);
        }
        if (!string.IsNullOrEmpty(connectionString.ProxyHost))
        {
            Socks5Proxy = Socks5ProxySettings.Create(
                connectionString.ProxyHost,
                connectionString.ProxyPort,
                connectionString.ProxyUsername,
                connectionString.ProxyPassword);
        }
    }

    internal void Validate()
    {
        if (Compressors.Contains(null))
        {
            throw new MongoConfigurationException($"{nameof(Compressors)} cannot contain null.");
        }

        // There are only a few compressor types, so a nested loop is cheaper than allocating a set.
        for (var i = 0; i < Compressors.Count - 1; i++)
        {
            var type = Compressors[i].Type;
            for (var j = i + 1; j < Compressors.Count; j++)
            {
                if (Compressors[j].Type == type)
                {
                    throw new MongoConfigurationException(
                        $"{nameof(Compressors)} contains the {type} compressor more than once. The server negotiates compression by type, so each type can be listed only once.");
                }
            }
        }
    }

    private static TimeSpan ZeroToInfinite(TimeSpan value)
        => value == TimeSpan.Zero ? Timeout.InfiniteTimeSpan : value;
}
