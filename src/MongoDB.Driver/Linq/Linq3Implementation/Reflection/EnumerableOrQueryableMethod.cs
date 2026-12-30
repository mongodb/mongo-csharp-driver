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

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection;

internal static class EnumerableOrQueryableMethod
{
    // methods (in this file matching Enumerable and Queryable methods are treated as if they were one method)
    private static readonly IReadOnlyMethodInfoSet s_aggregateWithFunc;
    private static readonly IReadOnlyMethodInfoSet s_aggregateWithSeedAndFunc;
    private static readonly IReadOnlyMethodInfoSet s_aggregateWithSeedFuncAndResultSelector;
    private static readonly IReadOnlyMethodInfoSet s_all;
    private static readonly IReadOnlyMethodInfoSet s_any;
    private static readonly IReadOnlyMethodInfoSet s_anyWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_append;
    private static readonly IReadOnlyMethodInfoSet s_concat;
    private static readonly IReadOnlyMethodInfoSet s_count;
    private static readonly IReadOnlyMethodInfoSet s_countWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_defaultIfEmpty;
    private static readonly IReadOnlyMethodInfoSet s_defaultIfEmptyWithDefaultValue;
    private static readonly IReadOnlyMethodInfoSet s_distinct;
    private static readonly IReadOnlyMethodInfoSet s_elementAt;
    private static readonly IReadOnlyMethodInfoSet s_elementAtOrDefault;
    private static readonly IReadOnlyMethodInfoSet s_except;
    private static readonly IReadOnlyMethodInfoSet s_first;
    private static readonly IReadOnlyMethodInfoSet s_firstOrDefault;
    private static readonly IReadOnlyMethodInfoSet s_firstWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_firstOrDefaultWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_groupByWithKeySelector;
    private static readonly IReadOnlyMethodInfoSet s_groupByWithKeySelectorAndElementSelector;
    private static readonly IReadOnlyMethodInfoSet s_groupByWithKeySelectorAndResultSelector;
    private static readonly IReadOnlyMethodInfoSet s_groupByWithKeySelectorElementSelectorAndResultSelector;
    private static readonly IReadOnlyMethodInfoSet s_intersect;
    private static readonly IReadOnlyMethodInfoSet s_last;
    private static readonly IReadOnlyMethodInfoSet s_lastOrDefault;
    private static readonly IReadOnlyMethodInfoSet s_lastWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_lastOrDefaultWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_longCount;
    private static readonly IReadOnlyMethodInfoSet s_longCountWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_ofType;
    private static readonly IReadOnlyMethodInfoSet s_orderBy;
    private static readonly IReadOnlyMethodInfoSet s_orderByDescending;
    private static readonly IReadOnlyMethodInfoSet s_prepend;
    private static readonly IReadOnlyMethodInfoSet s_reverse;
    private static readonly IReadOnlyMethodInfoSet s_select;
    private static readonly IReadOnlyMethodInfoSet s_selectManyWithCollectionSelectorAndResultSelector;
    private static readonly IReadOnlyMethodInfoSet s_selectManyWithSelector;
    private static readonly IReadOnlyMethodInfoSet s_selectManyWithSelectorTakingIndex;
    private static readonly IReadOnlyMethodInfoSet s_selectWithSelectorTakingIndex;
    private static readonly IReadOnlyMethodInfoSet s_single;
    private static readonly IReadOnlyMethodInfoSet s_singleOrDefault;
    private static readonly IReadOnlyMethodInfoSet s_singleWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_singleOrDefaultWithPredicate;
    private static readonly IReadOnlyMethodInfoSet s_skip;
    private static readonly IReadOnlyMethodInfoSet s_skipWhile;
    private static readonly IReadOnlyMethodInfoSet s_skipWhileWithPredicateTakingIndex;
    private static readonly IReadOnlyMethodInfoSet s_take;
    private static readonly IReadOnlyMethodInfoSet s_takeWhile;
    private static readonly IReadOnlyMethodInfoSet s_takeWhileWithPredicateTakingIndex;
    private static readonly IReadOnlyMethodInfoSet s_thenBy;
    private static readonly IReadOnlyMethodInfoSet s_thenByDescending;
    private static readonly IReadOnlyMethodInfoSet s_union;
    private static readonly IReadOnlyMethodInfoSet s_where;
    private static readonly IReadOnlyMethodInfoSet s_whereWithPredicateTakingIndex;
    private static readonly IReadOnlyMethodInfoSet s_zip;

