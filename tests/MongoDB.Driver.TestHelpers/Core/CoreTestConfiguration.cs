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
using System.Diagnostics;
using System.Linq;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver.Authentication;
using MongoDB.Driver.Core.Bindings;
using MongoDB.Driver.Core.Clusters;
using MongoDB.Driver.Core.Configuration;
using MongoDB.Driver.Core.Misc;
using MongoDB.Driver.Core.Operations;
using MongoDB.Driver.Core.Servers;
using MongoDB.Driver.Core.WireProtocol.Messages.Encoders;
using MongoDB.Driver.TestHelpers;
using Xunit.Sdk;

namespace MongoDB.Driver
{
    public static class CoreTestConfiguration
    {
        #region static
        private static Lazy<IClusterInternal> s_cluster = new Lazy<IClusterInternal>(CreateCluster, isThreadSafe: true);
        private static readonly Lazy<ConnectionString> s_connectionString = new Lazy<ConnectionString>(CreateConnectionString, isThreadSafe: true);
        private static readonly Lazy<ConnectionString> s_connectionStringWithMultipleShardRouters = new Lazy<ConnectionString>(
            GetConnectionStringWithMultipleShardRouters, isThreadSafe: true);
        private static readonly Lazy<DatabaseNamespace> s_databaseNamespace = new Lazy<DatabaseNamespace>(GetDatabaseNamespace, isThreadSafe: true);
        private static readonly Lazy<TimeSpan> s_defaultServerSelectionTimeout = new Lazy<TimeSpan>(GetDefaultServerSelectionTimeout, isThreadSafe: true);
        private static readonly Lazy<int> s_maxWireVersion = new Lazy<int>(GetMaxWireVersion, isThreadSafe: true);
        private static readonly MessageEncoderSettings s_messageEncoderSettings = new MessageEncoderSettings();
        private static readonly Lazy<int> s_numberOfMongoses = new Lazy<int>(GetNumberOfMongoses, isThreadSafe: true);
        private static readonly Lazy<ServerApi> s_serverApi = new Lazy<ServerApi>(GetServerApi, isThreadSafe: true);
        private static readonly Lazy<SemanticVersion> s_serverVersion = new Lazy<SemanticVersion>(GetServerVersion, isThreadSafe: true);
        private static readonly Lazy<string> s_storageEngine = new Lazy<string>(GetStorageEngine, isThreadSafe: true);
        private static TraceSource s_traceSource;

        internal static IClusterInternal Cluster
        {
            get { return s_cluster.Value; }
        }

        public static ConnectionString ConnectionString
        {
            get { return s_connectionString.Value; }
        }

        public static ConnectionString ConnectionStringWithMultipleShardRouters
        {
            get => s_connectionStringWithMultipleShardRouters.Value;
        }

        // ConnectionString.ToString() is redacted, so tests that need a usable connection string must use these
        public static string UnredactedConnectionString => s_connectionString.Value.ToUnredactedString();

        public static string UnredactedConnectionStringWithMultipleShardRouters =>
            s_connectionStringWithMultipleShardRouters.Value.ToUnredactedString();

        public static DatabaseNamespace DatabaseNamespace
        {
            get { return s_databaseNamespace.Value; }
        }

        public static ICluster ClusterWithConnectedPrimary
        {
            get
            {
                var timeout = s_defaultServerSelectionTimeout.Value;
                var cluster = s_cluster.Value;
                if (!SpinWait.SpinUntil(() => cluster.Description.Servers.Any(s => s.Type == ServerType.ReplicaSetPrimary), timeout))
                {
                    throw new Exception($"The cluster didn't find a primary during {timeout}. The current cluster description: {cluster.Description}.");
                }

                return cluster;
            }
        }

        internal static MessageEncoderSettings MessageEncoderSettings
        {
            get { return s_messageEncoderSettings; }
        }

        public static int NumberOfMongoses => s_numberOfMongoses.Value;

        public static bool RequireApiVersion
        {
            get { return s_serverApi.Value != null; }
        }

        public static ServerApi ServerApi
        {
            get { return s_serverApi.Value; }
        }

