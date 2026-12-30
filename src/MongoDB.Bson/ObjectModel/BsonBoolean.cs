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
using MongoDB.Shared;

namespace MongoDB.Bson;

/// <summary>
/// Represents a BSON boolean value.
/// </summary>
public class BsonBoolean : BsonValue, IComparable<BsonBoolean>, IEquatable<BsonBoolean>
{
    /// <summary>
    /// Initializes a new instance of the BsonBoolean class.
    /// </summary>
    /// <param name="value">The value.</param>
    public BsonBoolean(bool value)
    {
        Value = value;
    }

    /// <summary>
    /// Gets the instance of BsonBoolean that represents false.
    /// </summary>
    public static BsonBoolean False { get; } = new BsonBoolean(false);

    /// <summary>
    /// Gets the instance of BsonBoolean that represents true.
    /// </summary>
    public static BsonBoolean True { get; } = new BsonBoolean(true);

    /// <summary>
    /// Gets the BsonType of this BsonValue.
    /// </summary>
    public override BsonType BsonType
    {
        get { return BsonType.Boolean; }
    }

    /// <summary>
    /// Gets the value of this BsonBoolean.
    /// </summary>
    public bool Value { get; }

    /// <summary>
    /// Converts a bool to a BsonBoolean.
    /// </summary>
    /// <param name="value">A bool.</param>
    /// <returns>A BsonBoolean.</returns>
    public static implicit operator BsonBoolean(bool value)
    {
        return value ? True : False;
    }

    /// <summary>
    /// Compares two BsonBoolean values.
    /// </summary>
    /// <param name="lhs">The first BsonBoolean.</param>
    /// <param name="rhs">The other BsonBoolean.</param>
    /// <returns>True if the two BsonBoolean values are not equal according to ==.</returns>
    public static bool operator !=(BsonBoolean lhs, BsonBoolean rhs)
    {
        return !(lhs == rhs);
    }

    /// <summary>
    /// Compares two BsonBoolean values.
    /// </summary>
    /// <param name="lhs">The first BsonBoolean.</param>
    /// <param name="rhs">The other BsonBoolean.</param>
    /// <returns>True if the two BsonBoolean values are equal according to ==.</returns>
    public static bool operator ==(BsonBoolean lhs, BsonBoolean rhs)
    {
        if (object.ReferenceEquals(lhs, null)) { return object.ReferenceEquals(rhs, null); }
        return lhs.Equals(rhs);
    }

