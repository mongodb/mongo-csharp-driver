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
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection
{
    internal static class QueryableMethod
    {
        private static readonly MethodInfo s_aggregateWithFunc;
        private static readonly MethodInfo s_aggregateWithSeedAndFunc;
        private static readonly MethodInfo s_aggregateWithSeedFuncAndResultSelector;
        private static readonly MethodInfo s_all;
        private static readonly MethodInfo s_allWithPredicate;
        private static readonly MethodInfo s_any;
        private static readonly MethodInfo s_anyWithPredicate;
        private static readonly MethodInfo s_append;
        private static readonly MethodInfo s_asQueryable;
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
        private static readonly MethodInfo s_cast;
        private static readonly MethodInfo s_concat;
        private static readonly MethodInfo s_contains;
        private static readonly MethodInfo s_count;
        private static readonly MethodInfo s_countWithPredicate;
        private static readonly MethodInfo s_defaultIfEmpty;
        private static readonly MethodInfo s_defaultIfEmptyWithDefaultValue;
        private static readonly MethodInfo s_distinct;
        private static readonly MethodInfo s_elementAt;
        private static readonly MethodInfo s_elementAtOrDefault;
        private static readonly MethodInfo s_except;
        private static readonly MethodInfo s_first;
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
        private static readonly MethodInfo s_leftJoin;
        private static readonly MethodInfo s_last;
        private static readonly MethodInfo s_lastOrDefault;
        private static readonly MethodInfo s_lastOrDefaultWithPredicate;
        private static readonly MethodInfo s_lastWithPredicate;
        private static readonly MethodInfo s_longCount;
        private static readonly MethodInfo s_longCountWithPredicate;
        private static readonly MethodInfo s_max;
        private static readonly MethodInfo s_maxWithSelector;
        private static readonly MethodInfo s_min;
        private static readonly MethodInfo s_minWithSelector;
        private static readonly MethodInfo s_ofType;
        private static readonly MethodInfo s_orderBy;
        private static readonly MethodInfo s_orderByDescending;
        private static readonly MethodInfo s_prepend;
        private static readonly MethodInfo s_reverse;
        private static readonly MethodInfo s_select;
        private static readonly MethodInfo s_selectManyWithSelector;
        private static readonly MethodInfo s_selectManyWithCollectionSelectorAndResultSelector;
        private static readonly MethodInfo s_selectManyWithCollectionSelectorTakingIndexAndResultSelector;
        private static readonly MethodInfo s_selectManyWithSelectorTakingIndex;
        private static readonly MethodInfo s_selectWithSelectorTakingIndex;
        private static readonly MethodInfo s_sequenceEqual;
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
        private static readonly MethodInfo s_union;
        private static readonly MethodInfo s_where;
        private static readonly MethodInfo s_whereWithPredicateTakingIndex;
        private static readonly MethodInfo s_zip;

        private static readonly IReadOnlyMethodInfoSet s_averageOverloads;
        private static readonly IReadOnlyMethodInfoSet s_averageWithSelectorOverloads;
        private static readonly IReadOnlyMethodInfoSet s_countOverloads;
        private static readonly IReadOnlyMethodInfoSet s_firstOverloads;
        private static readonly IReadOnlyMethodInfoSet s_firstWithPredicateOverloads;
        private static readonly IReadOnlyMethodInfoSet s_groupByOverloads;
        private static readonly IReadOnlyMethodInfoSet s_groupByWithElementSelectorOverloads;
        private static readonly IReadOnlyMethodInfoSet s_groupByWithResultSelectorOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lastOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lastWithPredicateOverloads;
        private static readonly IReadOnlyMethodInfoSet s_longCountOverloads;
        private static readonly IReadOnlyMethodInfoSet s_maxOverloads;
        private static readonly IReadOnlyMethodInfoSet s_minOverloads;
        private static readonly IReadOnlyMethodInfoSet s_selectManyOverloads;
        private static readonly IReadOnlyMethodInfoSet s_singleOverloads;
        private static readonly IReadOnlyMethodInfoSet s_singleOrDefaultOverloads;
        private static readonly IReadOnlyMethodInfoSet s_singleWithPredicateOverloads;
        private static readonly IReadOnlyMethodInfoSet s_sumOverloads;
        private static readonly IReadOnlyMethodInfoSet s_sumWithSelectorOverloads;

        static QueryableMethod()
        {
            // initialize methods before sets of methods
            s_aggregateWithFunc = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object, object>> func) => source.Aggregate(func));
            s_aggregateWithSeedAndFunc = ReflectionInfo.Method((IQueryable<object> source, object seed, Expression<Func<object, object, object>> func) => source.Aggregate(seed, func));
            s_aggregateWithSeedFuncAndResultSelector = ReflectionInfo.Method((IQueryable<object> source, object seed, Expression<Func<object, object, object>> func, Expression<Func<object, object>> selector) => source.Aggregate(seed, func, selector));
            s_all = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.All(predicate));
            s_allWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.All(predicate));
            s_any = ReflectionInfo.Method((IQueryable<object> source) => source.Any());
            s_anyWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.Any(predicate));
            s_append = ReflectionInfo.Method((IQueryable<object> source, object element) => source.Append(element));
            s_asQueryable = ReflectionInfo.Method((IEnumerable<object> source) => source.AsQueryable());
            s_averageDecimal = ReflectionInfo.Method((IQueryable<decimal> source) => source.Average());
            s_averageDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector) => source.Average(selector));
            s_averageDouble = ReflectionInfo.Method((IQueryable<double> source) => source.Average());
            s_averageDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector) => source.Average(selector));
            s_averageInt32 = ReflectionInfo.Method((IQueryable<int> source) => source.Average());
            s_averageInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector) => source.Average(selector));
            s_averageInt64 = ReflectionInfo.Method((IQueryable<long> source) => source.Average());
            s_averageInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector) => source.Average(selector));
            s_averageNullableDecimal = ReflectionInfo.Method((IQueryable<decimal?> source) => source.Average());
            s_averageNullableDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector) => source.Average(selector));
            s_averageNullableDouble = ReflectionInfo.Method((IQueryable<double?> source) => source.Average());
            s_averageNullableDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector) => source.Average(selector));
            s_averageNullableInt32 = ReflectionInfo.Method((IQueryable<int?> source) => source.Average());
            s_averageNullableInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector) => source.Average(selector));
            s_averageNullableInt64 = ReflectionInfo.Method((IQueryable<long?> source) => source.Average());
            s_averageNullableInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector) => source.Average(selector));
            s_averageNullableSingle = ReflectionInfo.Method((IQueryable<float?> source) => source.Average());
            s_averageNullableSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector) => source.Average(selector));
            s_averageSingle = ReflectionInfo.Method((IQueryable<float> source) => source.Average());
            s_averageSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector) => source.Average(selector));
            s_cast = ReflectionInfo.Method((IQueryable<object> source) => source.Cast<object>());
            s_concat = ReflectionInfo.Method((IQueryable<object> source1, IEnumerable<object> source2) => source1.Concat(source2));
            s_contains = ReflectionInfo.Method((IQueryable<object> source, object item) => source.Contains(item));
            s_count = ReflectionInfo.Method((IQueryable<object> source) => source.Count());
            s_countWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.Count(predicate));
            s_defaultIfEmpty = ReflectionInfo.Method((IQueryable<object> source) => source.DefaultIfEmpty());
            s_defaultIfEmptyWithDefaultValue = ReflectionInfo.Method((IQueryable<object> source, object defaultValue) => source.DefaultIfEmpty(defaultValue));
            s_distinct = ReflectionInfo.Method((IQueryable<object> source) => source.Distinct());
            s_elementAt = ReflectionInfo.Method((IQueryable<object> source, int index) => source.ElementAt(index));
            s_elementAtOrDefault = ReflectionInfo.Method((IQueryable<object> source, int index) => source.ElementAtOrDefault(index));
            s_except = ReflectionInfo.Method((IQueryable<object> source1, IEnumerable<object> source2) => source1.Except(source2));
            s_first = ReflectionInfo.Method((IQueryable<object> source) => source.First());
            s_firstOrDefault = ReflectionInfo.Method((IQueryable<object> source) => source.FirstOrDefault());
            s_firstOrDefaultWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.FirstOrDefault(predicate));
            s_firstWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.First(predicate));
            s_groupByWithKeySelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> keySelector) => source.GroupBy(keySelector));
            s_groupByWithKeySelectorAndElementSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> keySelector, Expression<Func<object, object>> elementSelector) => source.GroupBy(keySelector, elementSelector));
            s_groupByWithKeySelectorAndResultSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> keySelector, Expression<Func<object, IEnumerable<object>, object>> resultSelector) => source.GroupBy(keySelector, resultSelector));
            s_groupByWithKeySelectorElementSelectorAndResultSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> keySelector, Expression<Func<object, object>> elementSelector, Expression<Func<object, IEnumerable<object>, object>> resultSelector) => source.GroupBy(keySelector, elementSelector, resultSelector));
            s_groupJoin = ReflectionInfo.Method((IQueryable<object> outer, IEnumerable<object> inner, Expression<Func<object, object>> outerKeySelector, Expression<Func<object, object>> innerKeySelector, Expression<Func<object, IEnumerable<object>, object>> resultSelector) => outer.GroupJoin(inner, outerKeySelector, innerKeySelector, resultSelector));
            s_intersect = ReflectionInfo.Method((IQueryable<object> source1, IEnumerable<object> source2) => source1.Intersect(source2));
            s_join = ReflectionInfo.Method((IQueryable<object> outer, IEnumerable<object> inner, Expression<Func<object, object>> outerKeySelector, Expression<Func<object, object>> innerKeySelector, Expression<Func<object, object, object>> resultSelector) => outer.Join(inner, outerKeySelector, innerKeySelector, resultSelector));
            s_leftJoin = typeof(Queryable).GetMethods()
                .FirstOrDefault(m => m.Name == "LeftJoin" && m.GetParameters().Length == 5);
            s_last = ReflectionInfo.Method((IQueryable<object> source) => source.Last());
            s_lastOrDefault = ReflectionInfo.Method((IQueryable<object> source) => source.LastOrDefault());
            s_lastOrDefaultWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.LastOrDefault(predicate));
            s_lastWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.Last(predicate));
            s_longCount = ReflectionInfo.Method((IQueryable<object> source) => source.LongCount());
            s_longCountWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.LongCount(predicate));
            s_max = ReflectionInfo.Method((IQueryable<object> source) => source.Max());
            s_maxWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> selector) => source.Max(selector));
            s_min = ReflectionInfo.Method((IQueryable<object> source) => source.Min());
            s_minWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> selector) => source.Min(selector));
            s_ofType = ReflectionInfo.Method((IQueryable source) => source.OfType<object>());
            s_orderBy = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> keySelector) => source.OrderBy(keySelector));
            s_orderByDescending = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> keySelector) => source.OrderByDescending(keySelector));
            s_prepend = ReflectionInfo.Method((IQueryable<object> source, object element) => source.Prepend(element));
            s_reverse = ReflectionInfo.Method((IQueryable<object> source) => source.Reverse());
            s_select = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> selector) => source.Select(selector));
            s_selectManyWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, IEnumerable<object>>> selector) => source.SelectMany(selector));
            s_selectManyWithCollectionSelectorAndResultSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, IEnumerable<object>>> collectionSelector, Expression<Func<object, object, object>> resultSelector) => source.SelectMany(collectionSelector, resultSelector));
            s_selectManyWithCollectionSelectorTakingIndexAndResultSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int, IEnumerable<object>>> collectionSelector, Expression<Func<object, object, object>> resultSelector) => source.SelectMany(collectionSelector, resultSelector));
            s_selectManyWithSelectorTakingIndex = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int, IEnumerable<object>>> selector) => source.SelectMany(selector));
            s_selectWithSelectorTakingIndex = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int, object>> selector) => source.Select(selector));
            s_sequenceEqual = ReflectionInfo.Method((IQueryable<object> source1, IEnumerable<object> source2) => source1.SequenceEqual(source2));
            s_single = ReflectionInfo.Method((IQueryable<object> source) => source.Single());
            s_singleOrDefault = ReflectionInfo.Method((IQueryable<object> source) => source.SingleOrDefault());
            s_singleOrDefaultWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.SingleOrDefault(predicate));
            s_singleWithPredicate = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.Single(predicate));
            s_skip = ReflectionInfo.Method((IQueryable<object> source, int count) => Queryable.Skip(source, count));
            s_skipWhile = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => Queryable.SkipWhile(source, predicate));
            s_skipWhileWithPredicateTakingIndex = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int, bool>> predicate) => Queryable.SkipWhile(source, predicate));
            s_sumDecimal = ReflectionInfo.Method((IQueryable<decimal> source) => source.Sum());
            s_sumDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector) => source.Sum(selector));
            s_sumDouble = ReflectionInfo.Method((IQueryable<double> source) => source.Sum());
            s_sumDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector) => source.Sum(selector));
            s_sumInt32 = ReflectionInfo.Method((IQueryable<int> source) => source.Sum());
            s_sumInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector) => source.Sum(selector));
            s_sumInt64 = ReflectionInfo.Method((IQueryable<long> source) => source.Sum());
            s_sumInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector) => source.Sum(selector));
            s_sumNullableDecimal = ReflectionInfo.Method((IQueryable<decimal?> source) => source.Sum());
            s_sumNullableDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector) => source.Sum(selector));
            s_sumNullableDouble = ReflectionInfo.Method((IQueryable<double?> source) => source.Sum());
            s_sumNullableDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector) => source.Sum(selector));
            s_sumNullableInt32 = ReflectionInfo.Method((IQueryable<int?> source) => source.Sum());
            s_sumNullableInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector) => source.Sum(selector));
            s_sumNullableInt64 = ReflectionInfo.Method((IQueryable<long?> source) => source.Sum());
            s_sumNullableInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector) => source.Sum(selector));
            s_sumNullableSingle = ReflectionInfo.Method((IQueryable<float?> source) => source.Sum());
            s_sumNullableSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector) => source.Sum(selector));
            s_sumSingle = ReflectionInfo.Method((IQueryable<float> source) => source.Sum());
            s_sumSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector) => source.Sum(selector));
            s_take = ReflectionInfo.Method((IQueryable<object> source, int count) => Queryable.Take(source, count));
