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
/// Represents settings for a BsonBinaryWriter.
/// </summary>
public class BsonBinaryWriterSettings : BsonWriterSettings
{
    /// <summary>
    /// Initializes a new instance of the BsonBinaryWriterSettings class.
    /// </summary>
    public BsonBinaryWriterSettings()
    {
    }

    /// <summary>
    /// Gets or sets the default BsonBinaryWriter settings.
    /// </summary>
    public static BsonBinaryWriterSettings Defaults
    {
        get
        {
            if (field == null)
            {
                field = new BsonBinaryWriterSettings();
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
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonBinaryWriterSettings)} is frozen."); }
            field = value;
        }
    } = Utf8Encodings.Strict;

    /// <summary>
    /// Gets or sets whether to fix the old binary data subtype on output.
    /// </summary>
    public bool FixOldBinarySubTypeOnOutput
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonBinaryWriterSettings)} is frozen."); }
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
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonBinaryWriterSettings)} is frozen."); }
            field = value;
        }
    } = BsonSerializationDomain.Default.BsonDefaults.MaxDocumentSize;

    /// <summary>
    /// Creates a clone of the settings.
    /// </summary>
    /// <returns>A clone of the settings.</returns>
    public new BsonBinaryWriterSettings Clone()
    {
        return (BsonBinaryWriterSettings)CloneImplementation();
    }

    /// <summary>
    /// Creates a clone of the settings.
    /// </summary>
    /// <returns>A clone of the settings.</returns>
    protected override BsonWriterSettings CloneImplementation()
    {
        var clone = new BsonBinaryWriterSettings
        {
            Encoding = Encoding,
            FixOldBinarySubTypeOnOutput = FixOldBinarySubTypeOnOutput,
            MaxDocumentSize = MaxDocumentSize,
            MaxSerializationDepth = MaxSerializationDepth
        };
        return clone;
    }
}