    /// <summary>
    /// Returns one of the two possible BsonBoolean values.
    /// </summary>
    /// <param name="value">An object to be mapped to a BsonBoolean.</param>
    /// <returns>A BsonBoolean or null.</returns>
    public static new BsonBoolean Create(object value)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return (BsonBoolean)BsonTypeMapper.MapToBsonValue(value, BsonType.Boolean);
    }

    /// <summary>
    /// Compares this BsonBoolean to another BsonBoolean.
    /// </summary>
    /// <param name="other">The other BsonBoolean.</param>
    /// <returns>A 32-bit signed integer that indicates whether this BsonBoolean is less than, equal to, or greather than the other.</returns>
    public int CompareTo(BsonBoolean other)
    {
        if (other == null) { return 1; }
        return (Value ? 1 : 0).CompareTo(other.Value ? 1 : 0);
    }

    /// <summary>
    /// Compares the BsonBoolean to another BsonValue.
    /// </summary>
    /// <param name="other">The other BsonValue.</param>
    /// <returns>A 32-bit signed integer that indicates whether this BsonBoolean is less than, equal to, or greather than the other BsonValue.</returns>
    public override int CompareTo(BsonValue other)
    {
        if (other == null) { return 1; }
        var otherBoolean = other as BsonBoolean;
        if (otherBoolean != null)
        {
            return (Value ? 1 : 0).CompareTo(otherBoolean.Value ? 1 : 0);
        }
        return CompareTypeTo(other);
    }

    /// <summary>
    /// Compares this BsonBoolean to another BsonBoolean.
    /// </summary>
    /// <param name="rhs">The other BsonBoolean.</param>
    /// <returns>True if the two BsonBoolean values are equal.</returns>
    public bool Equals(BsonBoolean rhs)
    {
        if (object.ReferenceEquals(rhs, null) || GetType() != rhs.GetType()) { return false; }
        return Value == rhs.Value;
    }

    /// <summary>
    /// Compares this BsonBoolean to another object.
    /// </summary>
    /// <param name="obj">The other object.</param>
    /// <returns>True if the other object is a BsonBoolean and equal to this one.</returns>
    public override bool Equals(object obj)
    {
        return Equals(obj as BsonBoolean); // works even if obj is null or of a different type
    }

    /// <summary>
    /// Gets the hash code.
    /// </summary>
    /// <returns>The hash code.</returns>
    public override int GetHashCode()
    {
        // see Effective Java by Joshua Bloch
        int hash = 17;
        hash = 37 * hash + Hasher.GetHashCode(BsonType);
        hash = 37 * hash + Value.GetHashCode();
        return hash;
    }

    /// <summary>
    /// Converts this BsonValue to a Boolean (using the JavaScript definition of truthiness).
    /// </summary>
    /// <returns>A Boolean.</returns>
    public override bool ToBoolean()
    {
        return Value;
    }

    /// <summary>
    /// Returns a string representation of the value.
    /// </summary>
    /// <returns>A string representation of the value.</returns>
    public override string ToString()
    {
        return JsonConvert.ToString(Value);
    }

    /// <inheritdoc/>
    protected override TypeCode IConvertibleGetTypeCodeImplementation()
    {
        return TypeCode.Boolean;
    }

    /// <inheritdoc/>
    protected override bool IConvertibleToBooleanImplementation(IFormatProvider provider)
    {
        return Value;
    }

    /// <inheritdoc/>
    protected override byte IConvertibleToByteImplementation(IFormatProvider provider)
    {
        return Convert.ToByte(Value, provider);
    }

    /// <inheritdoc/>
    protected override decimal IConvertibleToDecimalImplementation(IFormatProvider provider)
    {
        return Convert.ToDecimal(Value, provider);
    }

    /// <inheritdoc/>
    protected override double IConvertibleToDoubleImplementation(IFormatProvider provider)
    {
        return Convert.ToDouble(Value, provider);
    }

    /// <inheritdoc/>
    protected override short IConvertibleToInt16Implementation(IFormatProvider provider)
    {
        return Convert.ToInt16(Value, provider);
    }

    /// <inheritdoc/>
    protected override int IConvertibleToInt32Implementation(IFormatProvider provider)
    {
        return Convert.ToInt32(Value, provider);
    }

    /// <inheritdoc/>
    protected override long IConvertibleToInt64Implementation(IFormatProvider provider)
    {
        return Convert.ToInt64(Value, provider);
    }

    /// <inheritdoc/>
#pragma warning disable 3002
    protected override sbyte IConvertibleToSByteImplementation(IFormatProvider provider)
    {
        return Convert.ToSByte(Value, provider);
    }
#pragma warning restore

    /// <inheritdoc/>
    protected override float IConvertibleToSingleImplementation(IFormatProvider provider)
    {
        return Convert.ToSingle(Value, provider);
    }

    /// <inheritdoc/>
    protected override string IConvertibleToStringImplementation(IFormatProvider provider)
    {
        return Convert.ToString(Value, provider);
    }

    /// <inheritdoc/>
#pragma warning disable 3002
    protected override ushort IConvertibleToUInt16Implementation(IFormatProvider provider)
    {
        return Convert.ToUInt16(Value, provider);
    }
#pragma warning restore

    /// <inheritdoc/>
#pragma warning disable 3002
    protected override uint IConvertibleToUInt32Implementation(IFormatProvider provider)
    {
        return Convert.ToUInt32(Value, provider);
    }
#pragma warning restore

    /// <inheritdoc/>
#pragma warning disable 3002
    protected override ulong IConvertibleToUInt64Implementation(IFormatProvider provider)
    {
        return Convert.ToUInt64(Value, provider);
    }
#pragma warning restore
}