#if NET6_0_OR_GREATER
            s_takeLast = ReflectionInfo.Method((IQueryable<object> source, int count) => Queryable.TakeLast(source, count));
#endif
            s_takeWhile = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => Queryable.TakeWhile(source, predicate));
            s_takeWhileWithPredicateTakingIndex = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int, bool>> predicate) => Queryable.TakeWhile(source, predicate));
            s_thenBy = ReflectionInfo.Method((IOrderedQueryable<object> source, Expression<Func<object, object>> keySelector) => source.ThenBy(keySelector));
            s_thenByDescending = ReflectionInfo.Method((IOrderedQueryable<object> source, Expression<Func<object, object>> keySelector) => source.ThenByDescending(keySelector));
            s_union = ReflectionInfo.Method((IQueryable<object> source1, IEnumerable<object> source2) => source1.Union(source2));
            s_where = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate) => source.Where(predicate));
            s_whereWithPredicateTakingIndex = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int, bool>> predicate) => source.Where(predicate));
            s_zip = ReflectionInfo.Method((IQueryable<object> source1, IEnumerable<object> source2, Expression<Func<object, object, object>> resultSelector) => source1.Zip(source2, resultSelector));

            // initialize sets of methods after methods
            s_averageOverloads = MethodInfoSet.Create(
            [
                s_averageDecimal,
                s_averageDecimalWithSelector,
                s_averageDouble,
                s_averageDoubleWithSelector,
                s_averageInt32,
                s_averageInt32WithSelector,
                s_averageInt64,
                s_averageInt64WithSelector,
                s_averageNullableDecimal,
                s_averageNullableDecimalWithSelector,
                s_averageNullableDouble,
                s_averageNullableDoubleWithSelector,
                s_averageNullableInt32,
                s_averageNullableInt32WithSelector,
                s_averageNullableInt64,
                s_averageNullableInt64WithSelector,
                s_averageNullableSingle,
                s_averageNullableSingleWithSelector,
                s_averageSingle,
                s_averageSingleWithSelector
            ]);

            s_averageWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_averageDecimalWithSelector,
                s_averageDoubleWithSelector,
                s_averageInt32WithSelector,
                s_averageInt64WithSelector,
                s_averageNullableDecimalWithSelector,
                s_averageNullableDoubleWithSelector,
                s_averageNullableInt32WithSelector,
                s_averageNullableInt64WithSelector,
                s_averageNullableSingleWithSelector,
                s_averageSingleWithSelector
            ]);

            s_countOverloads = MethodInfoSet.Create(
            [
                s_count,
                s_countWithPredicate
            ]);

            s_firstOverloads = MethodInfoSet.Create(
            [
                s_first,
                s_firstOrDefault,
                s_firstOrDefaultWithPredicate,
                s_firstWithPredicate
            ]);

            s_firstWithPredicateOverloads = MethodInfoSet.Create(
            [
                s_firstOrDefaultWithPredicate,
                s_firstWithPredicate
            ]);

            s_groupByOverloads = MethodInfoSet.Create(
            [
                s_groupByWithKeySelector,
                s_groupByWithKeySelectorAndElementSelector,
                s_groupByWithKeySelectorAndResultSelector,
                s_groupByWithKeySelectorElementSelectorAndResultSelector
            ]);

            s_groupByWithElementSelectorOverloads = MethodInfoSet.Create(
            [
                s_groupByWithKeySelectorAndElementSelector,
                s_groupByWithKeySelectorElementSelectorAndResultSelector
            ]);

            s_groupByWithResultSelectorOverloads = MethodInfoSet.Create(
            [
                s_groupByWithKeySelectorAndResultSelector,
                s_groupByWithKeySelectorElementSelectorAndResultSelector
            ]);

            s_lastOverloads = MethodInfoSet.Create(
            [
                s_last,
                s_lastOrDefault,
                s_lastOrDefaultWithPredicate,
                s_lastWithPredicate
            ]);

            s_lastWithPredicateOverloads = MethodInfoSet.Create(
            [
                s_lastOrDefaultWithPredicate,
                s_lastWithPredicate
            ]);

            s_longCountOverloads = MethodInfoSet.Create(
            [
                s_longCount,
                s_longCountWithPredicate
            ]);

            s_maxOverloads = MethodInfoSet.Create(
            [
                s_max,
                s_maxWithSelector
            ]);

            s_minOverloads = MethodInfoSet.Create(
            [
                s_min,
                s_minWithSelector
            ]);

            s_selectManyOverloads = MethodInfoSet.Create(
            [
                s_selectManyWithSelector,
                s_selectManyWithCollectionSelectorAndResultSelector
            ]);

            s_singleOverloads = MethodInfoSet.Create(
            [
                s_single,
                s_singleOrDefault,
                s_singleOrDefaultWithPredicate,
                s_singleWithPredicate
            ]);

            s_singleOrDefaultOverloads = MethodInfoSet.Create(
            [
                s_singleOrDefault,
                s_singleOrDefaultWithPredicate
            ]);

            s_singleWithPredicateOverloads = MethodInfoSet.Create(
            [
                s_singleOrDefaultWithPredicate,
                s_singleWithPredicate
            ]);

            s_sumOverloads = MethodInfoSet.Create(
            [
                s_sumDecimal,
                s_sumDecimalWithSelector,
                s_sumDouble,
                s_sumDoubleWithSelector,
                s_sumInt32,
                s_sumInt32WithSelector,
                s_sumInt64,
                s_sumInt64WithSelector,
                s_sumNullableDecimal,
                s_sumNullableDecimalWithSelector,
                s_sumNullableDouble,
                s_sumNullableDoubleWithSelector,
                s_sumNullableInt32,
                s_sumNullableInt32WithSelector,
                s_sumNullableInt64,
                s_sumNullableInt64WithSelector,
                s_sumNullableSingle,
                s_sumNullableSingleWithSelector,
                s_sumSingle,
                s_sumSingleWithSelector
            ]);

            s_sumWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_sumDecimalWithSelector,
                s_sumDoubleWithSelector,
                s_sumInt32WithSelector,
                s_sumInt64WithSelector,
                s_sumNullableDecimalWithSelector,
                s_sumNullableDoubleWithSelector,
                s_sumNullableInt32WithSelector,
                s_sumNullableInt64WithSelector,
                s_sumNullableSingleWithSelector,
                s_sumSingleWithSelector,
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
        public static MethodInfo AsQueryable => s_asQueryable;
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
        public static MethodInfo Cast => s_cast;
        public static MethodInfo Concat => s_concat;
        public static MethodInfo Contains => s_contains;
        public static MethodInfo Count => s_count;
        public static MethodInfo CountWithPredicate => s_countWithPredicate;
        public static MethodInfo DefaultIfEmpty => s_defaultIfEmpty;
        public static MethodInfo DefaultIfEmptyWithDefaultValue => s_defaultIfEmptyWithDefaultValue;
        public static MethodInfo Distinct => s_distinct;
        public static MethodInfo ElementAt => s_elementAt;
        public static MethodInfo ElementAtOrDefault => s_elementAtOrDefault;
        public static MethodInfo Except => s_except;
        public static MethodInfo First => s_first;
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
        public static MethodInfo LeftJoin => s_leftJoin;
        public static MethodInfo Last => s_last;
        public static MethodInfo LastOrDefault => s_lastOrDefault;
        public static MethodInfo LastOrDefaultWithPredicate => s_lastOrDefaultWithPredicate;
        public static MethodInfo LastWithPredicate => s_lastWithPredicate;
        public static MethodInfo LongCount => s_longCount;
        public static MethodInfo LongCountWithPredicate => s_longCountWithPredicate;
        public static MethodInfo Max => s_max;
        public static MethodInfo MaxWithSelector => s_maxWithSelector;
        public static MethodInfo Min => s_min;
        public static MethodInfo MinWithSelector => s_minWithSelector;
        public static MethodInfo OfType => s_ofType;
        public static MethodInfo OrderBy => s_orderBy;
        public static MethodInfo OrderByDescending => s_orderByDescending;
        public static MethodInfo Prepend => s_prepend;
        public static MethodInfo Reverse => s_reverse;
        public static MethodInfo Select => s_select;
        public static MethodInfo SelectManyWithSelector => s_selectManyWithSelector;
        public static MethodInfo SelectManyWithCollectionSelectorAndResultSelector => s_selectManyWithCollectionSelectorAndResultSelector;
        public static MethodInfo SelectManyWithCollectionSelectorTakingIndexAndResultSelector => s_selectManyWithCollectionSelectorTakingIndexAndResultSelector; // TODO CSHARP-5978: not yet supported in nested expressions
        public static MethodInfo SelectManyWithSelectorTakingIndex => s_selectManyWithSelectorTakingIndex;
        public static MethodInfo SelectWithSelectorTakingIndex => s_selectWithSelectorTakingIndex;
        public static MethodInfo SequenceEqual => s_sequenceEqual;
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
        public static MethodInfo Union => s_union;
        public static MethodInfo Where => s_where;
        public static MethodInfo WhereWithPredicateTakingIndex => s_whereWithPredicateTakingIndex;
        public static MethodInfo Zip => s_zip;

        public static IReadOnlyMethodInfoSet AverageOverloads => s_averageOverloads;
        public static IReadOnlyMethodInfoSet AverageWithSelectorOverloads => s_averageWithSelectorOverloads;
        public static IReadOnlyMethodInfoSet CountOverloads => s_countOverloads;
        public static IReadOnlyMethodInfoSet FirstOverloads => s_firstOverloads;
        public static IReadOnlyMethodInfoSet FirstWithPredicateOverloads => s_firstWithPredicateOverloads;
        public static IReadOnlyMethodInfoSet GroupByOverloads => s_groupByOverloads;
        public static IReadOnlyMethodInfoSet GroupByWithElementSelectorOverloads => s_groupByWithElementSelectorOverloads;
        public static IReadOnlyMethodInfoSet GroupByWithResultSelectorOverloads => s_groupByWithResultSelectorOverloads;
        public static IReadOnlyMethodInfoSet LastOverloads => s_lastOverloads;
        public static IReadOnlyMethodInfoSet LastWithPredicateOverloads => s_lastWithPredicateOverloads;
        public static IReadOnlyMethodInfoSet LongCountOverloads => s_longCountOverloads;
        public static IReadOnlyMethodInfoSet MaxOverloads => s_maxOverloads;
        public static IReadOnlyMethodInfoSet MinOverloads => s_minOverloads;
        public static IReadOnlyMethodInfoSet SelectManyOverloads => s_selectManyOverloads;
        public static IReadOnlyMethodInfoSet SingleOverloads => s_singleOverloads;
        public static IReadOnlyMethodInfoSet SingleOrDefaultOverloads => s_singleOrDefaultOverloads;
        public static IReadOnlyMethodInfoSet SingleWithPredicateOverloads => s_singleWithPredicateOverloads;
        public static IReadOnlyMethodInfoSet SumOverloads => s_sumOverloads;
        public static IReadOnlyMethodInfoSet SumWithSelectorOverloads => s_sumWithSelectorOverloads;

        public static MethodInfo MakeSelect(Type tsource, Type tresult)
        {
            return s_select.MakeGenericMethod(tsource, tresult);
        }

        public static MethodInfo MakeWhere(Type tsource)
        {
            return s_where.MakeGenericMethod(tsource);
        }
    }
}
