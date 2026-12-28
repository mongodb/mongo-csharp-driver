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

namespace MongoDB.Bson.IO;

internal class BsonDocumentReaderContext
{
    private readonly BsonDocumentReaderContext _parentContext;

    internal BsonDocumentReaderContext(
        BsonDocumentReaderContext parentContext,
        ContextType contextType,
        BsonArray array)
    {
        _parentContext = parentContext;
        ContextType = contextType;
        Array = array;
    }

    internal BsonDocumentReaderContext(
        BsonDocumentReaderContext parentContext,
        ContextType contextType,
        BsonDocument document)
    {
        _parentContext = parentContext;
        ContextType = contextType;
        Document = document;
    }

    // used by Clone
    private BsonDocumentReaderContext(
        BsonDocumentReaderContext parentContext,
        ContextType contextType,
        BsonDocument document,
        BsonArray array,
        int index)
    {
        _parentContext = parentContext;
        ContextType = contextType;
        Document = document;
        Array = array;
        Index = index;
    }

    internal BsonArray Array { get; }

    internal ContextType ContextType { get; }

    internal BsonDocument Document { get; }

    internal int Index { get; set; }

    /// <summary>
    /// Creates a clone of the context.
    /// </summary>
    /// <returns>A clone of the context.</returns>
    public BsonDocumentReaderContext Clone()
    {
        return new BsonDocumentReaderContext(_parentContext, ContextType, Document, Array, Index);
    }

    public bool TryGetNextElement(out BsonElement element)
    {
        if (Index < Document.ElementCount)
        {
            element = Document.GetElement(Index++);
            return true;
        }
        else
        {
            element = default(BsonElement);
            return false;
        }
    }

    public bool TryGetNextValue(out BsonValue value)
    {
        if (Index < Array.Count)
        {
            value = Array[Index++];
            return true;
        }
        else
        {
            value = null;
            return false;
        }
    }

    public BsonDocumentReaderContext PopContext()
    {
        return _parentContext;
    }
}
