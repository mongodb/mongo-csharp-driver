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
using System.Globalization;
using System.Reflection;
using MongoDB.Driver.Linq.Linq3Implementation.Reflection;

namespace MongoDB.Driver.Linq.Linq3Implementation.Misc
{
    internal static class StringMethod
    {
        private static readonly MethodInfo s_anyStringInWithEnumerable;
        private static readonly MethodInfo s_anyStringInWithParams;
        private static readonly MethodInfo s_anyStringNinWithEnumerable;
        private static readonly MethodInfo s_anyStringNinWithParams;
        private static readonly MethodInfo s_compare;
        private static readonly MethodInfo s_compareWithIgnoreCase;
        private static readonly MethodInfo s_concatWith1Object;
        private static readonly MethodInfo s_concatWith2Objects;
        private static readonly MethodInfo s_concatWith3Objects;
        private static readonly MethodInfo s_concatWithObjectArray;
        private static readonly MethodInfo s_concatWith2Strings;
        private static readonly MethodInfo s_concatWith3Strings;
        private static readonly MethodInfo s_concatWith4Strings;
        private static readonly MethodInfo s_concatWithStringArray;
        private static readonly MethodInfo s_containsWithChar;
        private static readonly MethodInfo s_containsWithCharAndComparisonType;
        private static readonly MethodInfo s_containsWithString;
        private static readonly MethodInfo s_containsWithStringAndComparisonType;
        private static readonly MethodInfo s_endsWithWithChar;
        private static readonly MethodInfo s_endsWithWithString;
        private static readonly MethodInfo s_endsWithWithStringAndComparisonType;
        private static readonly MethodInfo s_endsWithWithStringAndIgnoreCaseAndCulture;
        private static readonly MethodInfo s_equals;
        private static readonly MethodInfo s_equalsWithComparisonType;
        private static readonly MethodInfo s_getChars;
        private static readonly MethodInfo s_indexOfAny;
        private static readonly MethodInfo s_indexOfAnyWithStartIndex;
        private static readonly MethodInfo s_indexOfAnyWithStartIndexAndCount;
        private static readonly MethodInfo s_indexOfBytesWithValue;
        private static readonly MethodInfo s_indexOfBytesWithValueAndStartIndex;
        private static readonly MethodInfo s_indexOfBytesWithValueAndStartIndexAndCount;
        private static readonly MethodInfo s_indexOfWithChar;
        private static readonly MethodInfo s_indexOfWithCharAndStartIndex;
        private static readonly MethodInfo s_indexOfWithCharAndStartIndexAndCount;
        private static readonly MethodInfo s_indexOfWithString;
        private static readonly MethodInfo s_indexOfWithStringAndStartIndex;
        private static readonly MethodInfo s_indexOfWithStringAndStartIndexAndCount;
        private static readonly MethodInfo s_indexOfWithStringAndComparisonType;
        private static readonly MethodInfo s_indexOfWithStringAndStartIndexAndComparisonType;
        private static readonly MethodInfo s_indexOfWithStringAndStartIndexAndCountAndComparisonType;
        private static readonly MethodInfo s_isNullOrEmpty;
        private static readonly MethodInfo s_isNullOrWhiteSpace;
        private static readonly MethodInfo s_replaceWithChars;
        private static readonly MethodInfo s_replaceWithString;
        private static readonly MethodInfo s_splitWithCharAndOptions;
        private static readonly MethodInfo s_splitWithCharAndCountAndOptions;
        private static readonly MethodInfo s_splitWithChars;
        private static readonly MethodInfo s_splitWithCharsAndCount;
        private static readonly MethodInfo s_splitWithCharsAndCountAndOptions;
        private static readonly MethodInfo s_splitWithCharsAndOptions;
        private static readonly MethodInfo s_splitWithStringAndOptions;
        private static readonly MethodInfo s_splitWithStringAndCountAndOptions;
        private static readonly MethodInfo s_splitWithStringsAndCountAndOptions;
        private static readonly MethodInfo s_splitWithStringsAndOptions;
        private static readonly MethodInfo s_startsWithWithChar;
        private static readonly MethodInfo s_startsWithWithString;
        private static readonly MethodInfo s_startsWithWithStringAndComparisonType;
        private static readonly MethodInfo s_startsWithWithStringAndIgnoreCaseAndCulture;
        private static readonly MethodInfo s_staticEquals;
        private static readonly MethodInfo s_staticEqualsWithComparisonType;
        private static readonly MethodInfo s_stringInWithEnumerable;
        private static readonly MethodInfo s_stringInWithParams;
        private static readonly MethodInfo s_stringNinWithEnumerable;
        private static readonly MethodInfo s_stringNinWithParams;
        private static readonly MethodInfo s_strLenBytes;
        private static readonly MethodInfo s_substrBytes;
        private static readonly MethodInfo s_substring;
        private static readonly MethodInfo s_substringWithLength;
        private static readonly MethodInfo s_toLower;
        private static readonly MethodInfo s_toLowerInvariant;
        private static readonly MethodInfo s_toLowerWithCulture;
        private static readonly MethodInfo s_toUpper;
        private static readonly MethodInfo s_toUpperInvariant;
        private static readonly MethodInfo s_toUpperWithCulture;
        private static readonly MethodInfo s_trim;
        private static readonly MethodInfo s_trimEnd;
        private static readonly MethodInfo s_trimStart;
        private static readonly MethodInfo s_trimWithChars;

