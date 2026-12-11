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
    internal static class MathMethod
    {
        private static readonly MethodInfo s_absDecimal;
        private static readonly MethodInfo s_absDouble;
        private static readonly MethodInfo s_absInt16;
        private static readonly MethodInfo s_absInt32;
        private static readonly MethodInfo s_absInt64;
        private static readonly MethodInfo s_absSByte;
        private static readonly MethodInfo s_absSingle;
        private static readonly MethodInfo s_acos;
        private static readonly MethodInfo s_acosh = null; // null when target framework does not have this method
        private static readonly MethodInfo s_asin;
        private static readonly MethodInfo s_asinh = null; // null when target framework does not have this method
        private static readonly MethodInfo s_atan;
        private static readonly MethodInfo s_atan2;
        private static readonly MethodInfo s_atanh = null; // null when target framework does not have this method
        private static readonly MethodInfo s_ceilingWithDecimal;
        private static readonly MethodInfo s_ceilingWithDouble;
        private static readonly MethodInfo s_cos;
        private static readonly MethodInfo s_cosh;
        private static readonly MethodInfo s_exp;
        private static readonly MethodInfo s_floorWithDecimal;
        private static readonly MethodInfo s_floorWithDouble;
        private static readonly MethodInfo s_log;
        private static readonly MethodInfo s_logWithNewBase;
        private static readonly MethodInfo s_log10;
        private static readonly MethodInfo s_pow;
        private static readonly MethodInfo s_roundWithDecimal;
        private static readonly MethodInfo s_roundWithDecimalAndDecimals;
        private static readonly MethodInfo s_roundWithDouble;
        private static readonly MethodInfo s_roundWithDoubleAndDigits;
        private static readonly MethodInfo s_sin;
        private static readonly MethodInfo s_sinh;
        private static readonly MethodInfo s_sqrt;
        private static readonly MethodInfo s_tan;
        private static readonly MethodInfo s_tanh;
        private static readonly MethodInfo s_truncateDecimal;
        private static readonly MethodInfo s_truncateDouble;

        private static readonly IReadOnlyMethodInfoSet s_absOverloads;
        private static readonly IReadOnlyMethodInfoSet s_logOverloads;
        private static readonly IReadOnlyMethodInfoSet s_roundOverloads;
        private static readonly IReadOnlyMethodInfoSet s_roundWithPlaceOverloads;
        private static readonly IReadOnlyMethodInfoSet s_trigonometricMethods;

        static MathMethod()
        {
            // initialize methods before sets of methods
#if NET6_0_OR_GREATER
            s_acosh = ReflectionInfo.Method((double d) => Math.Acosh(d));
            s_asinh = ReflectionInfo.Method((double d) => Math.Asinh(d));
            s_atanh = ReflectionInfo.Method((double d) => Math.Atanh(d));
#endif

            s_absDecimal = ReflectionInfo.Method((decimal value) => Math.Abs(value));
            s_absDouble = ReflectionInfo.Method((double value) => Math.Abs(value));
            s_absInt16 = ReflectionInfo.Method((short value) => Math.Abs(value));
            s_absInt32 = ReflectionInfo.Method((int value) => Math.Abs(value));
            s_absInt64 = ReflectionInfo.Method((long value) => Math.Abs(value));
            s_absSByte = ReflectionInfo.Method((sbyte value) => Math.Abs(value));
            s_absSingle = ReflectionInfo.Method((float value) => Math.Abs(value));
            s_acos = ReflectionInfo.Method((double d) => Math.Acos(d));
            s_asin = ReflectionInfo.Method((double d) => Math.Asin(d));
            s_atan = ReflectionInfo.Method((double d) => Math.Atan(d));
            s_atan2 = ReflectionInfo.Method((double x, double y) => Math.Atan2(x, y));
            s_ceilingWithDecimal = ReflectionInfo.Method((decimal d) => Math.Ceiling(d));
            s_ceilingWithDouble = ReflectionInfo.Method((double a) => Math.Ceiling(a));
            s_cos = ReflectionInfo.Method((double d) => Math.Cos(d));
            s_cosh = ReflectionInfo.Method((double a) => Math.Cosh(a));
            s_exp = ReflectionInfo.Method((double d) => Math.Exp(d));
            s_floorWithDecimal = ReflectionInfo.Method((decimal d) => Math.Floor(d));
            s_floorWithDouble = ReflectionInfo.Method((double d) => Math.Floor(d));
            s_log = ReflectionInfo.Method((double d) => Math.Log(d));
            s_logWithNewBase = ReflectionInfo.Method((double a, double newBase) => Math.Log(a, newBase));
            s_log10 = ReflectionInfo.Method((double d) => Math.Log10(d));
            s_pow = ReflectionInfo.Method((double x, double y) => Math.Pow(x, y));
            s_roundWithDecimal = ReflectionInfo.Method((decimal d) => Math.Round(d));
            s_roundWithDecimalAndDecimals = ReflectionInfo.Method((decimal d, int decimals) => Math.Round(d, decimals));
            s_roundWithDouble = ReflectionInfo.Method((double d) => Math.Round(d));
            s_roundWithDoubleAndDigits = ReflectionInfo.Method((double d, int digits) => Math.Round(d, digits));
            s_sin = ReflectionInfo.Method((double a) => Math.Sin(a));
            s_sinh = ReflectionInfo.Method((double a) => Math.Sinh(a));
            s_sqrt = ReflectionInfo.Method((double d) => Math.Sqrt(d));
            s_tan = ReflectionInfo.Method((double a) => Math.Tan(a));
            s_tanh = ReflectionInfo.Method((double a) => Math.Tanh(a));
            s_truncateDecimal = ReflectionInfo.Method((decimal d) => Math.Truncate(d));
            s_truncateDouble = ReflectionInfo.Method((double d) => Math.Truncate(d));

            // initialize sets of methods after methods
            s_absOverloads = MethodInfoSet.Create(
            [
                s_absDecimal,
                s_absDouble,
                s_absInt16,
                s_absInt32,
                s_absInt64,
                s_absSByte,
                s_absSingle
            ]);

            s_logOverloads = MethodInfoSet.Create(
            [
                s_log,
                s_log10, // it's convenient to treat Log10 as if it was an overload
                s_logWithNewBase
            ]);

            s_roundOverloads = MethodInfoSet.Create(
            [
                s_roundWithDecimal,
                s_roundWithDecimalAndDecimals,
                s_roundWithDouble,
                s_roundWithDoubleAndDigits
            ]);

            s_roundWithPlaceOverloads = MethodInfoSet.Create(
            [
                s_roundWithDecimalAndDecimals,
                s_roundWithDoubleAndDigits
            ]);

            s_trigonometricMethods = MethodInfoSet.Create(
            [
                s_acos,
                s_acosh,
                s_asin,
                s_asinh,
                s_atan,
                s_atanh,
                s_atan2,
                s_cos,
                s_cosh,
                s_sin,
                s_sinh,
                s_tan,
                s_tanh
            ]);
        }

        public static MethodInfo AbsDecimal => s_absDecimal;
        public static MethodInfo AbsDouble => s_absDouble;
        public static MethodInfo AbsInt16 => s_absInt16;
        public static MethodInfo AbsInt32 => s_absInt32;
        public static MethodInfo AbsInt64 => s_absInt64;
        public static MethodInfo AbsSByte => s_absSByte;
        public static MethodInfo AbsSingle => s_absSingle;
        public static MethodInfo Acos => s_acos;
        public static MethodInfo Acosh => s_acosh;
        public static MethodInfo Asin => s_asin;
        public static MethodInfo Asinh => s_asinh;
        public static MethodInfo Atan => s_atan;
        public static MethodInfo Atan2 => s_atan2;
        public static MethodInfo Atanh => s_atanh;
        public static MethodInfo CeilingWithDecimal => s_ceilingWithDecimal;
        public static MethodInfo CeilingWithDouble => s_ceilingWithDouble;
        public static MethodInfo Cos => s_cos;
        public static MethodInfo Cosh => s_cosh;
        public static MethodInfo Exp => s_exp;
        public static MethodInfo FloorWithDecimal => s_floorWithDecimal;
        public static MethodInfo FloorWithDouble => s_floorWithDouble;
        public static MethodInfo Log => s_log;
        public static MethodInfo LogWithNewBase => s_logWithNewBase;
        public static MethodInfo Log10 => s_log10;
        public static MethodInfo Pow => s_pow;
        public static MethodInfo RoundWithDecimal => s_roundWithDecimal;
        public static MethodInfo RoundWithDecimalAndDecimals => s_roundWithDecimalAndDecimals;
        public static MethodInfo RoundWithDouble => s_roundWithDouble;
        public static MethodInfo RoundWithDoubleAndDigits => s_roundWithDoubleAndDigits;
        public static MethodInfo Sin => s_sin;
        public static MethodInfo Sinh => s_sinh;
        public static MethodInfo Sqrt => s_sqrt;
        public static MethodInfo Tan => s_tan;
        public static MethodInfo Tanh => s_tanh;
        public static MethodInfo TruncateDecimal => s_truncateDecimal;
        public static MethodInfo TruncateDouble => s_truncateDouble;

        public static IReadOnlyMethodInfoSet AbsOverloads => s_absOverloads;
        public static IReadOnlyMethodInfoSet LogOverloads => s_logOverloads;
        public static IReadOnlyMethodInfoSet RoundOverloads => s_roundOverloads;
        public static IReadOnlyMethodInfoSet RoundWithPlaceOverloads => s_roundWithPlaceOverloads;
        public static IReadOnlyMethodInfoSet TrigonometricMethods => s_trigonometricMethods;
    }
}
