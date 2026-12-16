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
using MongoDB.Driver.Core.Misc;

namespace MongoDB.Driver.Encryption;

/// <summary>
/// Client encryption options.
/// </summary>
public sealed class ClientEncryptionOptions
{

    /// <summary>
    /// Initializes a new instance of the <see cref="ClientEncryptionOptions"/> class.
    /// </summary>
    /// <param name="keyVaultClient">The key vault client.</param>
    /// <param name="keyVaultNamespace">The key vault namespace.</param>
    /// <param name="kmsProviders">The KMS providers.</param>
    /// <param name="tlsOptions">The tls options.</param>
    /// <param name="kmsConnector">The KMS connector used to open connections to KMS hosts.</param>
    public ClientEncryptionOptions(
        IMongoClient keyVaultClient,
        CollectionNamespace keyVaultNamespace,
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> kmsProviders,
        Optional<IReadOnlyDictionary<string, SslSettings>> tlsOptions = default,
        Optional<IKmsConnector> kmsConnector = default)
        : this(keyVaultClient, keyVaultNamespace, kmsProviders, tlsOptions, kmsConnector, keyExpiration: null)
    {
    }

    private ClientEncryptionOptions(
        IMongoClient keyVaultClient,
        CollectionNamespace keyVaultNamespace,
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> kmsProviders,
        Optional<IReadOnlyDictionary<string, SslSettings>> tlsOptions = default,
        Optional<IKmsConnector> kmsConnector = default,
        Optional<TimeSpan?> keyExpiration = default)
    {
        KeyVaultClient = Ensure.IsNotNull(keyVaultClient, nameof(keyVaultClient));
        KeyVaultNamespace = Ensure.IsNotNull(keyVaultNamespace, nameof(keyVaultNamespace));
        KmsProviders = Ensure.IsNotNull(kmsProviders, nameof(kmsProviders));
        TlsOptions = tlsOptions.WithDefault(new Dictionary<string, SslSettings>());
        KmsConnector = kmsConnector.WithDefault(null);
        KeyExpiration = keyExpiration.WithDefault(null);

        EnsureKmsProvidersAreValid(KmsProviders);
        EnsureKmsProvidersTlsSettingsAreValid(TlsOptions);
    }

    /// <summary>
    /// Gets the data encryption key cache expiration time.
    /// </summary>
    public TimeSpan? KeyExpiration { get; private set; }

    /// <summary>
    /// Gets the KMS connector used to open connections to KMS hosts.
    /// </summary>
    /// <value>
    /// The KMS connector used to open connections to KMS hosts.
    /// </value>
    public IKmsConnector KmsConnector { get; }

    /// <summary>
    /// Gets the key vault client.
    /// </summary>
    /// <value>
    /// The key vault client.
    /// </value>
    public IMongoClient KeyVaultClient { get; }

    /// <summary>
    /// Gets the key vault namespace.
    /// </summary>
    /// <value>
    /// The key vault namespace.
    /// </value>
    public CollectionNamespace KeyVaultNamespace { get; }

    /// <summary>
    /// Gets the KMS providers.
    /// </summary>
    /// <value>
    /// The KMS providers.
    /// </value>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> KmsProviders { get; }

    /// <summary>
    /// Gets the tls options.
    /// </summary>
    /// <value>
    /// The tls options.
    /// </value>
    public IReadOnlyDictionary<string, SslSettings> TlsOptions { get; }

    /// <summary>
    /// Returns a new ClientEncryptionOptions instance with some settings changed.
    /// </summary>
    /// <param name="keyVaultClient">The key vault client.</param>
    /// <param name="keyVaultNamespace">The key vault namespace.</param>
    /// <param name="kmsProviders">The KMS providers.</param>
    /// <param name="tlsOptions">The tls options.</param>
    /// <param name="kmsConnector">The KMS connector used to open connections to KMS hosts.</param>
    /// <returns>A new ClientEncryptionOptions instance.</returns>
    public ClientEncryptionOptions With(
        Optional<IMongoClient> keyVaultClient = default,
        Optional<CollectionNamespace> keyVaultNamespace = default,
        Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>>> kmsProviders = default,
        Optional<IReadOnlyDictionary<string, SslSettings>> tlsOptions = default,
        Optional<IKmsConnector> kmsConnector = default)
    {
        return new ClientEncryptionOptions(
            keyVaultClient: keyVaultClient.WithDefault(KeyVaultClient),
            keyVaultNamespace: keyVaultNamespace.WithDefault(KeyVaultNamespace),
            kmsProviders: kmsProviders.WithDefault(KmsProviders),
            tlsOptions: Optional.Create(tlsOptions.WithDefault(TlsOptions)),
            kmsConnector: Optional.Create(kmsConnector.WithDefault(KmsConnector)),
            keyExpiration: KeyExpiration);
    }

    /// <summary>
    /// Sets the data encryption key cache expiration time. If not set, it defaults to 60 seconds.
    /// If set to TimeSpan.Zero, the cache never expires.
    /// </summary>
    /// <param name="keyExpiration">The data encryption key cache expiration time.</param>
    public void SetKeyExpiration(TimeSpan? keyExpiration)
    {
        KeyExpiration = keyExpiration;
    }

    private static void EnsureKmsProvidersAreValid(IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> kmsProviders)
    {
        foreach (var kmsProvider in kmsProviders)
        {
            foreach (var option in Ensure.IsNotNull(kmsProvider.Value, nameof(kmsProvider)))
            {
                var optionValue = Ensure.IsNotNull(option.Value, "kmsProviderOption");
                var isValid = optionValue is byte[] || optionValue is string;
                if (!isValid)
                {
                    throw new ArgumentException($"Invalid kms provider option type: {optionValue.GetType().Name}.");
                }
            }
        }
    }

    private static void EnsureKmsProvidersTlsSettingsAreValid(IReadOnlyDictionary<string, SslSettings> kmsProviderTlsSettings)
    {
        if (kmsProviderTlsSettings == null)
        {
            return;
        }

        foreach (var kmsProviderTlsSetting in kmsProviderTlsSettings)
        {
            var kmsProviderTlsSettingValue = Ensure.IsNotNull(kmsProviderTlsSetting.Value, nameof(kmsProviderTlsSetting.Value));

            if (kmsProviderTlsSettingValue.ServerCertificateValidationCallback != null) // tlsInsecure
            {
                throw new ArgumentException("Insecure TLS options prohibited.");
            }
        }
    }
}
