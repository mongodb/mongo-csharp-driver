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

using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;
using MongoDB.Driver.Linq.Linq3Implementation.Misc;

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection
{
    internal static class RegexMethod
    {
        private static readonly MethodInfo s_isMatch;
        private static readonly MethodInfo s_staticIsMatch;
        private static readonly MethodInfo s_staticIsMatchWithOptions;
        private static readonly MethodInfo s_replace;
        private static readonly MethodInfo s_staticReplace;
        private static readonly MethodInfo s_staticReplaceWithOptions;
        private static readonly MethodInfo s_split;
        private static readonly MethodInfo s_staticSplit;
        private static readonly MethodInfo s_staticSplitWithOptions;

        private static readonly IReadOnlyMethodInfoSet s_isMatchOverloads;
        private static readonly IReadOnlyMethodInfoSet s_replaceOverloads;
        private static readonly IReadOnlyMethodInfoSet s_splitOverloads;

        static RegexMethod()
        {
            s_isMatch = ReflectionInfo.Method((Regex regex, string input) => regex.IsMatch(input));
            s_staticIsMatch = ReflectionInfo.Method((string input, string pattern) => Regex.IsMatch(input, pattern));
            s_staticIsMatchWithOptions = ReflectionInfo.Method((string input, string pattern, RegexOptions options) => Regex.IsMatch(input, pattern, options));
            s_replace = ReflectionInfo.Method((Regex regex, string input, string replacement) => regex.Replace(input, replacement));
            s_staticReplace = ReflectionInfo.Method((string input, string pattern, string replacement) => Regex.Replace(input, pattern, replacement));
            s_staticReplaceWithOptions = ReflectionInfo.Method((string input, string pattern, string replacement, RegexOptions options) => Regex.Replace(input, pattern, replacement, options));
            s_split = ReflectionInfo.Method((Regex regex, string input) => regex.Split(input));
            s_staticSplit = ReflectionInfo.Method((string input, string pattern) => Regex.Split(input, pattern));
            s_staticSplitWithOptions = ReflectionInfo.Method((string input, string pattern, RegexOptions options) => Regex.Split(input, pattern, options));

            // initialize sets of methods after methods
            s_isMatchOverloads = MethodInfoSet.Create(
            [
                s_isMatch,
                s_staticIsMatch,
                s_staticIsMatchWithOptions
            ]);
            s_replaceOverloads = MethodInfoSet.Create(
            [
                s_replace,
                s_staticReplace,
                s_staticReplaceWithOptions
            ]);
            s_splitOverloads = MethodInfoSet.Create(
            [
                s_split,
                s_staticSplit,
                s_staticSplitWithOptions
            ]);
        }

        public static MethodInfo IsMatch => s_isMatch;
        public static MethodInfo StaticIsMatch => s_staticIsMatch;
        public static MethodInfo StaticIsMatchWithOptions => s_staticIsMatchWithOptions;
        public static MethodInfo Replace => s_replace;
        public static MethodInfo StaticReplace => s_staticReplace;
        public static MethodInfo StaticReplaceWithOptions => s_staticReplaceWithOptions;
        public static MethodInfo Split => s_split;
        public static MethodInfo StaticSplit => s_staticSplit;
        public static MethodInfo StaticSplitWithOptions => s_staticSplitWithOptions;

        public static IReadOnlyMethodInfoSet IsMatchOverloads => s_isMatchOverloads;
        public static IReadOnlyMethodInfoSet ReplaceOverloads => s_replaceOverloads;
        public static IReadOnlyMethodInfoSet SplitOverloads => s_splitOverloads;

        public static bool IsIsMatchMethod(MethodCallExpression expression, out Expression inputExpression, out Regex regex)
        {
            var method = expression.Method;
            var arguments = expression.Arguments;

            if (method.Is(s_isMatch))
            {
                var objectExpression = expression.Object;
                if (objectExpression is ConstantExpression objectConstantExpression)
                {
                    regex = (Regex)objectConstantExpression.Value;
                    inputExpression = arguments[0];
                    return true;
                }
            }

            if (method.IsOneOf(s_staticIsMatch, s_staticIsMatchWithOptions))
            {
                inputExpression = arguments[0];
                var patternExpression = arguments[1];
                var optionsExpression = arguments.Count < 3 ? null : arguments[2];

                string pattern;
                if (patternExpression is ConstantExpression patternConstantExpression)
                {
                    pattern = (string)patternConstantExpression.Value;
                }
                else
                {
                    goto returnFalse;
                }

                var options = RegexOptions.None;
                if (optionsExpression != null)
                {
                    if (optionsExpression is ConstantExpression optionsConstantExpression)
                    {
                        options = (RegexOptions)optionsConstantExpression.Value;
                    }
                    else
                    {
                        goto returnFalse;
                    }
                }

                regex = new Regex(pattern, options);
                return true;
            }

        returnFalse:
            inputExpression = null;
            regex = null;
            return false;
        }
    }
}
