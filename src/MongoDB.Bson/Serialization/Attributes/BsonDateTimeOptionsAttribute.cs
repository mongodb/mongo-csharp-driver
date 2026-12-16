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
using MongoDB.Bson.Serialization.Serializers;

namespace MongoDB.Bson.Serialization.Attributes;

/// <summary>
/// Specifies serialization options for a DateTime field or property.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class BsonDateTimeOptionsAttribute : BsonSerializationOptionsAttribute
{

    /// <summary>
    /// Initializes a new instance of the BsonDateTimeOptionsAttribute class.
    /// </summary>
    public BsonDateTimeOptionsAttribute()
    {
    }

    /// <summary>
    /// Gets or sets whether the DateTime consists of a Date only.
    /// </summary>
    public bool DateOnly { get; set; } = false;

    /// <summary>
    /// Gets or sets the DateTimeKind (Local, Unspecified or Utc).
    /// </summary>
    public DateTimeKind Kind { get; set; } = DateTimeKind.Utc;

    /// <summary>
    /// Gets or sets the external representation.
    /// </summary>
    public BsonType Representation { get; set; } = BsonType.DateTime;

    /// <summary>
    /// Reconfigures the specified serializer by applying this attribute to it.
    /// </summary>
    /// <param name="serializer">The serializer.</param>
    /// <returns>A reconfigured serializer.</returns>
    protected override IBsonSerializer Apply(IBsonSerializer serializer)
    {
        var dateTimeSerializer = serializer as DateTimeSerializer;
        if (dateTimeSerializer != null)
        {
            if (DateOnly)
            {
                return dateTimeSerializer.WithDateOnly(DateOnly, Representation);
            }
            else
            {
                return dateTimeSerializer.WithKind(Kind, Representation);
            }
        }

        return base.Apply(serializer);
    }
}
