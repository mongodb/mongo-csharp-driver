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

namespace MongoDB.Bson;

/// <summary>
/// Represents how duplicate names should be handled.
/// </summary>
public enum DuplicateNameHandling
{
    /// <summary>
    /// Overwrite original value with new value.
    /// </summary>
    Overwrite,
    /// <summary>
    /// Ignore duplicate name and keep original value.
    /// </summary>
    Ignore,
    /// <summary>
    /// Throw an exception.
    /// </summary>
    ThrowException
}

/// <summary>
/// Represents options used by the BsonTypeMapper.
/// </summary>
public class BsonTypeMapperOptions
{
    /// <summary>
    /// Initializes a new instance of the BsonTypeMapperOptions class.
    /// </summary>
    public BsonTypeMapperOptions()
    {
    }

    /// <summary>
    /// Gets or sets the default BsonTypeMapperOptions.
    /// </summary>
    public static BsonTypeMapperOptions Defaults
    {
        get;
        set
        {
            if (value.IsFrozen)
            {
                field = value;
            }
            else
            {
                field = value.Clone().Freeze();
            }
        }
    } = new BsonTypeMapperOptions();

    /// <summary>
    /// Gets or sets how duplicate names should be handled.
    /// </summary>
    public DuplicateNameHandling DuplicateNameHandling
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonTypeMapperOptions)} is frozen."); }
            field = value;
        }
    } // default value zero means Overwrite

    /// <summary>
    /// Gets whether the BsonTypeMapperOptions is frozen.
    /// </summary>
    public bool IsFrozen { get; private set; }

    /// <summary>
    /// Gets or sets the type that a BsonArray should be mapped to.
    /// </summary>
    public Type MapBsonArrayTo
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonTypeMapperOptions)} is frozen."); }
            field = value;
        }
    } = typeof(List<object>);

    /// <summary>
    /// Gets or sets the type that a BsonDocument should be mapped to.
    /// </summary>
    public Type MapBsonDocumentTo
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonTypeMapperOptions)} is frozen."); }
            field = value;
        }
    } = typeof(Dictionary<string, object>);

    /// <summary>
    /// Gets or sets whether binary sub type OldBinary should be mapped to byte[] the way sub type Binary is.
    /// </summary>
    public bool MapOldBinaryToByteArray
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(BsonTypeMapperOptions)} is frozen."); }
            field = value;
        }
    }

    /// <summary>
    /// Clones the BsonTypeMapperOptions.
    /// </summary>
    /// <returns>The cloned BsonTypeMapperOptions.</returns>
    public BsonTypeMapperOptions Clone()
    {
        return new BsonTypeMapperOptions
        {
            DuplicateNameHandling = DuplicateNameHandling,
            MapBsonArrayTo = MapBsonArrayTo,
            MapBsonDocumentTo = MapBsonDocumentTo,
            MapOldBinaryToByteArray = MapOldBinaryToByteArray
        };
    }

    /// <summary>
    /// Freezes the BsonTypeMapperOptions.
    /// </summary>
    /// <returns>The frozen BsonTypeMapperOptions.</returns>
    public BsonTypeMapperOptions Freeze()
    {
        if (!IsFrozen)
        {
            IsFrozen = true;
        }
        return this;
    }
}
