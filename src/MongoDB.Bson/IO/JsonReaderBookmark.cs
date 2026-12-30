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

/// <summary>
/// Represents a bookmark that can be used to return a reader to the current position and state.
/// </summary>
public class JsonReaderBookmark : BsonReaderBookmark
{
    private readonly JsonReaderContext _context;

    internal JsonReaderBookmark(
        BsonReaderState state,
        BsonType currentBsonType,
        string currentName,
        JsonReaderContext context,
        JsonToken currentToken,
        BsonValue currentValue,
        JsonToken pushedToken,
        int position)
        : base(state, currentBsonType, currentName)
    {
        _context = context.Clone();
        CurrentToken = currentToken;
        CurrentValue = currentValue;
        PushedToken = pushedToken;
        Position = position;
    }

    internal JsonToken CurrentToken { get; }

    internal BsonValue CurrentValue { get; }

    internal int Position { get; }

    internal JsonToken PushedToken { get; }

    internal JsonReaderContext CloneContext()
    {
        return _context.Clone();
    }
}
