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

using System.Collections.Generic;
using System.Linq;

namespace MongoDB.Driver.Encryption;

/// <summary>
/// Represent a kms key.
/// </summary>
internal class KmsKeyId
{

    /// <summary>
    /// Creates an <see cref="KmsKeyId"/> class.
    /// </summary>
    /// <param name="dataKeyOptionsBytes">The byte representation of dataOptions bson document.</param>
    /// <param name="alternateKeyNameBytes">The byte representation of alternate keyName.</param>
    /// <param name="keyMaterialBytes">The byte representation of key material.</param>
    public KmsKeyId(
        byte[] dataKeyOptionsBytes,
        IEnumerable<byte[]> alternateKeyNameBytes = null,
        byte[] keyMaterialBytes = null)
    {
        DataKeyOptionsBytes = dataKeyOptionsBytes;
        AlternateKeyNameBytes = (alternateKeyNameBytes ?? Enumerable.Empty<byte[]>()).ToList().AsReadOnly();
        KeyMaterialBytes = keyMaterialBytes;
    }

    /// <summary>
    /// Alternate key name bytes.
    /// </summary>
    public IReadOnlyList<byte[]> AlternateKeyNameBytes { get; }

    /// <summary>
    /// Data key options bytes.
    /// </summary>
    public byte[] DataKeyOptionsBytes { get; }

    /// <summary>
    /// Key material bytes.
    /// </summary>
    public byte[] KeyMaterialBytes { get; }

    internal void SetCredentials(ContextSafeHandle context, Status status)
    {
        if (DataKeyOptionsBytes != null)
        {
            PinnedBinary.RunAsPinnedBinary(context, DataKeyOptionsBytes, status, (h, pb) => Library.mongocrypt_ctx_setopt_key_encryption_key(h, pb));
        }

        SetAlternateKeyNamesIfConfigured(context, status);

        SetKeyMaterialIfConfigured(context, status);
    }

    private void SetAlternateKeyNamesIfConfigured(ContextSafeHandle context, Status status)
    {
        foreach (var alternateKeyNameBytes in AlternateKeyNameBytes)
        {
            PinnedBinary.RunAsPinnedBinary(context, alternateKeyNameBytes, status, (h, pb) => Library.mongocrypt_ctx_setopt_key_alt_name(h, pb));
        }
    }

    private void SetKeyMaterialIfConfigured(ContextSafeHandle context, Status status)
    {
        if (KeyMaterialBytes != null)
        {
            PinnedBinary.RunAsPinnedBinary(context, KeyMaterialBytes, status, (h, pb) => Library.mongocrypt_ctx_setopt_key_material(h, pb));
        }
    }
}
