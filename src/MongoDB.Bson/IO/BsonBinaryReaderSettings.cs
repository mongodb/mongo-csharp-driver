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
using MongoDB.Bson.Serialization;

namespace MongoDB.Bson.IO;

/// <summary>
/// Represents settings for a BsonBinaryReader.
/// </summary>
public class BsonBinaryReaderSettings : BsonReaderSettings
{
    /// <summary>
    /// Initializes a new instance of the BsonBinaryReaderSettings class.
    /// </summary>
    public BsonBinaryReaderSettings()
    {
    }

    /// <summary>
    /// Gets or sets the default settings for a BsonBinaryReader.
    /// </summary>
    public static BsonBinaryReaderSettings Defaults
    {
        get
        {
            if (field == null)
            {
                field = new BsonBinaryReaderSettings();
            }
            return field;
        }
        set;
    } = null;

    /// <summary>
    /// Gets or sets the Encoding.
    /// </summary>
    public UTF8Encoding Encoding
    {
        get;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonBinaryReaderSettings)} is frozen."); }
            field = value;
        }
    } = Utf8Encodings.Strict;

    /// <summary>
    /// Gets or sets whether to fix occurrences of the old binary subtype on input.
    /// </summary>
    public bool FixOldBinarySubTypeOnInput
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonBinaryReaderSettings)} is frozen."); }
            field = value;
        }
    } = true;

    /// <summary>
    /// Gets or sets whether to fix occurrences of the old representation of DateTime.MaxValue on input.
    /// </summary>
    public bool FixOldDateTimeMaxValueOnInput
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonBinaryReaderSettings)} is frozen."); }
            field = value;
        }
    } = true;

    /// <summary>
    /// Gets or sets the max document size.
    /// </summary>
    public int MaxDocumentSize
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonBinaryReaderSettings)} is frozen."); }
            field = value;
        }
    } = BsonSerializationDomain.Default.BsonDefaults.MaxDocumentSize;

    /// <summary>
    /// Creates a clone of the settings.
    /// </summary>
    /// <returns>A clone of the settings.</returns>
    public new BsonBinaryReaderSettings Clone()
    {
        return (BsonBinaryReaderSettings)CloneImplementation();
    }

    /// <summary>
    /// Creates a clone of the settings.
    /// </summary>
    /// <returns>A clone of the settings.</returns>
    protected override BsonReaderSettings CloneImplementation()
    {
        var clone = new BsonBinaryReaderSettings
        {
            Encoding = Encoding,
            FixOldBinarySubTypeOnInput = FixOldBinarySubTypeOnInput,
            FixOldDateTimeMaxValueOnInput = FixOldDateTimeMaxValueOnInput,
            MaxDocumentSize = MaxDocumentSize
        };

        return clone;
    }
}