        private static readonly IReadOnlyMethodInfoSet s_anyStringInOverloads;
        private static readonly IReadOnlyMethodInfoSet s_anyStringNinOverloads;
        private static readonly IReadOnlyMethodInfoSet s_compareOverloads;
        private static readonly IReadOnlyMethodInfoSet s_concatOverloads;
        private static readonly IReadOnlyMethodInfoSet s_containsOverloads;
        private static readonly IReadOnlyMethodInfoSet s_endsWithOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfAnyOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfBytesOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfWithCharOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfWithComparisonTypeOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfWithCountOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfWithStartIndexOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfWithStringOverloads;
        private static readonly IReadOnlyMethodInfoSet s_indexOfWithStringComparisonOverloads;
        private static readonly IReadOnlyMethodInfoSet s_replaceOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitWithCharOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitWithCharsOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitWithCountOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitWithOptionsOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitWithStringOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitWithStringsOverloads;
        private static readonly IReadOnlyMethodInfoSet s_startsWithOverloads;
        private static readonly IReadOnlyMethodInfoSet s_stringInOverloads;
        private static readonly IReadOnlyMethodInfoSet s_stringNinOverloads;
        private static readonly IReadOnlyMethodInfoSet s_toLowerOverloads;
        private static readonly IReadOnlyMethodInfoSet s_toUpperOverloads;
        private static readonly IReadOnlyMethodInfoSet s_trimOverloads;

        private static readonly IReadOnlyMethodInfoSet s_anyStringInOrNinOverloads;
        private static readonly IReadOnlyMethodInfoSet s_endsWithOrStartsWithOverloads;
        private static readonly IReadOnlyMethodInfoSet s_stringInOrNinOverloads;
        private static readonly IReadOnlyMethodInfoSet s_toLowerOrToUpperOverloads;

