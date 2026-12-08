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
using System.Security.Authentication;
using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Driver.Configuration;
using MongoDB.Driver.Encryption;
using Moq;
using Xunit;

namespace MongoDB.Driver.Tests.Configuration;

public class AutoEncryptionBuilderTests
{
    private static readonly CollectionNamespace __keyVaultNamespace = CollectionNamespace.FromFullName("encryption.__keyVault");
    private static readonly CollectionNamespace __collectionNamespace = CollectionNamespace.FromFullName("medical.patients");

    [Fact]
    public void Constructor_should_initialize_defaults()
    {
        var subject = new AutoEncryptionBuilder();

        subject.Enabled.Should().BeFalse();
        subject.BypassAutoEncryption.Should().BeFalse();
        subject.BypassQueryAnalysis.Should().NotHaveValue();
        subject.EncryptedFields.Should().BeEmpty();
        subject.ExtraOptions.Should().BeEmpty();
        subject.KeyExpiration.Should().NotHaveValue();
        subject.KeyVaultClient.Should().BeNull();
        subject.KeyVaultNamespace.Should().BeNull();
        subject.KmsConnector.Should().BeNull();
        subject.KmsProviders.Should().BeEmpty();
        subject.Schemas.Should().BeEmpty();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_return_null_when_not_enabled()
    {
        var subject = new AutoEncryptionBuilder();

        subject.ToAutoEncryptionOptions().Should().BeNull();
    }

    [Theory]
    [InlineData(nameof(AutoEncryptionBuilder.BypassAutoEncryption))]
    [InlineData(nameof(AutoEncryptionBuilder.BypassQueryAnalysis))]
    [InlineData(nameof(AutoEncryptionBuilder.EncryptedFields))]
    [InlineData(nameof(AutoEncryptionBuilder.ExtraOptions))]
    [InlineData(nameof(AutoEncryptionBuilder.KeyExpiration))]
    [InlineData(nameof(AutoEncryptionBuilder.KeyVaultClient))]
    [InlineData(nameof(AutoEncryptionBuilder.KeyVaultNamespace))]
    [InlineData(nameof(AutoEncryptionBuilder.KmsConnector))]
    [InlineData(nameof(AutoEncryptionBuilder.KmsProviders))]
    [InlineData(nameof(AutoEncryptionBuilder.Schemas))]
    public void ToAutoEncryptionOptions_should_throw_when_not_enabled_and_a_setting_is_changed(string property)
    {
        var subject = new AutoEncryptionBuilder();
        switch (property)
        {
            case nameof(AutoEncryptionBuilder.BypassAutoEncryption): subject.BypassAutoEncryption = true; break;
            case nameof(AutoEncryptionBuilder.BypassQueryAnalysis): subject.BypassQueryAnalysis = false; break;
            case nameof(AutoEncryptionBuilder.EncryptedFields): subject.EncryptedFields.Add(__collectionNamespace, new BsonDocument()); break;
            case nameof(AutoEncryptionBuilder.ExtraOptions): subject.ExtraOptions.Add("key", "value"); break;
            case nameof(AutoEncryptionBuilder.KeyExpiration): subject.KeyExpiration = TimeSpan.Zero; break;
            case nameof(AutoEncryptionBuilder.KeyVaultClient): subject.KeyVaultClient = new Mock<IMongoClient>().Object; break;
            case nameof(AutoEncryptionBuilder.KeyVaultNamespace): subject.KeyVaultNamespace = __keyVaultNamespace; break;
            case nameof(AutoEncryptionBuilder.KmsConnector): subject.KmsConnector = new Mock<IKmsConnector>().Object; break;
            case nameof(AutoEncryptionBuilder.KmsProviders): subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] }); break;
            case nameof(AutoEncryptionBuilder.Schemas): subject.Schemas.Add(__collectionNamespace, new BsonDocument()); break;
        }

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(nameof(AutoEncryptionBuilder.Enabled));
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_KeyVaultNamespace_is_missing()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(nameof(AutoEncryptionBuilder.KeyVaultNamespace));
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_no_kms_provider_is_added()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(nameof(AutoEncryptionBuilder.KmsProviders));
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_map_all_values()
    {
        var keyVaultClient = new MongoClient();
        var subject = new AutoEncryptionBuilder
        {
            Enabled = true,
            BypassAutoEncryption = true,
            BypassQueryAnalysis = true,
            KeyExpiration = TimeSpan.FromMinutes(5),
            KeyVaultClient = keyVaultClient,
            KeyVaultNamespace = __keyVaultNamespace
        };
        subject.ExtraOptions.Add("cryptSharedLibPath", "/lib/mongo_crypt_v1.so");
        var tls = new KmsTlsOptions { CheckCertificateRevocation = true, AllowedProtocols = SslProtocols.Tls12 };
        subject.KmsProviders.Add(new KmipKmsProviderOptions { Endpoint = "kmip.example.com", Tls = tls });
        subject.Schemas.Add(__collectionNamespace, new BsonDocument("bsonType", "object"));

        var result = subject.ToAutoEncryptionOptions();

        result.BypassAutoEncryption.Should().BeTrue();
        result.BypassQueryAnalysis.Should().BeTrue();
        result.ExtraOptions.Should().Equal(new Dictionary<string, object> { { "cryptSharedLibPath", "/lib/mongo_crypt_v1.so" } });
        result.KeyExpiration.Should().Be(TimeSpan.FromMinutes(5));
        result.KeyVaultClient.Should().BeSameAs(keyVaultClient);
        result.KeyVaultNamespace.Should().Be(__keyVaultNamespace);
        result.KmsProviders["kmip"].Should().Equal(new Dictionary<string, object> { { "endpoint", "kmip.example.com" } });
        result.TlsOptions["kmip"].CheckCertificateRevocation.Should().BeTrue();
        result.TlsOptions["kmip"].EnabledSslProtocols.Should().Be(SslProtocols.Tls12);
        result.SchemaMap[__collectionNamespace.FullName].Should().Be(new BsonDocument("bsonType", "object"));
        result.EncryptedFieldsMap.Should().BeNull();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_not_be_affected_by_later_changes_to_the_objects_added_to_the_builder()
    {
        var key = new byte[96];
        var tls = new KmsTlsOptions();
        var schema = new BsonDocument("bsonType", "object");
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.ExtraOptions.Add("cryptSharedLibPath", "/a");
        var provider = new LocalKmsProviderOptions { Key = key, Tls = tls };
        subject.KmsProviders.Add(provider);
        subject.Schemas.Add(__collectionNamespace, schema);

        var result = subject.ToAutoEncryptionOptions();
        key[0] = 1;
        provider.Key = new byte[96];
        tls.CheckCertificateRevocation = true;
        schema.Add("required", new BsonArray { "ssn" });
        subject.ExtraOptions["cryptSharedLibPath"] = "/b";

        var copiedKey = result.KmsProviders["local"].Should().ContainSingle().Which.Value.Should().BeOfType<byte[]>().Subject;
        copiedKey.Should().OnlyContain(b => b == 0);
        result.TlsOptions["local"].CheckCertificateRevocation.Should().BeFalse();
        result.SchemaMap[__collectionNamespace.FullName].Should().Be(new BsonDocument("bsonType", "object"));
        result.ExtraOptions["cryptSharedLibPath"].Should().Be("/a");
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_not_be_affected_by_later_changes_to_the_builder()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        var result = subject.ToAutoEncryptionOptions();

        subject.KmsProviders.Add(new AwsKmsProviderOptions());
        subject.KmsProviders.Add(new KmipKmsProviderOptions { Endpoint = "kmip.example.com", Tls = new KmsTlsOptions() });
        subject.Schemas.Add(__collectionNamespace, new BsonDocument("bsonType", "object"));
        subject.EncryptedFields.Add(CollectionNamespace.FromFullName("medical.visits"), new BsonDocument("fields", new BsonArray()));

        result.KmsProviders.Keys.Should().Equal("local");
        result.TlsOptions.Should().BeEmpty();
        result.SchemaMap.Should().BeNull();
        result.EncryptedFieldsMap.Should().BeNull();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_not_share_tls_settings_between_results()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new KmipKmsProviderOptions { Endpoint = "kmip.example.com", Tls = new KmsTlsOptions() });

        var result1 = subject.ToAutoEncryptionOptions();
        result1.TlsOptions["kmip"].CheckCertificateRevocation = true;
        var result2 = subject.ToAutoEncryptionOptions();

        result2.TlsOptions["kmip"].CheckCertificateRevocation.Should().BeFalse();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_use_defaults_for_options_that_are_not_set()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });

        var result = subject.ToAutoEncryptionOptions();

        result.BypassAutoEncryption.Should().BeFalse();
        result.BypassQueryAnalysis.Should().NotHaveValue();
        result.ExtraOptions.Should().BeNull();
        result.KeyExpiration.Should().NotHaveValue();
        result.KeyVaultClient.Should().BeNull();
        result.KmsConnector.Should().BeNull();
        result.SchemaMap.Should().BeNull();
        result.EncryptedFieldsMap.Should().BeNull();
        result.TlsOptions.Should().BeEmpty();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_map_encrypted_fields()
    {
        var encryptedFields = new BsonDocument("fields", new BsonArray { new BsonDocument("path", "ssn") });
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        subject.EncryptedFields.Add(__collectionNamespace, encryptedFields);

        var result = subject.ToAutoEncryptionOptions();

        result.EncryptedFieldsMap[__collectionNamespace.FullName].Should().Be(encryptedFields);
        result.SchemaMap.Should().BeNull();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_copy_encrypted_fields()
    {
        var encryptedFields = new BsonDocument("fields", new BsonArray());
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        subject.EncryptedFields.Add(__collectionNamespace, encryptedFields);

        var result = subject.ToAutoEncryptionOptions();
        encryptedFields["fields"].AsBsonArray.Add("added");

        result.EncryptedFieldsMap[__collectionNamespace.FullName].Should().Be(new BsonDocument("fields", new BsonArray()));
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_map_the_KmsConnector()
    {
        var kmsConnector = Mock.Of<IKmsConnector>();
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace, KmsConnector = kmsConnector };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });

        var result = subject.ToAutoEncryptionOptions();

        result.KmsConnector.Should().BeSameAs(kmsConnector);
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_keep_a_zero_KeyExpiration()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace, KeyExpiration = TimeSpan.Zero };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });

        var result = subject.ToAutoEncryptionOptions();

        result.KeyExpiration.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_only_a_schema_is_added()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true };
        subject.Schemas.Add(__collectionNamespace, new BsonDocument("bsonType", "object"));

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(nameof(AutoEncryptionBuilder.KeyVaultNamespace));
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_map_provider_names_to_their_prefixed_name()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Name = "name1", Key = new byte[96] });
        subject.KmsProviders.Add(new AwsKmsProviderOptions());
        subject.KmsProviders.Add(new AzureKmsProviderOptions { Name = "eu", TenantId = "t", ClientId = "c", ClientSecret = "s" });

        var result = subject.ToAutoEncryptionOptions();

        result.KmsProviders.Keys.Should().BeEquivalentTo("local", "local:name1", "aws", "azure:eu");
        result.KmsProviders["aws"].Should().BeEmpty();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_a_provider_name_is_used_twice()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain("local");
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_a_provider_is_null()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(null);

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_a_provider_name_is_empty()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Name = "", Key = new byte[96] });

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_the_local_key_is_missing()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions());

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(nameof(LocalKmsProviderOptions.Key));
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_a_named_provider_requests_on_demand_credentials()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new AwsKmsProviderOptions { Name = "name1" });

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<ArgumentException>();
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_throw_when_a_collection_has_both_a_schema_and_encrypted_fields()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        subject.Schemas.Add(__collectionNamespace, new BsonDocument());
        subject.EncryptedFields.Add(__collectionNamespace, new BsonDocument());

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(__collectionNamespace.FullName);
    }

    [Fact]
    public void ToAutoEncryptionOptions_should_allow_a_schema_and_encrypted_fields_for_different_collections()
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        subject.Schemas.Add(__collectionNamespace, new BsonDocument("a", 1));
        subject.EncryptedFields.Add(CollectionNamespace.FromFullName("medical.visits"), new BsonDocument("b", 2));

        var result = subject.ToAutoEncryptionOptions();

        result.SchemaMap.Keys.Should().Equal(__collectionNamespace.FullName);
        result.EncryptedFieldsMap.Keys.Should().Equal("medical.visits");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ToAutoEncryptionOptions_should_throw_when_a_document_is_null(bool schema)
    {
        var subject = new AutoEncryptionBuilder { Enabled = true, KeyVaultNamespace = __keyVaultNamespace };
        subject.KmsProviders.Add(new LocalKmsProviderOptions { Key = new byte[96] });
        (schema ? subject.Schemas : subject.EncryptedFields).Add(__collectionNamespace, null);

        var exception = Record.Exception(() => subject.ToAutoEncryptionOptions());

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(__collectionNamespace.FullName);
    }
}
