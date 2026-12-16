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
/// Represents a serializer for Int16s.
/// </summary>
public sealed class Int16Serializer : StructSerializerBase<short>, IRepresentationConfigurable<Int16Serializer>, IRepresentationConverterConfigurable<Int16Serializer>
{
    #region static
    /// <summary>
    /// Gets a cached instance of an Int16Serializer;
    /// </summary>
    public static Int16Serializer Instance { get; } = new();
    #endregion


    /// <summary>
    /// Initializes a new instance of the <see cref="Int16Serializer"/> class.
    /// </summary>
    public Int16Serializer()
        : this(BsonType.Int32)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Int16Serializer"/> class.
    /// </summary>
    /// <param name="representation">The representation.</param>
    public Int16Serializer(BsonType representation)
        : this(representation, new RepresentationConverter(false, false))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Int16Serializer"/> class.
    /// </summary>
    /// <param name="representation">The representation.</param>
    /// <param name="converter">The converter.</param>
    public Int16Serializer(BsonType representation, RepresentationConverter converter)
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
                var message = string.Format("{0} is not a valid representation for an Int16Serializer.", representation);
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
    public override short Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var bsonReader = context.Reader;

        var bsonType = bsonReader.GetCurrentBsonType();
        switch (bsonType)
        {
            case BsonType.Decimal128:
                return Converter.ToInt16(bsonReader.ReadDecimal128());

            case BsonType.Double:
                return Converter.ToInt16(bsonReader.ReadDouble());

            case BsonType.Int32:
                return Converter.ToInt16(bsonReader.ReadInt32());

            case BsonType.Int64:
                return Converter.ToInt16(bsonReader.ReadInt64());

            case BsonType.String:
                return JsonConvert.ToInt16(bsonReader.ReadString());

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
            obj is Int16Serializer other &&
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
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, short value)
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
                var message = string.Format("'{0}' is not a valid Int16 representation.", Representation);
                throw new BsonSerializationException(message);
        }
    }

    /// <summary>
    /// Returns a serializer that has been reconfigured with the specified item serializer.
    /// </summary>
    /// <param name="converter">The converter.</param>
    /// <returns>The reconfigured serializer.</returns>
    public Int16Serializer WithConverter(RepresentationConverter converter)
    {
        if (converter == Converter)
        {
            return this;
        }
        else
        {
            return new Int16Serializer(Representation, converter);
        }
    }

    /// <summary>
    /// Returns a serializer that has been reconfigured with the specified representation.
    /// </summary>
    /// <param name="representation">The representation.</param>
    /// <returns>The reconfigured serializer.</returns>
    public Int16Serializer WithRepresentation(BsonType representation)
    {
        if (representation == Representation)
        {
            return this;
        }
        else
        {
            return new Int16Serializer(representation, Converter);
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