        static StringMethod()
        {
            // initialize methods before sets of methods
#if NET6_0_OR_GREATER
            s_containsWithChar = ReflectionInfo.Method((string s, char value) => s.Contains(value));
            s_containsWithCharAndComparisonType = ReflectionInfo.Method((string s, char value, StringComparison comparisonType) => s.Contains(value, comparisonType));
            s_containsWithStringAndComparisonType = ReflectionInfo.Method((string s, string value, StringComparison comparisonType) => s.Contains(value, comparisonType));
            s_endsWithWithChar = ReflectionInfo.Method((string s, char value) => s.EndsWith(value));
            s_startsWithWithChar = ReflectionInfo.Method((string s, char value) => s.StartsWith(value));
#else
            s_containsWithChar = null;
            s_containsWithCharAndComparisonType = null;
            s_containsWithStringAndComparisonType = null;
            s_endsWithWithChar = null;
            s_startsWithWithChar = null;
#endif

            s_anyStringInWithEnumerable = ReflectionInfo.Method((IEnumerable<string> s, IEnumerable<StringOrRegularExpression> values) => s.AnyStringIn(values));
            s_anyStringInWithParams = ReflectionInfo.Method((IEnumerable<string> s, StringOrRegularExpression[] values) => s.AnyStringIn(values));
            s_anyStringNinWithEnumerable = ReflectionInfo.Method((IEnumerable<string> s, IEnumerable<StringOrRegularExpression> values) => s.AnyStringNin(values));
            s_anyStringNinWithParams = ReflectionInfo.Method((IEnumerable<string> s, StringOrRegularExpression[] values) => s.AnyStringNin(values));
            s_compare = ReflectionInfo.Method((string strA, string strB) => String.Compare(strA, strB));
            s_compareWithIgnoreCase = ReflectionInfo.Method((string strA, string strB, bool ignoreCase) => String.Compare(strA, strB, ignoreCase));
            s_concatWith1Object = ReflectionInfo.Method((object arg) => string.Concat(arg));
            s_concatWith2Objects = ReflectionInfo.Method((object arg0, object arg1) => string.Concat(arg0, arg1));
            s_concatWith3Objects = ReflectionInfo.Method((object arg0, object arg1, object arg2) => string.Concat(arg0, arg1, arg2));
            s_concatWithObjectArray = ReflectionInfo.Method((object[] args) => string.Concat(args));
            s_concatWith2Strings = ReflectionInfo.Method((string str0, string str1) => string.Concat(str0, str1));
            s_concatWith3Strings = ReflectionInfo.Method((string str0, string str1, string str2) => string.Concat(str0, str1, str2));
            s_concatWith4Strings = ReflectionInfo.Method((string str0, string str1, string str2, string str3) => string.Concat(str0, str1, str2, str3));
            s_concatWithStringArray = ReflectionInfo.Method((string[] s) => string.Concat(s));
            s_containsWithString = ReflectionInfo.Method((string s, string value) => s.Contains(value));
            s_endsWithWithString = ReflectionInfo.Method((string s, string value) => s.EndsWith(value));
            s_endsWithWithStringAndComparisonType = ReflectionInfo.Method((string s, string value, StringComparison comparisonType) => s.EndsWith(value, comparisonType));
            s_endsWithWithStringAndIgnoreCaseAndCulture = ReflectionInfo.Method((string s, string value, bool ignoreCase, CultureInfo culture) => s.EndsWith(value, ignoreCase, culture));
            s_equals = ReflectionInfo.Method((string s, string value) => s.Equals(value));
            s_equalsWithComparisonType = ReflectionInfo.Method((string s, string value, StringComparison comparisonType) => s.Equals(value, comparisonType));
            s_getChars = ReflectionInfo.Method((string s, int index) => s[index]);
            s_indexOfAny = ReflectionInfo.Method((string s, char[] anyOf) => s.IndexOfAny(anyOf));
            s_indexOfAnyWithStartIndex = ReflectionInfo.Method((string s, char[] anyOf, int startIndex) => s.IndexOfAny(anyOf, startIndex));
            s_indexOfAnyWithStartIndexAndCount = ReflectionInfo.Method((string s, char[] anyOf, int startIndex, int count) => s.IndexOfAny(anyOf, startIndex, count));
            s_indexOfBytesWithValue = ReflectionInfo.Method((string s, string value) => s.IndexOfBytes(value));
            s_indexOfBytesWithValueAndStartIndex = ReflectionInfo.Method((string s, string value, int startIndex) => s.IndexOfBytes(value, startIndex));
            s_indexOfBytesWithValueAndStartIndexAndCount = ReflectionInfo.Method((string s, string value, int startIndex, int count) => s.IndexOfBytes(value, startIndex, count));
            s_indexOfWithChar = ReflectionInfo.Method((string s, char value) => s.IndexOf(value));
            s_indexOfWithCharAndStartIndex = ReflectionInfo.Method((string s, char value, int startIndex) => s.IndexOf(value, startIndex));
            s_indexOfWithCharAndStartIndexAndCount = ReflectionInfo.Method((string s, char value, int startIndex, int count) => s.IndexOf(value, startIndex, count));
            s_indexOfWithString = ReflectionInfo.Method((string s, string value) => s.IndexOf(value));
            s_indexOfWithStringAndStartIndex = ReflectionInfo.Method((string s, string value, int startIndex) => s.IndexOf(value, startIndex));
            s_indexOfWithStringAndStartIndexAndCount = ReflectionInfo.Method((string s, string value, int startIndex, int count) => s.IndexOf(value, startIndex, count));
            s_indexOfWithStringAndComparisonType = ReflectionInfo.Method((string s, string value, StringComparison comparisonType) => s.IndexOf(value, comparisonType));
            s_indexOfWithStringAndStartIndexAndComparisonType = ReflectionInfo.Method((string s, string value, int startIndex, StringComparison comparisonType) => s.IndexOf(value, startIndex, comparisonType));
            s_indexOfWithStringAndStartIndexAndCountAndComparisonType = ReflectionInfo.Method((string s, string value, int startIndex, int count, StringComparison comparisonType) => s.IndexOf(value, startIndex, count, comparisonType));
            s_isNullOrEmpty = ReflectionInfo.Method((string value) => string.IsNullOrEmpty(value));
            s_isNullOrWhiteSpace = ReflectionInfo.Method((string value) => string.IsNullOrWhiteSpace(value));
            s_replaceWithChars = ReflectionInfo.Method((string s, char oldChar, char newChar) => s.Replace(oldChar, newChar));
            s_replaceWithString = ReflectionInfo.Method((string s, string oldValue, string newValue) => s.Replace(oldValue, newValue));
#if NET6_0_OR_GREATER
            s_splitWithCharAndOptions = ReflectionInfo.Method((string s, char separator, StringSplitOptions options) => s.Split(separator, options));
            s_splitWithCharAndCountAndOptions = ReflectionInfo.Method((string s, char separator, int count, StringSplitOptions options) => s.Split(separator, count, options));
#else
            s_splitWithCharAndOptions = null;
            s_splitWithCharAndCountAndOptions = null;
#endif
            s_splitWithChars = ReflectionInfo.Method((string s, char[] separator) => s.Split(separator));
            s_splitWithCharsAndCount = ReflectionInfo.Method((string s, char[] separator, int count) => s.Split(separator, count));
            s_splitWithCharsAndCountAndOptions = ReflectionInfo.Method((string s, char[] separator, int count, StringSplitOptions options) => s.Split(separator, count, options));
            s_splitWithCharsAndOptions = ReflectionInfo.Method((string s, char[] separator, StringSplitOptions options) => s.Split(separator, options));
#if NET6_0_OR_GREATER
            s_splitWithStringAndOptions = ReflectionInfo.Method((string s, string separator, StringSplitOptions options) => s.Split(separator, options));
            s_splitWithStringAndCountAndOptions = ReflectionInfo.Method((string s, string separator, int count, StringSplitOptions options) => s.Split(separator, count, options));
#else
            s_splitWithStringAndOptions = null;
            s_splitWithStringAndCountAndOptions = null;
#endif
            s_splitWithStringsAndCountAndOptions = ReflectionInfo.Method((string s, string[] separator, int count, StringSplitOptions options) => s.Split(separator, count, options));
            s_splitWithStringsAndOptions = ReflectionInfo.Method((string s, string[] separator, StringSplitOptions options) => s.Split(separator, options));
            s_startsWithWithString = ReflectionInfo.Method((string s, string value) => s.StartsWith(value));
            s_startsWithWithStringAndComparisonType = ReflectionInfo.Method((string s, string value, StringComparison comparisonType) => s.StartsWith(value, comparisonType));
            s_startsWithWithStringAndIgnoreCaseAndCulture = ReflectionInfo.Method((string s, string value, bool ignoreCase, CultureInfo culture) => s.StartsWith(value, ignoreCase, culture));
            s_staticEquals = ReflectionInfo.Method((string a, string b) => string.Equals(a, b));
            s_staticEqualsWithComparisonType = ReflectionInfo.Method((string a, string b, StringComparison comparisonType) => string.Equals(a, b, comparisonType));
            s_stringInWithEnumerable = ReflectionInfo.Method((string s, IEnumerable<StringOrRegularExpression> values) => s.StringIn(values));
            s_stringInWithParams = ReflectionInfo.Method((string s, StringOrRegularExpression[] values) => s.StringIn(values));
            s_stringNinWithEnumerable = ReflectionInfo.Method((string s, IEnumerable<StringOrRegularExpression> values) => s.StringNin(values));
            s_stringNinWithParams = ReflectionInfo.Method((string s, StringOrRegularExpression[] values) => s.StringNin(values));
            s_strLenBytes = ReflectionInfo.Method((string s) => s.StrLenBytes());
            s_substrBytes = ReflectionInfo.Method((string s, int startIndex, int length) => s.SubstrBytes(startIndex, length));
            s_substring = ReflectionInfo.Method((string s, int startIndex) => s.Substring(startIndex));
            s_substringWithLength = ReflectionInfo.Method((string s, int startIndex, int length) => s.Substring(startIndex, length));
            s_toLower = ReflectionInfo.Method((string s) => s.ToLower());
            s_toLowerInvariant = ReflectionInfo.Method((string s) => s.ToLowerInvariant());
            s_toLowerWithCulture = ReflectionInfo.Method((string s, CultureInfo culture) => s.ToLower(culture));
            s_toUpper = ReflectionInfo.Method((string s) => s.ToUpper());
            s_toUpperInvariant = ReflectionInfo.Method((string s) => s.ToUpperInvariant());
            s_toUpperWithCulture = ReflectionInfo.Method((string s, CultureInfo culture) => s.ToUpper(culture));
            s_trim = ReflectionInfo.Method((string s) => s.Trim());
            s_trimEnd = ReflectionInfo.Method((string s, char[] trimChars) => s.TrimEnd(trimChars));
            s_trimStart = ReflectionInfo.Method((string s, char[] trimChars) => s.TrimStart(trimChars));
            s_trimWithChars = ReflectionInfo.Method((string s, char[] trimChars) => s.Trim(trimChars));

            // initialize sets of methods after methods
            s_anyStringInOverloads = MethodInfoSet.Create(
            [
                s_anyStringInWithEnumerable,
                s_anyStringInWithParams
            ]);

            s_anyStringNinOverloads = MethodInfoSet.Create(
            [
                s_anyStringNinWithEnumerable,
                s_anyStringNinWithParams,
            ]);

            s_compareOverloads = MethodInfoSet.Create(
            [
                s_compare,
                s_compareWithIgnoreCase
            ]);

            s_concatOverloads = MethodInfoSet.Create(
            [
                s_concatWith1Object,
                s_concatWith2Objects,
                s_concatWith2Strings,
                s_concatWith3Objects,
                s_concatWith3Strings,
                s_concatWith4Strings,
                s_concatWithObjectArray,
                s_concatWithStringArray
            ]);

            s_containsOverloads = MethodInfoSet.Create(
            [
                s_containsWithChar,
                s_containsWithCharAndComparisonType,
                s_containsWithString,
                s_containsWithStringAndComparisonType
            ]);

            s_endsWithOverloads = MethodInfoSet.Create(
            [
                s_endsWithWithChar,
                s_endsWithWithString,
                s_endsWithWithStringAndComparisonType,
                s_endsWithWithStringAndIgnoreCaseAndCulture,
            ]);

            s_indexOfAnyOverloads = MethodInfoSet.Create(
            [
                s_indexOfAny,
                s_indexOfAnyWithStartIndex,
                s_indexOfAnyWithStartIndexAndCount,
            ]);

            s_indexOfOverloads = MethodInfoSet.Create(
            [
                s_indexOfAny,
                s_indexOfAnyWithStartIndex,
                s_indexOfAnyWithStartIndexAndCount,
                s_indexOfBytesWithValue,
                s_indexOfBytesWithValueAndStartIndex,
                s_indexOfBytesWithValueAndStartIndexAndCount,
                s_indexOfWithChar,
                s_indexOfWithCharAndStartIndex,
                s_indexOfWithCharAndStartIndexAndCount,
                s_indexOfWithString,
                s_indexOfWithStringAndComparisonType,
                s_indexOfWithStringAndStartIndex,
                s_indexOfWithStringAndStartIndexAndComparisonType,
                s_indexOfWithStringAndStartIndexAndCount,
                s_indexOfWithStringAndStartIndexAndCountAndComparisonType,
            ]);

            s_indexOfBytesOverloads = MethodInfoSet.Create(
            [
                s_indexOfBytesWithValue,
                s_indexOfBytesWithValueAndStartIndex,
                s_indexOfBytesWithValueAndStartIndexAndCount
            ]);

            s_indexOfWithCharOverloads = MethodInfoSet.Create(
            [
                s_indexOfWithChar,
                s_indexOfWithCharAndStartIndex,
                s_indexOfWithCharAndStartIndexAndCount,
            ]);

            s_indexOfWithComparisonTypeOverloads = MethodInfoSet.Create(
            [
                s_indexOfWithStringAndComparisonType,
                s_indexOfWithStringAndStartIndexAndComparisonType,
                s_indexOfWithStringAndStartIndexAndCountAndComparisonType
            ]);

            s_indexOfWithCountOverloads = MethodInfoSet.Create(
            [
                s_indexOfAnyWithStartIndexAndCount,
                s_indexOfBytesWithValueAndStartIndexAndCount,
                s_indexOfWithCharAndStartIndexAndCount,
                s_indexOfWithStringAndStartIndexAndCount,
                s_indexOfWithStringAndStartIndexAndCountAndComparisonType
            ]);

            s_indexOfWithStartIndexOverloads = MethodInfoSet.Create(
            [
                s_indexOfAnyWithStartIndex,
                s_indexOfAnyWithStartIndexAndCount,
                s_indexOfBytesWithValueAndStartIndex,
                s_indexOfBytesWithValueAndStartIndexAndCount,
                s_indexOfWithCharAndStartIndex,
                s_indexOfWithCharAndStartIndexAndCount,
                s_indexOfWithStringAndStartIndex,
                s_indexOfWithStringAndStartIndexAndCount,
                s_indexOfWithStringAndStartIndexAndComparisonType,
                s_indexOfWithStringAndStartIndexAndCountAndComparisonType
            ]);

            s_indexOfWithStringOverloads = MethodInfoSet.Create(
            [
                s_indexOfWithString,
                s_indexOfWithStringAndComparisonType,
                s_indexOfWithStringAndStartIndex,
                s_indexOfWithStringAndStartIndexAndComparisonType,
                s_indexOfWithStringAndStartIndexAndCount,
                s_indexOfWithStringAndStartIndexAndCountAndComparisonType
            ]);

            s_indexOfWithStringComparisonOverloads = MethodInfoSet.Create(
            [
                s_indexOfWithStringAndComparisonType,
                s_indexOfWithStringAndStartIndexAndComparisonType,
                s_indexOfWithStringAndStartIndexAndCountAndComparisonType
            ]);

            s_replaceOverloads = MethodInfoSet.Create(
            [
                s_replaceWithChars,
                s_replaceWithString
            ]);

            s_splitWithCharOverloads = MethodInfoSet.Create([
                s_splitWithCharAndOptions,
                s_splitWithCharAndCountAndOptions
            ]);

            s_splitWithCharsOverloads = MethodInfoSet.Create(
            [
                s_splitWithChars,
                s_splitWithCharsAndCount,
                s_splitWithCharsAndCountAndOptions,
                s_splitWithCharsAndOptions
            ]);

            s_splitWithCountOverloads = MethodInfoSet.Create(
            [
                s_splitWithCharAndCountAndOptions,
                s_splitWithCharsAndCount,
                s_splitWithCharsAndCountAndOptions,
                s_splitWithStringAndCountAndOptions,
                s_splitWithStringsAndCountAndOptions
            ]);

            s_splitWithOptionsOverloads = MethodInfoSet.Create(
            [
                s_splitWithCharAndCountAndOptions,
                s_splitWithCharAndOptions,
                s_splitWithCharsAndCountAndOptions,
                s_splitWithCharsAndOptions,
                s_splitWithStringAndCountAndOptions,
                s_splitWithStringAndOptions,
                s_splitWithStringsAndCountAndOptions,
                s_splitWithStringsAndOptions
            ]);

            s_splitWithStringOverloads = MethodInfoSet.Create(
            [
                s_splitWithStringAndCountAndOptions,
                s_splitWithStringAndOptions
            ]);

            s_splitWithStringsOverloads = MethodInfoSet.Create(
            [
                s_splitWithStringsAndCountAndOptions,
                s_splitWithStringsAndOptions
            ]);

            s_splitOverloads = MethodInfoSet.Create(
            [
                s_splitWithCharOverloads,
                s_splitWithCharsOverloads,
                s_splitWithStringOverloads,
                s_splitWithStringsOverloads
            ]);

            s_startsWithOverloads = MethodInfoSet.Create(
            [
                s_startsWithWithChar,
                s_startsWithWithString,
                s_startsWithWithStringAndComparisonType,
                s_startsWithWithStringAndIgnoreCaseAndCulture
            ]);

            s_stringInOverloads = MethodInfoSet.Create(
            [
                s_stringInWithEnumerable,
                s_stringInWithParams
            ]);

            s_stringNinOverloads = MethodInfoSet.Create(
            [
                s_stringNinWithEnumerable,
                s_stringNinWithParams
            ]);

            s_toLowerOverloads = MethodInfoSet.Create(
            [
                s_toLower,
                s_toLowerInvariant,
                s_toLowerWithCulture,
            ]);

            s_toUpperOverloads = MethodInfoSet.Create(
            [
                s_toUpper,
                s_toUpperInvariant,
                s_toUpperWithCulture,
            ]);

            s_trimOverloads = MethodInfoSet.Create(
            [
                s_trim,
                s_trimEnd,
                s_trimStart,
                s_trimWithChars
            ]);

            // initialize sets of sets of methods after sets of methods
            s_anyStringInOrNinOverloads = MethodInfoSet.Create(
            [
                s_anyStringInOverloads,
                s_anyStringNinOverloads
            ]);

            s_endsWithOrStartsWithOverloads = MethodInfoSet.Create(
            [
                s_endsWithOverloads,
                s_startsWithOverloads
            ]);

            s_stringInOrNinOverloads = MethodInfoSet.Create(
            [
                s_stringInOverloads,
                s_stringNinOverloads
            ]);

            s_toLowerOrToUpperOverloads = MethodInfoSet.Create(
            [
                s_toLowerOverloads,
                s_toUpperOverloads
            ]);
        }

