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
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization.Options;

namespace MongoDB.Bson.Serialization.Serializers;

/// <summary>
/// Represents a serializer for UInt64s.
/// </summary>
[CLSCompliant(false)]
public sealed class UInt64Serializer : StructSerializerBase<ulong>, IRepresentationConfigurable<UInt64Serializer>, IRepresentationConverterConfigurable<UInt64Serializer>
{
    #region static
    /// <summary>
    /// Gets a cached instance of an UInt64Serializer;
    /// </summary>
    public static UInt64Serializer Instance { get; } = new();
    #endregion


    /// <summary>
    /// Initializes a new instance of the <see cref="UInt64Serializer"/> class.
    /// </summary>
    public UInt64Serializer()
        : this(BsonType.Int64)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UInt64Serializer"/> class.
    /// </summary>
    /// <param name="representation">The representation.</param>
    public UInt64Serializer(BsonType representation)
        : this(representation, new RepresentationConverter(false, false))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UInt64Serializer"/> class.
    /// </summary>
    /// <param name="representation">The representation.</param>
    /// <param name="converter">The converter.</param>
    public UInt64Serializer(BsonType representation, RepresentationConverter converter)
    {
        switch (representation)
        {
            case BsonType.Decimal128:
            case BsonType.Double:
            case BsonType.Int32:
            case BsonType.Int64:
            case BsonType.String:
                break;

            default:
                var message = string.Format("{0} is not a valid representation for a UInt64Serializer.", representation);
                throw new ArgumentException(message);
        }

        Representation = representation;
        Converter = converter;
    }

    /// <summary>
    /// Gets the converter.
    /// </summary>
    /// <value>
    /// The converter.
    /// </value>
    public RepresentationConverter Converter { get; }

    /// <summary>
    /// Gets the representation.
    /// </summary>
    /// <value>
    /// The representation.
    /// </value>
    public BsonType Representation { get; }

    /// <summary>
    /// Deserializes a value.
    /// </summary>
    /// <param name="context">The deserialization context.</param>
    /// <param name="args">The deserialization args.</param>
    /// <returns>A deserialized value.</returns>
    public override ulong Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var bsonReader = context.Reader;

        var bsonType = bsonReader.GetCurrentBsonType();
        switch (bsonType)
        {
            case BsonType.Decimal128:
                return Converter.ToUInt64(bsonReader.ReadDecimal128());

            case BsonType.Double:
                return Converter.ToUInt64(bsonReader.ReadDouble());

            case BsonType.Int32:
                return Converter.ToUInt64(bsonReader.ReadInt32());

            case BsonType.Int64:
                return Converter.ToUInt64(bsonReader.ReadInt64());

            case BsonType.String:
                return JsonConvert.ToUInt64(bsonReader.ReadString());

            default:
                throw CreateCannotDeserializeFromBsonTypeException(bsonType);
        }
    }

    /// <inheritdoc/>
    public override bool Equals(object obj)
    {
        if (object.ReferenceEquals(obj, null)) { return false; }
        if (object.ReferenceEquals(this, obj)) { return true; }
        return
            base.Equals(obj) &&
            obj is UInt64Serializer other &&
            object.Equals(Converter, other.Converter) &&
            Representation.Equals(other.Representation);
    }

    /// <inheritdoc/>
    public override int GetHashCode() => 0;

    /// <summary>
    /// Serializes a value.
    /// </summary>
    /// <param name="context">The serialization context.</param>
    /// <param name="args">The serialization args.</param>
    /// <param name="value">The object.</param>
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, ulong value)
    {
        var bsonWriter = context.Writer;

        switch (Representation)
        {
            case BsonType.Decimal128:
                bsonWriter.WriteDecimal128(Converter.ToDecimal128(value));
                break;

            case BsonType.Double:
                bsonWriter.WriteDouble(Converter.ToDouble(value));
                break;

            case BsonType.Int32:
                bsonWriter.WriteInt32(Converter.ToInt32(value));
                break;

            case BsonType.Int64:
                bsonWriter.WriteInt64(Converter.ToInt64(value));
                break;

            case BsonType.String:
                bsonWriter.WriteString(JsonConvert.ToString(value));
                break;

            default:
                var message = string.Format("'{0}' is not a valid UInt64 representation.", Representation);
                throw new BsonSerializationException(message);
        }
    }

    /// <summary>
    /// Returns a serializer that has been reconfigured with the specified item serializer.
    /// </summary>
    /// <param name="converter">The converter.</param>
    /// <returns>The reconfigured serializer.</returns>
    public UInt64Serializer WithConverter(RepresentationConverter converter)
    {
        if (converter == Converter)
        {
            return this;
        }
        else
        {
            return new UInt64Serializer(Representation, converter);
        }
    }

    /// <summary>
    /// Returns a serializer that has been reconfigured with the specified representation.
    /// </summary>
    /// <param name="representation">The representation.</param>
    /// <returns>The reconfigured serializer.</returns>
    public UInt64Serializer WithRepresentation(BsonType representation)
    {
        if (representation == Representation)
        {
            return this;
        }
        else
        {
            return new UInt64Serializer(representation, Converter);
        }
    }

    IBsonSerializer IRepresentationConverterConfigurable.WithConverter(RepresentationConverter converter)
    {
        return WithConverter(converter);
    }

    IBsonSerializer IRepresentationConfigurable.WithRepresentation(BsonType representation)
    {
        return WithRepresentation(representation);
    }
}
