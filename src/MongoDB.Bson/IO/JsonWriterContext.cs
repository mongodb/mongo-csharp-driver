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

internal class JsonWriterContext
{
    internal JsonWriterContext(JsonWriterContext parentContext, ContextType contextType, string indentChars)
    {
        ParentContext = parentContext;
        ContextType = contextType;
        Indentation = (parentContext == null) ? indentChars : parentContext.Indentation + indentChars;
    }

    internal JsonWriterContext ParentContext { get; }

    internal ContextType ContextType { get; }

    internal string Indentation { get; }

    internal bool HasElements { get; set; } = false;
}