        public static MethodInfo AnyStringInWithEnumerable => s_anyStringInWithEnumerable;
        public static MethodInfo AnyStringInWithParams => s_anyStringInWithParams;
        public static MethodInfo AnyStringNinWithEnumerable => s_anyStringNinWithEnumerable;
        public static MethodInfo AnyStringNinWithParams => s_anyStringNinWithParams;
        public static MethodInfo Compare => s_compare;
        public static MethodInfo CompareWithIgnoreCase => s_compareWithIgnoreCase;
        public static MethodInfo ConcatWith1Object => s_concatWith1Object;
        public static MethodInfo ConcatWith2Objects => s_concatWith2Objects;
        public static MethodInfo ConcatWith3Objects => s_concatWith3Objects;
        public static MethodInfo ConcatWithObjectArray => s_concatWithObjectArray;
        public static MethodInfo ConcatWith2Strings => s_concatWith2Strings;
        public static MethodInfo ConcatWith3Strings => s_concatWith3Strings;
        public static MethodInfo ConcatWith4Strings => s_concatWith4Strings;
        public static MethodInfo ConcatWithStringArray => s_concatWithStringArray;
        public static MethodInfo ContainsWithChar => s_containsWithChar;
        public static MethodInfo ContainsWithCharAndComparisonType => s_containsWithCharAndComparisonType;
        public static MethodInfo ContainsWithString => s_containsWithString;
        public static MethodInfo ContainsWithStringAndComparisonType => s_containsWithStringAndComparisonType;
        public static MethodInfo EndsWithWithChar => s_endsWithWithChar;
        public static MethodInfo EndsWithWithString => s_endsWithWithString;
        public static MethodInfo EndsWithWithStringAndComparisonType => s_endsWithWithStringAndComparisonType;
        public static MethodInfo EndsWithWithStringAndIgnoreCaseAndCulture => s_endsWithWithStringAndIgnoreCaseAndCulture;
        public static MethodInfo EqualsInstanceMethod => s_equals;
        public static MethodInfo EqualsWithComparisonType => s_equalsWithComparisonType;
        public static MethodInfo GetChars => s_getChars;
        public static MethodInfo IndexOfAny => s_indexOfAny;
        public static MethodInfo IndexOfAnyWithStartIndex => s_indexOfAnyWithStartIndex;
        public static MethodInfo IndexOfAnyWithStartIndexAndCount => s_indexOfAnyWithStartIndexAndCount;
        public static MethodInfo IndexOfBytesWithValue => s_indexOfBytesWithValue;
        public static MethodInfo IndexOfBytesWithValueAndStartIndex => s_indexOfBytesWithValueAndStartIndex;
        public static MethodInfo IndexOfBytesWithValueAndStartIndexAndCount => s_indexOfBytesWithValueAndStartIndexAndCount;
        public static MethodInfo IndexOfWithChar => s_indexOfWithChar;
        public static MethodInfo IndexOfWithCharAndStartIndex => s_indexOfWithCharAndStartIndex;
        public static MethodInfo IndexOfWithCharAndStartIndexAndCount => s_indexOfWithCharAndStartIndexAndCount;
        public static MethodInfo IndexOfWithString => s_indexOfWithString;
        public static MethodInfo IndexOfWithStringAndStartIndex => s_indexOfWithStringAndStartIndex;
        public static MethodInfo IndexOfWithStringAndStartIndexAndCount => s_indexOfWithStringAndStartIndexAndCount;
        public static MethodInfo IndexOfWithStringAndComparisonType => s_indexOfWithStringAndComparisonType;
        public static MethodInfo IndexOfWithStringAndStartIndexAndComparisonType => s_indexOfWithStringAndStartIndexAndComparisonType;
        public static MethodInfo IndexOfWithStringAndStartIndexAndCountAndComparisonType => s_indexOfWithStringAndStartIndexAndCountAndComparisonType;
        public static MethodInfo IsNullOrEmpty => s_isNullOrEmpty;
        public static MethodInfo IsNullOrWhiteSpace => s_isNullOrWhiteSpace;
        public static MethodInfo ReplaceWithChars => s_replaceWithChars;
        public static MethodInfo ReplaceWithString => s_replaceWithString;
        public static MethodInfo SplitWithChars => s_splitWithChars;
        public static MethodInfo SplitWithCharsAndCount => s_splitWithCharsAndCount;
        public static MethodInfo SplitWithCharsAndCountAndOptions => s_splitWithCharsAndCountAndOptions;
        public static MethodInfo SplitWithCharsAndOptions => s_splitWithCharsAndOptions;
        public static MethodInfo SplitWithStringsAndCountAndOptions => s_splitWithStringsAndCountAndOptions;
        public static MethodInfo SplitWithStringsAndOptions => s_splitWithStringsAndOptions;
        public static MethodInfo StartsWithWithChar => s_startsWithWithChar;
        public static MethodInfo StartsWithWithString => s_startsWithWithString;
        public static MethodInfo StartsWithWithStringAndComparisonType => s_startsWithWithStringAndComparisonType;
        public static MethodInfo StartsWithWithStringAndIgnoreCaseAndCulture => s_startsWithWithStringAndIgnoreCaseAndCulture;
        public static MethodInfo StaticEquals => s_staticEquals;
        public static MethodInfo StaticEqualsWithComparisonType => s_staticEqualsWithComparisonType;
        public static MethodInfo StringInWithEnumerable => s_stringInWithEnumerable;
        public static MethodInfo StringInWithParams => s_stringInWithParams;
        public static MethodInfo StringNinWithEnumerable => s_stringNinWithEnumerable;
        public static MethodInfo StringNinWithParams => s_stringNinWithParams;
        public static MethodInfo StrLenBytes => s_strLenBytes;
        public static MethodInfo SubstrBytes => s_substrBytes;
        public static MethodInfo Substring => s_substring;
        public static MethodInfo SubstringWithLength => s_substringWithLength;
        public static MethodInfo ToLower => s_toLower;
        public static MethodInfo ToLowerInvariant => s_toLowerInvariant;
        public static MethodInfo ToLowerWithCulture => s_toLowerWithCulture;
        public static MethodInfo ToUpper => s_toUpper;
        public static MethodInfo ToUpperInvariant => s_toUpperInvariant;
        public static MethodInfo ToUpperWithCulture => s_toUpperWithCulture;
        public static MethodInfo Trim => s_trim;
        public static MethodInfo TrimEnd => s_trimEnd;
        public static MethodInfo TrimStart => s_trimStart;
        public static MethodInfo TrimWithChars => s_trimWithChars;

