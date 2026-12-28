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

namespace MongoDB.Bson.Serialization;

/// <summary>
/// Represents all the contextual information needed by a serializer to deserialize a value.
/// </summary>
public class BsonDeserializationContext
{
    private BsonDeserializationContext(
        IBsonReader reader,
        bool allowDuplicateElementNames,
        IBsonSerializer dynamicArraySerializer,
        IBsonSerializer dynamicDocumentSerializer)
    {
        Reader = reader;
        AllowDuplicateElementNames = allowDuplicateElementNames;
        DynamicArraySerializer = dynamicArraySerializer;
        DynamicDocumentSerializer = dynamicDocumentSerializer;
    }

    /// <summary>
    /// Gets a value indicating whether to allow duplicate element names.
    /// </summary>
    /// <value>
    /// <c>true</c> if duplicate element names shoud be allowed; otherwise, <c>false</c>.
    /// </value>
    public bool AllowDuplicateElementNames { get; }

    /// <summary>
    /// Gets the dynamic array serializer.
    /// </summary>
    /// <value>
    /// The dynamic array serializer.
    /// </value>
    public IBsonSerializer DynamicArraySerializer { get; }

    /// <summary>
    /// Gets the dynamic document serializer.
    /// </summary>
    /// <value>
    /// The dynamic document serializer.
    /// </value>
    public IBsonSerializer DynamicDocumentSerializer { get; }

    /// <summary>
    /// Gets the reader.
    /// </summary>
    /// <value>
    /// The reader.
    /// </value>
    public IBsonReader Reader { get; }

    /// <summary>
    /// Creates a root context.
    /// </summary>
    /// <param name="reader">The reader.</param>
    /// <param name="configurator">The configurator.</param>
    /// <returns>
    /// A root context.
    /// </returns>
    public static BsonDeserializationContext CreateRoot(
        IBsonReader reader,
        Action<Builder> configurator = null)
    {
        var builder = new Builder(reader, BsonSerializationDomain.Default);
        if (configurator != null)
        {
            configurator(builder);
        }
        return builder.Build();
    }

    internal static BsonDeserializationContext CreateRoot(
        IBsonReader reader,
        IBsonSerializationDomain serializationDomain,
        Action<Builder> configurator = null)
    {
        var builder = new Builder(reader, serializationDomain);
        if (configurator != null)
        {
            configurator(builder);
        }
        return builder.Build();
    }

    /// <summary>
    /// Creates a new context with some values changed.
    /// </summary>
    /// <param name="configurator">The configurator.</param>
    /// <returns>
    /// A new context.
    /// </returns>
    public BsonDeserializationContext With(
        Action<Builder> configurator = null)
    {
        var builder = new Builder(this, Reader);
        if (configurator != null)
        {
            configurator(builder);
        }
        return builder.Build();
    }

    /// <summary>
    /// Represents a builder for a BsonDeserializationContext.
    /// </summary>
    public class Builder
    {
        internal Builder(IBsonReader reader, IBsonSerializationDomain serializationDomain)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }
            if (serializationDomain == null)
            {
                throw new ArgumentNullException(nameof(serializationDomain));
            }

            Reader = reader;
            DynamicArraySerializer = serializationDomain.BsonDefaults.DynamicArraySerializer;
            DynamicDocumentSerializer = serializationDomain.BsonDefaults.DynamicDocumentSerializer;
        }

        internal Builder(BsonDeserializationContext other, IBsonReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }

            Reader = reader;
            if (other != null)
            {
                AllowDuplicateElementNames = other.AllowDuplicateElementNames;
                DynamicArraySerializer = other.DynamicArraySerializer;
                DynamicDocumentSerializer = other.DynamicDocumentSerializer;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to allow duplicate element names.
        /// </summary>
        /// <value>
        /// <c>true</c> if duplicate element names should be allowed; otherwise, <c>false</c>.
        /// </value>
        public bool AllowDuplicateElementNames { get; set; }

        /// <summary>
        /// Gets or sets the dynamic array serializer.
        /// </summary>
        /// <value>
        /// The dynamic array serializer.
        /// </value>
        public IBsonSerializer DynamicArraySerializer { get; set; }

        /// <summary>
        /// Gets or sets the dynamic document serializer.
        /// </summary>
        /// <value>
        /// The dynamic document serializer.
        /// </value>
        public IBsonSerializer DynamicDocumentSerializer { get; set; }

        /// <summary>
        /// Gets the reader.
        /// </summary>
        /// <value>
        /// The reader.
        /// </value>
        public IBsonReader Reader { get; }

        /// <summary>
        /// Builds the BsonDeserializationContext instance.
        /// </summary>
        /// <returns>A BsonDeserializationContext.</returns>
        internal BsonDeserializationContext Build()
        {
            return new BsonDeserializationContext(Reader, AllowDuplicateElementNames, DynamicArraySerializer, DynamicDocumentSerializer);
        }
    }
}
