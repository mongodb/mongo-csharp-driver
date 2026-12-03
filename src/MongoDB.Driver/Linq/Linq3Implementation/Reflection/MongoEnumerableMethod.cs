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

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection
{
    internal static class MongoEnumerableMethod
    {
        private static readonly MethodInfo s_allElements;
        private static readonly MethodInfo s_allMatchingElements;
        private static readonly MethodInfo s_firstMatchingElement;
        private static readonly MethodInfo s_medianDecimal;
        private static readonly MethodInfo s_medianDecimalWithSelector;
        private static readonly MethodInfo s_medianDouble;
        private static readonly MethodInfo s_medianDoubleWithSelector;
        private static readonly MethodInfo s_medianInt32;
        private static readonly MethodInfo s_medianInt32WithSelector;
        private static readonly MethodInfo s_medianInt64;
        private static readonly MethodInfo s_medianInt64WithSelector;
        private static readonly MethodInfo s_medianNullableDecimal;
        private static readonly MethodInfo s_medianNullableDecimalWithSelector;
        private static readonly MethodInfo s_medianNullableDouble;
        private static readonly MethodInfo s_medianNullableDoubleWithSelector;
        private static readonly MethodInfo s_medianNullableInt32;
        private static readonly MethodInfo s_medianNullableInt32WithSelector;
        private static readonly MethodInfo s_medianNullableInt64;
        private static readonly MethodInfo s_medianNullableInt64WithSelector;
        private static readonly MethodInfo s_medianNullableSingle;
        private static readonly MethodInfo s_medianNullableSingleWithSelector;
        private static readonly MethodInfo s_medianSingle;
        private static readonly MethodInfo s_medianSingleWithSelector;
        private static readonly MethodInfo s_percentileDecimal;
        private static readonly MethodInfo s_percentileDecimalWithSelector;
        private static readonly MethodInfo s_percentileDouble;
        private static readonly MethodInfo s_percentileDoubleWithSelector;
        private static readonly MethodInfo s_percentileInt32;
        private static readonly MethodInfo s_percentileInt32WithSelector;
        private static readonly MethodInfo s_percentileInt64;
        private static readonly MethodInfo s_percentileInt64WithSelector;
        private static readonly MethodInfo s_percentileNullableDecimal;
        private static readonly MethodInfo s_percentileNullableDecimalWithSelector;
        private static readonly MethodInfo s_percentileNullableDouble;
        private static readonly MethodInfo s_percentileNullableDoubleWithSelector;
        private static readonly MethodInfo s_percentileNullableInt32;
        private static readonly MethodInfo s_percentileNullableInt32WithSelector;
        private static readonly MethodInfo s_percentileNullableInt64;
        private static readonly MethodInfo s_percentileNullableInt64WithSelector;
        private static readonly MethodInfo s_percentileNullableSingle;
        private static readonly MethodInfo s_percentileNullableSingleWithSelector;
        private static readonly MethodInfo s_percentileSingle;
        private static readonly MethodInfo s_percentileSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationDecimal;
        private static readonly MethodInfo s_standardDeviationPopulationDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationDouble;
        private static readonly MethodInfo s_standardDeviationPopulationDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationInt32;
        private static readonly MethodInfo s_standardDeviationPopulationInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationInt64;
        private static readonly MethodInfo s_standardDeviationPopulationInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDecimal;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDouble;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt32;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt64;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableSingle;
        private static readonly MethodInfo s_standardDeviationPopulationNullableSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationSingle;
        private static readonly MethodInfo s_standardDeviationPopulationSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleDecimal;
        private static readonly MethodInfo s_standardDeviationSampleDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleDouble;
        private static readonly MethodInfo s_standardDeviationSampleDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleInt32;
        private static readonly MethodInfo s_standardDeviationSampleInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleInt64;
        private static readonly MethodInfo s_standardDeviationSampleInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableDecimal;
        private static readonly MethodInfo s_standardDeviationSampleNullableDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableDouble;
        private static readonly MethodInfo s_standardDeviationSampleNullableDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt32;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt64;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableSingle;
        private static readonly MethodInfo s_standardDeviationSampleNullableSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleSingle;
        private static readonly MethodInfo s_standardDeviationSampleSingleWithSelector;
        private static readonly MethodInfo s_whereWithLimit;

        private static readonly IReadOnlyMethodInfoSet s_medianOverloads;
        private static readonly IReadOnlyMethodInfoSet s_medianWithSelectorOverloads;
        private static readonly IReadOnlyMethodInfoSet s_percentileOverloads;
        private static readonly IReadOnlyMethodInfoSet s_percentileWithSelectorOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationWithSelectorOverloads;

        static MongoEnumerableMethod()
        {
            // initialize methods before sets of methods
            s_allElements = ReflectionInfo.Method((IEnumerable<object> source) => source.AllElements());
            s_allMatchingElements = ReflectionInfo.Method((IEnumerable<object> source, string identifier) => source.AllMatchingElements(identifier));
            s_firstMatchingElement = ReflectionInfo.Method((IEnumerable<object> source) => source.FirstMatchingElement());
            s_medianDecimal = ReflectionInfo.Method((IEnumerable<decimal> source) => source.Median());
            s_medianDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector) => source.Median(selector));
            s_medianDouble = ReflectionInfo.Method((IEnumerable<double> source) => source.Median());
            s_medianDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector) => source.Median(selector));
            s_medianInt32 = ReflectionInfo.Method((IEnumerable<int> source) => source.Median());
            s_medianInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector) => source.Median(selector));
            s_medianInt64 = ReflectionInfo.Method((IEnumerable<long> source) => source.Median());
            s_medianInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector) => source.Median(selector));
            s_medianNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source) => source.Median());
            s_medianNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector) => source.Median(selector));
            s_medianNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source) => source.Median());
            s_medianNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector) => source.Median(selector));
            s_medianNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source) => source.Median());
            s_medianNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector) => source.Median(selector));
            s_medianNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source) => source.Median());
            s_medianNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector) => source.Median(selector));
            s_medianNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source) => source.Median());
            s_medianNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector) => source.Median(selector));
            s_medianSingle = ReflectionInfo.Method((IEnumerable<float> source) => source.Median());
            s_medianSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector) => source.Median(selector));
            s_percentileDecimal = ReflectionInfo.Method((IEnumerable<decimal> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileDouble = ReflectionInfo.Method((IEnumerable<double> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileInt32 = ReflectionInfo.Method((IEnumerable<int> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileInt64 = ReflectionInfo.Method((IEnumerable<long> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_percentileSingle = ReflectionInfo.Method((IEnumerable<float> source, IEnumerable<double> percentiles) => source.Percentile(percentiles));
            s_percentileSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector, IEnumerable<double> percentiles) => source.Percentile(selector, percentiles));
            s_standardDeviationPopulationDecimal = ReflectionInfo.Method((IEnumerable<decimal> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationDouble = ReflectionInfo.Method((IEnumerable<double> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationInt32 = ReflectionInfo.Method((IEnumerable<int> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationInt64 = ReflectionInfo.Method((IEnumerable<long> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationSingle = ReflectionInfo.Method((IEnumerable<float> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationSampleDecimal = ReflectionInfo.Method((IEnumerable<decimal> source) => source.StandardDeviationSample());
            s_standardDeviationSampleDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleDouble = ReflectionInfo.Method((IEnumerable<double> source) => source.StandardDeviationSample());
            s_standardDeviationSampleDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleInt32 = ReflectionInfo.Method((IEnumerable<int> source) => source.StandardDeviationSample());
            s_standardDeviationSampleInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleInt64 = ReflectionInfo.Method((IEnumerable<long> source) => source.StandardDeviationSample());
            s_standardDeviationSampleInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleSingle = ReflectionInfo.Method((IEnumerable<float> source) => source.StandardDeviationSample());
            s_standardDeviationSampleSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector) => source.StandardDeviationSample(selector));
            s_whereWithLimit = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate, int limit) => source.Where(predicate, limit));

            // initialize sets of methods after methods
            s_medianOverloads = MethodInfoSet.Create(
            [
                s_medianDecimal,
                s_medianDecimalWithSelector,
                s_medianDouble,
                s_medianDoubleWithSelector,
                s_medianInt32,
                s_medianInt32WithSelector,
                s_medianInt64,
                s_medianInt64WithSelector,
                s_medianNullableDecimal,
                s_medianNullableDecimalWithSelector,
                s_medianNullableDouble,
                s_medianNullableDoubleWithSelector,
                s_medianNullableInt32,
                s_medianNullableInt32WithSelector,
                s_medianNullableInt64,
                s_medianNullableInt64WithSelector,
                s_medianNullableSingle,
                s_medianNullableSingleWithSelector,
                s_medianSingle,
                s_medianSingleWithSelector
            ]);

            s_medianWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_medianDecimalWithSelector,
                s_medianDoubleWithSelector,
                s_medianInt32WithSelector,
                s_medianInt64WithSelector,
                s_medianNullableDecimalWithSelector,
                s_medianNullableDoubleWithSelector,
                s_medianNullableInt32WithSelector,
                s_medianNullableInt64WithSelector,
                s_medianNullableSingleWithSelector,
                s_medianSingleWithSelector
            ]);

            s_percentileOverloads = MethodInfoSet.Create(
            [
                s_percentileDecimal,
                s_percentileDecimalWithSelector,
                s_percentileDouble,
                s_percentileDoubleWithSelector,
                s_percentileInt32,
                s_percentileInt32WithSelector,
                s_percentileInt64,
                s_percentileInt64WithSelector,
                s_percentileNullableDecimal,
                s_percentileNullableDecimalWithSelector,
                s_percentileNullableDouble,
                s_percentileNullableDoubleWithSelector,
                s_percentileNullableInt32,
                s_percentileNullableInt32WithSelector,
                s_percentileNullableInt64,
                s_percentileNullableInt64WithSelector,
                s_percentileNullableSingle,
                s_percentileNullableSingleWithSelector,
                s_percentileSingle,
                s_percentileSingleWithSelector
            ]);

            s_percentileWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_percentileDecimalWithSelector,
                s_percentileDoubleWithSelector,
                s_percentileInt32WithSelector,
                s_percentileInt64WithSelector,
                s_percentileNullableDecimalWithSelector,
                s_percentileNullableDoubleWithSelector,
                s_percentileNullableInt32WithSelector,
                s_percentileNullableInt64WithSelector,
                s_percentileNullableSingleWithSelector,
                s_percentileSingleWithSelector
            ]);

            s_standardDeviationOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationPopulationDecimal,
                s_standardDeviationPopulationDecimalWithSelector,
                s_standardDeviationPopulationDouble,
                s_standardDeviationPopulationDoubleWithSelector,
                s_standardDeviationPopulationInt32,
                s_standardDeviationPopulationInt32WithSelector,
                s_standardDeviationPopulationInt64,
                s_standardDeviationPopulationInt64WithSelector,
                s_standardDeviationPopulationNullableDecimal,
                s_standardDeviationPopulationNullableDecimalWithSelector,
                s_standardDeviationPopulationNullableDouble,
                s_standardDeviationPopulationNullableDoubleWithSelector,
                s_standardDeviationPopulationNullableInt32,
                s_standardDeviationPopulationNullableInt32WithSelector,
                s_standardDeviationPopulationNullableInt64,
                s_standardDeviationPopulationNullableInt64WithSelector,
                s_standardDeviationPopulationNullableSingle,
                s_standardDeviationPopulationNullableSingleWithSelector,
                s_standardDeviationPopulationSingle,
                s_standardDeviationPopulationSingleWithSelector,
                s_standardDeviationSampleDecimal,
                s_standardDeviationSampleDecimalWithSelector,
                s_standardDeviationSampleDouble,
                s_standardDeviationSampleDoubleWithSelector,
                s_standardDeviationSampleInt32,
                s_standardDeviationSampleInt32WithSelector,
                s_standardDeviationSampleInt64,
                s_standardDeviationSampleInt64WithSelector,
                s_standardDeviationSampleNullableDecimal,
                s_standardDeviationSampleNullableDecimalWithSelector,
                s_standardDeviationSampleNullableDouble,
                s_standardDeviationSampleNullableDoubleWithSelector,
                s_standardDeviationSampleNullableInt32,
                s_standardDeviationSampleNullableInt32WithSelector,
                s_standardDeviationSampleNullableInt64,
                s_standardDeviationSampleNullableInt64WithSelector,
                s_standardDeviationSampleNullableSingle,
                s_standardDeviationSampleNullableSingleWithSelector,
                s_standardDeviationSampleSingle,
                s_standardDeviationSampleSingleWithSelector,
            ]);

            s_standardDeviationWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationPopulationDecimalWithSelector,
                s_standardDeviationPopulationDoubleWithSelector,
                s_standardDeviationPopulationInt32WithSelector,
                s_standardDeviationPopulationInt64WithSelector,
                s_standardDeviationPopulationNullableDecimalWithSelector,
                s_standardDeviationPopulationNullableDoubleWithSelector,
                s_standardDeviationPopulationNullableInt32WithSelector,
                s_standardDeviationPopulationNullableInt64WithSelector,
                s_standardDeviationPopulationNullableSingleWithSelector,
                s_standardDeviationPopulationSingleWithSelector,
                s_standardDeviationSampleDecimalWithSelector,
                s_standardDeviationSampleDoubleWithSelector,
                s_standardDeviationSampleInt32WithSelector,
                s_standardDeviationSampleInt64WithSelector,
                s_standardDeviationSampleNullableDecimalWithSelector,
                s_standardDeviationSampleNullableDoubleWithSelector,
                s_standardDeviationSampleNullableInt32WithSelector,
                s_standardDeviationSampleNullableInt64WithSelector,
                s_standardDeviationSampleNullableSingleWithSelector,
                s_standardDeviationSampleSingleWithSelector,
            ]);
        }

        public static MethodInfo AllElements => s_allElements;
        public static MethodInfo AllMatchingElements => s_allMatchingElements;
        public static MethodInfo FirstMatchingElement => s_firstMatchingElement;
        public static MethodInfo MedianDecimal => s_medianDecimal;
        public static MethodInfo MedianDecimalWithSelector => s_medianDecimalWithSelector;
        public static MethodInfo MedianDouble => s_medianDouble;
        public static MethodInfo MedianDoubleWithSelector => s_medianDoubleWithSelector;
        public static MethodInfo MedianInt32 => s_medianInt32;
        public static MethodInfo MedianInt32WithSelector => s_medianInt32WithSelector;
        public static MethodInfo MedianInt64 => s_medianInt64;
        public static MethodInfo MedianInt64WithSelector => s_medianInt64WithSelector;
        public static MethodInfo MedianNullableDecimal => s_medianNullableDecimal;
        public static MethodInfo MedianNullableDecimalWithSelector => s_medianNullableDecimalWithSelector;
        public static MethodInfo MedianNullableDouble => s_medianNullableDouble;
        public static MethodInfo MedianNullableDoubleWithSelector => s_medianNullableDoubleWithSelector;
        public static MethodInfo MedianNullableInt32 => s_medianNullableInt32;
        public static MethodInfo MedianNullableInt32WithSelector => s_medianNullableInt32WithSelector;
        public static MethodInfo MedianNullableInt64 => s_medianNullableInt64;
        public static MethodInfo MedianNullableInt64WithSelector => s_medianNullableInt64WithSelector;
        public static MethodInfo MedianNullableSingle => s_medianNullableSingle;
        public static MethodInfo MedianNullableSingleWithSelector => s_medianNullableSingleWithSelector;
        public static MethodInfo MedianSingle => s_medianSingle;
        public static MethodInfo MedianSingleWithSelector => s_medianSingleWithSelector;
        public static MethodInfo PercentileDecimal => s_percentileDecimal;
        public static MethodInfo PercentileDecimalWithSelector => s_percentileDecimalWithSelector;
        public static MethodInfo PercentileDouble => s_percentileDouble;
        public static MethodInfo PercentileDoubleWithSelector => s_percentileDoubleWithSelector;
        public static MethodInfo PercentileInt32 => s_percentileInt32;
        public static MethodInfo PercentileInt32WithSelector => s_percentileInt32WithSelector;
        public static MethodInfo PercentileInt64 => s_percentileInt64;
        public static MethodInfo PercentileInt64WithSelector => s_percentileInt64WithSelector;
        public static MethodInfo PercentileNullableDecimal => s_percentileNullableDecimal;
        public static MethodInfo PercentileNullableDecimalWithSelector => s_percentileNullableDecimalWithSelector;
        public static MethodInfo PercentileNullableDouble => s_percentileNullableDouble;
        public static MethodInfo PercentileNullableDoubleWithSelector => s_percentileNullableDoubleWithSelector;
        public static MethodInfo PercentileNullableInt32 => s_percentileNullableInt32;
        public static MethodInfo PercentileNullableInt32WithSelector => s_percentileNullableInt32WithSelector;
        public static MethodInfo PercentileNullableInt64 => s_percentileNullableInt64;
        public static MethodInfo PercentileNullableInt64WithSelector => s_percentileNullableInt64WithSelector;
        public static MethodInfo PercentileNullableSingle => s_percentileNullableSingle;
        public static MethodInfo PercentileNullableSingleWithSelector => s_percentileNullableSingleWithSelector;
        public static MethodInfo PercentileSingle => s_percentileSingle;
        public static MethodInfo PercentileSingleWithSelector => s_percentileSingleWithSelector;
        public static MethodInfo StandardDeviationPopulationDecimal => s_standardDeviationPopulationDecimal;
        public static MethodInfo StandardDeviationPopulationDecimalWithSelector => s_standardDeviationPopulationDecimalWithSelector;
        public static MethodInfo StandardDeviationPopulationDouble => s_standardDeviationPopulationDouble;
        public static MethodInfo StandardDeviationPopulationDoubleWithSelector => s_standardDeviationPopulationDoubleWithSelector;
        public static MethodInfo StandardDeviationPopulationInt32 => s_standardDeviationPopulationInt32;
        public static MethodInfo StandardDeviationPopulationInt32WithSelector => s_standardDeviationPopulationInt32WithSelector;
        public static MethodInfo StandardDeviationPopulationInt64 => s_standardDeviationPopulationInt64;
        public static MethodInfo StandardDeviationPopulationInt64WithSelector => s_standardDeviationPopulationInt64WithSelector;
        public static MethodInfo StandardDeviationPopulationNullableDecimal => s_standardDeviationPopulationNullableDecimal;
        public static MethodInfo StandardDeviationPopulationNullableDecimalWithSelector => s_standardDeviationPopulationNullableDecimalWithSelector;
        public static MethodInfo StandardDeviationPopulationNullableDouble => s_standardDeviationPopulationNullableDouble;
        public static MethodInfo StandardDeviationPopulationNullableDoubleWithSelector => s_standardDeviationPopulationNullableDoubleWithSelector;
        public static MethodInfo StandardDeviationPopulationNullableInt32 => s_standardDeviationPopulationNullableInt32;
        public static MethodInfo StandardDeviationPopulationNullableInt32WithSelector => s_standardDeviationPopulationNullableInt32WithSelector;
        public static MethodInfo StandardDeviationPopulationNullableInt64 => s_standardDeviationPopulationNullableInt64;
        public static MethodInfo StandardDeviationPopulationNullableInt64WithSelector => s_standardDeviationPopulationNullableInt64WithSelector;
        public static MethodInfo StandardDeviationPopulationNullableSingle => s_standardDeviationPopulationNullableSingle;
        public static MethodInfo StandardDeviationPopulationNullableSingleWithSelector => s_standardDeviationPopulationNullableSingleWithSelector;
        public static MethodInfo StandardDeviationPopulationSingle => s_standardDeviationPopulationSingle;
        public static MethodInfo StandardDeviationPopulationSingleWithSelector => s_standardDeviationPopulationSingleWithSelector;
        public static MethodInfo StandardDeviationSampleDecimal => s_standardDeviationSampleDecimal;
        public static MethodInfo StandardDeviationSampleDecimalWithSelector => s_standardDeviationSampleDecimalWithSelector;
        public static MethodInfo StandardDeviationSampleDouble => s_standardDeviationSampleDouble;
        public static MethodInfo StandardDeviationSampleDoubleWithSelector => s_standardDeviationSampleDoubleWithSelector;
        public static MethodInfo StandardDeviationSampleInt32 => s_standardDeviationSampleInt32;
        public static MethodInfo StandardDeviationSampleInt32WithSelector => s_standardDeviationSampleInt32WithSelector;
        public static MethodInfo StandardDeviationSampleInt64 => s_standardDeviationSampleInt64;
        public static MethodInfo StandardDeviationSampleInt64WithSelector => s_standardDeviationSampleInt64WithSelector;
        public static MethodInfo StandardDeviationSampleNullableDecimal => s_standardDeviationSampleNullableDecimal;
        public static MethodInfo StandardDeviationSampleNullableDecimalWithSelector => s_standardDeviationSampleNullableDecimalWithSelector;
        public static MethodInfo StandardDeviationSampleNullableDouble => s_standardDeviationSampleNullableDouble;
        public static MethodInfo StandardDeviationSampleNullableDoubleWithSelector => s_standardDeviationSampleNullableDoubleWithSelector;
        public static MethodInfo StandardDeviationSampleNullableInt32 => s_standardDeviationSampleNullableInt32;
        public static MethodInfo StandardDeviationSampleNullableInt32WithSelector => s_standardDeviationSampleNullableInt32WithSelector;
        public static MethodInfo StandardDeviationSampleNullableInt64 => s_standardDeviationSampleNullableInt64;
        public static MethodInfo StandardDeviationSampleNullableInt64WithSelector => s_standardDeviationSampleNullableInt64WithSelector;
        public static MethodInfo StandardDeviationSampleNullableSingle => s_standardDeviationSampleNullableSingle;
        public static MethodInfo StandardDeviationSampleNullableSingleWithSelector => s_standardDeviationSampleNullableSingleWithSelector;
        public static MethodInfo StandardDeviationSampleSingle => s_standardDeviationSampleSingle;
        public static MethodInfo StandardDeviationSampleSingleWithSelector => s_standardDeviationSampleSingleWithSelector;
        public static MethodInfo WhereWithLimit => s_whereWithLimit;

        public static IReadOnlyMethodInfoSet MedianOverloads => s_medianOverloads;
        public static IReadOnlyMethodInfoSet MedianWithSelectorOverloads => s_medianWithSelectorOverloads;
        public static IReadOnlyMethodInfoSet PercentileOverloads => s_percentileOverloads;
        public static IReadOnlyMethodInfoSet PercentileWithSelectorOverloads => s_percentileWithSelectorOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationOverloads => s_standardDeviationOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationWithSelectorOverloads => s_standardDeviationWithSelectorOverloads;
    }
}
