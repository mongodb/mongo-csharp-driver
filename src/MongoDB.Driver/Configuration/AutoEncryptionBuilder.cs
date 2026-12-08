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
using System.Collections.ObjectModel;
using MongoDB.Bson;
using MongoDB.Driver.Core.Misc;
using MongoDB.Driver.Encryption;

namespace MongoDB.Driver.Configuration;

/// <summary>
/// Configures automatic client-side field level encryption for a <see cref="MongoClient"/>.
/// </summary>
public sealed class AutoEncryptionBuilder
{
    internal AutoEncryptionBuilder()
    {
    }

    /// <summary>
    /// Gets or sets a value indicating whether automatic encryption is enabled. When <c>false</c>, no automatic
    /// encryption is configured and changing any other setting from its default value is an error. The default value is <c>false</c>.
    /// </summary>
    public bool Enabled
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets a value indicating whether to bypass automatic encryption. Decryption still occurs.
    /// The default value is <c>false</c>.
    /// </summary>
    public bool BypassAutoEncryption
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets a value indicating whether to bypass query analysis, which removes the need for
    /// mongocryptd or the crypt shared library. The default value is <c>null</c>.
    /// </summary>
    public bool? BypassQueryAnalysis
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets how long a data key may be cached before it is fetched from the key vault again.
    /// The default value is <c>null</c>, which uses the libmongocrypt default of 60 seconds.
    /// </summary>
    public TimeSpan? KeyExpiration
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the client used to access the key vault. The default value is <c>null</c>, which
    /// uses the client being built.
    /// </summary>
    public IMongoClient KeyVaultClient
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the collection holding the data keys. Required.
    /// </summary>
    public CollectionNamespace KeyVaultNamespace
    {
        get;
        set => field = Ensure.IsNotNull(value, nameof(KeyVaultNamespace));
    }

    /// <summary>
    /// Gets or sets the connector used to open connections to KMS hosts. The default value is
    /// <c>null</c>, which connects directly.
    /// </summary>
    public IKmsConnector KmsConnector
    {
        get;
        set;
    }

    /// <summary>
    /// Gets the encrypted fields of the Queryable Encryption collections, keyed by collection. A collection
    /// cannot have both encrypted fields and a schema. The documents are copied when the client is built.
    /// The default value is an empty dictionary.
    /// </summary>
    public Dictionary<CollectionNamespace, BsonDocument> EncryptedFields { get; } = new();

    /// <summary>
    /// Gets options passed through to libmongocrypt, such as the mongocryptd spawn arguments. The options are
    /// copied when the client is built. The default value is an empty dictionary.
    /// </summary>
    public Dictionary<string, object> ExtraOptions { get; } = new();

    /// <summary>
    /// Gets the KMS providers. At least one is required, and each must have a distinct
    /// <see cref="KmsProviderOptions.Name"/> within its type. The options are copied when the client is
    /// built. The default value is an empty list.
    /// </summary>
    public List<KmsProviderOptions> KmsProviders { get; } = new();

    /// <summary>
    /// Gets the JSON schemas of the client-side field level encryption collections, keyed by collection. A
    /// collection cannot have both a schema and encrypted fields. The documents are copied when the client
    /// is built. The default value is an empty dictionary.
    /// </summary>
    public Dictionary<CollectionNamespace, BsonDocument> Schemas { get; } = new();

    // Returns null when automatic encryption is not enabled, and throws if it is not enabled but other settings were changed. Everything is validated and copied here,
    // so that later changes to this builder or to the objects added to it do not reach a client that was already
    // built. The exception is the SslSettings, which are mutable and are therefore created anew on every call.
    internal AutoEncryptionOptions ToAutoEncryptionOptions()
    {
        if (!Enabled)
        {
            if (HasNonDefaultValues())
            {
                throw new MongoConfigurationException($"{nameof(Enabled)} must be true when any other automatic encryption setting is changed from its default value.");
            }

            return null;
        }

        if (KeyVaultNamespace == null)
        {
            throw new MongoConfigurationException($"{nameof(KeyVaultNamespace)} must be set when automatic encryption is enabled.");
        }
        if (KmsProviders.Count == 0)
        {
            throw new MongoConfigurationException($"At least one item must be added to {nameof(KmsProviders)} when automatic encryption is enabled.");
        }

        var kmsProviders = new Dictionary<string, IReadOnlyDictionary<string, object>>();
        var tlsOptions = new Dictionary<string, SslSettings>();
        foreach (var provider in KmsProviders)
        {
            if (provider == null)
            {
                throw new MongoConfigurationException($"{nameof(KmsProviders)} cannot contain null.");
            }

            var name = provider.GetRegisteredName();
            if (kmsProviders.ContainsKey(name))
            {
                throw new MongoConfigurationException($"KMS provider \"{name}\" is registered more than once.");
            }

            kmsProviders.Add(name, new ReadOnlyDictionary<string, object>(provider.ToKmsProviderOptions(isNamed: provider.Name != null)));
            if (provider.Tls != null)
            {
                tlsOptions.Add(name, provider.Tls.ToSslSettings());
            }
        }

        var schemaMap = CopyDocuments(Schemas, nameof(Schemas));
        var encryptedFieldsMap = CopyDocuments(EncryptedFields, nameof(EncryptedFields));
        foreach (var key in schemaMap.Keys)
        {
            if (encryptedFieldsMap.ContainsKey(key))
            {
                throw new MongoConfigurationException(
                    $"Collection \"{key}\" has both a schema and encrypted fields; a collection cannot have both.");
            }
        }

        var options = new AutoEncryptionOptions(
            KeyVaultNamespace,
            kmsProviders,
            bypassAutoEncryption: BypassAutoEncryption,
            extraOptions: Optional.Create<IReadOnlyDictionary<string, object>>(ExtraOptions.Count == 0 ? null : new ReadOnlyDictionary<string, object>(new Dictionary<string, object>(ExtraOptions))),
            keyVaultClient: Optional.Create(KeyVaultClient),
            schemaMap: Optional.Create<IReadOnlyDictionary<string, BsonDocument>>(schemaMap.Count == 0 ? null : schemaMap),
            tlsOptions: tlsOptions,
            encryptedFieldsMap: Optional.Create<IReadOnlyDictionary<string, BsonDocument>>(encryptedFieldsMap.Count == 0 ? null : encryptedFieldsMap),
            bypassQueryAnalysis: BypassQueryAnalysis,
            kmsConnector: Optional.Create(KmsConnector));
        options.SetKeyExpiration(KeyExpiration);
        return options;
    }

    private bool HasNonDefaultValues() =>
        BypassAutoEncryption ||
        BypassQueryAnalysis != null ||
        KeyExpiration != null ||
        KeyVaultClient != null ||
        KeyVaultNamespace != null ||
        KmsConnector != null ||
        EncryptedFields.Count > 0 ||
        ExtraOptions.Count > 0 ||
        KmsProviders.Count > 0 ||
        Schemas.Count > 0;

    private static Dictionary<string, BsonDocument> CopyDocuments(Dictionary<CollectionNamespace, BsonDocument> documents, string propertyName)
    {
        var copy = new Dictionary<string, BsonDocument>();
        foreach (var item in documents)
        {
            if (item.Value == null)
            {
                throw new MongoConfigurationException($"{propertyName}[\"{item.Key.FullName}\"] cannot be null.");
            }

            copy.Add(item.Key.FullName, (BsonDocument)item.Value.DeepClone());
        }

        return copy;
    }
}
