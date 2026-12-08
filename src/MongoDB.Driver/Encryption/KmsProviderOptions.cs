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

namespace MongoDB.Driver.Encryption;

/// <summary>
/// Base class of the options of a KMS provider registered with
/// <see cref="Configuration.AutoEncryptionBuilder.KmsProviders"/>.
/// </summary>
public abstract class KmsProviderOptions
{
    // not extensible outside of the driver
    internal KmsProviderOptions()
    {
    }

    /// <summary>
    /// Gets or sets the name of this provider instance, without the provider type prefix. The default value
    /// is <c>null</c>, which registers the default (unnamed) provider of its type, such as <c>"aws"</c>.
    /// A value such as <c>"name1"</c> registers a named provider, such as <c>"aws:name1"</c>. At most one
    /// provider can be registered under each name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the TLS options used to reach the KMS host. The default value is <c>null</c>, which
    /// uses the default TLS options.
    /// </summary>
    public KmsTlsOptions Tls { get; set; }

    // the provider type, such as "aws"
    internal abstract string ProviderType { get; }

    internal abstract Dictionary<string, object> ToKmsProviderOptions(bool isNamed);

    internal string GetRegisteredName()
    {
        if (Name == null)
        {
            return ProviderType;
        }
        if (Name.Length == 0)
        {
            throw new MongoConfigurationException($"The {nameof(Name)} of a {ProviderType} KMS provider cannot be empty. Use null for the default provider.");
        }

        return $"{ProviderType}:{Name}";
    }
}