    private static readonly IReadOnlyMethodInfoSet s_aggregateOverloads;
    private static readonly IReadOnlyMethodInfoSet s_aggregateWithSeedOverloads;
    private static readonly IReadOnlyMethodInfoSet s_appendOrPrepend;
    private static readonly IReadOnlyMethodInfoSet s_averageOverloads;
    private static readonly IReadOnlyMethodInfoSet s_averageWithSelectorOverloads;
    private static readonly IReadOnlyMethodInfoSet s_countOverloads;
    private static readonly IReadOnlyMethodInfoSet s_countWithPredicateOverloads;
    private static readonly IReadOnlyMethodInfoSet s_defaultIfEmptyOverloads;
    private static readonly IReadOnlyMethodInfoSet s_elementAtOverloads;
    private static readonly IReadOnlyMethodInfoSet s_firstOrLastWithPredicateOverloads;
    private static readonly IReadOnlyMethodInfoSet s_firstOrLastOrSingleOverloads;
    private static readonly IReadOnlyMethodInfoSet s_firstOrLastOrSingleWithPredicateOverloads;
    private static readonly IReadOnlyMethodInfoSet s_firstOverloads;
    private static readonly IReadOnlyMethodInfoSet s_firstOrDefaultOverloads;
    private static readonly IReadOnlyMethodInfoSet s_firstOrLastOverloads;
    private static readonly IReadOnlyMethodInfoSet s_firstWithPredicateOverloads;
    private static readonly IReadOnlyMethodInfoSet s_groupByOverloads;
    private static readonly IReadOnlyMethodInfoSet s_lastOverloads;
    private static readonly IReadOnlyMethodInfoSet s_lastOrDefaultOverloads;
    private static readonly IReadOnlyMethodInfoSet s_lastWithPredicateOverloads;
    private static readonly IReadOnlyMethodInfoSet s_maxOrMinOverloads;
    private static readonly IReadOnlyMethodInfoSet s_maxOrMinWithSelectorOverloads;
    private static readonly IReadOnlyMethodInfoSet s_maxOverloads;
    private static readonly IReadOnlyMethodInfoSet s_maxWithSelectorOverloads;
    private static readonly IReadOnlyMethodInfoSet s_minOverloads;
    private static readonly IReadOnlyMethodInfoSet s_minWithSelectorOverloads;
    private static readonly IReadOnlyMethodInfoSet s_orderByOrThenByOverloads;
    private static readonly IReadOnlyMethodInfoSet s_orderByOverloads;
    private static readonly IReadOnlyMethodInfoSet s_reverseOverloads;
    private static readonly IReadOnlyMethodInfoSet s_selectManyOverloads;
    private static readonly IReadOnlyMethodInfoSet s_singleOverloads;
    private static readonly IReadOnlyMethodInfoSet s_singleWithPredicateOverloads;
    private static readonly IReadOnlyMethodInfoSet s_skipOrTakeOverloads;
    private static readonly IReadOnlyMethodInfoSet s_skipOverloads;
    private static readonly IReadOnlyMethodInfoSet s_skipWhileOrTakeWhile;
    private static readonly IReadOnlyMethodInfoSet s_skipWhileWithPredicateTakingIndexOrTakeWhileWithPredicateTakingIndex;
    private static readonly IReadOnlyMethodInfoSet s_sumOverloads;
    private static readonly IReadOnlyMethodInfoSet s_sumWithSelectorOverloads;
    private static readonly IReadOnlyMethodInfoSet s_takeLastOverloads;
    private static readonly IReadOnlyMethodInfoSet s_takeOverloads;
    private static readonly IReadOnlyMethodInfoSet s_thenByOverloads;

