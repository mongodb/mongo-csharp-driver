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
using System.Net.Sockets;
using System.Security.Authentication;
using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver.Compression;
using MongoDB.Driver.Configuration;
using MongoDB.Driver.Core.Clusters.ServerSelectors;
using MongoDB.Driver.Core.Configuration;
using MongoDB.Driver.Core.Connections;
using MongoDB.Driver.Core.Events;
using MongoDB.Driver.Core.Servers;
using MongoDB.TestHelpers.XunitExtensions;
using Moq;
using Xunit;

namespace MongoDB.Driver.Tests
{
    public class ClusterKeyTests
    {
        private const string Key1 = "Mng0NCt4ZHVUYUJCa1kxNkVyNUR1QURhZ2h2UzR2d2RrZzh0cFBwM3R6NmdWMDFBMUN3YkQ5aXRRMkhGRGdQV09wOGVNYUMxT2k3NjZKelhaQmRCZGJkTXVyZG9uSjFk";
        private const string Key2 = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA";

        [Fact]
        public void Equals_should_return_true_if_all_fields_are_equal()
        {
            var subject1 = CreateSubject();
            var subject2 = CreateSubject();
            subject1.Should().NotBeSameAs(subject2);
            subject1.Equals(subject2).Should().BeTrue();
            subject1.GetHashCode().Should().Be(subject2.GetHashCode());
        }

        [Fact]
        public void Equals_should_return_true_if_only_SerializationDomain_differs()
        {
            var settings1 = new MongoClientSettings
            {
                SerializationDomain = BsonSerializationDomain.CreateWithDefaultConfiguration("A")
            };
            var settings2 = new MongoClientSettings
            {
                SerializationDomain = BsonSerializationDomain.CreateWithDefaultConfiguration("B")
            };

            var key1 = settings1.ToClusterKey();
            var key2 = settings2.ToClusterKey();

            key1.Should().NotBeSameAs(key2);
            key1.Equals(key2).Should().BeTrue();
            key1.GetHashCode().Should().Be(key2.GetHashCode());
        }

