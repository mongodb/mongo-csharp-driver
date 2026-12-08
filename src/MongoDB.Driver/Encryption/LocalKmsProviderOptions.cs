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
/// Options for the local KMS provider, which uses a master key held by the application rather than a
/// remote key management service.
/// </summary>
public sealed class LocalKmsProviderOptions : KmsProviderOptions
{
    /// <summary>
    /// Gets or sets the 96 byte master key. Required.
    /// </summary>
    public byte[] Key { get; set; }

    internal override string ProviderType => "local";

    internal override Dictionary<string, object> ToKmsProviderOptions(bool isNamed)
    {
        if (Key == null)
        {
            throw new MongoConfigurationException($"{nameof(Key)} must be set.");
        }

        return new Dictionary<string, object> { { "key", Key.Clone() } };
    }
}