    static EnumerableOrQueryableMethod()
    {
        // initialize methods before sets of methods (in this file matching Enumerable and Queryable methods are treated as if they were one method)
        s_aggregateWithFunc = MethodInfoSet.Create(
        [
            EnumerableMethod.AggregateWithFunc,
            QueryableMethod.AggregateWithFunc
        ]);

        s_aggregateWithSeedAndFunc = MethodInfoSet.Create(
        [
            EnumerableMethod.AggregateWithSeedAndFunc,
            QueryableMethod.AggregateWithSeedAndFunc
        ]);

        s_aggregateWithSeedFuncAndResultSelector = MethodInfoSet.Create(
        [
            EnumerableMethod.AggregateWithSeedFuncAndResultSelector,
            QueryableMethod.AggregateWithSeedFuncAndResultSelector
        ]);

        s_all = MethodInfoSet.Create(
        [
            EnumerableMethod.All,
            QueryableMethod.All
        ]);

        s_any = MethodInfoSet.Create(
        [
            EnumerableMethod.Any,
            QueryableMethod.Any,
        ]);

        s_anyWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.AnyWithPredicate,
            QueryableMethod.AnyWithPredicate
        ]);

        s_append = MethodInfoSet.Create(
        [
            EnumerableMethod.Append,
            QueryableMethod.Append
        ]);

        s_concat = MethodInfoSet.Create(
        [
            EnumerableMethod.Concat,
            QueryableMethod.Concat
        ]);

        s_count = MethodInfoSet.Create(
        [
            EnumerableMethod.Count,
            QueryableMethod.Count
        ]);

        s_countWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.CountWithPredicate,
            QueryableMethod.CountWithPredicate
        ]);

        s_defaultIfEmpty = MethodInfoSet.Create(
        [
            EnumerableMethod.DefaultIfEmpty,
            QueryableMethod.DefaultIfEmpty
        ]);

        s_defaultIfEmptyWithDefaultValue = MethodInfoSet.Create(
        [
            EnumerableMethod.DefaultIfEmptyWithDefaultValue,
            QueryableMethod.DefaultIfEmptyWithDefaultValue,
        ]);

        s_distinct = MethodInfoSet.Create(
        [
            EnumerableMethod.Distinct,
            QueryableMethod.Distinct
        ]);

        s_elementAt = MethodInfoSet.Create(
        [
            EnumerableMethod.ElementAt,
            QueryableMethod.ElementAt
        ]);

        s_elementAtOrDefault = MethodInfoSet.Create(
        [
            EnumerableMethod.ElementAtOrDefault,
            QueryableMethod.ElementAtOrDefault
        ]);

        s_except = MethodInfoSet.Create(
        [
            EnumerableMethod.Except,
            QueryableMethod.Except
        ]);

        s_first = MethodInfoSet.Create(
        [
            EnumerableMethod.First,
            QueryableMethod.First
        ]);

        s_firstOrDefault = MethodInfoSet.Create(
        [
            EnumerableMethod.FirstOrDefault,
            QueryableMethod.FirstOrDefault
        ]);

        s_firstOrDefaultWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.FirstOrDefaultWithPredicate,
            QueryableMethod.FirstOrDefaultWithPredicate
        ]);

        s_firstWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.FirstWithPredicate,
            QueryableMethod.FirstWithPredicate
        ]);

        s_groupByWithKeySelector = MethodInfoSet.Create(
        [
            EnumerableMethod.GroupByWithKeySelector,
            QueryableMethod.GroupByWithKeySelector
        ]);

        s_groupByWithKeySelectorAndElementSelector = MethodInfoSet.Create(
        [
            EnumerableMethod.GroupByWithKeySelectorAndElementSelector,
            QueryableMethod.GroupByWithKeySelectorAndElementSelector
        ]);

        s_groupByWithKeySelectorAndResultSelector = MethodInfoSet.Create(
        [
            EnumerableMethod.GroupByWithKeySelectorAndResultSelector,
            QueryableMethod.GroupByWithKeySelectorAndResultSelector
        ]);

        s_groupByWithKeySelectorElementSelectorAndResultSelector = MethodInfoSet.Create(
        [
            EnumerableMethod.GroupByWithKeySelectorElementSelectorAndResultSelector,
            QueryableMethod.GroupByWithKeySelectorElementSelectorAndResultSelector
        ]);

        s_intersect = MethodInfoSet.Create(
        [
            EnumerableMethod.Intersect,
            QueryableMethod.Intersect
        ]);

        s_last = MethodInfoSet.Create(
        [
            EnumerableMethod.Last,
            QueryableMethod.Last
        ]);

        s_lastOrDefault = MethodInfoSet.Create(
        [
            EnumerableMethod.LastOrDefault,
            QueryableMethod.LastOrDefault
        ]);

        s_lastOrDefaultWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.LastOrDefaultWithPredicate,
            QueryableMethod.LastOrDefaultWithPredicate
        ]);

        s_lastWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.LastWithPredicate,
            QueryableMethod.LastWithPredicate
        ]);

        s_longCount = MethodInfoSet.Create(
        [
            EnumerableMethod.LongCount,
            QueryableMethod.LongCount
        ]);

        s_longCountWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.LongCountWithPredicate,
            QueryableMethod.LongCountWithPredicate
        ]);

        s_ofType = MethodInfoSet.Create(
        [
            EnumerableMethod.OfType,
            QueryableMethod.OfType
        ]);

        s_orderBy = MethodInfoSet.Create(
        [
            EnumerableMethod.OrderBy,
            QueryableMethod.OrderBy
        ]);

        s_orderByDescending = MethodInfoSet.Create(
        [
            EnumerableMethod.OrderByDescending,
            QueryableMethod.OrderByDescending
        ]);

        s_prepend = MethodInfoSet.Create(
        [
            EnumerableMethod.Prepend,
            QueryableMethod.Prepend
        ]);

        s_reverse = MethodInfoSet.Create(
        [
            EnumerableMethod.Reverse,
            QueryableMethod.Reverse
        ]);

        s_select = MethodInfoSet.Create(
        [
            EnumerableMethod.Select,
            QueryableMethod.Select
        ]);

        s_selectManyWithCollectionSelectorAndResultSelector = MethodInfoSet.Create(
        [
            EnumerableMethod.SelectManyWithCollectionSelectorAndResultSelector,
            QueryableMethod.SelectManyWithCollectionSelectorAndResultSelector
        ]);

        s_selectManyWithSelector = MethodInfoSet.Create(
        [
            EnumerableMethod.SelectManyWithSelector,
            QueryableMethod.SelectManyWithSelector
        ]);

        s_selectManyWithSelectorTakingIndex = MethodInfoSet.Create(
        [
            EnumerableMethod.SelectManyWithSelectorTakingIndex,
            QueryableMethod.SelectManyWithSelectorTakingIndex
        ]);

        s_selectWithSelectorTakingIndex = MethodInfoSet.Create(
        [
            EnumerableMethod.SelectWithSelectorTakingIndex,
            QueryableMethod.SelectWithSelectorTakingIndex
        ]);

        s_single = MethodInfoSet.Create(
        [
            EnumerableMethod.Single,
            QueryableMethod.Single
        ]);

        s_singleOrDefault = MethodInfoSet.Create(
        [
            EnumerableMethod.SingleOrDefault,
            QueryableMethod.SingleOrDefault
        ]);

        s_singleOrDefaultWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.SingleOrDefaultWithPredicate,
            QueryableMethod.SingleOrDefaultWithPredicate
        ]);

        s_singleWithPredicate = MethodInfoSet.Create(
        [
            EnumerableMethod.SingleWithPredicate,
            QueryableMethod.SingleWithPredicate
        ]);

        s_skip = MethodInfoSet.Create(
        [
            EnumerableMethod.Skip,
            QueryableMethod.Skip
        ]);

        s_skipWhile = MethodInfoSet.Create(
        [
            EnumerableMethod.SkipWhile,
            QueryableMethod.SkipWhile
        ]);

        s_skipWhileWithPredicateTakingIndex = MethodInfoSet.Create(
        [
            EnumerableMethod.SkipWhileWithPredicateTakingIndex,
            QueryableMethod.SkipWhileWithPredicateTakingIndex
        ]);

        s_take = MethodInfoSet.Create(
        [
            EnumerableMethod.Take,
            QueryableMethod.Take
        ]);

        s_takeWhile = MethodInfoSet.Create(
        [
            EnumerableMethod.TakeWhile,
            QueryableMethod.TakeWhile
        ]);

        s_takeWhileWithPredicateTakingIndex = MethodInfoSet.Create(
        [
            EnumerableMethod.TakeWhileWithPredicateTakingIndex,
            QueryableMethod.TakeWhileWithPredicateTakingIndex
        ]);

        s_thenBy = MethodInfoSet.Create(
        [
            EnumerableMethod.ThenBy,
            QueryableMethod.ThenBy
        ]);

        s_thenByDescending = MethodInfoSet.Create(
        [
            EnumerableMethod.ThenByDescending,
            QueryableMethod.ThenByDescending
        ]);

        s_union = MethodInfoSet.Create(
        [
            EnumerableMethod.Union,
            QueryableMethod.Union,
        ]);

        s_where = MethodInfoSet.Create(
        [
            EnumerableMethod.Where,
            QueryableMethod.Where,
        ]);

        s_whereWithPredicateTakingIndex = MethodInfoSet.Create(
        [
            EnumerableMethod.WhereWithPredicateTakingIndex,
            QueryableMethod.WhereWithPredicateTakingIndex
        ]);

        s_zip = MethodInfoSet.Create(
        [
            EnumerableMethod.Zip,
            QueryableMethod.Zip
        ]);

        // initialize sets of methods after methods
        s_aggregateOverloads = MethodInfoSet.Create(
        [
            s_aggregateWithFunc,
            s_aggregateWithSeedAndFunc,
            s_aggregateWithSeedFuncAndResultSelector
        ]);

        s_aggregateWithSeedOverloads = MethodInfoSet.Create(
        [
            s_aggregateWithSeedAndFunc,
            s_aggregateWithSeedFuncAndResultSelector
        ]);

        s_appendOrPrepend = MethodInfoSet.Create(
        [
            s_append,
            s_prepend
        ]);

        s_averageOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.AverageDecimal,
            EnumerableMethod.AverageDecimalWithSelector,
            EnumerableMethod.AverageDouble,
            EnumerableMethod.AverageDoubleWithSelector,
            EnumerableMethod.AverageInt32,
            EnumerableMethod.AverageInt32WithSelector,
            EnumerableMethod.AverageInt64,
            EnumerableMethod.AverageInt64WithSelector,
            EnumerableMethod.AverageNullableDecimal,
            EnumerableMethod.AverageNullableDecimalWithSelector,
            EnumerableMethod.AverageNullableDouble,
            EnumerableMethod.AverageNullableDoubleWithSelector,
            EnumerableMethod.AverageNullableInt32,
            EnumerableMethod.AverageNullableInt32WithSelector,
            EnumerableMethod.AverageNullableInt64,
            EnumerableMethod.AverageNullableInt64WithSelector,
            EnumerableMethod.AverageNullableSingle,
            EnumerableMethod.AverageNullableSingleWithSelector,
            EnumerableMethod.AverageSingle,
            EnumerableMethod.AverageSingleWithSelector,
            QueryableMethod.AverageDecimal,
            QueryableMethod.AverageDecimalWithSelector,
            QueryableMethod.AverageDouble,
            QueryableMethod.AverageDoubleWithSelector,
            QueryableMethod.AverageInt32,
            QueryableMethod.AverageInt32WithSelector,
            QueryableMethod.AverageInt64,
            QueryableMethod.AverageInt64WithSelector,
            QueryableMethod.AverageNullableDecimal,
            QueryableMethod.AverageNullableDecimalWithSelector,
            QueryableMethod.AverageNullableDouble,
            QueryableMethod.AverageNullableDoubleWithSelector,
            QueryableMethod.AverageNullableInt32,
            QueryableMethod.AverageNullableInt32WithSelector,
            QueryableMethod.AverageNullableInt64,
            QueryableMethod.AverageNullableInt64WithSelector,
            QueryableMethod.AverageNullableSingle,
            QueryableMethod.AverageNullableSingleWithSelector,
            QueryableMethod.AverageSingle,
            QueryableMethod.AverageSingleWithSelector
        ]);

        s_averageWithSelectorOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.AverageDecimalWithSelector,
            EnumerableMethod.AverageDoubleWithSelector,
            EnumerableMethod.AverageInt32WithSelector,
            EnumerableMethod.AverageInt64WithSelector,
            EnumerableMethod.AverageNullableDecimalWithSelector,
            EnumerableMethod.AverageNullableDoubleWithSelector,
            EnumerableMethod.AverageNullableInt32WithSelector,
            EnumerableMethod.AverageNullableInt64WithSelector,
            EnumerableMethod.AverageNullableSingleWithSelector,
            EnumerableMethod.AverageSingleWithSelector,
            QueryableMethod.AverageDecimalWithSelector,
            QueryableMethod.AverageDoubleWithSelector,
            QueryableMethod.AverageInt32WithSelector,
            QueryableMethod.AverageInt64WithSelector,
            QueryableMethod.AverageNullableDecimalWithSelector,
            QueryableMethod.AverageNullableDoubleWithSelector,
            QueryableMethod.AverageNullableInt32WithSelector,
            QueryableMethod.AverageNullableInt64WithSelector,
            QueryableMethod.AverageNullableSingleWithSelector,
            QueryableMethod.AverageSingleWithSelector,
        ]);

        s_countOverloads = MethodInfoSet.Create(
        [
            s_count,
            s_countWithPredicate,
            s_longCount, // it's conventiont to treat LongCount as if it was an overload of Count
            s_longCountWithPredicate
        ]);

        s_countWithPredicateOverloads = MethodInfoSet.Create(
        [
            s_countWithPredicate,
            s_longCountWithPredicate // it's conventiont to treat LongCount as if it was an overload of Count
        ]);

        s_defaultIfEmptyOverloads = MethodInfoSet.Create(
        [
            s_defaultIfEmpty,
            s_defaultIfEmptyWithDefaultValue
        ]);

        s_elementAtOverloads = MethodInfoSet.Create(
        [
            s_elementAt,
            s_elementAtOrDefault // it's conventiont to treat ElementAtOrDefault as if it was an overload of ElementAt
        ]);

        s_firstOverloads = MethodInfoSet.Create(
        [
            s_first,
            s_firstOrDefault, // it's convenient to treat FirstOrDefault as if it was an overload
            s_firstOrDefaultWithPredicate,
            s_firstWithPredicate
        ]);

        s_firstOrDefaultOverloads = MethodInfoSet.Create(
        [
            s_firstOrDefault,
            s_firstOrDefaultWithPredicate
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

        s_lastOverloads = MethodInfoSet.Create(
        [
            s_last,
            s_lastOrDefault, // it's convenient to treat LastOrDefault as if it was an overload
            s_lastOrDefaultWithPredicate,
            s_lastWithPredicate
        ]);

        s_lastOrDefaultOverloads = MethodInfoSet.Create(
        [
            s_lastOrDefault,
            s_lastOrDefaultWithPredicate
        ]);

        s_lastWithPredicateOverloads = MethodInfoSet.Create(
        [
            s_lastOrDefaultWithPredicate,
            s_lastWithPredicate
        ]);

        s_maxOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.Max,
            EnumerableMethod.MaxDecimal,
            EnumerableMethod.MaxDecimalWithSelector,
            EnumerableMethod.MaxDouble,
            EnumerableMethod.MaxDoubleWithSelector,
            EnumerableMethod.MaxInt32,
            EnumerableMethod.MaxInt32WithSelector,
            EnumerableMethod.MaxInt64,
            EnumerableMethod.MaxInt64WithSelector,
            EnumerableMethod.MaxNullableDecimal,
            EnumerableMethod.MaxNullableDecimalWithSelector,
            EnumerableMethod.MaxNullableDouble,
            EnumerableMethod.MaxNullableDoubleWithSelector,
            EnumerableMethod.MaxNullableInt32,
            EnumerableMethod.MaxNullableInt32WithSelector,
            EnumerableMethod.MaxNullableInt64,
            EnumerableMethod.MaxNullableInt64WithSelector,
            EnumerableMethod.MaxNullableSingle,
            EnumerableMethod.MaxNullableSingleWithSelector,
            EnumerableMethod.MaxSingle,
            EnumerableMethod.MaxSingleWithSelector,
            EnumerableMethod.MaxWithSelector,
            QueryableMethod.Max,
            QueryableMethod.MaxWithSelector,
        ]);

        s_maxWithSelectorOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.MaxDecimalWithSelector,
            EnumerableMethod.MaxDoubleWithSelector,
            EnumerableMethod.MaxInt32WithSelector,
            EnumerableMethod.MaxInt64WithSelector,
            EnumerableMethod.MaxNullableDecimalWithSelector,
            EnumerableMethod.MaxNullableDoubleWithSelector,
            EnumerableMethod.MaxNullableInt32WithSelector,
            EnumerableMethod.MaxNullableInt64WithSelector,
            EnumerableMethod.MaxNullableSingleWithSelector,
            EnumerableMethod.MaxSingleWithSelector,
            EnumerableMethod.MaxWithSelector,
            QueryableMethod.MaxWithSelector
        ]);

        s_minOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.Min,
            EnumerableMethod.MinDecimal,
            EnumerableMethod.MinDecimalWithSelector,
            EnumerableMethod.MinDouble,
            EnumerableMethod.MinDoubleWithSelector,
            EnumerableMethod.MinInt32,
            EnumerableMethod.MinInt32WithSelector,
            EnumerableMethod.MinInt64,
            EnumerableMethod.MinInt64WithSelector,
            EnumerableMethod.MinNullableDecimal,
            EnumerableMethod.MinNullableDecimalWithSelector,
            EnumerableMethod.MinNullableDouble,
            EnumerableMethod.MinNullableDoubleWithSelector,
            EnumerableMethod.MinNullableInt32,
            EnumerableMethod.MinNullableInt32WithSelector,
            EnumerableMethod.MinNullableInt64,
            EnumerableMethod.MinNullableInt64WithSelector,
            EnumerableMethod.MinNullableSingle,
            EnumerableMethod.MinNullableSingleWithSelector,
            EnumerableMethod.MinSingle,
            EnumerableMethod.MinSingleWithSelector,
            EnumerableMethod.MinWithSelector,
            QueryableMethod.Min,
            QueryableMethod.MinWithSelector,
        ]);

        s_minWithSelectorOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.MinDecimalWithSelector,
            EnumerableMethod.MinDoubleWithSelector,
            EnumerableMethod.MinInt32WithSelector,
            EnumerableMethod.MinInt64WithSelector,
            EnumerableMethod.MinNullableDecimalWithSelector,
            EnumerableMethod.MinNullableDoubleWithSelector,
            EnumerableMethod.MinNullableInt32WithSelector,
            EnumerableMethod.MinNullableInt64WithSelector,
            EnumerableMethod.MinNullableSingleWithSelector,
            EnumerableMethod.MinSingleWithSelector,
            EnumerableMethod.MinWithSelector,
            QueryableMethod.MinWithSelector
        ]);

        s_orderByOverloads = MethodInfoSet.Create(
        [
            s_orderBy,
            s_orderByDescending
        ]);

        s_reverseOverloads = MethodInfoSet.Create(
        [
            s_reverse,
            [EnumerableMethod.ReverseWithArray]
        ]);

        s_selectManyOverloads = MethodInfoSet.Create(
        [
            s_selectManyWithSelector,
            s_selectManyWithCollectionSelectorAndResultSelector
        ]);

        s_singleOverloads = MethodInfoSet.Create(
        [
            s_single,
            s_singleOrDefault, // it's convenient to treat SingleOrDefault as if it was an overload
            s_singleOrDefaultWithPredicate,
            s_singleWithPredicate
        ]);

        s_singleWithPredicateOverloads = MethodInfoSet.Create(
        [
            s_singleOrDefaultWithPredicate,
            s_singleWithPredicate
        ]);

        s_skipOverloads = MethodInfoSet.Create(
        [
            s_skip,
            s_skipWhile, // it's convenient to treat SkipWhile as if it was an overload
            s_skipWhileWithPredicateTakingIndex,
            [MongoQueryableMethod.SkipWithLong] // it's convenient to group our custom Skip method with the EnumerableOrQueryable Skip methods
        ]);

        s_skipWhileOrTakeWhile = MethodInfoSet.Create(
        [
            s_skipWhile,
            s_skipWhileWithPredicateTakingIndex,
            s_takeWhile,
            s_takeWhileWithPredicateTakingIndex
        ]);

        s_skipWhileWithPredicateTakingIndexOrTakeWhileWithPredicateTakingIndex = MethodInfoSet.Create(
        [
            s_skipWhileWithPredicateTakingIndex,
            s_takeWhileWithPredicateTakingIndex
        ]);

        s_sumOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.SumDecimal,
            EnumerableMethod.SumDecimalWithSelector,
            EnumerableMethod.SumDouble,
            EnumerableMethod.SumDoubleWithSelector,
            EnumerableMethod.SumInt32,
            EnumerableMethod.SumInt32WithSelector,
            EnumerableMethod.SumInt64,
            EnumerableMethod.SumInt64WithSelector,
            EnumerableMethod.SumNullableDecimal,
            EnumerableMethod.SumNullableDecimalWithSelector,
            EnumerableMethod.SumNullableDouble,
            EnumerableMethod.SumNullableDoubleWithSelector,
            EnumerableMethod.SumNullableInt32,
            EnumerableMethod.SumNullableInt32WithSelector,
            EnumerableMethod.SumNullableInt64,
            EnumerableMethod.SumNullableInt64WithSelector,
            EnumerableMethod.SumNullableSingle,
            EnumerableMethod.SumNullableSingleWithSelector,
            EnumerableMethod.SumSingle,
            EnumerableMethod.SumSingleWithSelector,
            QueryableMethod.SumDecimal,
            QueryableMethod.SumDecimalWithSelector,
            QueryableMethod.SumDouble,
            QueryableMethod.SumDoubleWithSelector,
            QueryableMethod.SumInt32,
            QueryableMethod.SumInt32WithSelector,
            QueryableMethod.SumInt64,
            QueryableMethod.SumInt64WithSelector,
            QueryableMethod.SumNullableDecimal,
            QueryableMethod.SumNullableDecimalWithSelector,
            QueryableMethod.SumNullableDouble,
            QueryableMethod.SumNullableDoubleWithSelector,
            QueryableMethod.SumNullableInt32,
            QueryableMethod.SumNullableInt32WithSelector,
            QueryableMethod.SumNullableInt64,
            QueryableMethod.SumNullableInt64WithSelector,
            QueryableMethod.SumNullableSingle,
            QueryableMethod.SumNullableSingleWithSelector,
            QueryableMethod.SumSingle,
            QueryableMethod.SumSingleWithSelector
        ]);

        s_sumWithSelectorOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.SumDecimalWithSelector,
            EnumerableMethod.SumDoubleWithSelector,
            EnumerableMethod.SumInt32WithSelector,
            EnumerableMethod.SumInt64WithSelector,
            EnumerableMethod.SumNullableDecimalWithSelector,
            EnumerableMethod.SumNullableDoubleWithSelector,
            EnumerableMethod.SumNullableInt32WithSelector,
            EnumerableMethod.SumNullableInt64WithSelector,
            EnumerableMethod.SumNullableSingleWithSelector,
            EnumerableMethod.SumSingleWithSelector,
            QueryableMethod.SumDecimalWithSelector,
            QueryableMethod.SumDoubleWithSelector,
            QueryableMethod.SumInt32WithSelector,
            QueryableMethod.SumInt64WithSelector,
            QueryableMethod.SumNullableDecimalWithSelector,
            QueryableMethod.SumNullableDoubleWithSelector,
            QueryableMethod.SumNullableInt32WithSelector,
            QueryableMethod.SumNullableInt64WithSelector,
            QueryableMethod.SumNullableSingleWithSelector,
            QueryableMethod.SumSingleWithSelector,
        ]);

        s_takeLastOverloads = MethodInfoSet.Create(
        [
            EnumerableMethod.TakeLast,
            QueryableMethod.TakeLast
        ]);

        s_takeOverloads = MethodInfoSet.Create(
        [
            s_take,
            s_takeWhile, // it's convenient to treat TakeWhile as if it was an overload of Take
            s_takeWhileWithPredicateTakingIndex,
            [MongoQueryableMethod.TakeWithLong] // it's convenient to group our custom Take method with the EnumerableOrQueryable Take methods
        ]);

        s_thenByOverloads = MethodInfoSet.Create(
        [
            s_thenBy,
            s_thenByDescending
        ]);

        // initialize sets that depend on other sets last
        s_firstOrLastOrSingleOverloads = MethodInfoSet.Create(
        [
            s_firstOverloads,
            s_lastOverloads,
            s_singleOverloads
        ]);

        s_firstOrLastOrSingleWithPredicateOverloads = MethodInfoSet.Create(
        [
            s_firstWithPredicateOverloads,
            s_lastWithPredicateOverloads,
            s_singleWithPredicateOverloads
        ]);

        s_firstOrLastOverloads = MethodInfoSet.Create(
        [
            s_firstOverloads,
            s_lastOverloads
        ]);

        s_firstOrLastWithPredicateOverloads = MethodInfoSet.Create(
        [
            s_firstWithPredicateOverloads,
            s_lastWithPredicateOverloads
        ]);

        s_maxOrMinOverloads = MethodInfoSet.Create(
        [
            s_maxOverloads,
            s_minOverloads
        ]);

        s_maxOrMinWithSelectorOverloads = MethodInfoSet.Create(
        [
            s_maxWithSelectorOverloads,
            s_minWithSelectorOverloads
        ]);

        s_orderByOrThenByOverloads = MethodInfoSet.Create(
        [
            s_orderByOverloads,
            s_thenByOverloads
        ]);

        s_skipOrTakeOverloads = MethodInfoSet.Create(
        [
            s_skipOverloads,
            s_takeOverloads,
            s_takeLastOverloads
        ]);
    }

    public static IReadOnlyMethodInfoSet AggregateWithFunc => s_aggregateWithFunc;
    public static IReadOnlyMethodInfoSet AggregateWithSeedAndFunc => s_aggregateWithSeedAndFunc;
    public static IReadOnlyMethodInfoSet AggregateWithSeedFuncAndResultSelector => s_aggregateWithSeedFuncAndResultSelector;
    public static IReadOnlyMethodInfoSet All => s_all;
    public static IReadOnlyMethodInfoSet Any => s_any;
    public static IReadOnlyMethodInfoSet AnyWithPredicate => s_anyWithPredicate;
    public static IReadOnlyMethodInfoSet Append => s_append;
    public static IReadOnlyMethodInfoSet Concat => s_concat;
    public static IReadOnlyMethodInfoSet Count => s_count;
    public static IReadOnlyMethodInfoSet CountWithPredicate => s_countWithPredicate;
    public static IReadOnlyMethodInfoSet DefaultIfEmpty => s_defaultIfEmpty;
    public static IReadOnlyMethodInfoSet DefaultIfEmptyWithDefaultValue => s_defaultIfEmptyWithDefaultValue;
    public static IReadOnlyMethodInfoSet Distinct => s_distinct;
    public static IReadOnlyMethodInfoSet ElementAt => s_elementAt;
    public static IReadOnlyMethodInfoSet ElementAtOrDefault => s_elementAtOrDefault;
    public static IReadOnlyMethodInfoSet Except => s_except;
    public static IReadOnlyMethodInfoSet First => s_first;
    public static IReadOnlyMethodInfoSet FirstOrDefault => s_firstOrDefault;
    public static IReadOnlyMethodInfoSet FirstOrDefaultWithPredicate => s_firstOrDefaultWithPredicate;
    public static IReadOnlyMethodInfoSet FirstWithPredicate => s_firstWithPredicate;
    public static IReadOnlyMethodInfoSet GroupByWithKeySelector => s_groupByWithKeySelector;
    public static IReadOnlyMethodInfoSet GroupByWithKeySelectorAndElementSelector => s_groupByWithKeySelectorAndElementSelector;
    public static IReadOnlyMethodInfoSet GroupByWithKeySelectorAndResultSelector => s_groupByWithKeySelectorAndResultSelector;
    public static IReadOnlyMethodInfoSet GroupByWithKeySelectorElementSelectorAndResultSelector => s_groupByWithKeySelectorElementSelectorAndResultSelector;
    public static IReadOnlyMethodInfoSet Intersect => s_intersect;
    public static IReadOnlyMethodInfoSet Last => s_last;
    public static IReadOnlyMethodInfoSet LastOrDefault => s_lastOrDefault;
    public static IReadOnlyMethodInfoSet LastOrDefaultWithPredicate => s_lastOrDefaultWithPredicate;
    public static IReadOnlyMethodInfoSet LastWithPredicate => s_lastWithPredicate;
    public static IReadOnlyMethodInfoSet LongCount => s_longCount;
    public static IReadOnlyMethodInfoSet LongCountWithPredicate => s_longCountWithPredicate;
    public static IReadOnlyMethodInfoSet OfType => s_ofType;
    public static IReadOnlyMethodInfoSet Reverse => s_reverse;
    public static IReadOnlyMethodInfoSet Select => s_select;
    public static IReadOnlyMethodInfoSet SelectManyWithCollectionSelectorAndResultSelector => s_selectManyWithCollectionSelectorAndResultSelector;
    public static IReadOnlyMethodInfoSet SelectManyWithSelector => s_selectManyWithSelector;
    public static IReadOnlyMethodInfoSet SelectManyWithSelectorTakingIndex => s_selectManyWithSelectorTakingIndex;
    public static IReadOnlyMethodInfoSet SelectWithSelectorTakingIndex => s_selectWithSelectorTakingIndex;
    public static IReadOnlyMethodInfoSet Single => s_single;
    public static IReadOnlyMethodInfoSet SingleOrDefault => s_singleOrDefault;
    public static IReadOnlyMethodInfoSet SingleOrDefaultWithPredicate => s_singleOrDefaultWithPredicate;
    public static IReadOnlyMethodInfoSet SingleWithPredicate => s_singleWithPredicate;
    public static IReadOnlyMethodInfoSet Skip => s_skip;
    public static IReadOnlyMethodInfoSet SkipWhile => s_skipWhile;
    public static IReadOnlyMethodInfoSet SkipWhileWithPredicateTakingIndex => s_skipWhileWithPredicateTakingIndex;
    public static IReadOnlyMethodInfoSet Take => s_take;
    public static IReadOnlyMethodInfoSet TakeWhile => s_takeWhile;
    public static IReadOnlyMethodInfoSet TakeWhileWithPredicateTakingIndex => s_takeWhileWithPredicateTakingIndex;
    public static IReadOnlyMethodInfoSet Union => s_union;
    public static IReadOnlyMethodInfoSet Where => s_where;
    public static IReadOnlyMethodInfoSet WhereWithPredicateTakingIndex => s_whereWithPredicateTakingIndex;
    public static IReadOnlyMethodInfoSet Zip => s_zip;

    public static IReadOnlyMethodInfoSet AggregateOverloads => s_aggregateOverloads;
    public static IReadOnlyMethodInfoSet AggregateWithSeedOverloads => s_aggregateWithSeedOverloads;
    public static IReadOnlyMethodInfoSet AppendOrPrepend => s_appendOrPrepend;
    public static IReadOnlyMethodInfoSet AverageOverloads => s_averageOverloads;
    public static IReadOnlyMethodInfoSet AverageWithSelectorOverloads => s_averageWithSelectorOverloads;
    public static IReadOnlyMethodInfoSet CountOverloads => s_countOverloads;
    public static IReadOnlyMethodInfoSet CountWithPredicateOverloads => s_countWithPredicateOverloads;
    public static IReadOnlyMethodInfoSet DefaultIfEmptyOverloads => s_defaultIfEmptyOverloads;
    public static IReadOnlyMethodInfoSet ElementAtOverloads => s_elementAtOverloads;
    public static IReadOnlyMethodInfoSet FirstOverloads => s_firstOverloads;
    public static IReadOnlyMethodInfoSet FirstOrDefaultOverloads => s_firstOrDefaultOverloads;
    public static IReadOnlyMethodInfoSet FirstWithPredicateOverloads => s_firstWithPredicateOverloads;
    public static IReadOnlyMethodInfoSet GroupByOverloads => s_groupByOverloads;
    public static IReadOnlyMethodInfoSet FirstOrLastOverloads => s_firstOrLastOverloads;
    public static IReadOnlyMethodInfoSet FirstOrLastWithPredicateOverloads => s_firstOrLastWithPredicateOverloads;
    public static IReadOnlyMethodInfoSet FirstOrLastOrSingleOverloads => s_firstOrLastOrSingleOverloads;
    public static IReadOnlyMethodInfoSet FirstOrLastOrSingleWithPredicateOverloads => s_firstOrLastOrSingleWithPredicateOverloads;
    public static IReadOnlyMethodInfoSet LastOverloads => s_lastOverloads;
    public static IReadOnlyMethodInfoSet LastOrDefaultOverloads => s_lastOrDefaultOverloads;
    public static IReadOnlyMethodInfoSet LastWithPredicateOverloads => s_lastWithPredicateOverloads;
    public static IReadOnlyMethodInfoSet MaxOverloads => s_maxOverloads;
    public static IReadOnlyMethodInfoSet MaxWithSelectorOverloads => s_maxWithSelectorOverloads;
    public static IReadOnlyMethodInfoSet MaxOrMinOverloads => s_maxOrMinOverloads;
    public static IReadOnlyMethodInfoSet MaxOrMinWithSelectorOverloads => s_maxOrMinWithSelectorOverloads;
    public static IReadOnlyMethodInfoSet MinOverloads => s_minOverloads;
    public static IReadOnlyMethodInfoSet MinWithSelectorOverloads => s_minWithSelectorOverloads;
    public static IReadOnlyMethodInfoSet OrderByOrThenByOverloads => s_orderByOrThenByOverloads;
    public static IReadOnlyMethodInfoSet OrderByOverloads => s_orderByOverloads;
    public static IReadOnlyMethodInfoSet ReverseOverloads => s_reverseOverloads;
    public static IReadOnlyMethodInfoSet SelectManyOverloads => s_selectManyOverloads;
    public static IReadOnlyMethodInfoSet SingleOverloads => s_singleOverloads;
    public static IReadOnlyMethodInfoSet SingleWithPredicateOverloads => s_singleWithPredicateOverloads;
    public static IReadOnlyMethodInfoSet SkipOrTakeOverloads => s_skipOrTakeOverloads;
    public static IReadOnlyMethodInfoSet SkipOverloads => s_skipOverloads;
    public static IReadOnlyMethodInfoSet SkipWhileOrTakeWhile => s_skipWhileOrTakeWhile;
    public static IReadOnlyMethodInfoSet SkipWhileWithPredicateTakingIndexOrTakeWhileWithPredicateTakingIndex => s_skipWhileWithPredicateTakingIndexOrTakeWhileWithPredicateTakingIndex;
    public static IReadOnlyMethodInfoSet SumOverloads => s_sumOverloads;
    public static IReadOnlyMethodInfoSet SumWithSelectorOverloads => s_sumWithSelectorOverloads;
    public static IReadOnlyMethodInfoSet TakeLastOverloads => s_takeLastOverloads;
    public static IReadOnlyMethodInfoSet TakeOverloads => s_takeOverloads;
    public static IReadOnlyMethodInfoSet ThenByOverloads => s_thenByOverloads;
}
