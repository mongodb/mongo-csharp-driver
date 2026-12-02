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
/// Options for the KMIP KMS provider.
/// </summary>
public sealed class KmipKmsProviderOptions : KmsProviderOptions
{
    /// <summary>
    /// Gets or sets the endpoint of the KMIP server, as <c>host</c> or <c>host:port</c>. Required.
    /// </summary>
    public string Endpoint { get; set; }

    internal override string ProviderType => "kmip";

    internal override Dictionary<string, object> ToKmsProviderOptions(bool isNamed) => ToKmsProviderOptions();

    internal Dictionary<string, object> ToKmsProviderOptions()
    {
        if (string.IsNullOrEmpty(Endpoint))
        {
            throw new ArgumentException($"{nameof(Endpoint)} must be set.", "options");
        }

        return new Dictionary<string, object> { { "endpoint", Endpoint } };
    }
}
