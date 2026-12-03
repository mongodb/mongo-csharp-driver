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
    internal static class DateTimeMethod
    {
        private static readonly MethodInfo s_add;
        private static readonly MethodInfo s_addDays;
        private static readonly MethodInfo s_addDaysWithTimezone;
        private static readonly MethodInfo s_addHours;
        private static readonly MethodInfo s_addHoursWithTimezone;
        private static readonly MethodInfo s_addMilliseconds;
        private static readonly MethodInfo s_addMillisecondsWithTimezone;
        private static readonly MethodInfo s_addMinutes;
        private static readonly MethodInfo s_addMinutesWithTimezone;
        private static readonly MethodInfo s_addMonths;
        private static readonly MethodInfo s_addMonthsWithTimezone;
        private static readonly MethodInfo s_addQuarters;
        private static readonly MethodInfo s_addQuartersWithTimezone;
        private static readonly MethodInfo s_addSeconds;
        private static readonly MethodInfo s_addSecondsWithTimezone;
        private static readonly MethodInfo s_addTicks;
        private static readonly MethodInfo s_addWeeks;
        private static readonly MethodInfo s_addWeeksWithTimezone;
        private static readonly MethodInfo s_addWithTimezone;
        private static readonly MethodInfo s_addWithUnit;
        private static readonly MethodInfo s_addWithUnitAndTimezone;
        private static readonly MethodInfo s_addYears;
        private static readonly MethodInfo s_addYearsWithTimezone;
        private static readonly MethodInfo s_parse;
        private static readonly MethodInfo s_subtractWithDateTime;
        private static readonly MethodInfo s_subtractWithDateTimeAndTimezone;
        private static readonly MethodInfo s_subtractWithDateTimeAndUnit;
        private static readonly MethodInfo s_subtractWithDateTimeAndUnitAndTimezone;
        private static readonly MethodInfo s_subtractWithTimeSpan;
        private static readonly MethodInfo s_subtractWithTimeSpanAndTimezone;
        private static readonly MethodInfo s_subtractWithUnit;
        private static readonly MethodInfo s_subtractWithUnitAndTimezone;
        private static readonly MethodInfo s_toStringWithFormat;
        private static readonly MethodInfo s_toStringWithFormatAndTimezone;
        private static readonly MethodInfo s_truncate;
        private static readonly MethodInfo s_truncateWithBinSize;
        private static readonly MethodInfo s_truncateWithBinSizeAndTimezone;
        private static readonly MethodInfo s_week;
        private static readonly MethodInfo s_weekWithTimezone;

        private static readonly IReadOnlyMethodInfoSet s_addOrSubtractOverloads;
        private static readonly IReadOnlyMethodInfoSet s_addOrSubtractWithTimeSpanOverloads;
        private static readonly IReadOnlyMethodInfoSet s_addOrSubtractWithTimezoneOverloads;
        private static readonly IReadOnlyMethodInfoSet s_addOrSubtractWithUnitOverloads;
        private static readonly IReadOnlyMethodInfoSet s_subtractReturningDateTimeOverloads;
        private static readonly IReadOnlyMethodInfoSet s_subtractReturningInt64Overloads;
        private static readonly IReadOnlyMethodInfoSet s_subtractReturningTimeSpanWithMillisecondsUnitsOverloads;
        private static readonly IReadOnlyMethodInfoSet s_subtractWithDateTimeOverloads;
        private static readonly IReadOnlyMethodInfoSet s_subtractWithTimezoneOverloads;
        private static readonly IReadOnlyMethodInfoSet s_subtractWithUnitOverloads;

        static DateTimeMethod()
        {
            // initialize methods before sets of methods
            s_add = ReflectionInfo.Method((DateTime @this, TimeSpan value) => @this.Add(value));
            s_addDays = ReflectionInfo.Method((DateTime @this, double value) => @this.AddDays(value));
            s_addDaysWithTimezone = ReflectionInfo.Method((DateTime @this, double value, string timezone) => @this.AddDays(value, timezone));
            s_addHours = ReflectionInfo.Method((DateTime @this, double value) => @this.AddHours(value));
            s_addHoursWithTimezone = ReflectionInfo.Method((DateTime @this, double value, string timezone) => @this.AddHours(value, timezone));
            s_addMilliseconds = ReflectionInfo.Method((DateTime @this, double value) => @this.AddMilliseconds(value));
            s_addMillisecondsWithTimezone = ReflectionInfo.Method((DateTime @this, double value, string timezone) => @this.AddMilliseconds(value, timezone));
            s_addMinutes = ReflectionInfo.Method((DateTime @this, double value) => @this.AddMinutes(value));
            s_addMinutesWithTimezone = ReflectionInfo.Method((DateTime @this, double value, string timezone) => @this.AddMinutes(value, timezone));
            s_addMonths = ReflectionInfo.Method((DateTime @this, int value) => @this.AddMonths(value));
            s_addMonthsWithTimezone = ReflectionInfo.Method((DateTime @this, int value, string timezone) => @this.AddMonths(value, timezone));
            s_addQuarters = ReflectionInfo.Method((DateTime @this, int value) => @this.AddQuarters(value));
            s_addQuartersWithTimezone = ReflectionInfo.Method((DateTime @this, int value, string timezone) => @this.AddQuarters(value, timezone));
            s_addSeconds = ReflectionInfo.Method((DateTime @this, double value) => @this.AddSeconds(value));
            s_addSecondsWithTimezone = ReflectionInfo.Method((DateTime @this, double value, string timezone) => @this.AddSeconds(value, timezone));
            s_addTicks = ReflectionInfo.Method((DateTime @this, long value) => @this.AddTicks(value));
            s_addWeeks = ReflectionInfo.Method((DateTime @this, int value) => @this.AddWeeks(value));
            s_addWeeksWithTimezone = ReflectionInfo.Method((DateTime @this, int value, string timezone) => @this.AddWeeks(value, timezone));
            s_addWithTimezone = ReflectionInfo.Method((DateTime @this, TimeSpan value, string timezone) => @this.Add(value, timezone));
            s_addWithUnit = ReflectionInfo.Method((DateTime @this, long value, DateTimeUnit unit) => @this.Add(value, unit));
            s_addWithUnitAndTimezone = ReflectionInfo.Method((DateTime @this, long value, DateTimeUnit unit, string timezone) => @this.Add(value, unit, timezone));
            s_addYears = ReflectionInfo.Method((DateTime @this, int value) => @this.AddYears(value));
            s_addYearsWithTimezone = ReflectionInfo.Method((DateTime @this, int value, string timezone) => @this.AddYears(value, timezone));
            s_parse = ReflectionInfo.Method((string s) => DateTime.Parse(s));
            s_subtractWithDateTime = ReflectionInfo.Method((DateTime @this, DateTime value) => @this.Subtract(value));
            s_subtractWithDateTimeAndTimezone = ReflectionInfo.Method((DateTime @this, DateTime value, string timezone) => @this.Subtract(value, timezone));
            s_subtractWithDateTimeAndUnit = ReflectionInfo.Method((DateTime @this, DateTime value, DateTimeUnit unit) => @this.Subtract(value, unit));
            s_subtractWithDateTimeAndUnitAndTimezone = ReflectionInfo.Method((DateTime @this, DateTime value, DateTimeUnit unit, string timezone) => @this.Subtract(value, unit, timezone));
            s_subtractWithTimeSpan = ReflectionInfo.Method((DateTime @this, TimeSpan value) => @this.Subtract(value));
            s_subtractWithTimeSpanAndTimezone = ReflectionInfo.Method((DateTime @this, TimeSpan value, string timezone) => @this.Subtract(value, timezone));
            s_subtractWithUnit = ReflectionInfo.Method((DateTime @this, long value, DateTimeUnit unit) => @this.Subtract(value, unit));
            s_subtractWithUnitAndTimezone = ReflectionInfo.Method((DateTime @this, long value, DateTimeUnit unit, string timezone) => @this.Subtract(value, unit, timezone));
            s_toStringWithFormat = ReflectionInfo.Method((DateTime @this, string format) => @this.ToString(format));
            s_toStringWithFormatAndTimezone = ReflectionInfo.Method((DateTime @this, string format, string timezone) => @this.ToString(format, timezone));
            s_truncate = ReflectionInfo.Method((DateTime @this, DateTimeUnit unit) => @this.Truncate(unit));
            s_truncateWithBinSize = ReflectionInfo.Method((DateTime @this, DateTimeUnit unit, long binSize) => @this.Truncate(unit, binSize));
            s_truncateWithBinSizeAndTimezone = ReflectionInfo.Method((DateTime @this, DateTimeUnit unit, long binSize, string timezone) => @this.Truncate(unit, binSize, timezone));
            s_week = ReflectionInfo.Method((DateTime @this) => @this.Week());
            s_weekWithTimezone = ReflectionInfo.Method((DateTime @this, string timezone) => @this.Week(timezone));

            // initialize sets of methods after methods
            s_addOrSubtractOverloads = MethodInfoSet.Create(
            [
                s_add,
                s_addDays,
                s_addDaysWithTimezone,
                s_addHours,
                s_addHoursWithTimezone,
                s_addMilliseconds,
                s_addMillisecondsWithTimezone,
                s_addMinutes,
                s_addMinutesWithTimezone,
                s_addMonths,
                s_addMonthsWithTimezone,
                s_addQuarters,
                s_addQuartersWithTimezone,
                s_addSeconds,
                s_addSecondsWithTimezone,
                s_addTicks,
                s_addWeeks,
                s_addWeeksWithTimezone,
                s_addWithTimezone,
                s_addWithUnit,
                s_addWithUnitAndTimezone,
                s_addYears,
                s_addYearsWithTimezone,
                s_subtractWithTimeSpan,
                s_subtractWithTimeSpanAndTimezone,
                s_subtractWithUnit,
                s_subtractWithUnitAndTimezone
            ]);

            s_addOrSubtractWithTimeSpanOverloads = MethodInfoSet.Create(
            [
                s_add,
                s_addWithTimezone,
                s_subtractWithTimeSpan,
                s_subtractWithTimeSpanAndTimezone
            ]);

            s_addOrSubtractWithTimezoneOverloads = MethodInfoSet.Create(
            [
                s_addDaysWithTimezone,
                s_addHoursWithTimezone,
                s_addMillisecondsWithTimezone,
                s_addMinutesWithTimezone,
                s_addMonthsWithTimezone,
                s_addQuartersWithTimezone,
                s_addSecondsWithTimezone,
                s_addWeeksWithTimezone,
                s_addWithTimezone,
                s_addWithUnitAndTimezone,
                s_addYearsWithTimezone,
                s_subtractWithTimeSpanAndTimezone,
                s_subtractWithUnitAndTimezone
            ]);

            s_addOrSubtractWithUnitOverloads = MethodInfoSet.Create(
            [
                s_addWithUnit,
                s_addWithUnitAndTimezone,
                s_subtractWithUnit,
                s_subtractWithUnitAndTimezone
            ]);

            s_subtractReturningDateTimeOverloads = MethodInfoSet.Create(
            [
                s_subtractWithTimeSpan,
                s_subtractWithTimeSpanAndTimezone,
                s_subtractWithUnit,
                s_subtractWithUnitAndTimezone
            ]);

            s_subtractReturningInt64Overloads = MethodInfoSet.Create(
            [
                s_subtractWithDateTimeAndUnit,
                s_subtractWithDateTimeAndUnitAndTimezone
            ]);

            s_subtractReturningTimeSpanWithMillisecondsUnitsOverloads = MethodInfoSet.Create(
            [
                s_subtractWithDateTime,
                s_subtractWithDateTimeAndTimezone
            ]);

            s_subtractWithDateTimeOverloads = MethodInfoSet.Create(
            [
                s_subtractWithDateTime,
                s_subtractWithDateTimeAndTimezone,
                s_subtractWithDateTimeAndUnit,
                s_subtractWithDateTimeAndUnitAndTimezone
            ]);

            s_subtractWithTimezoneOverloads = MethodInfoSet.Create(
            [
                s_subtractWithDateTimeAndTimezone,
                s_subtractWithDateTimeAndUnitAndTimezone
            ]);

            s_subtractWithUnitOverloads = MethodInfoSet.Create(
            [
                s_subtractWithDateTimeAndUnit,
                s_subtractWithDateTimeAndUnitAndTimezone
            ]);
        }

        public static MethodInfo Add => s_add;
        public static MethodInfo AddDays => s_addDays;
        public static MethodInfo AddDaysWithTimezone => s_addDaysWithTimezone;
        public static MethodInfo AddHours => s_addHours;
        public static MethodInfo AddHoursWithTimezone => s_addHoursWithTimezone;
        public static MethodInfo AddMilliseconds => s_addMilliseconds;
        public static MethodInfo AddMillisecondsWithTimezone => s_addMillisecondsWithTimezone;
        public static MethodInfo AddMinutes => s_addMinutes;
        public static MethodInfo AddMinutesWithTimezone => s_addMinutesWithTimezone;
        public static MethodInfo AddMonths => s_addMonths;
        public static MethodInfo AddMonthsWithTimezone => s_addMonthsWithTimezone;
        public static MethodInfo AddQuarters => s_addQuarters;
        public static MethodInfo AddQuartersWithTimezone => s_addQuartersWithTimezone;
        public static MethodInfo AddSeconds => s_addSeconds;
        public static MethodInfo AddSecondsWithTimezone => s_addSecondsWithTimezone;
        public static MethodInfo AddTicks => s_addTicks;
        public static MethodInfo AddWeeks => s_addWeeks;
        public static MethodInfo AddWeeksWithTimezone => s_addWeeksWithTimezone;
        public static MethodInfo AddWithTimezone => s_addWithTimezone;
        public static MethodInfo AddWithUnit => s_addWithUnit;
        public static MethodInfo AddWithUnitAndTimezone => s_addWithUnitAndTimezone;
        public static MethodInfo AddYears => s_addYears;
        public static MethodInfo AddYearsWithTimezone => s_addYearsWithTimezone;
        public static MethodInfo Parse => s_parse;
        public static MethodInfo SubtractWithDateTime => s_subtractWithDateTime;
        public static MethodInfo SubtractWithDateTimeAndTimezone => s_subtractWithDateTimeAndTimezone;
        public static MethodInfo SubtractWithDateTimeAndUnit => s_subtractWithDateTimeAndUnit;
        public static MethodInfo SubtractWithDateTimeAndUnitAndTimezone => s_subtractWithDateTimeAndUnitAndTimezone;
        public static MethodInfo SubtractWithTimeSpan => s_subtractWithTimeSpan;
        public static MethodInfo SubtractWithTimeSpanAndTimezone => s_subtractWithTimeSpanAndTimezone;
        public static MethodInfo SubtractWithUnit => s_subtractWithUnit;
        public static MethodInfo SubtractWithUnitAndTimezone => s_subtractWithUnitAndTimezone;
        public static MethodInfo ToStringWithFormat => s_toStringWithFormat;
        public static MethodInfo ToStringWithFormatAndTimezone => s_toStringWithFormatAndTimezone;
        public static MethodInfo Truncate => s_truncate;
        public static MethodInfo TruncateWithBinSize => s_truncateWithBinSize;
        public static MethodInfo TruncateWithBinSizeAndTimezone => s_truncateWithBinSizeAndTimezone;
        public static MethodInfo Week => s_week;
        public static MethodInfo WeekWithTimezone => s_weekWithTimezone;

        public static IReadOnlyMethodInfoSet AddOrSubtractOverloads => s_addOrSubtractOverloads;
        public static IReadOnlyMethodInfoSet AddOrSubtractWithTimeSpanOverloads => s_addOrSubtractWithTimeSpanOverloads;
        public static IReadOnlyMethodInfoSet AddOrSubtractWithTimezoneOverloads => s_addOrSubtractWithTimezoneOverloads;
        public static IReadOnlyMethodInfoSet AddOrSubtractWithUnitOverloads => s_addOrSubtractWithUnitOverloads;
        public static IReadOnlyMethodInfoSet SubtractReturningDateTimeOverloads => s_subtractReturningDateTimeOverloads;
        public static IReadOnlyMethodInfoSet SubtractReturningInt64Overloads => s_subtractReturningInt64Overloads;
        public static IReadOnlyMethodInfoSet SubtractReturningTimeSpanWithMillisecondsUnitsOverloads => s_subtractReturningTimeSpanWithMillisecondsUnitsOverloads;
        public static IReadOnlyMethodInfoSet SubtractWithDateTimeOverloads => s_subtractWithDateTimeOverloads;
        public static IReadOnlyMethodInfoSet SubtractWithTimezoneOverloads => s_subtractWithTimezoneOverloads;
        public static IReadOnlyMethodInfoSet SubtractWithUnitOverloads => s_subtractWithUnitOverloads;
    }
}
