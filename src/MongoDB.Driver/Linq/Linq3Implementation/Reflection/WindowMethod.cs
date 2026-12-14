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
    internal static class WindowMethod
    {
        private static readonly MethodInfo s_addToSet;
        private static readonly MethodInfo s_averageWithDecimal;
        private static readonly MethodInfo s_averageWithDouble;
        private static readonly MethodInfo s_averageWithInt32;
        private static readonly MethodInfo s_averageWithInt64;
        private static readonly MethodInfo s_averageWithNullableDecimal;
        private static readonly MethodInfo s_averageWithNullableDouble;
        private static readonly MethodInfo s_averageWithNullableInt32;
        private static readonly MethodInfo s_averageWithNullableInt64;
        private static readonly MethodInfo s_averageWithNullableSingle;
        private static readonly MethodInfo s_averageWithSingle;
        private static readonly MethodInfo s_bottom;
        private static readonly MethodInfo s_bottomN;
        private static readonly MethodInfo s_concatArrays;
        private static readonly MethodInfo s_count;
        private static readonly MethodInfo s_covariancePopulationWithDecimals;
        private static readonly MethodInfo s_covariancePopulationWithDoubles;
        private static readonly MethodInfo s_covariancePopulationWithInt32s;
        private static readonly MethodInfo s_covariancePopulationWithInt64s;
        private static readonly MethodInfo s_covariancePopulationWithNullableDecimals;
        private static readonly MethodInfo s_covariancePopulationWithNullableDoubles;
        private static readonly MethodInfo s_covariancePopulationWithNullableInt32s;
        private static readonly MethodInfo s_covariancePopulationWithNullableInt64s;
        private static readonly MethodInfo s_covariancePopulationWithNullableSingles;
        private static readonly MethodInfo s_covariancePopulationWithSingles;
        private static readonly MethodInfo s_covarianceSampleWithDecimals;
        private static readonly MethodInfo s_covarianceSampleWithDoubles;
        private static readonly MethodInfo s_covarianceSampleWithInt32s;
        private static readonly MethodInfo s_covarianceSampleWithInt64s;
        private static readonly MethodInfo s_covarianceSampleWithNullableDecimals;
        private static readonly MethodInfo s_covarianceSampleWithNullableDoubles;
        private static readonly MethodInfo s_covarianceSampleWithNullableInt32s;
        private static readonly MethodInfo s_covarianceSampleWithNullableInt64s;
        private static readonly MethodInfo s_covarianceSampleWithNullableSingles;
        private static readonly MethodInfo s_covarianceSampleWithSingles;
        private static readonly MethodInfo s_denseRank;
        private static readonly MethodInfo s_derivativeWithDecimal;
        private static readonly MethodInfo s_derivativeWithDecimalAndUnit;
        private static readonly MethodInfo s_derivativeWithDouble;
        private static readonly MethodInfo s_derivativeWithDoubleAndUnit;
        private static readonly MethodInfo s_derivativeWithInt32;
        private static readonly MethodInfo s_derivativeWithInt32AndUnit;
        private static readonly MethodInfo s_derivativeWithInt64;
        private static readonly MethodInfo s_derivativeWithInt64AndUnit;
        private static readonly MethodInfo s_derivativeWithSingle;
        private static readonly MethodInfo s_derivativeWithSingleAndUnit;
        private static readonly MethodInfo s_documentNumber;
        private static readonly MethodInfo s_exponentialMovingAverageWithDecimal;
        private static readonly MethodInfo s_exponentialMovingAverageWithDouble;
        private static readonly MethodInfo s_exponentialMovingAverageWithInt32;
        private static readonly MethodInfo s_exponentialMovingAverageWithInt64;
        private static readonly MethodInfo s_exponentialMovingAverageWithSingle;
        private static readonly MethodInfo s_first;
        private static readonly MethodInfo s_firstN;
        private static readonly MethodInfo s_integralWithDecimal;
        private static readonly MethodInfo s_integralWithDecimalAndUnit;
        private static readonly MethodInfo s_integralWithDouble;
        private static readonly MethodInfo s_integralWithDoubleAndUnit;
        private static readonly MethodInfo s_integralWithInt32;
        private static readonly MethodInfo s_integralWithInt32AndUnit;
        private static readonly MethodInfo s_integralWithInt64;
        private static readonly MethodInfo s_integralWithInt64AndUnit;
        private static readonly MethodInfo s_integralWithSingle;
        private static readonly MethodInfo s_integralWithSingleAndUnit;
        private static readonly MethodInfo s_last;
        private static readonly MethodInfo s_lastN;
        private static readonly MethodInfo s_locf;
        private static readonly MethodInfo s_max;
        private static readonly MethodInfo s_maxN;
        private static readonly MethodInfo s_medianWithDecimal;
        private static readonly MethodInfo s_medianWithDouble;
        private static readonly MethodInfo s_medianWithInt32;
        private static readonly MethodInfo s_medianWithInt64;
        private static readonly MethodInfo s_medianWithNullableDecimal;
        private static readonly MethodInfo s_medianWithNullableDouble;
        private static readonly MethodInfo s_medianWithNullableInt32;
        private static readonly MethodInfo s_medianWithNullableInt64;
        private static readonly MethodInfo s_medianWithNullableSingle;
        private static readonly MethodInfo s_medianWithSingle;
        private static readonly MethodInfo s_min;
        private static readonly MethodInfo s_minMaxScalerWithDecimal;
        private static readonly MethodInfo s_minMaxScalerWithDouble;
        private static readonly MethodInfo s_minMaxScalerWithInt32;
        private static readonly MethodInfo s_minMaxScalerWithInt64;
        private static readonly MethodInfo s_minMaxScalerWithNullableDecimal;
        private static readonly MethodInfo s_minMaxScalerWithNullableDouble;
        private static readonly MethodInfo s_minMaxScalerWithNullableInt32;
        private static readonly MethodInfo s_minMaxScalerWithNullableInt64;
        private static readonly MethodInfo s_minMaxScalerWithNullableSingle;
        private static readonly MethodInfo s_minMaxScalerWithSingle;
        private static readonly MethodInfo s_minN;
        private static readonly MethodInfo s_percentileWithDecimal;
        private static readonly MethodInfo s_percentileWithDouble;
        private static readonly MethodInfo s_percentileWithInt32;
        private static readonly MethodInfo s_percentileWithInt64;
        private static readonly MethodInfo s_percentileWithNullableDecimal;
        private static readonly MethodInfo s_percentileWithNullableDouble;
        private static readonly MethodInfo s_percentileWithNullableInt32;
        private static readonly MethodInfo s_percentileWithNullableInt64;
        private static readonly MethodInfo s_percentileWithNullableSingle;
        private static readonly MethodInfo s_percentileWithSingle;
        private static readonly MethodInfo s_push;
        private static readonly MethodInfo s_rank;
        private static readonly MethodInfo s_setUnion;
        private static readonly MethodInfo s_shift;
        private static readonly MethodInfo s_shiftWithDefaultValue;
        private static readonly MethodInfo s_standardDeviationPopulationWithDecimal;
        private static readonly MethodInfo s_standardDeviationPopulationWithDouble;
        private static readonly MethodInfo s_standardDeviationPopulationWithInt32;
        private static readonly MethodInfo s_standardDeviationPopulationWithInt64;
        private static readonly MethodInfo s_standardDeviationPopulationWithNullableDecimal;
        private static readonly MethodInfo s_standardDeviationPopulationWithNullableDouble;
        private static readonly MethodInfo s_standardDeviationPopulationWithNullableInt32;
        private static readonly MethodInfo s_standardDeviationPopulationWithNullableInt64;
        private static readonly MethodInfo s_standardDeviationPopulationWithNullableSingle;
        private static readonly MethodInfo s_standardDeviationPopulationWithSingle;
        private static readonly MethodInfo s_standardDeviationSampleWithDecimal;
        private static readonly MethodInfo s_standardDeviationSampleWithDouble;
        private static readonly MethodInfo s_standardDeviationSampleWithInt32;
        private static readonly MethodInfo s_standardDeviationSampleWithInt64;
        private static readonly MethodInfo s_standardDeviationSampleWithNullableDecimal;
        private static readonly MethodInfo s_standardDeviationSampleWithNullableDouble;
        private static readonly MethodInfo s_standardDeviationSampleWithNullableInt32;
        private static readonly MethodInfo s_standardDeviationSampleWithNullableInt64;
        private static readonly MethodInfo s_standardDeviationSampleWithNullableSingle;
        private static readonly MethodInfo s_standardDeviationSampleWithSingle;
        private static readonly MethodInfo s_sumWithDecimal;
        private static readonly MethodInfo s_sumWithDouble;
        private static readonly MethodInfo s_sumWithInt32;
        private static readonly MethodInfo s_sumWithInt64;
        private static readonly MethodInfo s_sumWithNullableDecimal;
        private static readonly MethodInfo s_sumWithNullableDouble;
        private static readonly MethodInfo s_sumWithNullableInt32;
        private static readonly MethodInfo s_sumWithNullableInt64;
        private static readonly MethodInfo s_sumWithNullableSingle;
        private static readonly MethodInfo s_sumWithSingle;
        private static readonly MethodInfo s_top;
        private static readonly MethodInfo s_topN;

        private static readonly IReadOnlyMethodInfoSet s_averageOverloads;
        private static readonly IReadOnlyMethodInfoSet s_covariancePopulationOverloads;
        private static readonly IReadOnlyMethodInfoSet s_covarianceSampleOverloads;
        private static readonly IReadOnlyMethodInfoSet s_derivativeOverloads;
        private static readonly IReadOnlyMethodInfoSet s_exponentialMovingAverageOverloads;
        private static readonly IReadOnlyMethodInfoSet s_integralOverloads;
        private static readonly IReadOnlyMethodInfoSet s_medianOverloads;
        private static readonly IReadOnlyMethodInfoSet s_minMaxScalerOverloads;
        private static readonly IReadOnlyMethodInfoSet s_percentileOverloads;
        private static readonly IReadOnlyMethodInfoSet s_pickOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationPopulationOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationSampleOverloads;
        private static readonly IReadOnlyMethodInfoSet s_sumOverloads;

        private static readonly IReadOnlyMethodInfoSet s_covarianceOverloads;
        private static readonly IReadOnlyMethodInfoSet s_derivativeOrIntegralOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationOverloads;

        static WindowMethod()
        {
            // initialize methods before sets of methods
            s_addToSet = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, SetWindowFieldsWindow window) => partition.AddToSet(selector, window));
            s_averageWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithNullableDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithNullableDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithNullableInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithNullableInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithNullableSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_averageWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, SetWindowFieldsWindow window) => partition.Average(selector, window));
            s_bottom = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, SortDefinition<object> sortBy, Func<object, object> selector, SetWindowFieldsWindow window) => partition.Bottom(sortBy, selector, window));
            s_bottomN = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, SortDefinition<object> sortBy, Func<object, object> selector, int n, SetWindowFieldsWindow window) => partition.BottomN(sortBy, selector, n, window));
            s_concatArrays = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, IEnumerable<object>> selector, SetWindowFieldsWindow window) => partition.ConcatArrays(selector, window));
            s_count = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, SetWindowFieldsWindow window) => partition.Count(window));
            s_covariancePopulationWithDecimals = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector1, Func<object, decimal> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithDoubles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector1, Func<object, double> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithInt32s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector1, Func<object, int> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithInt64s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector1, Func<object, long> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithNullableDecimals = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector1, Func<object, decimal?> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithNullableDoubles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector1, Func<object, double?> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithNullableInt32s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector1, Func<object, int?> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithNullableInt64s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector1, Func<object, long?> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithNullableSingles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector1, Func<object, float?> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covariancePopulationWithSingles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector1, Func<object, float> selector2, SetWindowFieldsWindow window) => partition.CovariancePopulation(selector1, selector2, window));
            s_covarianceSampleWithDecimals = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector1, Func<object, decimal> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithDoubles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector1, Func<object, double> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithInt32s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector1, Func<object, int> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithInt64s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector1, Func<object, long> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithNullableDecimals = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector1, Func<object, decimal?> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithNullableDoubles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector1, Func<object, double?> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithNullableInt32s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector1, Func<object, int?> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithNullableInt64s = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector1, Func<object, long?> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithNullableSingles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector1, Func<object, float?> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_covarianceSampleWithSingles = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector1, Func<object, float> selector2, SetWindowFieldsWindow window) => partition.CovarianceSample(selector1, selector2, window));
            s_denseRank = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition) => partition.DenseRank());
            s_derivativeWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, SetWindowFieldsWindow window) => partition.Derivative(selector, window));
            s_derivativeWithDecimalAndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Derivative(selector, unit, window));
            s_derivativeWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, SetWindowFieldsWindow window) => partition.Derivative(selector, window));
            s_derivativeWithDoubleAndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Derivative(selector, unit, window));
            s_derivativeWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, SetWindowFieldsWindow window) => partition.Derivative(selector, window));
            s_derivativeWithInt32AndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Derivative(selector, unit, window));
            s_derivativeWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, SetWindowFieldsWindow window) => partition.Derivative(selector, window));
            s_derivativeWithInt64AndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Derivative(selector, unit, window));
            s_derivativeWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, SetWindowFieldsWindow window) => partition.Derivative(selector, window));
            s_derivativeWithSingleAndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Derivative(selector, unit, window)); ;
            s_documentNumber = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition) => partition.DocumentNumber());
            s_exponentialMovingAverageWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, ExponentialMovingAverageWeighting weighting, SetWindowFieldsWindow window) => partition.ExponentialMovingAverage(selector, weighting, window));
            s_exponentialMovingAverageWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, ExponentialMovingAverageWeighting weighting, SetWindowFieldsWindow window) => partition.ExponentialMovingAverage(selector, weighting, window));
            s_exponentialMovingAverageWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, ExponentialMovingAverageWeighting weighting, SetWindowFieldsWindow window) => partition.ExponentialMovingAverage(selector, weighting, window));
            s_exponentialMovingAverageWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, ExponentialMovingAverageWeighting weighting, SetWindowFieldsWindow window) => partition.ExponentialMovingAverage(selector, weighting, window));
            s_exponentialMovingAverageWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, ExponentialMovingAverageWeighting weighting, SetWindowFieldsWindow window) => partition.ExponentialMovingAverage(selector, weighting, window));
            s_first = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, SetWindowFieldsWindow window) => partition.First(selector, window));
            s_firstN = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, int n, SetWindowFieldsWindow window) => partition.FirstN(selector, n, window));
            s_integralWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, SetWindowFieldsWindow window) => partition.Integral(selector, window));
            s_integralWithDecimalAndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Integral(selector, unit, window));
            s_integralWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, SetWindowFieldsWindow window) => partition.Integral(selector, window));
            s_integralWithDoubleAndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Integral(selector, unit, window));
            s_integralWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, SetWindowFieldsWindow window) => partition.Integral(selector, window));
            s_integralWithInt32AndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Integral(selector, unit, window));
            s_integralWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, SetWindowFieldsWindow window) => partition.Integral(selector, window));
            s_integralWithInt64AndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Integral(selector, unit, window));
            s_integralWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, SetWindowFieldsWindow window) => partition.Integral(selector, window));
            s_integralWithSingleAndUnit = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, WindowTimeUnit unit, SetWindowFieldsWindow window) => partition.Integral(selector, unit, window)); ;
            s_last = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, SetWindowFieldsWindow window) => partition.Last(selector, window));
            s_lastN = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, int n, SetWindowFieldsWindow window) => partition.LastN(selector, n, window));
            s_locf = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, SetWindowFieldsWindow window) => partition.Locf(selector, window));
            s_max = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, SetWindowFieldsWindow window) => partition.Max(selector, window));
            s_maxN = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, int n, SetWindowFieldsWindow window) => partition.MaxN(selector, n, window));
            s_medianWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithNullableDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithNullableDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithNullableInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithNullableInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithNullableSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_medianWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, SetWindowFieldsWindow window) => partition.Median(selector, window));
            s_min = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, SetWindowFieldsWindow window) => partition.Min(selector, window));
            s_minMaxScalerWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithNullableDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithNullableDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithNullableInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithNullableInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithNullableSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minMaxScalerWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, double min, double max, SetWindowFieldsWindow window) => partition.MinMaxScaler(selector, min, max, window));
            s_minN = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, int n, SetWindowFieldsWindow window) => partition.MinN(selector, n, window));
            s_percentileWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithNullableDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithNullableDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithNullableInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithNullableInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithNullableSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_percentileWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, IEnumerable<double> percentiles, SetWindowFieldsWindow window) => partition.Percentile(selector, percentiles, window));
            s_push = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, SetWindowFieldsWindow window) => partition.Push(selector, window));
            s_rank = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition) => partition.Rank());
            s_setUnion = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, IEnumerable<object>> selector, SetWindowFieldsWindow window) => partition.SetUnion(selector, window));
            s_shift = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, int by) => partition.Shift(selector, by));
            s_shiftWithDefaultValue = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, object> selector, int by, object defaultValue) => partition.Shift(selector, by, defaultValue));
            s_standardDeviationPopulationWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithNullableDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithNullableDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithNullableInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithNullableInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithNullableSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationPopulationWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, SetWindowFieldsWindow window) => partition.StandardDeviationPopulation(selector, window));
            s_standardDeviationSampleWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithNullableDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithNullableDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithNullableInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithNullableInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithNullableSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_standardDeviationSampleWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, SetWindowFieldsWindow window) => partition.StandardDeviationSample(selector, window));
            s_sumWithDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithNullableDecimal = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, decimal?> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithNullableDouble = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, double?> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithNullableInt32 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, int?> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithNullableInt64 = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, long?> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithNullableSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float?> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_sumWithSingle = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, Func<object, float> selector, SetWindowFieldsWindow window) => partition.Sum(selector, window));
            s_top = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, SortDefinition<object> sortBy, Func<object, object> selector, SetWindowFieldsWindow window) => partition.Top(sortBy, selector, window));
            s_topN = ReflectionInfo.Method((ISetWindowFieldsPartition<object> partition, SortDefinition<object> sortBy, Func<object, object> selector, int n, SetWindowFieldsWindow window) => partition.TopN(sortBy, selector, n, window));

            // initialize sets of methods after methods
            s_averageOverloads = MethodInfoSet.Create(
            [
                s_averageWithDecimal,
                s_averageWithDouble,
                s_averageWithInt32,
                s_averageWithInt64,
                s_averageWithNullableDecimal,
                s_averageWithNullableDouble,
                s_averageWithNullableInt32,
                s_averageWithNullableInt64,
                s_averageWithNullableSingle,
                s_averageWithSingle
            ]);

            s_covariancePopulationOverloads = MethodInfoSet.Create(
            [
                s_covariancePopulationWithDecimals,
                s_covariancePopulationWithDoubles,
                s_covariancePopulationWithInt32s,
                s_covariancePopulationWithInt64s,
                s_covariancePopulationWithNullableDecimals,
                s_covariancePopulationWithNullableDoubles,
                s_covariancePopulationWithNullableInt32s,
                s_covariancePopulationWithNullableInt64s,
                s_covariancePopulationWithNullableSingles,
                s_covariancePopulationWithSingles
            ]);

            s_covarianceSampleOverloads = MethodInfoSet.Create(
            [
                s_covarianceSampleWithDecimals,
                s_covarianceSampleWithDoubles,
                s_covarianceSampleWithInt32s,
                s_covarianceSampleWithInt64s,
                s_covarianceSampleWithNullableDecimals,
                s_covarianceSampleWithNullableDoubles,
                s_covarianceSampleWithNullableInt32s,
                s_covarianceSampleWithNullableInt64s,
                s_covarianceSampleWithNullableSingles,
                s_covarianceSampleWithSingles
            ]);

            s_derivativeOverloads = MethodInfoSet.Create(
            [
                s_derivativeWithDecimal,
                s_derivativeWithDecimalAndUnit,
                s_derivativeWithDouble,
                s_derivativeWithDoubleAndUnit,
                s_derivativeWithInt32,
                s_derivativeWithInt32AndUnit,
                s_derivativeWithInt64,
                s_derivativeWithInt64AndUnit,
                s_derivativeWithSingle,
                s_derivativeWithSingleAndUnit
            ]);

            s_exponentialMovingAverageOverloads = MethodInfoSet.Create(
            [
                s_exponentialMovingAverageWithDecimal,
                s_exponentialMovingAverageWithDouble,
                s_exponentialMovingAverageWithInt32,
                s_exponentialMovingAverageWithInt64,
                s_exponentialMovingAverageWithSingle
            ]);

            s_integralOverloads = MethodInfoSet.Create(
            [
                s_integralWithDecimal,
                s_integralWithDecimalAndUnit,
                s_integralWithDouble,
                s_integralWithDoubleAndUnit,
                s_integralWithInt32,
                s_integralWithInt32AndUnit,
                s_integralWithInt64,
                s_integralWithInt64AndUnit,
                s_integralWithSingle,
                s_integralWithSingleAndUnit
            ]);

            s_medianOverloads = MethodInfoSet.Create(
            [
                s_medianWithDecimal,
                s_medianWithDouble,
                s_medianWithInt32,
                s_medianWithInt64,
                s_medianWithNullableDecimal,
                s_medianWithNullableDouble,
                s_medianWithNullableInt32,
                s_medianWithNullableInt64,
                s_medianWithNullableSingle,
                s_medianWithSingle
            ]);

            s_minMaxScalerOverloads = MethodInfoSet.Create(
            [
                s_minMaxScalerWithDecimal,
                s_minMaxScalerWithDouble,
                s_minMaxScalerWithInt32,
                s_minMaxScalerWithInt64,
                s_minMaxScalerWithNullableDecimal,
                s_minMaxScalerWithNullableDouble,
                s_minMaxScalerWithNullableInt32,
                s_minMaxScalerWithNullableInt64,
                s_minMaxScalerWithNullableSingle,
                s_minMaxScalerWithSingle
            ]);

            s_percentileOverloads = MethodInfoSet.Create(
            [
                s_percentileWithDecimal,
                s_percentileWithDouble,
                s_percentileWithInt32,
                s_percentileWithInt64,
                s_percentileWithNullableDecimal,
                s_percentileWithNullableDouble,
                s_percentileWithNullableInt32,
                s_percentileWithNullableInt64,
                s_percentileWithNullableSingle,
                s_percentileWithSingle
            ]);

            s_pickOverloads = MethodInfoSet.Create(
            [
                s_bottom,
                s_bottomN,
                s_firstN,
                s_lastN,
                s_maxN,
                s_minN,
                s_top,
                s_topN
            ]);

            s_standardDeviationPopulationOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationPopulationWithDecimal,
                s_standardDeviationPopulationWithDouble,
                s_standardDeviationPopulationWithInt32,
                s_standardDeviationPopulationWithInt64,
                s_standardDeviationPopulationWithNullableDecimal,
                s_standardDeviationPopulationWithNullableDouble,
                s_standardDeviationPopulationWithNullableInt32,
                s_standardDeviationPopulationWithNullableInt64,
                s_standardDeviationPopulationWithNullableSingle,
                s_standardDeviationPopulationWithSingle
            ]);

            s_standardDeviationSampleOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationSampleWithDecimal,
                s_standardDeviationSampleWithDouble,
                s_standardDeviationSampleWithInt32,
                s_standardDeviationSampleWithInt64,
                s_standardDeviationSampleWithNullableDecimal,
                s_standardDeviationSampleWithNullableDouble,
                s_standardDeviationSampleWithNullableInt32,
                s_standardDeviationSampleWithNullableInt64,
                s_standardDeviationSampleWithNullableSingle,
                s_standardDeviationSampleWithSingle
            ]);

            s_sumOverloads = MethodInfoSet.Create(
            [
                s_sumWithDecimal,
                s_sumWithDouble,
                s_sumWithInt32,
                s_sumWithInt64,
                s_sumWithNullableDecimal,
                s_sumWithNullableDouble,
                s_sumWithNullableInt32,
                s_sumWithNullableInt64,
                s_sumWithNullableSingle,
                s_sumWithSingle
            ]);

            // initialize sets of sets of methods after sets of methods
            s_covarianceOverloads = MethodInfoSet.Create(
            [
                s_covariancePopulationOverloads,
                s_covarianceSampleOverloads
            ]);

            s_derivativeOrIntegralOverloads = MethodInfoSet.Create(
            [
                s_derivativeOverloads,
                s_integralOverloads
            ]);

            s_standardDeviationOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationPopulationOverloads,
                s_standardDeviationSampleOverloads
            ]);
        }

        public static MethodInfo AddToSet => s_addToSet;
        public static MethodInfo AverageWithDecimal => s_averageWithDecimal;
        public static MethodInfo AverageWithDouble => s_averageWithDouble;
        public static MethodInfo AverageWithInt32 => s_averageWithInt32;
        public static MethodInfo AverageWithInt64 => s_averageWithInt64;
        public static MethodInfo AverageWithNullableDecimal => s_averageWithNullableDecimal;
        public static MethodInfo AverageWithNullableDouble => s_averageWithNullableDouble;
        public static MethodInfo AverageWithNullableInt32 => s_averageWithNullableInt32;
        public static MethodInfo AverageWithNullableInt64 => s_averageWithNullableInt64;
        public static MethodInfo AverageWithNullableSingle => s_averageWithNullableSingle;
        public static MethodInfo AverageWithSingle => s_averageWithSingle;
        public static MethodInfo Bottom => s_bottom;
        public static MethodInfo BottomN => s_bottomN;
        public static MethodInfo ConcatArrays => s_concatArrays;
        public static MethodInfo Count => s_count;
        public static MethodInfo CovariancePopulationWithDecimals => s_covariancePopulationWithDecimals;
        public static MethodInfo CovariancePopulationWithDoubles => s_covariancePopulationWithDoubles;
        public static MethodInfo CovariancePopulationWithInt32s => s_covariancePopulationWithInt32s;
        public static MethodInfo CovariancePopulationWithInt64s => s_covariancePopulationWithInt64s;
        public static MethodInfo CovariancePopulationWithNullableDecimals => s_covariancePopulationWithNullableDecimals;
        public static MethodInfo CovariancePopulationWithNullableDoubles => s_covariancePopulationWithNullableDoubles;
        public static MethodInfo CovariancePopulationWithNullableInt32s => s_covariancePopulationWithNullableInt32s;
        public static MethodInfo CovariancePopulationWithNullableInt64s => s_covariancePopulationWithNullableInt64s;
        public static MethodInfo CovariancePopulationWithNullableSingles => s_covariancePopulationWithNullableSingles;
        public static MethodInfo CovariancePopulationWithSingles => s_covariancePopulationWithSingles;
        public static MethodInfo CovarianceSampleWithDecimals => s_covarianceSampleWithDecimals;
        public static MethodInfo CovarianceSampleWithDoubles => s_covarianceSampleWithDoubles;
        public static MethodInfo CovarianceSampleWithInt32s => s_covarianceSampleWithInt32s;
        public static MethodInfo CovarianceSampleWithInt64s => s_covarianceSampleWithInt64s;
        public static MethodInfo CovarianceSampleWithNullableDecimals => s_covarianceSampleWithNullableDecimals;
        public static MethodInfo CovarianceSampleWithNullableDoubles => s_covarianceSampleWithNullableDoubles;
        public static MethodInfo CovarianceSampleWithNullableInt32s => s_covarianceSampleWithNullableInt32s;
        public static MethodInfo CovarianceSampleWithNullableInt64s => s_covarianceSampleWithNullableInt64s;
        public static MethodInfo CovarianceSampleWithNullableSingles => s_covarianceSampleWithNullableSingles;
        public static MethodInfo CovarianceSampleWithSingles => s_covarianceSampleWithSingles;
        public static MethodInfo DenseRank => s_denseRank;
        public static MethodInfo DerivativeWithDecimal => s_derivativeWithDecimal;
        public static MethodInfo DerivativeWithDecimalAndUnit => s_derivativeWithDecimalAndUnit;
        public static MethodInfo DerivativeWithDouble => s_derivativeWithDouble;
        public static MethodInfo DerivativeWithDoubleAndUnit => s_derivativeWithDoubleAndUnit;
        public static MethodInfo DerivativeWithInt32 => s_derivativeWithInt32;
        public static MethodInfo DerivativeWithInt32AndUnit => s_derivativeWithInt32AndUnit;
        public static MethodInfo DerivativeWithInt64 => s_derivativeWithInt64;
        public static MethodInfo DerivativeWithInt64AndUnit => s_derivativeWithInt64AndUnit;
        public static MethodInfo DerivativeWithSingle => s_derivativeWithSingle;
        public static MethodInfo DerivativeWithSingleAndUnit => s_derivativeWithSingleAndUnit;
        public static MethodInfo DocumentNumber => s_documentNumber;
        public static MethodInfo ExponentialMovingAverageWithDecimal => s_exponentialMovingAverageWithDecimal;
        public static MethodInfo ExponentialMovingAverageWithDouble => s_exponentialMovingAverageWithDouble;
        public static MethodInfo ExponentialMovingAverageWithInt32 => s_exponentialMovingAverageWithInt32;
        public static MethodInfo ExponentialMovingAverageWithInt64 => s_exponentialMovingAverageWithInt64;
        public static MethodInfo ExponentialMovingAverageWithSingle => s_exponentialMovingAverageWithSingle;
        public static MethodInfo First => s_first;
        public static MethodInfo FirstN => s_firstN;
        public static MethodInfo IntegralWithDecimal => s_integralWithDecimal;
        public static MethodInfo IntegralWithDecimalAndUnit => s_integralWithDecimalAndUnit;
        public static MethodInfo IntegralWithDouble => s_integralWithDouble;
        public static MethodInfo IntegralWithDoubleAndUnit => s_integralWithDoubleAndUnit;
        public static MethodInfo IntegralWithInt32 => s_integralWithInt32;
        public static MethodInfo IntegralWithInt32AndUnit => s_integralWithInt32AndUnit;
        public static MethodInfo IntegralWithInt64 => s_integralWithInt64;
        public static MethodInfo IntegralWithInt64AndUnit => s_integralWithInt64AndUnit;
        public static MethodInfo IntegralWithSingle => s_integralWithSingle;
        public static MethodInfo IntegralWithSingleAndUnit => s_integralWithSingleAndUnit;
        public static MethodInfo Last => s_last;
        public static MethodInfo LastN => s_lastN;
        public static MethodInfo Locf => s_locf;
        public static MethodInfo Max => s_max;
        public static MethodInfo MaxN => s_maxN;
        public static MethodInfo MedianWithDecimal => s_medianWithDecimal;
        public static MethodInfo MedianWithDouble => s_medianWithDouble;
        public static MethodInfo MedianWithInt32 => s_medianWithInt32;
        public static MethodInfo MedianWithInt64 => s_medianWithInt64;
        public static MethodInfo MedianWithNullableDecimal => s_medianWithNullableDecimal;
        public static MethodInfo MedianWithNullableDouble => s_medianWithNullableDouble;
        public static MethodInfo MedianWithNullableInt32 => s_medianWithNullableInt32;
        public static MethodInfo MedianWithNullableInt64 => s_medianWithNullableInt64;
        public static MethodInfo MedianWithNullableSingle => s_medianWithNullableSingle;
        public static MethodInfo MedianWithSingle => s_medianWithSingle;
        public static MethodInfo Min => s_min;
        public static MethodInfo MinMaxScalerWithDecimal => s_minMaxScalerWithDecimal;
        public static MethodInfo MinMaxScalerWithDouble => s_minMaxScalerWithDouble;
        public static MethodInfo MinMaxScalerWithInt32 => s_minMaxScalerWithInt32;
        public static MethodInfo MinMaxScalerWithInt64 => s_minMaxScalerWithInt64;
        public static MethodInfo MinMaxScalerWithNullableDecimal => s_minMaxScalerWithNullableDecimal;
        public static MethodInfo MinMaxScalerWithNullableDouble => s_minMaxScalerWithNullableDouble;
        public static MethodInfo MinMaxScalerWithNullableInt32 => s_minMaxScalerWithNullableInt32;
        public static MethodInfo MinMaxScalerWithNullableInt64 => s_minMaxScalerWithNullableInt64;
        public static MethodInfo MinMaxScalerWithNullableSingle => s_minMaxScalerWithNullableSingle;
        public static MethodInfo MinMaxScalerWithSingle => s_minMaxScalerWithSingle;
        public static MethodInfo MinN => s_minN;
        public static MethodInfo PercentileWithDecimal => s_percentileWithDecimal;
        public static MethodInfo PercentileWithDouble => s_percentileWithDouble;
        public static MethodInfo PercentileWithInt32 => s_percentileWithInt32;
        public static MethodInfo PercentileWithInt64 => s_percentileWithInt64;
        public static MethodInfo PercentileWithNullableDecimal => s_percentileWithNullableDecimal;
        public static MethodInfo PercentileWithNullableDouble => s_percentileWithNullableDouble;
        public static MethodInfo PercentileWithNullableInt32 => s_percentileWithNullableInt32;
        public static MethodInfo PercentileWithNullableInt64 => s_percentileWithNullableInt64;
        public static MethodInfo PercentileWithNullableSingle => s_percentileWithNullableSingle;
        public static MethodInfo PercentileWithSingle => s_percentileWithSingle;
        public static MethodInfo Push => s_push;
        public static MethodInfo Rank => s_rank;
        public static MethodInfo SetUnion => s_setUnion;
        public static MethodInfo Shift => s_shift;
        public static MethodInfo ShiftWithDefaultValue => s_shiftWithDefaultValue;
        public static MethodInfo StandardDeviationPopulationWithDecimal => s_standardDeviationPopulationWithDecimal;
        public static MethodInfo StandardDeviationPopulationWithDouble => s_standardDeviationPopulationWithDouble;
        public static MethodInfo StandardDeviationPopulationWithInt32 => s_standardDeviationPopulationWithInt32;
        public static MethodInfo StandardDeviationPopulationWithInt64 => s_standardDeviationPopulationWithInt64;
        public static MethodInfo StandardDeviationPopulationWithNullableDecimal => s_standardDeviationPopulationWithNullableDecimal;
        public static MethodInfo StandardDeviationPopulationWithNullableDouble => s_standardDeviationPopulationWithNullableDouble;
        public static MethodInfo StandardDeviationPopulationWithNullableInt32 => s_standardDeviationPopulationWithNullableInt32;
        public static MethodInfo StandardDeviationPopulationWithNullableInt64 => s_standardDeviationPopulationWithNullableInt64;
        public static MethodInfo StandardDeviationPopulationWithNullableSingle => s_standardDeviationPopulationWithNullableSingle;
        public static MethodInfo StandardDeviationPopulationWithSingle => s_standardDeviationPopulationWithSingle;
        public static MethodInfo StandardDeviationSampleWithDecimal => s_standardDeviationSampleWithDecimal;
        public static MethodInfo StandardDeviationSampleWithDouble => s_standardDeviationSampleWithDouble;
        public static MethodInfo StandardDeviationSampleWithInt32 => s_standardDeviationSampleWithInt32;
        public static MethodInfo StandardDeviationSampleWithInt64 => s_standardDeviationSampleWithInt64;
        public static MethodInfo StandardDeviationSampleWithNullableDecimal => s_standardDeviationSampleWithNullableDecimal;
        public static MethodInfo StandardDeviationSampleWithNullableDouble => s_standardDeviationSampleWithNullableDouble;
        public static MethodInfo StandardDeviationSampleWithNullableInt32 => s_standardDeviationSampleWithNullableInt32;
        public static MethodInfo StandardDeviationSampleWithNullableInt64 => s_standardDeviationSampleWithNullableInt64;
        public static MethodInfo StandardDeviationSampleWithNullableSingle => s_standardDeviationSampleWithNullableSingle;
        public static MethodInfo StandardDeviationSampleWithSingle => s_standardDeviationSampleWithSingle;
        public static MethodInfo SumWithDecimal => s_sumWithDecimal;
        public static MethodInfo SumWithDouble => s_sumWithDouble;
        public static MethodInfo SumWithInt32 => s_sumWithInt32;
        public static MethodInfo SumWithInt64 => s_sumWithInt64;
        public static MethodInfo SumWithNullableDecimal => s_sumWithNullableDecimal;
        public static MethodInfo SumWithNullableDouble => s_sumWithNullableDouble;
        public static MethodInfo SumWithNullableInt32 => s_sumWithNullableInt32;
        public static MethodInfo SumWithNullableInt64 => s_sumWithNullableInt64;
        public static MethodInfo SumWithNullableSingle => s_sumWithNullableSingle;
        public static MethodInfo SumWithSingle => s_sumWithSingle;
        public static MethodInfo Top => s_top;
        public static MethodInfo TopN => s_topN;

        public static IReadOnlyMethodInfoSet AverageOverloads => s_averageOverloads;
        public static IReadOnlyMethodInfoSet CovariancePopulationOverloads => s_covariancePopulationOverloads;
        public static IReadOnlyMethodInfoSet CovarianceSampleOverloads => s_covarianceSampleOverloads;
        public static IReadOnlyMethodInfoSet DerivativeOverloads => s_derivativeOverloads;
        public static IReadOnlyMethodInfoSet ExponentialMovingAverageOverloads => s_exponentialMovingAverageOverloads;
        public static IReadOnlyMethodInfoSet IntegralOverloads => s_integralOverloads;
        public static IReadOnlyMethodInfoSet MedianOverloads => s_medianOverloads;
        public static IReadOnlyMethodInfoSet MinMaxScalerOverloads => s_minMaxScalerOverloads;
        public static IReadOnlyMethodInfoSet PercentileOverloads => s_percentileOverloads;
        public static IReadOnlyMethodInfoSet PickOverloads => s_pickOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationPopulationOverloads => s_standardDeviationPopulationOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationSampleOverloads => s_standardDeviationSampleOverloads;
        public static IReadOnlyMethodInfoSet SumOverloads => s_sumOverloads;

        public static IReadOnlyMethodInfoSet CovarianceOverloads => s_covarianceOverloads;
        public static IReadOnlyMethodInfoSet DerivativeOrIntegralOverloads => s_derivativeOrIntegralOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationOverloads => s_standardDeviationOverloads;
    }
}