        public static SemanticVersion ServerVersion => s_serverVersion.Value;

        public static int MaxWireVersion => s_maxWireVersion.Value;

        public static string StorageEngine => s_storageEngine.Value;

        public static TraceSource TraceSource
        {
            get { return s_traceSource; }
        }

        public static ClusterBuilder ConfigureCluster()
        {
            return ConfigureCluster(new ClusterBuilder());
        }

        public static ClusterBuilder ConfigureCluster(ClusterBuilder builder)
        {
            builder = builder
                .ConfigureWithConnectionString(s_connectionString.Value, s_serverApi.Value)
                .ConfigureCluster(c => c.With(serverSelectionTimeout: s_defaultServerSelectionTimeout.Value))
                .ConfigureServer(s =>
                {
                    if (Debugger.IsAttached)
                    {
                        s = s.With(heartbeatTimeout: TimeSpan.FromDays(1), serverMonitoringMode: ServerMonitoringMode.Poll);
                    }

                    return s;
                }); ;

            if (s_connectionString.Value.Tls.HasValue &&
                s_connectionString.Value.Tls.Value &&
                s_connectionString.Value.AuthMechanism != null &&
                s_connectionString.Value.AuthMechanism == MongoDBX509Authenticator.MechanismName)
            {
                var certificateFilename = Environment.GetEnvironmentVariable("MONGO_X509_CLIENT_CERTIFICATE_PATH");
                if (certificateFilename != null)
                {
                    builder.ConfigureSsl(ssl =>
                    {
                        var password = Environment.GetEnvironmentVariable("MONGO_X509_CLIENT_CERTIFICATE_PASSWORD");
                        X509Certificate cert;
                        if (password == null)
                        {
                            cert = X509CertificateLoader.LoadCertificateFromFile(certificateFilename);
                        }
                        else
                        {
                            cert = X509CertificateLoader.LoadPkcs12FromFile(certificateFilename, password);
                        }
                        return ssl.With(
                            clientCertificates: new[] { cert });
                    });
                }
            }

            if (TestServerCertificateValidator.IsConfigured &&
                __connectionString.Value.Tls.GetValueOrDefault(false) &&
                !__connectionString.Value.TlsInsecure.GetValueOrDefault(false))
            {
                // Trust the evergreen test CA without installing it into the OS trust store.
                builder = builder.ConfigureSsl(ssl => ssl.ServerCertificateValidationCallback == null
                    ? ssl.With(serverCertificateValidationCallback: new RemoteCertificateValidationCallback(TestServerCertificateValidator.Validate))
                    : ssl);
            }

            return ConfigureLogging(builder);
        }

        public static ClusterBuilder ConfigureLogging(ClusterBuilder builder)
        {
            var environmentVariable = Environment.GetEnvironmentVariable("MONGO_LOGGING");
            if (environmentVariable == null)
            {
                return builder;
            }

            SourceLevels defaultLevel;
            if (!Enum.TryParse<SourceLevels>(environmentVariable, ignoreCase: true, result: out defaultLevel))
            {
                return builder;
            }

            s_traceSource = new TraceSource("mongodb-tests", defaultLevel);
            s_traceSource.Listeners.Clear(); // remove the default listener
            var listener = new TextWriterTraceListener(Console.Out);
            listener.TraceOutputOptions = TraceOptions.DateTime;
            s_traceSource.Listeners.Add(listener);
            return builder.TraceWith(s_traceSource);
        }

        internal static IClusterInternal CreateCluster()
        {
            return CreateCluster(b => b);
        }

        internal static IClusterInternal CreateCluster(Func<ClusterBuilder, ClusterBuilder> postConfigurator, bool allowDataBearingServers = false)
        {
            var builder = new ClusterBuilder();
            builder = ConfigureCluster(builder);
            builder = postConfigurator(builder);
            return CreateCluster(builder, allowDataBearingServers);
        }

