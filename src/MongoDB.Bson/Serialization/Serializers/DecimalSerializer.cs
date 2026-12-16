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
/// Represents a serializer for Decimals.
/// </summary>
public sealed class DecimalSerializer : StructSerializerBase<decimal>, IRepresentationConfigurable<DecimalSerializer>, IRepresentationConverterConfigurable<DecimalSerializer>
{
    #region static
    /// <summary>
    /// Gets a cached instance of a DecimalSerializer with Decimal128 representation.
    /// </summary>
    public static DecimalSerializer Instance { get; } = new DecimalSerializer();
    #endregion


    /// <summary>
    /// Initializes a new instance of the <see cref="DecimalSerializer"/> class.
    /// </summary>
    public DecimalSerializer()
        : this(BsonType.Decimal128)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DecimalSerializer"/> class.
    /// </summary>
    /// <param name="representation">The representation.</param>
    public DecimalSerializer(BsonType representation)
        : this(representation, new RepresentationConverter(allowOverflow: false, allowTruncation: true))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DecimalSerializer"/> class.
    /// </summary>
    /// <param name="representation">The representation.</param>
    /// <param name="converter">The converter.</param>
    public DecimalSerializer(BsonType representation, RepresentationConverter converter)
    {
        switch (representation)
        {
            case BsonType.Array:
            case BsonType.Decimal128:
            case BsonType.Double:
            case BsonType.Int32:
            case BsonType.Int64:
            case BsonType.String:
                break;

            default:
                var message = string.Format("{0} is not a valid representation for a DecimalSerializer.", representation);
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
    public override decimal Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var bsonReader = context.Reader;

        var bsonType = bsonReader.GetCurrentBsonType();
        switch (bsonType)
        {
            case BsonType.Array:
                var array = BsonArraySerializer.Instance.Deserialize(context);
                var bits = new int[4];
                bits[0] = array[0].AsInt32;
                bits[1] = array[1].AsInt32;
                bits[2] = array[2].AsInt32;
                bits[3] = array[3].AsInt32;
                return new decimal(bits);

            case BsonType.Decimal128:
                return Converter.ToDecimal(bsonReader.ReadDecimal128());

            case BsonType.Double:
                return Converter.ToDecimal(bsonReader.ReadDouble());

            case BsonType.Int32:
                return Converter.ToDecimal(bsonReader.ReadInt32());

            case BsonType.Int64:
                return Converter.ToDecimal(bsonReader.ReadInt64());

            case BsonType.String:
                return JsonConvert.ToDecimal(bsonReader.ReadString());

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
            obj is DecimalSerializer other &&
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
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, decimal value)
    {
        var bsonWriter = context.Writer;

        switch (Representation)
        {
            case BsonType.Array:
                bsonWriter.WriteStartArray();
                var bits = Decimal.GetBits(value);
                bsonWriter.WriteInt32(bits[0]);
                bsonWriter.WriteInt32(bits[1]);
                bsonWriter.WriteInt32(bits[2]);
                bsonWriter.WriteInt32(bits[3]);
                bsonWriter.WriteEndArray();
                break;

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
                var message = string.Format("'{0}' is not a valid Decimal representation.", Representation);
                throw new BsonSerializationException(message);
        }
    }

    /// <summary>
    /// Returns a serializer that has been reconfigured with the specified item serializer.
    /// </summary>
    /// <param name="converter">The converter.</param>
    /// <returns>The reconfigured serializer.</returns>
    public DecimalSerializer WithConverter(RepresentationConverter converter)
    {
        if (converter == Converter)
        {
            return this;
        }
        else
        {
            return new DecimalSerializer(Representation, converter);
        }
    }

    /// <summary>
    /// Returns a serializer that has been reconfigured with the specified representation.
    /// </summary>
    /// <param name="representation">The representation.</param>
    /// <returns>The reconfigured serializer.</returns>
    public DecimalSerializer WithRepresentation(BsonType representation)
    {
        if (representation == Representation)
        {
            return this;
        }
        else
        {
            return new DecimalSerializer(representation, Converter);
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
