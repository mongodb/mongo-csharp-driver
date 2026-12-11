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
using System.Text;
using MongoDB.Bson.IO;
using MongoDB.Driver.Core.Misc;

namespace MongoDB.Driver
{
    /// <summary>
    /// Default values for various Mongo settings.
    /// </summary>
    public static class MongoDefaults
    {
        private static bool s_assignIdOnInsert = true;
        private static string s_authenticationMechanism = null;
        private static TimeSpan s_connectTimeout = TimeSpan.FromSeconds(30);
        private static TimeSpan s_localThreshold = TimeSpan.FromMilliseconds(15);
        private static TimeSpan s_maxConnectionIdleTime = TimeSpan.FromMinutes(10);
        private static TimeSpan s_maxConnectionLifeTime = TimeSpan.FromMinutes(30);
        private static int s_maxBatchCount = 1000;
        private static int s_maxConnectionPoolSize = 100;
        private static int s_maxMessageLength = 16000000; // 16MB (not 16 MiB!)
        private static int s_minConnectionPoolSize = 0;
        private static TimeSpan s_operationTimeout = TimeSpan.FromSeconds(30);
        private static UTF8Encoding s_readEncoding = Utf8Encodings.Strict;
        private static TimeSpan s_serverSelectionTimeout = TimeSpan.FromSeconds(30);
        private static TimeSpan s_socketTimeout = TimeSpan.Zero; // use operating system default (presumably infinite)
        private static int s_tcpReceiveBufferSize = 64 * 1024; // 64KiB (note: larger than 2MiB fails on Mac using Mono)
        private static int s_tcpSendBufferSize = 64 * 1024; // 64KiB (TODO: what is the optimum value for the buffers?)
        private static TimeSpan s_waitQueueTimeout = TimeSpan.FromMinutes(2); // default wait queue timeout is 2 minutes
        private static UTF8Encoding s_writeEncoding = Utf8Encodings.Strict;
        private static int s_maxDocumentSize = 4 * 1024 * 1024; // 4 MiB. Original MongoDB max document size

        /// <summary>
        /// Gets or sets whether the driver should assign a value to empty Ids on Insert.
        /// </summary>
        public static bool AssignIdOnInsert
        {
            get { return s_assignIdOnInsert; }
            set { s_assignIdOnInsert = value; }
        }

        /// <summary>
        /// Gets or sets the default authentication mechanism.
        /// </summary>
        public static string AuthenticationMechanism
        {
            get { return s_authenticationMechanism; }
            set { s_authenticationMechanism = value; }
        }

        /// <summary>
        /// Gets or sets the connect timeout.
        /// </summary>
        public static TimeSpan ConnectTimeout
        {
            get { return s_connectTimeout; }
            set { s_connectTimeout = value; }
        }

        /// <summary>
        /// Gets or sets the default local threshold.
        /// </summary>
        public static TimeSpan LocalThreshold
        {
            get { return s_localThreshold; }
            set { s_localThreshold = value; }
        }

        /// <summary>
        /// Gets or sets the maximum batch count.
        /// </summary>
        public static int MaxBatchCount
        {
            get { return s_maxBatchCount; }
            set { s_maxBatchCount = value; }
        }

        /// <summary>
        /// Gets or sets the max connection idle time.
        /// </summary>
        public static TimeSpan MaxConnectionIdleTime
        {
            get { return s_maxConnectionIdleTime; }
            set { s_maxConnectionIdleTime = value; }
        }

        /// <summary>
        /// Gets or sets the max connection life time.
        /// </summary>
        public static TimeSpan MaxConnectionLifeTime
        {
            get { return s_maxConnectionLifeTime; }
            set { s_maxConnectionLifeTime = value; }
        }

        /// <summary>
        /// Gets or sets the max connection pool size.
        /// </summary>
        public static int MaxConnectionPoolSize
        {
            get { return s_maxConnectionPoolSize; }
            set { s_maxConnectionPoolSize = Ensure.IsGreaterThanZero(value, nameof(MaxConnectionPoolSize)); }
        }

        /// <summary>
        /// Gets or sets the max document size
        /// </summary>
        public static int MaxDocumentSize
        {
            get { return s_maxDocumentSize; }
            set { s_maxDocumentSize = value; }
        }

        /// <summary>
        /// Gets or sets the max message length.
        /// </summary>
        public static int MaxMessageLength
        {
            get { return s_maxMessageLength; }
            set { s_maxMessageLength = value; }
        }

        /// <summary>
        /// Gets or sets the min connection pool size.
        /// </summary>
        public static int MinConnectionPoolSize
        {
            get { return s_minConnectionPoolSize; }
            set { s_minConnectionPoolSize = value; }
        }

        /// <summary>
        /// Gets or sets the operation timeout.
        /// </summary>
        public static TimeSpan OperationTimeout
        {
            get { return s_operationTimeout; }
            set { s_operationTimeout = value; }
        }

        /// <summary>
        /// Gets or sets the Read Encoding.
        /// </summary>
        public static UTF8Encoding ReadEncoding
        {
            get { return s_readEncoding; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }
                s_readEncoding = value;
            }
        }

        /// <summary>
        /// Gets or sets the server selection timeout.
        /// </summary>
        public static TimeSpan ServerSelectionTimeout
        {
            get { return s_serverSelectionTimeout; }
            set { s_serverSelectionTimeout = value; }
        }

        /// <summary>
        /// Gets or sets the socket timeout.
        /// </summary>
        public static TimeSpan SocketTimeout
        {
            get { return s_socketTimeout; }
            set { s_socketTimeout = value; }
        }

        /// <summary>
        /// Gets or sets the TCP receive buffer size.
        /// </summary>
        public static int TcpReceiveBufferSize
        {
            get { return s_tcpReceiveBufferSize; }
            set { s_tcpReceiveBufferSize = value; }
        }

        /// <summary>
        /// Gets or sets the TCP send buffer size.
        /// </summary>
        public static int TcpSendBufferSize
        {
            get { return s_tcpSendBufferSize; }
            set { s_tcpSendBufferSize = value; }
        }

        /// <summary>
        /// Gets or sets the wait queue timeout.
        /// </summary>
        public static TimeSpan WaitQueueTimeout
        {
            get { return s_waitQueueTimeout; }
            set { s_waitQueueTimeout = value; }
        }

        /// <summary>
        /// Gets or sets the Write Encoding.
        /// </summary>
        public static UTF8Encoding WriteEncoding
        {
            get { return s_writeEncoding; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }
                s_writeEncoding = value;
            }
        }
    }
}
