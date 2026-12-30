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
using System.Linq;

namespace MongoDB.Bson.Serialization.IdGenerators;

/// <summary>
/// Represents an Id generator for Guids stored in BsonBinaryData values.
/// </summary>
public class BsonBinaryDataGuidGenerator : IIdGenerator
{
    private static readonly byte[] s_emptyGuidBytes = Guid.Empty.ToByteArray();

    /// <summary>
    /// Initializes a new instance of the BsonBinaryDataGuidGenerator class.
    /// </summary>
    /// <param name="guidRepresentation">The GuidRepresentation to use when generating new Id values.</param>
    public BsonBinaryDataGuidGenerator(GuidRepresentation guidRepresentation)
    {
        GuidRepresentation = guidRepresentation;
    }

    /// <summary>
    /// Gets an instance of BsonBinaryDataGuidGenerator for CSharpLegacy GuidRepresentation.
    /// </summary>
    public static BsonBinaryDataGuidGenerator CSharpLegacyInstance { get; } = new BsonBinaryDataGuidGenerator(GuidRepresentation.CSharpLegacy);

    /// <summary>
    /// Gets an instance of BsonBinaryDataGuidGenerator for JavaLegacy GuidRepresentation.
    /// </summary>
    public static BsonBinaryDataGuidGenerator JavaLegacyInstance { get; } = new BsonBinaryDataGuidGenerator(GuidRepresentation.JavaLegacy);

    /// <summary>
    /// Gets an instance of BsonBinaryDataGuidGenerator for PythonLegacy GuidRepresentation.
    /// </summary>
    public static BsonBinaryDataGuidGenerator PythonLegacyInstance { get; } = new BsonBinaryDataGuidGenerator(GuidRepresentation.PythonLegacy);

    /// <summary>
    /// Gets an instance of BsonBinaryDataGuidGenerator for Standard GuidRepresentation.
    /// </summary>
    public static BsonBinaryDataGuidGenerator StandardInstance { get; } = new BsonBinaryDataGuidGenerator(GuidRepresentation.Standard);

    /// <summary>
    /// Gets an instance of BsonBinaryDataGuidGenerator for Unspecifed GuidRepresentation.
    /// </summary>
    public static BsonBinaryDataGuidGenerator UnspecifedInstance { get; } = new BsonBinaryDataGuidGenerator(GuidRepresentation.Unspecified);

    /// <summary>
    /// Gets the Guid representation.
    /// </summary>
    public GuidRepresentation GuidRepresentation { get; }

    /// <summary>
    /// Gets the instance of BsonBinaryDataGuidGenerator for a GuidRepresentation.
    /// </summary>
    /// <param name="guidRepresentation">The GuidRepresentation.</param>
    /// <returns>The instance of BsonBinaryDataGuidGenerator for a GuidRepresentation.</returns>
    public static BsonBinaryDataGuidGenerator GetInstance(GuidRepresentation guidRepresentation)
    {
        switch (guidRepresentation)
        {
            case GuidRepresentation.CSharpLegacy: return CSharpLegacyInstance;
            case GuidRepresentation.JavaLegacy: return JavaLegacyInstance;
            case GuidRepresentation.PythonLegacy: return PythonLegacyInstance;
            case GuidRepresentation.Standard: return StandardInstance;
            case GuidRepresentation.Unspecified: return UnspecifedInstance;
            default: throw new ArgumentOutOfRangeException(nameof(guidRepresentation));
        }
    }

    /// <summary>
    /// Generates an Id for a document.
    /// </summary>
    /// <param name="container">The container of the document (will be a MongoCollection when called from the C# driver). </param>
    /// <param name="document">The document.</param>
    /// <returns>An Id.</returns>
    public object GenerateId(object container, object document)
    {
        return new BsonBinaryData(Guid.NewGuid(), GuidRepresentation);
    }

    /// <summary>
    /// Tests whether an Id is empty.
    /// </summary>
    /// <param name="id">The Id.</param>
    /// <returns>True if the Id is empty.</returns>
    public bool IsEmpty(object id)
    {
        if (id == null || ((BsonValue)id).IsBsonNull)
        {
            return true;
        }

        var idBsonBinaryData = (BsonBinaryData)id;
        var subType = idBsonBinaryData.SubType;
        if (subType != BsonBinarySubType.UuidLegacy && subType != BsonBinarySubType.UuidStandard)
        {
            throw new ArgumentOutOfRangeException(nameof(id), $"The binary sub type of the id value passed to the {nameof(BsonBinaryDataGuidGenerator)} {nameof(IsEmpty)} method is not UuidLegacy or UuidStandard.");
        }
        return idBsonBinaryData.Bytes.SequenceEqual(s_emptyGuidBytes);
    }
}