        [Theory]
        [InlineData("AllowInsecureTls", true)]
        [InlineData("ApplicationName", true)]
        [InlineData("BypassQueryAnalysis", true)]
        [InlineData("ClusterConfigurator", true)]
        [InlineData("Compressors", true)]
        [InlineData("ConnectTimeout", true)]
        [InlineData("Credential", false)]
        [InlineData("DirectConnection", true)]
        [InlineData("libraryInfo", true)]
        [InlineData("EncryptedFieldsMap", true)]
        [InlineData("HeartbeatInterval", true)]
        [InlineData("HeartbeatTimeout", true)]
        [InlineData("IPv6", true)]
        [InlineData("KmsProviders", true)]
        [InlineData("MaxConnecting", true)]
        [InlineData("MaxConnectionIdleTime", true)]
        [InlineData("MaxConnectionLifeTime", true)]
        [InlineData("MaxConnectionPoolSize", true)]
        [InlineData("MinConnectionPoolSize", true)]
        [InlineData("ReceiveBufferSize", true)]
        [InlineData("ReplicaSetName", true)]
        [InlineData("LoadBalanced", true)]
        [InlineData("LocalThreshold", true)]
        [InlineData("SchemaMap", true)]
        [InlineData("Scheme", true)]
        [InlineData("SendBufferSize", true)]
        [InlineData("ServerApi", true)]
        [InlineData("Servers", false)]
        [InlineData("ServerMonitoringMode", true)]
        [InlineData("ServerSelectionTimeout", true)]
        [InlineData("SocketTimeout", true)]
        [InlineData("Socks5ProxySettings", true)]
        [InlineData("SrvAllowedHostsSuffix", true)]
        [InlineData("SrvMaxHosts", true)]
        [InlineData("SslSettings", true)]
        [InlineData("TracingOptions", true)]
        [InlineData("UseTls", true)]
        [InlineData("WaitQueueTimeout", true)]
        public void Equals_should_return_false_if_any_field_is_not_equal(string notEqualFieldName, bool expectEqualHashCode)
        {
            var subject1 = CreateSubject();
            var subject2 = CreateSubject(notEqualFieldName);
            subject1.Should().NotBeSameAs(subject2);
            subject1.Equals(subject2).Should().BeFalse();
            subject1.GetHashCode().Equals(subject2.GetHashCode()).Should().Be(expectEqualHashCode);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        public void Equals_should_return_false_if_kms_providers_have_different_records_count(
            bool skipTheLastMainRecord,
            bool skipTheLastNestedRecord)
        {
            var kmsProvider1 = GetKmsProviders();
            var kmsProvider2 = GetKmsProviders(skipTheLastMainRecord: skipTheLastMainRecord, skipTheLastNestedRecord: skipTheLastNestedRecord);

            var subject1 = CreateSubjectWith(kmsProvidersValue: kmsProvider1);
            var subject2 = CreateSubjectWith(kmsProvidersValue: kmsProvider2);
            subject1.Should().NotBe(subject2);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        public void Equals_should_return_true_if_kms_providers_have_the_same_items_but_with_different_order(
            bool withReverseInMainKeys,
            bool withReverseInNestedKeys)
        {
            var kmsProviders1 = GetKmsProviders();
            var kmsProviders2 = GetKmsProviders(withReverseInMainKeys: withReverseInMainKeys, withReverseInNestedKeys: withReverseInNestedKeys);

            var subject1 = CreateSubjectWith(kmsProvidersValue: kmsProviders1);
            var subject2 = CreateSubjectWith(kmsProvidersValue: kmsProviders2);
            subject1.Should().Be(subject2);
        }

        [Theory]
        [ParameterAttributeData]
        public void Equals_should_return_true_if_schema_maps_have_the_same_items_but_with_different_order(
            [Values(false, true)] bool withReverse)
        {
            var schemaMap1 = GetMaps();
            var schemaMap2 = GetMaps(withReverse: withReverse);

            var subject1 = CreateSubjectWith(schemaMapValue: schemaMap1);
            var subject2 = CreateSubjectWith(schemaMapValue: schemaMap2);
            subject1.Should().Be(subject2);
        }

        [Theory]
        [ParameterAttributeData]
        public void Equals_should_return_true_if_encryptedFields_maps_have_the_same_items_but_with_different_order(
            [Values(false, true)] bool withReverse)
        {
            var map1 = GetMaps();
            var map2 = GetMaps(withReverse: withReverse);

            var subject1 = CreateSubjectWith(encryptedFieldsMap: map1);
            var subject2 = CreateSubjectWith(encryptedFieldsMap: map2);
            subject1.Should().Be(subject2);
        }

        // private methods
        [Fact]
        public void Equals_should_return_true_if_the_builder_cluster_configurations_are_equal()
        {
            var preServerSelector = Mock.Of<IServerSelector>();
            Action<Socket> socketConfigurator = _ => { };

            var key1 = CreateBuilderClusterKey(preServerSelector, socketConfigurator, TimeSpan.FromSeconds(30));
            var key2 = CreateBuilderClusterKey(preServerSelector, socketConfigurator, TimeSpan.FromSeconds(30));

            key1.ClusterConfigurator.Should().NotBeSameAs(key2.ClusterConfigurator);
            key1.Equals(key2).Should().BeTrue();
            key1.GetHashCode().Should().Be(key2.GetHashCode());
        }

        [Fact]
        public void Equals_should_return_false_if_the_builder_cluster_configurations_differ()
        {
            var preServerSelector = Mock.Of<IServerSelector>();
            Action<Socket> socketConfigurator = _ => { };
            var key = CreateBuilderClusterKey(preServerSelector, socketConfigurator, TimeSpan.FromSeconds(30));

            key.Equals(CreateBuilderClusterKey(Mock.Of<IServerSelector>(), socketConfigurator, TimeSpan.FromSeconds(30))).Should().BeFalse();
            key.Equals(CreateBuilderClusterKey(preServerSelector, _ => { }, TimeSpan.FromSeconds(30))).Should().BeFalse();
            key.Equals(CreateBuilderClusterKey(preServerSelector, socketConfigurator, TimeSpan.FromSeconds(31))).Should().BeFalse();
            key.Equals(CreateBuilderClusterKey(null, socketConfigurator, TimeSpan.FromSeconds(30))).Should().BeFalse();
        }

        [Fact]
        public void Equals_should_return_false_if_the_builders_subscribed_different_subscribers()
        {
            var subscriber = Mock.Of<IEventSubscriber>();

            var sameSubscriber1 = MongoClientBuilder.FromEndPoints("host1").Diagnostics(d => d.Subscribe(subscriber)).ToMongoClientSettings().ToClusterKey();
            var sameSubscriber2 = MongoClientBuilder.FromEndPoints("host1").Diagnostics(d => d.Subscribe(subscriber)).ToMongoClientSettings().ToClusterKey();
            var otherSubscriber = MongoClientBuilder.FromEndPoints("host1").Diagnostics(d => d.Subscribe(Mock.Of<IEventSubscriber>())).ToMongoClientSettings().ToClusterKey();
            var sameHandler1 = MongoClientBuilder.FromEndPoints("host1").Diagnostics(d => d.Subscribe<ClusterOpeningEvent>(_ => { })).ToMongoClientSettings().ToClusterKey();

            sameSubscriber1.Equals(sameSubscriber2).Should().BeTrue();
            sameSubscriber1.Equals(otherSubscriber).Should().BeFalse();
            sameSubscriber1.Equals(sameHandler1).Should().BeFalse();
        }

        [Fact]
        public void Equals_should_return_true_if_neither_builder_has_a_cluster_configuration()
        {
            var key1 = MongoClientBuilder.FromEndPoints("host1").ToMongoClientSettings().ToClusterKey();
            var key2 = MongoClientBuilder.FromEndPoints("host1").ToMongoClientSettings().ToClusterKey();

            key1.ClusterConfigurator.Should().BeNull();
            key1.Equals(key2).Should().BeTrue();
        }

        [Fact]
        public void Equals_should_not_treat_a_builder_cluster_configuration_as_equal_to_a_user_configurator()
        {
            var builderKey = MongoClientBuilder.FromEndPoints("host1")
                .ConnectionPool(pool => pool.MaintenanceInterval = TimeSpan.FromSeconds(30))
                .ToMongoClientSettings().ToClusterKey();
            var settings = MongoClientBuilder.FromEndPoints("host1").ToMongoClientSettings();
            settings.ClusterConfigurator = _ => { };
            var userKey = settings.ToClusterKey();

            builderKey.Equals(userKey).Should().BeFalse();
            userKey.Equals(builderKey).Should().BeFalse();
        }

        private static ClusterKey CreateBuilderClusterKey(IServerSelector preServerSelector, Action<Socket> socketConfigurator, TimeSpan maintenanceInterval)
            => MongoClientBuilder.FromEndPoints("host1")
                .Operations(operations => operations.PreServerSelector = preServerSelector)
                .Network(network => network.SocketConfigurator = socketConfigurator)
                .ConnectionPool(pool => pool.MaintenanceInterval = maintenanceInterval)
                .ToMongoClientSettings()
                .ToClusterKey();

        private ClusterKey CreateSubject(string notEqualFieldName = null)
        {
            var allowInsecureTls = true;
            var applicationName = "app1";
            var bypassQueryAnalysis = false;
            var clusterConfigurator = new Action<ClusterBuilder>(b => { });
            var compressors = new CompressorConfiguration[0];
            var connectTimeout = TimeSpan.FromSeconds(1);
            var credential = MongoCredential.CreateCredential("source", "username", "password");
            var directConnection = false;
            var libraryInfo = new LibraryInfo("name", "1.0.0");
            var encryptedFieldsMap = new Dictionary<string, BsonDocument>();
            var heartbeatInterval = TimeSpan.FromSeconds(7);
            var heartbeatTimeout = TimeSpan.FromSeconds(8);
            var ipv6 = false;
            var kmsProviders = new Dictionary<string, IReadOnlyDictionary<string, object>>();
            var loadBalanced = true;
            var localThreshold = TimeSpan.FromMilliseconds(20);
            var loggingSettings = new LoggingSettings();
            var maxConnecting = 3;
            var maxConnectionIdleTime = TimeSpan.FromSeconds(2);
            var maxConnectionLifeTime = TimeSpan.FromSeconds(3);
            var maxConnectionPoolSize = 50;
            var minConnectionPoolSize = 5;
            var receiveBufferSize = 1;
            var replicaSetName = "abc";
            var schemaMap = new Dictionary<string, BsonDocument>();
            var scheme = ConnectionStringScheme.MongoDB;
            var sendBufferSize = 1;
            var serverApi = new ServerApi(ServerApiVersion.V1, true, true);
            var servers = new[] { new MongoServerAddress("localhost") };
            var serverMonitoringMode = ServerMonitoringMode.Stream;
            var serverSelectionTimeout = TimeSpan.FromSeconds(6);
            var socketTimeout = TimeSpan.FromSeconds(4);
            var socks5ProxySettings = Socks5ProxySettings.Create("localhost", 1080, "user", "password");
            string srvAllowedHostsSuffix = null;
            var srvMaxHosts = 0;
            var srvServiceName = "mongodb";
            var sslSettings = new SslSettings
            {
                CheckCertificateRevocation = true,
                EnabledSslProtocols = SslProtocols.Tls12
            };
            var tracingOptions = new TracingOptions();
            var useTls = false;
            var waitQueueTimeout = TimeSpan.FromSeconds(5);

            if (notEqualFieldName != null)
            {
                switch (notEqualFieldName)
                {
                    case "AllowInsecureTls": allowInsecureTls = !allowInsecureTls; break;
                    case "ApplicationName": applicationName = "app2"; break;
                    case "BypassQueryAnalysis": bypassQueryAnalysis = true; break;
                    case "ClusterConfigurator": clusterConfigurator = new Action<ClusterBuilder>(b => { }); break;
                    case "Compressors": compressors = new[] { new CompressorConfiguration(CompressorType.Zlib) }; break;
                    case "ConnectTimeout": connectTimeout = TimeSpan.FromSeconds(99); break;
                    case "Credential": credential = MongoCredential.CreateCredential("different", "different", "different"); break;
#pragma warning disable CS0618 // Type or member is obsolete
                    case "DirectConnection": directConnection = true; break;
#pragma warning restore CS0618 // Type or member is obsolete
                    case "libraryInfo": libraryInfo = new LibraryInfo("name", "1.0.1"); break;
                    case "EncryptedFieldsMap": encryptedFieldsMap.Add("k1", new BsonDocument()); break;
                    case "HeartbeatInterval": heartbeatInterval = TimeSpan.FromSeconds(99); break;
                    case "HeartbeatTimeout": heartbeatTimeout = TimeSpan.FromSeconds(99); break;
                    case "IPv6": ipv6 = !ipv6; break;
                    case "KmsProviders": kmsProviders.Add("local", new Dictionary<string, object>() { { "key", "test" } }); break;
                    case "LoadBalanced": loadBalanced = false; break;
                    case "LocalThreshold": localThreshold = TimeSpan.FromMilliseconds(99); break;
                    case "MaxConnecting": maxConnecting = 4; break;
                    case "MaxConnectionIdleTime": maxConnectionIdleTime = TimeSpan.FromSeconds(99); break;
                    case "MaxConnectionLifeTime": maxConnectionLifeTime = TimeSpan.FromSeconds(99); break;
                    case "MaxConnectionPoolSize": maxConnectionPoolSize = 99; break;
                    case "MinConnectionPoolSize": minConnectionPoolSize = 99; break;
                    case "ReceiveBufferSize": receiveBufferSize = 2; break;
                    case "ReplicaSetName": replicaSetName = "different"; break;
                    case "SchemaMap": schemaMap.Add("db.coll", new BsonDocument()); break;
                    case "Scheme": scheme = ConnectionStringScheme.MongoDBPlusSrv; break;
                    case "SendBufferSize": sendBufferSize = 2; break;
                    case "ServerApi": serverApi = new ServerApi(ServerApiVersion.V1); break;
                    case "Servers": servers = new[] { new MongoServerAddress("different") }; break;
                    case "ServerMonitoringMode": serverMonitoringMode = ServerMonitoringMode.Poll; break;
                    case "ServerSelectionTimeout": serverSelectionTimeout = TimeSpan.FromSeconds(98); break;
                    case "SocketTimeout": socketTimeout = TimeSpan.FromSeconds(99); break;
                    case "Socks5ProxySettings": socks5ProxySettings = Socks5ProxySettings.Create("different", 1080, "user", "password"); break;
                    case "SrvAllowedHostsSuffix": srvAllowedHostsSuffix = ".mydomain.net"; break;
                    case "SrvMaxHosts": srvMaxHosts = 3; break;
                    case "SrvServiceName": srvServiceName = "customname"; break;
                    case "SslSettings": sslSettings.CheckCertificateRevocation = !sslSettings.CheckCertificateRevocation; break;
                    case "TracingOptions": tracingOptions = new TracingOptions { Disabled = true }; break;
                    case "UseTls": useTls = !useTls; break;
                    case "WaitQueueTimeout": waitQueueTimeout = TimeSpan.FromSeconds(99); break;
                    default: throw new ArgumentException($"Invalid field name: \"{notEqualFieldName}\".", nameof(notEqualFieldName));
                }
            }

            return new ClusterKey(
                allowInsecureTls,
                applicationName,
                clusterConfigurator,
                compressors,
                connectTimeout,
                credential,
                new CryptClientSettings(bypassQueryAnalysis, null, null, encryptedFieldsMap, false, kmsProviders, schemaMap),
                directConnection,
                heartbeatInterval,
                heartbeatTimeout,
                ipv6,
                libraryInfo,
                loadBalanced,
                localThreshold,
                loggingSettings,
                maxConnecting,
                maxConnectionIdleTime,
                maxConnectionLifeTime,
                maxConnectionPoolSize,
                minConnectionPoolSize,
                receiveBufferSize,
                replicaSetName,
                scheme,
                sendBufferSize,
                serverApi,
                servers,
                serverMonitoringMode,
                serverSelectionTimeout,
                socketTimeout,
                socks5ProxySettings,
                srvAllowedHostsSuffix,
                srvMaxHosts,
                srvServiceName,
                sslSettings,
                tracingOptions,
                useTls,
                waitQueueTimeout);
        }

        internal ClusterKey CreateSubjectWith(
            Dictionary<string, IReadOnlyDictionary<string, object>> kmsProvidersValue = null,
            Dictionary<string, BsonDocument> schemaMapValue = null,
            Dictionary<string, BsonDocument> encryptedFieldsMap = null)
        {
            var allowInsecureTls = true;
            var applicationName = "app1";
            var bypassQueryAnalysis = false;
            var clusterConfigurator = new Action<ClusterBuilder>(b => { });
            var compressors = new CompressorConfiguration[0];
            var connectTimeout = TimeSpan.FromSeconds(1);
            var credential = MongoCredential.CreateCredential("source", "username", "password");
            var directConnection = false;
            var libraryInfo = new LibraryInfo("my_lib");
            var heartbeatInterval = TimeSpan.FromSeconds(7);
            var heartbeatTimeout = TimeSpan.FromSeconds(8);
            var ipv6 = false;
            var kmsProviders = kmsProvidersValue ?? new Dictionary<string, IReadOnlyDictionary<string, object>>();
            var loadBalanced = true;
            var localThreshold = TimeSpan.FromMilliseconds(20);
            var loggingSettings = new LoggingSettings();
            var maxConnecting = 3;
            var maxConnectionIdleTime = TimeSpan.FromSeconds(2);
            var maxConnectionLifeTime = TimeSpan.FromSeconds(3);
            var maxConnectionPoolSize = 50;
            var minConnectionPoolSize = 5;
            var receiveBufferSize = 1;
            var replicaSetName = "abc";
            var schemaMap = schemaMapValue ?? new Dictionary<string, BsonDocument>();
            var scheme = ConnectionStringScheme.MongoDB;
            var sendBufferSize = 1;
            var serverApi = new ServerApi(ServerApiVersion.V1, true, true);
            var servers = new[] { new MongoServerAddress("localhost") };
            var serverMonitoringMode = ServerMonitoringMode.Stream;
            var serverSelectionTimeout = TimeSpan.FromSeconds(6);
            var socketTimeout = TimeSpan.FromSeconds(4);
            var socks5ProxySettings = Socks5ProxySettings.Create("localhost", 1080, "user", "password");
            var srvAllowedHostsSuffix = ".mydomain.net";
            var srvMaxHosts = 3;
            var srvServiceName = "customname";
            var sslSettings = new SslSettings
            {
                CheckCertificateRevocation = true,
                EnabledSslProtocols = SslProtocols.Tls12
            };
            var tracingOptions = new TracingOptions();
            var useTls = false;
            var waitQueueTimeout = TimeSpan.FromSeconds(5);

            return new ClusterKey(
                allowInsecureTls,
                applicationName,
                clusterConfigurator,
                compressors,
                connectTimeout,
                credential,
                new CryptClientSettings(bypassQueryAnalysis, null, null, encryptedFieldsMap, false, kmsProviders, schemaMap),
                directConnection,
                heartbeatInterval,
                heartbeatTimeout,
                ipv6,
                libraryInfo,
                loadBalanced,
                localThreshold,
                loggingSettings,
                maxConnecting,
                maxConnectionIdleTime,
                maxConnectionLifeTime,
                maxConnectionPoolSize,
                minConnectionPoolSize,
                receiveBufferSize,
                replicaSetName,
                scheme,
                sendBufferSize,
                serverApi,
                servers,
                serverMonitoringMode,
                serverSelectionTimeout,
                socketTimeout,
                socks5ProxySettings,
                srvAllowedHostsSuffix,
                srvMaxHosts,
                srvServiceName,
                sslSettings,
                tracingOptions,
                useTls,
                waitQueueTimeout);
        }

        private Dictionary<string, IReadOnlyDictionary<string, object>> GetKmsProviders(
            bool withReverseInMainKeys = false,
            bool withReverseInNestedKeys = false,
            bool skipTheLastMainRecord = false,
            bool skipTheLastNestedRecord = false)
        {
            var options1 = new Dictionary<string, object>
            {
                { "key1", new BsonBinaryData(Convert.FromBase64String(Key1)).Bytes },
            };
            if (!skipTheLastNestedRecord)
            {
                options1.Add("key2", new BsonBinaryData(Convert.FromBase64String(Key2)).Bytes);
            }

            var options2 = new Dictionary<string, object>
            {
                { "key1", "value1" },
                { "key2", "value2" },
                { "key3", "value3" }
            };

            Dictionary<string, IReadOnlyDictionary<string, object>> kmsProviders = null;
            if (withReverseInNestedKeys)
            {
                kmsProviders =
                    new Dictionary<string, IReadOnlyDictionary<string, object>>()
                    {
                        { "options1", options1.Reverse().ToDictionary(k => k.Key, v => v.Value) },
                    };

                if (!skipTheLastMainRecord)
                {
                    kmsProviders.Add("options2", options2.Reverse().ToDictionary(k => k.Key, v => v.Value));
                }
            }
            else
            {
                kmsProviders =
                    new Dictionary<string, IReadOnlyDictionary<string, object>>()
                    {
                        { "options1", options1 },
                    };

                if (!skipTheLastMainRecord)
                {
                    kmsProviders.Add("options2", options2);
                }
            }

            return withReverseInMainKeys
                ? kmsProviders.Reverse().ToDictionary(k => k.Key, v => v.Value)
                : kmsProviders;
        }

        private Dictionary<string, BsonDocument> GetMaps(
            bool withReverse = false,
            bool skipLastRecord = false)
        {
            var options = new Dictionary<string, BsonDocument>
            {
                { "key1", new BsonDocument("a", 1) }
            };
            if (!skipLastRecord)
            {
                options.Add("key2", new BsonDocument("b", 2));
            }

            return withReverse
                ? options.Reverse().ToDictionary(k => k.Key, v => v.Value)
                : options;
        }
    }
}