        internal static IClusterInternal CreateCluster(ClusterBuilder builder, bool allowDataBearingServers = false)
        {
            var expectedServerKey = allowDataBearingServers ? "Databearing" : "Writable";

            bool hasExpectedServer = false;
            var cluster = builder.BuildClusterInternal();
            cluster.DescriptionChanged += (o, e) =>
            {
                var anyExpectedServer = e.NewClusterDescription.Servers.Any(
                    description => allowDataBearingServers ? description.IsDataBearing : description.Type.IsWritable());
                if (s_traceSource != null)
                {
                    s_traceSource.TraceEvent(TraceEventType.Information, 0, $"CreateCluster: DescriptionChanged event handler called.");
                    s_traceSource.TraceEvent(TraceEventType.Information, 0, $"CreateCluster: any{expectedServerKey}Server = {anyExpectedServer}.");
                    s_traceSource.TraceEvent(TraceEventType.Information, 0, $"CreateCluster: new description: {e.NewClusterDescription.ToString()}.");
                }
                Volatile.Write(ref hasExpectedServer, anyExpectedServer);
            };
            if (s_traceSource != null)
            {
                s_traceSource.TraceEvent(TraceEventType.Information, 0, "CreateCluster: initializing cluster.");
            }
            cluster.Initialize();

            // wait until the cluster has connected to the expected server
            if (!SpinWait.SpinUntil(() => Volatile.Read(ref hasExpectedServer), TimeSpan.FromSeconds(30)))
            {
                var message = $"Test cluster has no {expectedServerKey.ToLower()} server. Client view of the cluster is {cluster.Description}.";
                throw new Exception(message);
            }

            if (s_traceSource != null)
            {
                s_traceSource.TraceEvent(TraceEventType.Information, 0, $"CreateCluster: {expectedServerKey.ToLower()} server found.");
            }

            return cluster;
        }

        public static CollectionNamespace GetCollectionNamespaceForTestClass(Type testClassType)
        {
            var collectionName = TruncateCollectionNameIfTooLong(s_databaseNamespace.Value, testClassType.Name);
            return new CollectionNamespace(s_databaseNamespace.Value, collectionName);
        }

        public static CollectionNamespace GetCollectionNamespaceForTestMethod(string className, string methodName)
        {
            var collectionName = TruncateCollectionNameIfTooLong(s_databaseNamespace.Value, $"{className}-{methodName}");
            return new CollectionNamespace(s_databaseNamespace.Value, collectionName);
        }

        public static string GetCryptSharedLibPath() => Environment.GetEnvironmentVariable("CRYPT_SHARED_LIB_PATH");

        public static ConnectionString CreateConnectionString() =>
            new(Environment.GetEnvironmentVariable("MONGODB_URI") ??
                Environment.GetEnvironmentVariable("MONGO_URI") ??
                "mongodb://localhost");

        private static ConnectionString GetConnectionStringWithMultipleShardRouters()
        {
            var uri = Environment.GetEnvironmentVariable("MONGODB_URI_WITH_MULTIPLE_MONGOSES") ?? "mongodb://localhost,localhost:27018";
            return new ConnectionString(uri);
        }

        private static DatabaseNamespace GetDatabaseNamespace()
        {
            if (!string.IsNullOrEmpty(s_connectionString.Value.DatabaseName))
            {
                return new DatabaseNamespace(s_connectionString.Value.DatabaseName);
            }

            var timestamp = DateTime.Now.ToString("MMddHHmm");
            return new DatabaseNamespace("Tests" + timestamp);
        }

        private static ServerApi GetServerApi()
        {
            var serverApiVersion = Environment.GetEnvironmentVariable("MONGODB_API_VERSION");

            if (serverApiVersion == null)
            {
                return null;
            }

            if (serverApiVersion != "1")
            {
                throw new ArgumentException($"Server API version \"{serverApiVersion}\" is not supported");
            }

            return new ServerApi(ServerApiVersion.V1);
        }

        public static DatabaseNamespace GetDatabaseNamespaceForTestClass(Type testClassType)
        {
            var databaseName = TruncateDatabaseNameIfTooLong(s_databaseNamespace.Value.DatabaseName + "-" + testClassType.Name);
            if (databaseName.Length >= 64)
            {
                databaseName = databaseName.Substring(0, 63);
            }
            return new DatabaseNamespace(databaseName);
        }

