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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using MongoDB.Driver.Linq.Linq3Implementation.Misc;

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection
{
    internal static class EnumerableMethod
    {
        private static readonly MethodInfo s_aggregateWithFunc;
        private static readonly MethodInfo s_aggregateWithSeedAndFunc;
        private static readonly MethodInfo s_aggregateWithSeedFuncAndResultSelector;
        private static readonly MethodInfo s_all;
        private static readonly MethodInfo s_allWithPredicate;
        private static readonly MethodInfo s_any;
        private static readonly MethodInfo s_anyWithPredicate;
        private static readonly MethodInfo s_append;
        private static readonly MethodInfo s_averageDecimal;
        private static readonly MethodInfo s_averageDecimalWithSelector;
        private static readonly MethodInfo s_averageDouble;
        private static readonly MethodInfo s_averageDoubleWithSelector;
        private static readonly MethodInfo s_averageInt32;
        private static readonly MethodInfo s_averageInt32WithSelector;
        private static readonly MethodInfo s_averageInt64;
        private static readonly MethodInfo s_averageInt64WithSelector;
        private static readonly MethodInfo s_averageNullableDecimal;
        private static readonly MethodInfo s_averageNullableDecimalWithSelector;
        private static readonly MethodInfo s_averageNullableDouble;
        private static readonly MethodInfo s_averageNullableDoubleWithSelector;
        private static readonly MethodInfo s_averageNullableInt32;
        private static readonly MethodInfo s_averageNullableInt32WithSelector;
        private static readonly MethodInfo s_averageNullableInt64;
        private static readonly MethodInfo s_averageNullableInt64WithSelector;
        private static readonly MethodInfo s_averageNullableSingle;
        private static readonly MethodInfo s_averageNullableSingleWithSelector;
        private static readonly MethodInfo s_averageSingle;
        private static readonly MethodInfo s_averageSingleWithSelector;
        private static readonly MethodInfo s_bottom;
        private static readonly MethodInfo s_bottomN;
        private static readonly MethodInfo s_bottomNWithComputedN;
        private static readonly MethodInfo s_cast;
        private static readonly MethodInfo s_concat;
        private static readonly MethodInfo s_contains;
        private static readonly MethodInfo s_containsWithComparer;
        private static readonly MethodInfo s_count;
        private static readonly MethodInfo s_countWithPredicate;
        private static readonly MethodInfo s_defaultIfEmpty;
        private static readonly MethodInfo s_defaultIfEmptyWithDefaultValue;
        private static readonly MethodInfo s_distinct;
        private static readonly MethodInfo s_elementAt;
        private static readonly MethodInfo s_elementAtOrDefault;
        private static readonly MethodInfo s_except;
        private static readonly MethodInfo s_first;
        private static readonly MethodInfo s_firstN;
        private static readonly MethodInfo s_firstNWithComputedN;
        private static readonly MethodInfo s_firstOrDefault;
        private static readonly MethodInfo s_firstOrDefaultWithPredicate;
        private static readonly MethodInfo s_firstWithPredicate;
        private static readonly MethodInfo s_groupByWithKeySelector;
        private static readonly MethodInfo s_groupByWithKeySelectorAndElementSelector;
        private static readonly MethodInfo s_groupByWithKeySelectorAndResultSelector;
        private static readonly MethodInfo s_groupByWithKeySelectorElementSelectorAndResultSelector;
        private static readonly MethodInfo s_groupJoin;
        private static readonly MethodInfo s_intersect;
        private static readonly MethodInfo s_join;
        private static readonly MethodInfo s_last;
        private static readonly MethodInfo s_lastN;
        private static readonly MethodInfo s_lastNWithComputedN;
        private static readonly MethodInfo s_lastOrDefault;
        private static readonly MethodInfo s_lastOrDefaultWithPredicate;
        private static readonly MethodInfo s_lastWithPredicate;
        private static readonly MethodInfo s_longCount;
        private static readonly MethodInfo s_longCountWithPredicate;
        private static readonly MethodInfo s_max;
        private static readonly MethodInfo s_maxDecimal;
        private static readonly MethodInfo s_maxDecimalWithSelector;
        private static readonly MethodInfo s_maxDouble;
        private static readonly MethodInfo s_maxDoubleWithSelector;
        private static readonly MethodInfo s_maxInt32;
        private static readonly MethodInfo s_maxInt32WithSelector;
        private static readonly MethodInfo s_maxInt64;
        private static readonly MethodInfo s_maxInt64WithSelector;
        private static readonly MethodInfo s_maxN;
        private static readonly MethodInfo s_maxNullableDecimal;
        private static readonly MethodInfo s_maxNullableDecimalWithSelector;
        private static readonly MethodInfo s_maxNullableDouble;
        private static readonly MethodInfo s_maxNullableDoubleWithSelector;
        private static readonly MethodInfo s_maxNullableInt32;
        private static readonly MethodInfo s_maxNullableInt32WithSelector;
        private static readonly MethodInfo s_maxNullableInt64;
        private static readonly MethodInfo s_maxNullableInt64WithSelector;
        private static readonly MethodInfo s_maxNullableSingle;
        private static readonly MethodInfo s_maxNullableSingleWithSelector;
        private static readonly MethodInfo s_maxNWithComputedN;
        private static readonly MethodInfo s_maxSingle;
        private static readonly MethodInfo s_maxSingleWithSelector;
        private static readonly MethodInfo s_maxWithSelector;
        private static readonly MethodInfo s_min;
        private static readonly MethodInfo s_minDecimal;
        private static readonly MethodInfo s_minDecimalWithSelector;
        private static readonly MethodInfo s_minDouble;
        private static readonly MethodInfo s_minDoubleWithSelector;
        private static readonly MethodInfo s_minInt32;
        private static readonly MethodInfo s_minInt32WithSelector;
        private static readonly MethodInfo s_minInt64;
        private static readonly MethodInfo s_minInt64WithSelector;
        private static readonly MethodInfo s_minN;
        private static readonly MethodInfo s_minNullableDecimal;
        private static readonly MethodInfo s_minNullableDecimalWithSelector;
        private static readonly MethodInfo s_minNullableDouble;
        private static readonly MethodInfo s_minNullableDoubleWithSelector;
        private static readonly MethodInfo s_minNullableInt32;
        private static readonly MethodInfo s_minNullableInt32WithSelector;
        private static readonly MethodInfo s_minNullableInt64;
        private static readonly MethodInfo s_minNullableInt64WithSelector;
        private static readonly MethodInfo s_minNullableSingle;
        private static readonly MethodInfo s_minNullableSingleWithSelector;
        private static readonly MethodInfo s_minNWithComputedN;
        private static readonly MethodInfo s_minSingle;
        private static readonly MethodInfo s_minSingleWithSelector;
        private static readonly MethodInfo s_minWithSelector;
        private static readonly MethodInfo s_ofType;
        private static readonly MethodInfo s_orderBy;
        private static readonly MethodInfo s_orderByDescending;
        private static readonly MethodInfo s_prepend;
        private static readonly MethodInfo s_range;
        private static readonly MethodInfo s_repeat;
        private static readonly MethodInfo s_reverse;
        private static readonly MethodInfo s_reverseWithArray; // will be null on target frameworks that don't have this method
        private static readonly MethodInfo s_select;
        private static readonly MethodInfo s_selectManyWithSelector;
        private static readonly MethodInfo s_selectManyWithCollectionSelectorAndResultSelector;
        private static readonly MethodInfo s_selectManyWithCollectionSelectorTakingIndexAndResultSelector;
        private static readonly MethodInfo s_selectManyWithSelectorTakingIndex;
        private static readonly MethodInfo s_selectWithSelectorTakingIndex;
        private static readonly MethodInfo s_sequenceEqual;
        private static readonly MethodInfo s_sequenceEqualWithComparer;
        private static readonly MethodInfo s_single;
        private static readonly MethodInfo s_singleOrDefault;
        private static readonly MethodInfo s_singleOrDefaultWithPredicate;
        private static readonly MethodInfo s_singleWithPredicate;
        private static readonly MethodInfo s_skip;
        private static readonly MethodInfo s_skipWhile;
        private static readonly MethodInfo s_skipWhileWithPredicateTakingIndex;
        private static readonly MethodInfo s_sumDecimal;
        private static readonly MethodInfo s_sumDecimalWithSelector;
        private static readonly MethodInfo s_sumDouble;
        private static readonly MethodInfo s_sumDoubleWithSelector;
        private static readonly MethodInfo s_sumInt32;
        private static readonly MethodInfo s_sumInt32WithSelector;
        private static readonly MethodInfo s_sumInt64;
        private static readonly MethodInfo s_sumInt64WithSelector;
        private static readonly MethodInfo s_sumNullableDecimal;
        private static readonly MethodInfo s_sumNullableDecimalWithSelector;
        private static readonly MethodInfo s_sumNullableDouble;
        private static readonly MethodInfo s_sumNullableDoubleWithSelector;
        private static readonly MethodInfo s_sumNullableInt32;
        private static readonly MethodInfo s_sumNullableInt32WithSelector;
        private static readonly MethodInfo s_sumNullableInt64;
        private static readonly MethodInfo s_sumNullableInt64WithSelector;
        private static readonly MethodInfo s_sumNullableSingle;
        private static readonly MethodInfo s_sumNullableSingleWithSelector;
        private static readonly MethodInfo s_sumSingle;
        private static readonly MethodInfo s_sumSingleWithSelector;
        private static readonly MethodInfo s_take;
        private static readonly MethodInfo s_takeLast = null; // null when target framework does not have this method
        private static readonly MethodInfo s_takeWhile;
        private static readonly MethodInfo s_takeWhileWithPredicateTakingIndex;
        private static readonly MethodInfo s_thenBy;
        private static readonly MethodInfo s_thenByDescending;
        private static readonly MethodInfo s_toArray;
        private static readonly MethodInfo s_toList;
        private static readonly MethodInfo s_top;
        private static readonly MethodInfo s_topN;
        private static readonly MethodInfo s_topNWithComputedN;
        private static readonly MethodInfo s_union;
        private static readonly MethodInfo s_where;
        private static readonly MethodInfo s_whereWithPredicateTakingIndex;
        private static readonly MethodInfo s_zip;

        private static readonly IReadOnlyMethodInfoSet s_pickOverloads;
        private static readonly IReadOnlyMethodInfoSet s_pickOverloadsThatCanOnlyBeUsedAsGroupByAccumulators;
        private static readonly IReadOnlyMethodInfoSet s_pickWithComputedNOverloads;
        private static readonly IReadOnlyMethodInfoSet s_pickWithNOverloads;
        private static readonly IReadOnlyMethodInfoSet s_pickWithSortByOverloads;
        private static readonly IReadOnlyMethodInfoSet s_reverseOverloads;

        static EnumerableMethod()
        {
            // initialize methods before sets of methods
            s_aggregateWithFunc = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object, object> func) => source.Aggregate(func));
            s_aggregateWithSeedAndFunc = ReflectionInfo.Method((IEnumerable<object> source, object seed, Func<object, object, object> func) => source.Aggregate(seed, func));
            s_aggregateWithSeedFuncAndResultSelector = ReflectionInfo.Method((IEnumerable<object> source, object seed, Func<object, object, object> func, Func<object, object> resultSelector) => source.Aggregate(seed, func, resultSelector));
            s_all = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.All(predicate));
            s_allWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.All(predicate));
            s_any = ReflectionInfo.Method((IEnumerable<object> source) => source.Any());
            s_anyWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.Any(predicate));
            s_append = ReflectionInfo.Method((IEnumerable<object> source, object element) => source.Append(element));
            s_averageDecimal = ReflectionInfo.Method((IEnumerable<decimal> source) => source.Average());
            s_averageDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector) => source.Average(selector));
            s_averageDouble = ReflectionInfo.Method((IEnumerable<double> source) => source.Average());
            s_averageDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector) => source.Average(selector));
            s_averageInt32 = ReflectionInfo.Method((IEnumerable<int> source) => source.Average());
            s_averageInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector) => source.Average(selector));
            s_averageInt64 = ReflectionInfo.Method((IEnumerable<long> source) => source.Average());
            s_averageInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector) => source.Average(selector));
            s_averageNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source) => source.Average());
            s_averageNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector) => source.Average(selector));
            s_averageNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source) => source.Average());
            s_averageNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector) => source.Average(selector));
            s_averageNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source) => source.Average());
            s_averageNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector) => source.Average(selector));
            s_averageNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source) => source.Average());
            s_averageNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector) => source.Average(selector));
            s_averageNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source) => source.Average());
            s_averageNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector) => source.Average(selector));
            s_averageSingle = ReflectionInfo.Method((IEnumerable<float> source) => source.Average());
            s_averageSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector) => source.Average(selector));
            s_bottom = ReflectionInfo.Method((IEnumerable<object> source, SortDefinition<object> sortBy, Func<object, object> selector) => source.Bottom(sortBy, selector));
            s_bottomN = ReflectionInfo.Method((IEnumerable<object> source, SortDefinition<object> sortBy, Func<object, object> selector, int n) => source.BottomN(sortBy, selector, n));
            s_bottomNWithComputedN = ReflectionInfo.Method((IEnumerable<object> source, SortDefinition<object> sortBy, Func<object, object> selector, object key, Func<object, int> n) => source.BottomN(sortBy, selector, key, n));
            s_cast = ReflectionInfo.Method((IEnumerable source) => source.Cast<object>());
            s_concat = ReflectionInfo.Method((IEnumerable<object> first, IEnumerable<object> second) => first.Concat(second));
            s_contains = ReflectionInfo.Method((IEnumerable<object> source, object value) => source.Contains(value));
            s_containsWithComparer = ReflectionInfo.Method((IEnumerable<object> source, object value, IEqualityComparer<object> comparer) => source.Contains(value, comparer));
            s_count = ReflectionInfo.Method((IEnumerable<object> source) => source.Count());
            s_countWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.Count(predicate));
            s_defaultIfEmpty = ReflectionInfo.Method((IEnumerable<object> source) => source.DefaultIfEmpty());
            s_defaultIfEmptyWithDefaultValue = ReflectionInfo.Method((IEnumerable<object> source, object defaultValue) => source.DefaultIfEmpty(defaultValue));
            s_distinct = ReflectionInfo.Method((IEnumerable<object> source) => source.Distinct());
            s_elementAt = ReflectionInfo.Method((IEnumerable<object> source, int index) => source.ElementAt(index));
            s_elementAtOrDefault = ReflectionInfo.Method((IEnumerable<object> source, int index) => source.ElementAtOrDefault(index));
            s_except = ReflectionInfo.Method((IEnumerable<object> first, IEnumerable<object> second) => first.Except(second));
            s_first = ReflectionInfo.Method((IEnumerable<object> source) => source.First());
            s_firstN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, int n) => source.FirstN(selector, n));
            s_firstNWithComputedN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, object key, Func<object, int> n) => source.FirstN(selector, key, n));
            s_firstOrDefault = ReflectionInfo.Method((IEnumerable<object> source) => source.FirstOrDefault());
            s_firstOrDefaultWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.FirstOrDefault(predicate));
            s_firstWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.First(predicate));
            s_groupByWithKeySelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> keySelector) => source.GroupBy(keySelector));
            s_groupByWithKeySelectorAndElementSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> keySelector, Func<object, object> elementSelector) => source.GroupBy(keySelector, elementSelector));
            s_groupByWithKeySelectorAndResultSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> keySelector, Func<object, object, object> resultSelector) => source.GroupBy(keySelector, resultSelector));
            s_groupByWithKeySelectorElementSelectorAndResultSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> keySelector, Func<object, object> elementSelector, Func<object, IEnumerable<object>, object> resultSelector) => source.GroupBy(keySelector, elementSelector, resultSelector));
            s_groupJoin = ReflectionInfo.Method((IEnumerable<object> outer, IEnumerable<object> inner, Func<object, object> outerKeySelector, Func<object, object> innerKeySelector, Func<object, IEnumerable<object>, object> resultSelector) => outer.GroupJoin(inner, outerKeySelector, innerKeySelector, resultSelector));
            s_intersect = ReflectionInfo.Method((IEnumerable<object> first, IEnumerable<object> second) => first.Intersect(second));
            s_join = ReflectionInfo.Method((IEnumerable<object> outer, IEnumerable<object> inner, Func<object, object> outerKeySelector, Func<object, object> innerKeySelector, Func<object, object, object> resultSelector) => outer.Join(inner, outerKeySelector, innerKeySelector, resultSelector));
            s_last = ReflectionInfo.Method((IEnumerable<object> source) => source.Last());
            s_lastN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, int n) => source.LastN(selector, n));
            s_lastNWithComputedN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, object key, Func<object, int> n) => source.LastN(selector, key, n));
            s_lastOrDefault = ReflectionInfo.Method((IEnumerable<object> source) => source.LastOrDefault());
            s_lastOrDefaultWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.LastOrDefault(predicate));
            s_lastWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.Last(predicate));
            s_longCount = ReflectionInfo.Method((IEnumerable<object> source) => source.LongCount());
            s_longCountWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.LongCount(predicate));
            s_max = ReflectionInfo.Method((IEnumerable<object> source) => source.Max());
            s_maxDecimal = ReflectionInfo.Method((IEnumerable<decimal> source) => source.Max());
            s_maxDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector) => source.Max(selector));
            s_maxDouble = ReflectionInfo.Method((IEnumerable<double> source) => source.Max());
            s_maxDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector) => source.Max(selector));
            s_maxInt32 = ReflectionInfo.Method((IEnumerable<int> source) => source.Max());
            s_maxInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector) => source.Max(selector));
            s_maxInt64 = ReflectionInfo.Method((IEnumerable<long> source) => source.Max());
            s_maxInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector) => source.Max(selector));
            s_maxN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, int n) => source.MaxN(selector, n));
            s_maxNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source) => source.Max());
            s_maxNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector) => source.Max(selector));
            s_maxNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source) => source.Max());
            s_maxNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector) => source.Max(selector));
            s_maxNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source) => source.Max());
            s_maxNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector) => source.Max(selector));
            s_maxNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source) => source.Max());
            s_maxNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector) => source.Max(selector));
            s_maxNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source) => source.Max());
            s_maxNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector) => source.Max(selector));
            s_maxNWithComputedN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, object key, Func<object, int> n) => source.MaxN(selector, key, n));
            s_maxSingle = ReflectionInfo.Method((IEnumerable<float> source) => source.Max());
            s_maxSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector) => source.Max(selector));
            s_maxWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector) => source.Max(selector));
            s_min = ReflectionInfo.Method((IEnumerable<object> source) => source.Min());
            s_minDecimal = ReflectionInfo.Method((IEnumerable<decimal> source) => source.Min());
            s_minDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector) => source.Min(selector));
            s_minDouble = ReflectionInfo.Method((IEnumerable<double> source) => source.Min());
            s_minDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector) => source.Min(selector));
            s_minN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, int n) => source.MinN(selector, n));
            s_minInt32 = ReflectionInfo.Method((IEnumerable<int> source) => source.Min());
            s_minInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector) => source.Min(selector));
            s_minInt64 = ReflectionInfo.Method((IEnumerable<long> source) => source.Min());
            s_minInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector) => source.Min(selector));
            s_minNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source) => source.Min());
            s_minNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector) => source.Min(selector));
            s_minNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source) => source.Min());
            s_minNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector) => source.Min(selector));
            s_minNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source) => source.Min());
            s_minNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector) => source.Min(selector));
            s_minNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source) => source.Min());
            s_minNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector) => source.Min(selector));
            s_minNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source) => source.Min());
            s_minNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector) => source.Min(selector));
            s_minNWithComputedN = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector, object key, Func<object, int> n) => source.MinN(selector, key, n));
            s_minSingle = ReflectionInfo.Method((IEnumerable<float> source) => source.Min());
            s_minSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector) => source.Min(selector));
            s_minWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector) => source.Min(selector));
            s_ofType = ReflectionInfo.Method((IEnumerable source) => source.OfType<object>());
            s_orderBy = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> keySelector) => source.OrderBy(keySelector));
            s_orderByDescending = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> keySelector) => source.OrderByDescending(keySelector));
            s_prepend = ReflectionInfo.Method((IEnumerable<object> source, object element) => source.Prepend(element));
            s_range = ReflectionInfo.Method((int start, int count) => Enumerable.Range(start, count));
            s_repeat = ReflectionInfo.Method((object element, int count) => Enumerable.Repeat(element, count));
            s_reverse = ReflectionInfo.Method((IEnumerable<object> source) => source.Reverse());
            s_reverseWithArray = GetReverseWithArrayMethodInfo(); // support users running net10 even though we don't target net10 yet
            s_select = ReflectionInfo.Method((IEnumerable<object> source, Func<object, object> selector) => source.Select(selector));
            s_selectManyWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, IEnumerable<object>> selector) => source.SelectMany(selector));
            s_selectManyWithCollectionSelectorAndResultSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, IEnumerable<object>> collectionSelector, Func<object, object, object> resultSelector) => source.SelectMany(collectionSelector, resultSelector));
            s_selectManyWithCollectionSelectorTakingIndexAndResultSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int, IEnumerable<object>> collectionSelector, Func<object, object, object> resultSelector) => source.SelectMany(collectionSelector, resultSelector));
            s_selectManyWithSelectorTakingIndex = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int, IEnumerable<object>> selector) => source.SelectMany(selector));
            s_selectWithSelectorTakingIndex = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int, object> selector) => source.Select(selector));
            s_sequenceEqual = ReflectionInfo.Method((IEnumerable<object> first, IEnumerable<object> second) => first.SequenceEqual(second));
            s_sequenceEqualWithComparer = ReflectionInfo.Method((IEnumerable<object> first, IEnumerable<object> second, IEqualityComparer<object> comparer) => first.SequenceEqual(second, comparer));
            s_single = ReflectionInfo.Method((IEnumerable<object> source) => source.Single());
            s_singleOrDefault = ReflectionInfo.Method((IEnumerable<object> source) => source.SingleOrDefault());
            s_singleOrDefaultWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.SingleOrDefault(predicate));
            s_singleWithPredicate = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.Single(predicate));
            s_skip = ReflectionInfo.Method((IEnumerable<object> source, int count) => source.Skip(count));
            s_skipWhile = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.SkipWhile(predicate));
            s_skipWhileWithPredicateTakingIndex = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int, bool> predicate) => source.SkipWhile(predicate));
            s_sumDecimal = ReflectionInfo.Method((IEnumerable<decimal> source) => source.Sum());
            s_sumDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal> selector) => source.Sum(selector));
            s_sumDouble = ReflectionInfo.Method((IEnumerable<double> source) => source.Sum());
            s_sumDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double> selector) => source.Sum(selector));
            s_sumInt32 = ReflectionInfo.Method((IEnumerable<int> source) => source.Sum());
            s_sumInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int> selector) => source.Sum(selector));
            s_sumInt64 = ReflectionInfo.Method((IEnumerable<long> source) => source.Sum());
            s_sumInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long> selector) => source.Sum(selector));
            s_sumNullableDecimal = ReflectionInfo.Method((IEnumerable<decimal?> source) => source.Sum());
            s_sumNullableDecimalWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, decimal?> selector) => source.Sum(selector));
            s_sumNullableDouble = ReflectionInfo.Method((IEnumerable<double?> source) => source.Sum());
            s_sumNullableDoubleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, double?> selector) => source.Sum(selector));
            s_sumNullableInt32 = ReflectionInfo.Method((IEnumerable<int?> source) => source.Sum());
            s_sumNullableInt32WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int?> selector) => source.Sum(selector));
            s_sumNullableInt64 = ReflectionInfo.Method((IEnumerable<long?> source) => source.Sum());
            s_sumNullableInt64WithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, long?> selector) => source.Sum(selector));
            s_sumNullableSingle = ReflectionInfo.Method((IEnumerable<float?> source) => source.Sum());
            s_sumNullableSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float?> selector) => source.Sum(selector));
            s_sumSingle = ReflectionInfo.Method((IEnumerable<float> source) => source.Sum());
            s_sumSingleWithSelector = ReflectionInfo.Method((IEnumerable<object> source, Func<object, float> selector) => source.Sum(selector));
            s_take = ReflectionInfo.Method((IEnumerable<object> source, int count) => source.Take(count));