        public static IReadOnlyMethodInfoSet AnyStringInOverloads => s_anyStringInOverloads;
        public static IReadOnlyMethodInfoSet AnyStringNinOverloads => s_anyStringNinOverloads;
        public static IReadOnlyMethodInfoSet CompareOverloads => s_compareOverloads;
        public static IReadOnlyMethodInfoSet ConcatOverloads => s_concatOverloads;
        public static IReadOnlyMethodInfoSet ContainsOverloads => s_containsOverloads;
        public static IReadOnlyMethodInfoSet EndsWithOverloads => s_endsWithOverloads;
        public static IReadOnlyMethodInfoSet IndexOfAnyOverloads => s_indexOfAnyOverloads;
        public static IReadOnlyMethodInfoSet IndexOfOverloads => s_indexOfOverloads;
        public static IReadOnlyMethodInfoSet IndexOfBytesOverloads => s_indexOfBytesOverloads;
        public static IReadOnlyMethodInfoSet IndexOfWithCountOverloads => s_indexOfWithCountOverloads;
        public static IReadOnlyMethodInfoSet IndexOfWithCharOverloads => s_indexOfWithCharOverloads;
        public static IReadOnlyMethodInfoSet IndexOfWithComparisonTypeOverloads => s_indexOfWithComparisonTypeOverloads;
        public static IReadOnlyMethodInfoSet IndexOfWithStartIndexOverloads => s_indexOfWithStartIndexOverloads;
        public static IReadOnlyMethodInfoSet IndexOfWithStringOverloads => s_indexOfWithStringOverloads;
        public static IReadOnlyMethodInfoSet IndexOfWithStringComparisonOverloads => s_indexOfWithStringComparisonOverloads;
        public static IReadOnlyMethodInfoSet ReplaceOverloads => s_replaceOverloads;
        public static IReadOnlyMethodInfoSet SplitOverloads => s_splitOverloads;
        public static IReadOnlyMethodInfoSet SplitWithCharOverloads => s_splitWithCharOverloads;
        public static IReadOnlyMethodInfoSet SplitWithCharsOverloads => s_splitWithCharsOverloads;
        public static IReadOnlyMethodInfoSet SplitWithCountOverloads => s_splitWithCountOverloads;
        public static IReadOnlyMethodInfoSet SplitWithOptionsOverloads => s_splitWithOptionsOverloads;
        public static IReadOnlyMethodInfoSet SplitWithStringOverloads => s_splitWithStringOverloads;
        public static IReadOnlyMethodInfoSet SplitWithStringsOverloads => s_splitWithStringsOverloads;
        public static IReadOnlyMethodInfoSet StartsWithOverloads => s_startsWithOverloads;
        public static IReadOnlyMethodInfoSet StringInOverloads => s_stringInOverloads;
        public static IReadOnlyMethodInfoSet StringNinOverloads => s_stringNinOverloads;
        public static IReadOnlyMethodInfoSet ToLowerOverloads => s_toLowerOverloads;
        public static IReadOnlyMethodInfoSet ToUpperOverloads => s_toUpperOverloads;
        public static IReadOnlyMethodInfoSet TrimOverloads => s_trimOverloads;

        public static IReadOnlyMethodInfoSet AnyStringInOrNinOverloads => s_anyStringInOrNinOverloads;
        public static IReadOnlyMethodInfoSet EndsWithOrStartsWithOverloads => s_endsWithOrStartsWithOverloads;
        public static IReadOnlyMethodInfoSet StringInOrNinOverloads => s_stringInOrNinOverloads;
        public static IReadOnlyMethodInfoSet ToLowerOrToUpperOverloads => s_toLowerOrToUpperOverloads;
    }
}