        private static int GetMaxWireVersion()
        {
            using (var session = StartSession())
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadBinding())
            {
                var command = new BsonDocument("hello", 1);
                var operation = new ReadCommandOperation<BsonDocument>(DatabaseNamespace.Admin, command, BsonDocumentSerializer.Instance, s_messageEncoderSettings);
                var response = operation.Execute(operationContext, binding);
                return response["maxWireVersion"].AsInt32;
            }
        }

        private static SemanticVersion GetServerVersion()
        {
            using (var session = StartSession())
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadBinding())
            {
                var command = new BsonDocument("buildinfo", 1);
                var operation = new ReadCommandOperation<BsonDocument>(DatabaseNamespace.Admin, command, BsonDocumentSerializer.Instance, s_messageEncoderSettings);
                var response = operation.Execute(operationContext, binding);
                return SemanticVersion.Parse(response["version"].AsString);
            }
        }

        public static BsonDocument GetServerParameters()
        {
            using (var session = StartSession())
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadBinding())
            {
                var command = new BsonDocument("getParameter", new BsonString("*"));
                var operation = new ReadCommandOperation<BsonDocument>(DatabaseNamespace.Admin, command, BsonDocumentSerializer.Instance, s_messageEncoderSettings);
                var serverParameters = operation.Execute(operationContext, binding);

                return serverParameters;
            }
        }

        public static bool ShouldSkipMongocryptdTests_SERVER_106469() =>
            RuntimeInformation.IsOSPlatform(OSPlatform.Windows) &&
            ServerVersion >= new SemanticVersion(8, 1, 9999);

        public static void SkipMongocryptdTests_SERVER_106469(bool checkForSharedLib = false)
        {
            if (ShouldSkipMongocryptdTests_SERVER_106469() &&
                (!checkForSharedLib || GetCryptSharedLibPath() == null))
            {
                throw new SkipException("Test skipped because of SERVER-106469.");
            }
        }

        internal static ICoreSessionHandle StartSession()
        {
            return StartSession(s_cluster.Value);
        }

        internal static ICoreSessionHandle StartSession(IClusterInternal cluster, CoreSessionOptions options = null)
        {
            if (AreSessionsSupported(cluster))
            {
                return cluster.StartSession(options);
            }
            else
            {
                return NoCoreSession.NewHandle();
            }
        }

        private static bool AreSessionsSupported(ICluster cluster)
        {
            SpinWait.SpinUntil(() => cluster.Description.Servers.Any(s => s.State == ServerState.Connected), TimeSpan.FromSeconds(30));
            return AreSessionsSupported(cluster.Description);
        }

        private static bool AreSessionsSupported(ClusterDescription clusterDescription)
        {
            return
                clusterDescription.Servers.Any(s => s.State == ServerState.Connected) &&
                (clusterDescription.LogicalSessionTimeout.HasValue || clusterDescription.Type == ClusterType.LoadBalanced);
        }

        private static IReadBindingHandle CreateReadBinding()
        {
            return CreateReadBinding(ReadPreference.Primary);
        }

        private static IReadBindingHandle CreateReadBinding(ReadPreference readPreference)
        {
            return CreateReadBinding(s_cluster.Value, readPreference);
        }

        private static IReadBindingHandle CreateReadBinding(IClusterInternal cluster, ReadPreference readPreference)
        {
            var binding = new ReadPreferenceBinding(cluster, readPreference);
            return new ReadBindingHandle(binding);
        }

        private static IReadWriteBindingHandle CreateReadWriteBinding(ICoreSessionHandle session)
        {
            var binding = new WritableServerBinding(s_cluster.Value);
            return new ReadWriteBindingHandle(binding);
        }

        private static IEnumerable<BsonDocument> FindDocuments(IClusterInternal cluster, CollectionNamespace collectionNamespace)
        {
            using (var session = StartSession(cluster))
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadBinding(cluster, ReadPreference.Primary))
            {
                var operation = new FindOperation<BsonDocument>(collectionNamespace, BsonDocumentSerializer.Instance, s_messageEncoderSettings);

                return operation.Execute(operationContext, binding).ToList();
            }
        }

        private static int GetNumberOfMongoses()
        {
            var clusterType = s_cluster.Value.Description.Type;
            if (clusterType == ClusterType.Sharded || clusterType == ClusterType.LoadBalanced)
            {
                var mongosCollection = new CollectionNamespace("config", "mongos");
                var mongosDocuments = FindDocuments(s_cluster.Value, mongosCollection).ToList();
                return mongosDocuments.Count;
            }
            else
            {
                throw new InvalidOperationException("Cluster is not sharded or load balanced.");
            }
        }

        private static TimeSpan GetDefaultServerSelectionTimeout()
        {
            var serverSelectionTimeoutString = Environment.GetEnvironmentVariable("MONGO_SERVER_SELECTION_TIMEOUT_MS");
            if (serverSelectionTimeoutString == null)
            {
                serverSelectionTimeoutString = "30000";
            }

            return TimeSpan.FromMilliseconds(int.Parse(serverSelectionTimeoutString));
        }

        private static string GetStorageEngine()
        {
            string result;

            var clusterType = s_cluster.Value.Description.Type;
            switch (clusterType)
            {
                case ClusterType.LoadBalanced:
                    // Load balancing only supported for servers higher than 50
                    result = "wiredTiger";
                    break;
                case ClusterType.Sharded:
                    {
                        // mongos cannot provide this data directly, so we need connection to a particular mongos shard
                        var shardsCollection = new CollectionNamespace("config", "shards");
                        var shards = FindDocuments(s_cluster.Value, shardsCollection).FirstOrDefault();
                        if (shards != null)
                        {
                            var fullHosts = shards["host"].AsString; // for example: "shard01/localhost:27018,localhost:27019,localhost:27020"
                            var firstHost = fullHosts.Substring(fullHosts.IndexOf('/') + 1).Split(',')[0];
                            using (var cluster = CreateCluster(
                                configurator => configurator.ConfigureCluster(cs => cs.With(endPoints: new[] { EndPointHelper.Parse(firstHost) })),
                                allowDataBearingServers: true))
                            {
                                result = GetStorageEngineForCluster(cluster);
                            }
                        }
                        else
                        {
                            throw new InvalidOperationException("mongos has not been found.");
                        }
                        break;
                    }

                default:
                    result = GetStorageEngineForCluster(s_cluster.Value);
                    break;
            }

            return result ?? "wiredTiger";

            string GetStorageEngineForCluster(IClusterInternal cluster)
            {
                var command = new BsonDocument("serverStatus", 1);
                using (var session = StartSession(cluster))
                using (var operationContext = new OperationContext(session))
                using (var binding = CreateReadBinding(cluster, ReadPreference.PrimaryPreferred))
                {
                    var operation = new ReadCommandOperation<BsonDocument>(DatabaseNamespace.Admin, command, BsonDocumentSerializer.Instance, s_messageEncoderSettings);

                    var response = operation.Execute(operationContext, binding);
                    if (response.TryGetValue("storageEngine", out var storageEngine) && storageEngine.AsBsonDocument.TryGetValue("name", out var name))
                    {
                        return name.AsString;
                    }

                    return null;
                }
            }
        }

        public static void TearDown()
        {
            if (s_cluster.IsValueCreated)
            {
                // TODO: DropDatabase
                //DropDatabase();
                s_cluster.Value.Dispose();
                s_cluster = new Lazy<IClusterInternal>(CreateCluster, isThreadSafe: true);
            }
        }

        private static string TruncateCollectionNameIfTooLong(DatabaseNamespace databaseNamespace, string collectionName)
        {
            var fullNameLength = databaseNamespace.DatabaseName.Length + 1 + collectionName.Length;
            if (fullNameLength <= 120)
            {
                return collectionName;
            }
            else
            {
                var maxCollectionNameLength = 120 - (databaseNamespace.DatabaseName.Length + 1);
                return collectionName.Substring(0, maxCollectionNameLength - 1);
            }
        }

        private static string TruncateDatabaseNameIfTooLong(string databaseName)
        {
            if (databaseName.Length < 64)
            {
                return databaseName;
            }
            else
            {
                return databaseName.Substring(0, 63);
            }
        }
        #endregion
    }
}