#if NET6_0_OR_GREATER
            s_takeLast = ReflectionInfo.Method((IEnumerable<object> source, int count) => source.TakeLast(count));
#endif
            s_takeWhile = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.TakeWhile(predicate));
            s_takeWhileWithPredicateTakingIndex = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int, bool> predicate) => source.TakeWhile(predicate));
            s_thenBy = ReflectionInfo.Method((IOrderedEnumerable<object> source, Func<object, object> keySelector) => source.ThenBy(keySelector));
            s_thenByDescending = ReflectionInfo.Method((IOrderedEnumerable<object> source, Func<object, object> keySelector) => source.ThenByDescending(keySelector));
            s_toArray = ReflectionInfo.Method((IEnumerable<object> source) => source.ToArray());
            s_toList = ReflectionInfo.Method((IEnumerable<object> source) => source.ToList());
            s_top = ReflectionInfo.Method((IEnumerable<object> source, SortDefinition<object> sortBy, Func<object, object> selector) => source.Top(sortBy, selector));
            s_topN = ReflectionInfo.Method((IEnumerable<object> source, SortDefinition<object> sortBy, Func<object, object> selector, int n) => source.TopN(sortBy, selector, n));
            s_topNWithComputedN = ReflectionInfo.Method((IEnumerable<object> source, SortDefinition<object> sortBy, Func<object, object> selector, object key, Func<object, int> n) => source.TopN(sortBy, selector, key, n));
            s_union = ReflectionInfo.Method((IEnumerable<object> first, IEnumerable<object> second) => first.Union(second));
            s_where = ReflectionInfo.Method((IEnumerable<object> source, Func<object, bool> predicate) => source.Where(predicate));
            s_whereWithPredicateTakingIndex = ReflectionInfo.Method((IEnumerable<object> source, Func<object, int, bool> predicate) => source.Where(predicate));
            s_zip = ReflectionInfo.Method((IEnumerable<object> first, IEnumerable<object> second, Func<object, object, object> resultSelector) => first.Zip(second, resultSelector));

            // initialize sets of methods after methods
            s_pickOverloads = MethodInfoSet.Create(
            [
                s_bottom,
                s_bottomN,
                s_bottomNWithComputedN,
                s_firstN,
                s_firstNWithComputedN,
                s_lastN,
                s_lastNWithComputedN,
                s_maxN,
                s_maxNWithComputedN,
                s_minN,
                s_minNWithComputedN,
                s_top,
                s_topN,
                s_topNWithComputedN
            ]);

            s_pickOverloadsThatCanOnlyBeUsedAsGroupByAccumulators = MethodInfoSet.Create(
            [
                s_bottom,
                s_bottomN,
                s_bottomNWithComputedN,
                s_firstNWithComputedN,
                s_lastNWithComputedN,
                s_maxNWithComputedN,
                s_minNWithComputedN,
                s_top,
                s_topN,
                s_topNWithComputedN
            ]);

            s_pickWithComputedNOverloads = MethodInfoSet.Create(
            [
                s_bottomNWithComputedN,
                s_firstNWithComputedN,
                s_lastNWithComputedN,
                s_maxNWithComputedN,
                s_minNWithComputedN,
                s_topNWithComputedN
            ]);

            s_pickWithNOverloads = MethodInfoSet.Create(
            [
                s_bottomN,
                s_firstN,
                s_lastN,
                s_maxN,
                s_minN,
                s_topN
            ]);

            s_pickWithSortByOverloads = MethodInfoSet.Create(
            [
                s_bottom,
                s_bottomN,
                s_bottomNWithComputedN,
                s_top,
                s_topN,
                s_topNWithComputedN
            ]);

            s_reverseOverloads = MethodInfoSet.Create(
            [
                s_reverse,
                s_reverseWithArray
            ]);
        }

        public static MethodInfo AggregateWithFunc => s_aggregateWithFunc;
        public static MethodInfo AggregateWithSeedAndFunc => s_aggregateWithSeedAndFunc;
        public static MethodInfo AggregateWithSeedFuncAndResultSelector => s_aggregateWithSeedFuncAndResultSelector;
        public static MethodInfo All => s_all;
        public static MethodInfo AllWithPredicate => s_allWithPredicate;
        public static MethodInfo Any => s_any;
        public static MethodInfo AnyWithPredicate => s_anyWithPredicate;
        public static MethodInfo Append => s_append;
        public static MethodInfo AverageDecimal => s_averageDecimal;
        public static MethodInfo AverageDecimalWithSelector => s_averageDecimalWithSelector;
        public static MethodInfo AverageDouble => s_averageDouble;
        public static MethodInfo AverageDoubleWithSelector => s_averageDoubleWithSelector;
        public static MethodInfo AverageInt32 => s_averageInt32;
        public static MethodInfo AverageInt32WithSelector => s_averageInt32WithSelector;
        public static MethodInfo AverageInt64 => s_averageInt64;
        public static MethodInfo AverageInt64WithSelector => s_averageInt64WithSelector;
        public static MethodInfo AverageNullableDecimal => s_averageNullableDecimal;
        public static MethodInfo AverageNullableDecimalWithSelector => s_averageNullableDecimalWithSelector;
        public static MethodInfo AverageNullableDouble => s_averageNullableDouble;
        public static MethodInfo AverageNullableDoubleWithSelector => s_averageNullableDoubleWithSelector;
        public static MethodInfo AverageNullableInt32 => s_averageNullableInt32;
        public static MethodInfo AverageNullableInt32WithSelector => s_averageNullableInt32WithSelector;
        public static MethodInfo AverageNullableInt64 => s_averageNullableInt64;
        public static MethodInfo AverageNullableInt64WithSelector => s_averageNullableInt64WithSelector;
        public static MethodInfo AverageNullableSingle => s_averageNullableSingle;
        public static MethodInfo AverageNullableSingleWithSelector => s_averageNullableSingleWithSelector;
        public static MethodInfo AverageSingle => s_averageSingle;
        public static MethodInfo AverageSingleWithSelector => s_averageSingleWithSelector;
        public static MethodInfo Bottom => s_bottom;
        public static MethodInfo BottomN => s_bottomN;
        public static MethodInfo BottomNWithComputedN => s_bottomNWithComputedN;
        public static MethodInfo Cast => s_cast;
        public static MethodInfo Concat => s_concat;
        public static MethodInfo Contains => s_contains;
        public static MethodInfo ContainsWithComparer => s_containsWithComparer;
        public static MethodInfo Count => s_count;
        public static MethodInfo CountWithPredicate => s_countWithPredicate;
        public static MethodInfo DefaultIfEmpty => s_defaultIfEmpty;
        public static MethodInfo DefaultIfEmptyWithDefaultValue => s_defaultIfEmptyWithDefaultValue;
        public static MethodInfo Distinct => s_distinct;
        public static MethodInfo ElementAt => s_elementAt;
        public static MethodInfo ElementAtOrDefault => s_elementAtOrDefault;
        public static MethodInfo Except => s_except;
        public static MethodInfo First => s_first;
        public static MethodInfo FirstN => s_firstN;
        public static MethodInfo FirstNWithComputedN => s_firstNWithComputedN;
        public static MethodInfo FirstOrDefault => s_firstOrDefault;
        public static MethodInfo FirstOrDefaultWithPredicate => s_firstOrDefaultWithPredicate;
        public static MethodInfo FirstWithPredicate => s_firstWithPredicate;
        public static MethodInfo GroupByWithKeySelector => s_groupByWithKeySelector;
        public static MethodInfo GroupByWithKeySelectorAndElementSelector => s_groupByWithKeySelectorAndElementSelector;
        public static MethodInfo GroupByWithKeySelectorAndResultSelector => s_groupByWithKeySelectorAndResultSelector;
        public static MethodInfo GroupByWithKeySelectorElementSelectorAndResultSelector => s_groupByWithKeySelectorElementSelectorAndResultSelector;
        public static MethodInfo GroupJoin => s_groupJoin;
        public static MethodInfo Intersect => s_intersect;
        public static MethodInfo Join => s_join;
        public static MethodInfo Last => s_last;
        public static MethodInfo LastN => s_lastN;
        public static MethodInfo LastNWithComputedN => s_lastNWithComputedN;
        public static MethodInfo LastOrDefault => s_lastOrDefault;
        public static MethodInfo LastOrDefaultWithPredicate => s_lastOrDefaultWithPredicate;
        public static MethodInfo LastWithPredicate => s_lastWithPredicate;
        public static MethodInfo LongCount => s_longCount;
        public static MethodInfo LongCountWithPredicate => s_longCountWithPredicate;
        public static MethodInfo Max => s_max;
        public static MethodInfo MaxDecimal => s_maxDecimal;
        public static MethodInfo MaxDecimalWithSelector => s_maxDecimalWithSelector;
        public static MethodInfo MaxDouble => s_maxDouble;
        public static MethodInfo MaxDoubleWithSelector => s_maxDoubleWithSelector;
        public static MethodInfo MaxInt32 => s_maxInt32;
        public static MethodInfo MaxInt32WithSelector => s_maxInt32WithSelector;
        public static MethodInfo MaxInt64 => s_maxInt64;
        public static MethodInfo MaxInt64WithSelector => s_maxInt64WithSelector;
        public static MethodInfo MaxN => s_maxN;
        public static MethodInfo MaxNullableDecimal => s_maxNullableDecimal;
        public static MethodInfo MaxNullableDecimalWithSelector => s_maxNullableDecimalWithSelector;
        public static MethodInfo MaxNullableDouble => s_maxNullableDouble;
        public static MethodInfo MaxNullableDoubleWithSelector => s_maxNullableDoubleWithSelector;
        public static MethodInfo MaxNullableInt32 => s_maxNullableInt32;
        public static MethodInfo MaxNullableInt32WithSelector => s_maxNullableInt32WithSelector;
        public static MethodInfo MaxNullableInt64 => s_maxNullableInt64;
        public static MethodInfo MaxNullableInt64WithSelector => s_maxNullableInt64WithSelector;
        public static MethodInfo MaxNullableSingle => s_maxNullableSingle;
        public static MethodInfo MaxNullableSingleWithSelector => s_maxNullableSingleWithSelector;
        public static MethodInfo MaxNWithComputedN => s_maxNWithComputedN;
        public static MethodInfo MaxSingle => s_maxSingle;
        public static MethodInfo MaxSingleWithSelector => s_maxSingleWithSelector;
        public static MethodInfo MaxWithSelector => s_maxWithSelector;
        public static MethodInfo Min => s_min;
        public static MethodInfo MinDecimal => s_minDecimal;
        public static MethodInfo MinDecimalWithSelector => s_minDecimalWithSelector;
        public static MethodInfo MinDouble => s_minDouble;
        public static MethodInfo MinDoubleWithSelector => s_minDoubleWithSelector;
        public static MethodInfo MinInt32 => s_minInt32;
        public static MethodInfo MinInt32WithSelector => s_minInt32WithSelector;
        public static MethodInfo MinInt64 => s_minInt64;
        public static MethodInfo MinInt64WithSelector => s_minInt64WithSelector;
        public static MethodInfo MinN => s_minN;
        public static MethodInfo MinNullableDecimal => s_minNullableDecimal;
        public static MethodInfo MinNullableDecimalWithSelector => s_minNullableDecimalWithSelector;
        public static MethodInfo MinNullableDouble => s_minNullableDouble;
        public static MethodInfo MinNullableDoubleWithSelector => s_minNullableDoubleWithSelector;
        public static MethodInfo MinNullableInt32 => s_minNullableInt32;
        public static MethodInfo MinNullableInt32WithSelector => s_minNullableInt32WithSelector;
        public static MethodInfo MinNullableInt64 => s_minNullableInt64;
        public static MethodInfo MinNullableInt64WithSelector => s_minNullableInt64WithSelector;
        public static MethodInfo MinNullableSingle => s_minNullableSingle;
        public static MethodInfo MinNullableSingleWithSelector => s_minNullableSingleWithSelector;
        public static MethodInfo MinNWithComputedN => s_minNWithComputedN;
        public static MethodInfo MinSingle => s_minSingle;
        public static MethodInfo MinSingleWithSelector => s_minSingleWithSelector;
        public static MethodInfo MinWithSelector => s_minWithSelector;
        public static MethodInfo OfType => s_ofType;
        public static MethodInfo OrderBy => s_orderBy;
        public static MethodInfo OrderByDescending => s_orderByDescending;
        public static MethodInfo Prepend => s_prepend;
        public static MethodInfo Range => s_range;
        public static MethodInfo Repeat => s_repeat;
        public static MethodInfo Reverse => s_reverse;
        public static MethodInfo ReverseWithArray => s_reverseWithArray;
        public static MethodInfo Select => s_select;
        public static MethodInfo SelectManyWithSelector => s_selectManyWithSelector;
        public static MethodInfo SelectManyWithCollectionSelectorAndResultSelector => s_selectManyWithCollectionSelectorAndResultSelector;
        public static MethodInfo SelectManyWithCollectionSelectorTakingIndexAndResultSelector => s_selectManyWithCollectionSelectorTakingIndexAndResultSelector; // TODO CSHARP-5978: not yet supported in nested expressions
        public static MethodInfo SelectManyWithSelectorTakingIndex => s_selectManyWithSelectorTakingIndex;
        public static MethodInfo SelectWithSelectorTakingIndex => s_selectWithSelectorTakingIndex;
        public static MethodInfo SequenceEqual => s_sequenceEqual;
        public static MethodInfo SequenceEqualWithComparer => s_sequenceEqualWithComparer;
        public static MethodInfo Single => s_single;
        public static MethodInfo SingleOrDefault => s_singleOrDefault;
        public static MethodInfo SingleOrDefaultWithPredicate => s_singleOrDefaultWithPredicate;
        public static MethodInfo SingleWithPredicate => s_singleWithPredicate;
        public static MethodInfo Skip => s_skip;
        public static MethodInfo SkipWhile => s_skipWhile;
        public static MethodInfo SkipWhileWithPredicateTakingIndex => s_skipWhileWithPredicateTakingIndex;
        public static MethodInfo SumDecimal => s_sumDecimal;
        public static MethodInfo SumDecimalWithSelector => s_sumDecimalWithSelector;
        public static MethodInfo SumDouble => s_sumDouble;
        public static MethodInfo SumDoubleWithSelector => s_sumDoubleWithSelector;
        public static MethodInfo SumInt32 => s_sumInt32;
        public static MethodInfo SumInt32WithSelector => s_sumInt32WithSelector;
        public static MethodInfo SumInt64 => s_sumInt64;
        public static MethodInfo SumInt64WithSelector => s_sumInt64WithSelector;
        public static MethodInfo SumNullableDecimal => s_sumNullableDecimal;
        public static MethodInfo SumNullableDecimalWithSelector => s_sumNullableDecimalWithSelector;
        public static MethodInfo SumNullableDouble => s_sumNullableDouble;
        public static MethodInfo SumNullableDoubleWithSelector => s_sumNullableDoubleWithSelector;
        public static MethodInfo SumNullableInt32 => s_sumNullableInt32;
        public static MethodInfo SumNullableInt32WithSelector => s_sumNullableInt32WithSelector;
        public static MethodInfo SumNullableInt64 => s_sumNullableInt64;
        public static MethodInfo SumNullableInt64WithSelector => s_sumNullableInt64WithSelector;
        public static MethodInfo SumNullableSingle => s_sumNullableSingle;
        public static MethodInfo SumNullableSingleWithSelector => s_sumNullableSingleWithSelector;
        public static MethodInfo SumSingle => s_sumSingle;
        public static MethodInfo SumSingleWithSelector => s_sumSingleWithSelector;
        public static MethodInfo Take => s_take;
        public static MethodInfo TakeLast => s_takeLast;
        public static MethodInfo TakeWhile => s_takeWhile;
        public static MethodInfo TakeWhileWithPredicateTakingIndex => s_takeWhileWithPredicateTakingIndex;
        public static MethodInfo ThenBy => s_thenBy;
        public static MethodInfo ThenByDescending => s_thenByDescending;
        public static MethodInfo ToArray => s_toArray;
        public static MethodInfo ToList => s_toList;
        public static MethodInfo Top => s_top;
        public static MethodInfo TopN => s_topN;
        public static MethodInfo TopNWithComputedN => s_topNWithComputedN;
        public static MethodInfo Union => s_union;
        public static MethodInfo Where => s_where;
        public static MethodInfo WhereWithPredicateTakingIndex => s_whereWithPredicateTakingIndex;
        public static MethodInfo Zip => s_zip;

        public static IReadOnlyMethodInfoSet PickOverloads => s_pickOverloads;
        public static IReadOnlyMethodInfoSet PickOverloadsThatCanOnlyBeUsedAsGroupByAccumulators => s_pickOverloadsThatCanOnlyBeUsedAsGroupByAccumulators;
        public static IReadOnlyMethodInfoSet PickWithComputedNOverloads => s_pickWithComputedNOverloads;
        public static IReadOnlyMethodInfoSet PickWithNOverloads => s_pickWithNOverloads;
        public static IReadOnlyMethodInfoSet PickWithSortByOverloads => s_pickWithSortByOverloads;
        public static IReadOnlyMethodInfoSet ReverseOverloads => s_reverseOverloads;

        public static bool IsContainsMethod(MethodInfo method)
        {
            var parameters = method.GetParameters();
            if (method.Name == "Contains" && method.ReturnType == typeof(bool))
            {
                if (method.IsStatic)
                {
                    return parameters.Length == 2 && parameters[0].ParameterType.ImplementsIEnumerableOf(parameters[1].ParameterType);
                }

                return parameters.Length == 1 && method.DeclaringType.ImplementsIEnumerableOf(parameters[0].ParameterType);
            }

            return false;
        }

        public static bool IsContainsMethod(MethodCallExpression methodCallExpression, out Expression sourceExpression, out Expression valueExpression)
        {
            var method = methodCallExpression.Method;
            if (IsContainsMethod(method))
            {
                var arguments = methodCallExpression.Arguments;
                sourceExpression = method.IsStatic ? arguments[0] : methodCallExpression.Object;
                valueExpression = method.IsStatic ? arguments[1] : arguments[0];
                return true;
            }

            sourceExpression = null;
            valueExpression = null;
            return false;
        }

        public static bool IsToArrayMethod(MethodCallExpression methodCallExpression, out Expression sourceExpression)
        {
            var method = methodCallExpression.Method;
            var parameters = method.GetParameters();
            var arguments = methodCallExpression.Arguments;

            if (method.Name == "ToArray")
            {
                var returnType = method.ReturnType;
                if (returnType.IsArray)
                {
                    var returnItemType = returnType.GetElementType();

                    sourceExpression = method switch
                    {
                        _ when method.IsStatic && parameters.Length == 1 => arguments[0],
                        _ when !method.IsStatic && parameters.Length == 0 => methodCallExpression.Object,
                        _ => null
                    };
                    if (sourceExpression != null)
                    {
                        var sourceType = sourceExpression.Type;
                        if (sourceType.ImplementsIEnumerable(out var sourceItemType) &&
                            sourceItemType == returnItemType)
                        {
                            return true;
                        }
                    }
                }
            }

            sourceExpression = null;
            return false;
        }

        public static MethodInfo MakeSelect(Type sourceType, Type resultType)
        {
            return s_select.MakeGenericMethod(sourceType, resultType);
        }

        public static MethodInfo MakeWhere(Type tsource)
        {
            return s_where.MakeGenericMethod(tsource);
        }

        private static MethodInfo GetReverseWithArrayMethodInfo()
        {
            // returns null on target frameworks that don't have this method
            return
                typeof(Enumerable)
                .GetMethods()
                .SingleOrDefault(m =>
                    m.IsPublic &&
                    m.IsStatic &&
                    m.Name == "Reverse" &&
                    m.IsGenericMethodDefinition &&
                    m.GetGenericArguments() is var genericArguments &&
                    genericArguments.Length == 1 &&
                    genericArguments[0] is var tsource &&
                    m.ReturnType == typeof(IEnumerable<>).MakeGenericType(tsource) &&
                    m.GetParameters() is var parameters &&
                    parameters.Length == 1 &&
                    parameters[0] is var sourceParameter &&
                    sourceParameter.ParameterType == tsource.MakeArrayType());
        }
    }
}
