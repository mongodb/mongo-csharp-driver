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
using MongoDB.Bson;

namespace MongoDB.Driver.Tests.UnifiedTestOperations;

public class OperationResult
{
    private OperationResult(
        IEnumerator<ChangeStreamDocument<BsonDocument>> changeStream = null,
        IEnumerator<BsonDocument> cursor = null,
        Exception exception = null,
        BsonValue result = null)
    {
        ChangeStream = changeStream;
        Cursor = cursor;
        Exception = exception;
        Result = result;
    }

    public static OperationResult Empty() => new OperationResult();

    public static OperationResult FromChangeStream(IEnumerator<ChangeStreamDocument<BsonDocument>> changeStream) =>
        new OperationResult(changeStream: changeStream);

    public static OperationResult FromCursor(IEnumerator<BsonDocument> cursor) => new OperationResult(cursor: cursor);

    public static OperationResult FromException(Exception exception) => new OperationResult(exception: exception);

    public static OperationResult FromResult(BsonValue result) => new OperationResult(result: result);

    public IEnumerator<BsonDocument> Cursor { get; }
    public IEnumerator<ChangeStreamDocument<BsonDocument>> ChangeStream { get; }
    public Exception Exception { get; }
    public BsonValue Result { get; }
}
