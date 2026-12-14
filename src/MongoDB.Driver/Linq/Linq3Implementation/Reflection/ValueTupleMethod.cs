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
using System.Reflection;

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection
{
    internal static class ValueTupleMethod
    {
        private static readonly MethodInfo s_create1;
        private static readonly MethodInfo s_create2;
        private static readonly MethodInfo s_create3;
        private static readonly MethodInfo s_create4;
        private static readonly MethodInfo s_create5;
        private static readonly MethodInfo s_create6;
        private static readonly MethodInfo s_create7;
        private static readonly MethodInfo s_create8;

        private static readonly IReadOnlyMethodInfoSet s_createOverloads;

        static ValueTupleMethod()
        {
            // initialize methods before sets of methods
            s_create1 = ReflectionInfo.Method((object item1) => ValueTuple.Create(item1));
            s_create2 = ReflectionInfo.Method((object item1, object item2) => ValueTuple.Create(item1, item2));
            s_create3 = ReflectionInfo.Method((object item1, object item2, object item3) => ValueTuple.Create(item1, item2, item3));
            s_create4 = ReflectionInfo.Method((object item1, object item2, object item3, object item4) => ValueTuple.Create(item1, item2, item3, item4));
            s_create5 = ReflectionInfo.Method((object item1, object item2, object item3, object item4, object item5) => ValueTuple.Create(item1, item2, item3, item4, item5));
            s_create6 = ReflectionInfo.Method((object item1, object item2, object item3, object item4, object item5, object item6) => ValueTuple.Create(item1, item2, item3, item4, item5, item6));
            s_create7 = ReflectionInfo.Method((object item1, object item2, object item3, object item4, object item5, object item6, object item7) => ValueTuple.Create(item1, item2, item3, item4, item5, item6, item7));
            s_create8 = ReflectionInfo.Method((object item1, object item2, object item3, object item4, object item5, object item6, object item7, object item8) => ValueTuple.Create(item1, item2, item3, item4, item5, item6, item7, item8));

            // initialize sets of methods after methods
            s_createOverloads = MethodInfoSet.Create(
            [
                s_create1,
                s_create2,
                s_create3,
                s_create4,
                s_create5,
                s_create6,
                s_create7,
                s_create8
            ]);
        }

        public static MethodInfo Create1 => s_create1;
        public static MethodInfo Create2 => s_create2;
        public static MethodInfo Create3 => s_create3;
        public static MethodInfo Create4 => s_create4;
        public static MethodInfo Create5 => s_create5;
        public static MethodInfo Create6 => s_create6;
        public static MethodInfo Create7 => s_create7;
        public static MethodInfo Create8 => s_create8;

        public static IReadOnlyMethodInfoSet CreateOverloads => s_createOverloads;
    }
}
