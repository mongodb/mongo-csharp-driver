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
using System.Reflection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection
{
    internal static class MqlMethod
    {
        private static readonly MethodInfo s_constantWithRepresentation;
        private static readonly MethodInfo s_constantWithSerializer;
        private static readonly MethodInfo s_convert;
        private static readonly MethodInfo s_createObjectId;
        private static readonly MethodInfo s_dateFromString;
        private static readonly MethodInfo s_dateFromStringWithFormat;
        private static readonly MethodInfo s_dateFromStringWithFormatAndTimezone;
        private static readonly MethodInfo s_dateFromStringWithFormatAndTimezoneAndOnErrorAndOnNull;
        private static readonly MethodInfo s_deserializeEJson;
        private static readonly MethodInfo s_encStrContains;
        private static readonly MethodInfo s_encStrEndsWith;
        private static readonly MethodInfo s_encStrNormalizedEq;
        private static readonly MethodInfo s_encStrStartsWith;
        private static readonly MethodInfo s_exists;
        private static readonly MethodInfo s_field;
        private static readonly MethodInfo s_hash;
        private static readonly MethodInfo s_hexHash;
        private static readonly MethodInfo s_isMissing;
        private static readonly MethodInfo s_isNullOrMissing;
        private static readonly MethodInfo s_serializeEJson;
        private static readonly MethodInfo s_sigmoid;
        private static readonly MethodInfo s_subtype;
        private static readonly MethodInfo s_toHashedIndexKey;

        private static readonly IReadOnlyMethodInfoSet s_dateFromStringOverloads;
        private static readonly IReadOnlyMethodInfoSet s_dateFromStringWithFormatOverloads;
        private static readonly IReadOnlyMethodInfoSet s_dateFromStringWithTimezoneOverloads;
        private static readonly IReadOnlyMethodInfoSet s_encStrMethodOverloads;
        private static readonly IReadOnlyMethodInfoSet s_similarityFunctionOverloads;

        static MqlMethod()
        {
            // initialize methods before sets of methods
            s_constantWithRepresentation = ReflectionInfo.Method((object value, BsonType representation) => Mql.Constant(value, representation));
            s_constantWithSerializer = ReflectionInfo.Method((object value, IBsonSerializer<object> serializer) => Mql.Constant(value, serializer));
            s_convert = ReflectionInfo.Method((object value, ConvertOptions<object> options) => Mql.Convert(value, options));
            s_createObjectId = ReflectionInfo.Method(() => Mql.CreateObjectId());
            s_dateFromString = ReflectionInfo.Method((string dateStringl) => Mql.DateFromString(dateStringl));
            s_dateFromStringWithFormat = ReflectionInfo.Method((string dateString, string format) => Mql.DateFromString(dateString, format));
            s_dateFromStringWithFormatAndTimezone = ReflectionInfo.Method((string dateString, string format, string timezone) => Mql.DateFromString(dateString, format, timezone));
            s_dateFromStringWithFormatAndTimezoneAndOnErrorAndOnNull = ReflectionInfo.Method((string dateString, string format, string timezone, DateTime? onError, DateTime? onNull) => Mql.DateFromString(dateString, format, timezone, onError, onNull));
            s_deserializeEJson = ReflectionInfo.Method((object value, DeserializeEJsonOptions<object> options) => Mql.DeserializeEJson(value, options));
            s_encStrContains = ReflectionInfo.Method((string input, string value) => Mql.EncStrContains(input, value));
            s_encStrEndsWith = ReflectionInfo.Method((string input, string value) => Mql.EncStrEndsWith(input, value));
            s_encStrNormalizedEq = ReflectionInfo.Method((string input, string value) => Mql.EncStrNormalizedEq(input, value));
            s_encStrStartsWith = ReflectionInfo.Method((string input, string value) => Mql.EncStrStartsWith(input, value));
            s_exists = ReflectionInfo.Method((object field) => Mql.Exists(field));
            s_field = ReflectionInfo.Method((object container, string fieldName, IBsonSerializer<object> serializer) => Mql.Field<object, object>(container, fieldName, serializer));
            s_hash = ReflectionInfo.Method((object value, MqlHashAlgorithm algorithm) => Mql.Hash(value, algorithm));
            s_hexHash = ReflectionInfo.Method((object value, MqlHashAlgorithm algorithm) => Mql.HexHash(value, algorithm));
            s_isMissing = ReflectionInfo.Method((object field) => Mql.IsMissing(field));
            s_isNullOrMissing = ReflectionInfo.Method((object field) => Mql.IsNullOrMissing(field));
            s_serializeEJson = ReflectionInfo.Method((object value, SerializeEJsonOptions<object> options) => Mql.SerializeEJson(value, options));
            s_sigmoid = ReflectionInfo.Method((double value) => Mql.Sigmoid(value));
            s_subtype = ReflectionInfo.Method((object value) => Mql.Subtype(value));
            s_toHashedIndexKey = ReflectionInfo.Method((object value) => Mql.ToHashedIndexKey(value));

            var dotProductEnumerable = ReflectionInfo.Method((IEnumerable<object> vectors1, IEnumerable<object> vectors2, bool normalizeScore) => Mql.SimilarityDotProduct(vectors1, vectors2, normalizeScore));
            var dotProductMemory = ReflectionInfo.Method((ReadOnlyMemory<object> vectors1, ReadOnlyMemory<object> vectors2, bool normalizeScore) => Mql.SimilarityDotProduct(vectors1, vectors2, normalizeScore));
            var euclideanEnumerable = ReflectionInfo.Method((IEnumerable<object> vectors1, IEnumerable<object> vectors2, bool normalizeScore) => Mql.SimilarityEuclidean(vectors1, vectors2, normalizeScore));
            var euclideanMemory = ReflectionInfo.Method((ReadOnlyMemory<object> vectors1, ReadOnlyMemory<object> vectors2, bool normalizeScore) => Mql.SimilarityEuclidean(vectors1, vectors2, normalizeScore));
            var cosineEnumerable = ReflectionInfo.Method((IEnumerable<object> vectors1, IEnumerable<object> vectors2, bool normalizeScore) => Mql.SimilarityCosine(vectors1, vectors2, normalizeScore));
            var cosineMemory = ReflectionInfo.Method((ReadOnlyMemory<object> vectors1, ReadOnlyMemory<object> vectors2, bool normalizeScore) => Mql.SimilarityCosine(vectors1, vectors2, normalizeScore));

            // initialize sets of methods after methods
            s_dateFromStringOverloads = MethodInfoSet.Create(
            [
                s_dateFromString,
                s_dateFromStringWithFormat,
                s_dateFromStringWithFormatAndTimezone,
                s_dateFromStringWithFormatAndTimezoneAndOnErrorAndOnNull
            ]);

            s_dateFromStringWithFormatOverloads = MethodInfoSet.Create(
            [
               s_dateFromStringWithFormat,
               s_dateFromStringWithFormatAndTimezone,
               s_dateFromStringWithFormatAndTimezoneAndOnErrorAndOnNull
            ]);

            s_dateFromStringWithTimezoneOverloads = MethodInfoSet.Create(
            [
                s_dateFromStringWithFormatAndTimezone,
                s_dateFromStringWithFormatAndTimezoneAndOnErrorAndOnNull
            ]);

            s_encStrMethodOverloads = MethodInfoSet.Create(
            [
                s_encStrContains,
                s_encStrEndsWith,
                s_encStrNormalizedEq,
                s_encStrStartsWith,
            ]);

            s_similarityFunctionOverloads = MethodInfoSet.Create(
            [
                dotProductEnumerable,
                dotProductMemory,
                euclideanEnumerable,
                euclideanMemory,
                cosineEnumerable,
                cosineMemory,
            ]);
        }

        public static MethodInfo ConstantWithRepresentation => s_constantWithRepresentation;
        public static MethodInfo ConstantWithSerializer => s_constantWithSerializer;
        public static MethodInfo Convert => s_convert;
        public static MethodInfo CreateObjectId => s_createObjectId;
        public static MethodInfo DateFromString => s_dateFromString;
        public static MethodInfo DateFromStringWithFormat => s_dateFromStringWithFormat;
        public static MethodInfo DateFromStringWithFormatAndTimezone => s_dateFromStringWithFormatAndTimezone;
        public static MethodInfo DateFromStringWithFormatAndTimezoneAndOnErrorAndOnNull => s_dateFromStringWithFormatAndTimezoneAndOnErrorAndOnNull;
        public static MethodInfo DeserializeEJson => s_deserializeEJson;
        public static MethodInfo EncStrContains => s_encStrContains;
        public static MethodInfo EncStrEndsWith => s_encStrEndsWith;
        public static MethodInfo EncStrNormalizedEq => s_encStrNormalizedEq;
        public static MethodInfo EncStrStartsWith => s_encStrStartsWith;
        public static MethodInfo Exists => s_exists;
        public static MethodInfo Field => s_field;
        public static MethodInfo Hash => s_hash;
        public static MethodInfo HexHash => s_hexHash;
        public static MethodInfo IsMissing => s_isMissing;
        public static MethodInfo IsNullOrMissing => s_isNullOrMissing;
        public static MethodInfo SerializeEJson => s_serializeEJson;
        public static MethodInfo Sigmoid => s_sigmoid;
        public static MethodInfo Subtype => s_subtype;
        public static MethodInfo ToHashedIndexKey => s_toHashedIndexKey;

        public static IReadOnlyMethodInfoSet DateFromStringOverloads => s_dateFromStringOverloads;
        public static IReadOnlyMethodInfoSet DateFromStringWithFormatOverloads => s_dateFromStringWithFormatOverloads;
        public static IReadOnlyMethodInfoSet DateFromStringWithTimezoneOverloads => s_dateFromStringWithTimezoneOverloads;
        public static IReadOnlyMethodInfoSet EncStrMethodOverloads => s_encStrMethodOverloads;
        public static IReadOnlyMethodInfoSet SimilarityFunctionOverloads => s_similarityFunctionOverloads;
    }
}
