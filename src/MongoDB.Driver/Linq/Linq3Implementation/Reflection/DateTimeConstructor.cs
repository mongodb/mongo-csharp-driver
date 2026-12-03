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
    internal static class DateTimeConstructor
    {
        private static readonly ConstructorInfo s_withYearMonthDay;
        private static readonly ConstructorInfo s_withYearMonthDayHourMinuteSecond;
        private static readonly ConstructorInfo s_withYearMonthDayHourMinuteSecondMillisecond;

        static DateTimeConstructor()
        {
            s_withYearMonthDay = ReflectionInfo.Constructor((int year, int month, int day) => new DateTime(year, month, day));
            s_withYearMonthDayHourMinuteSecond = ReflectionInfo.Constructor((int year, int month, int day, int hour, int minute, int second) => new DateTime(year, month, day, hour, minute, second));
            s_withYearMonthDayHourMinuteSecondMillisecond = ReflectionInfo.Constructor((int year, int month, int day, int hour, int minute, int second, int millisecond) => new DateTime(year, month, day, hour, minute, second, millisecond));
        }

        public static ConstructorInfo WithYearMonthDay => s_withYearMonthDay;
        public static ConstructorInfo WithYearMonthDayHourMinuteSecond => s_withYearMonthDayHourMinuteSecond;
        public static ConstructorInfo WithYearMonthDayHourMinuteSecondMillisecond => s_withYearMonthDayHourMinuteSecondMillisecond;
    }
}
