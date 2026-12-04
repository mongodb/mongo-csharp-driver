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
using System.Threading;
using MongoDB.Bson.Serialization;

namespace MongoDB.Driver.Linq.Linq3Implementation.Reflection
{
    internal static class MongoQueryableMethod
    {
        private static readonly MethodInfo s_anyAsync;
        private static readonly MethodInfo s_anyWithPredicateAsync;
        private static readonly MethodInfo s_appendStage;
        private static readonly MethodInfo s_as;
        private static readonly MethodInfo s_averageDecimalAsync;
        private static readonly MethodInfo s_averageDecimalWithSelectorAsync;
        private static readonly MethodInfo s_averageDoubleAsync;
        private static readonly MethodInfo s_averageDoubleWithSelectorAsync;
        private static readonly MethodInfo s_averageInt32Async;
        private static readonly MethodInfo s_averageInt32WithSelectorAsync;
        private static readonly MethodInfo s_averageInt64Async;
        private static readonly MethodInfo s_averageInt64WithSelectorAsync;
        private static readonly MethodInfo s_averageNullableDecimalAsync;
        private static readonly MethodInfo s_averageNullableDecimalWithSelectorAsync;
        private static readonly MethodInfo s_averageNullableDoubleAsync;
        private static readonly MethodInfo s_averageNullableDoubleWithSelectorAsync;
        private static readonly MethodInfo s_averageNullableInt32Async;
        private static readonly MethodInfo s_averageNullableInt32WithSelectorAsync;
        private static readonly MethodInfo s_averageNullableInt64Async;
        private static readonly MethodInfo s_averageNullableInt64WithSelectorAsync;
        private static readonly MethodInfo s_averageNullableSingleAsync;
        private static readonly MethodInfo s_averageNullableSingleWithSelectorAsync;
        private static readonly MethodInfo s_averageSingleAsync;
        private static readonly MethodInfo s_averageSingleWithSelectorAsync;
        private static readonly MethodInfo s_countAsync;
        private static readonly MethodInfo s_countWithPredicateAsync;
        private static readonly MethodInfo s_densifyWithArrayPartitionByFields;
        private static readonly MethodInfo s_documents;
        private static readonly MethodInfo s_documentsWithSerializer;
        private static readonly MethodInfo s_firstAsync;
        private static readonly MethodInfo s_firstOrDefaultAsync;
        private static readonly MethodInfo s_firstOrDefaultWithPredicateAsync;
        private static readonly MethodInfo s_firstWithPredicateAsync;
        private static readonly MethodInfo s_leftJoin;
        private static readonly MethodInfo s_longCountAsync;
        private static readonly MethodInfo s_longCountWithPredicateAsync;
        private static readonly MethodInfo s_lookupWithDocumentsAndLocalFieldAndForeignField;
        private static readonly MethodInfo s_lookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline;
        private static readonly MethodInfo s_lookupWithDocumentsAndPipeline;
        private static readonly MethodInfo s_lookupWithFromAndLocalFieldAndForeignField;
        private static readonly MethodInfo s_lookupWithFromAndLocalFieldAndForeignFieldAndPipeline;
        private static readonly MethodInfo s_lookupWithFromAndPipeline;
        private static readonly MethodInfo s_maxAsync;
        private static readonly MethodInfo s_maxWithSelectorAsync;
        private static readonly MethodInfo s_minAsync;
        private static readonly MethodInfo s_minWithSelectorAsync;
        private static readonly MethodInfo s_sample;
        private static readonly MethodInfo s_singleAsync;
        private static readonly MethodInfo s_singleOrDefaultAsync;
        private static readonly MethodInfo s_singleOrDefaultWithPredicateAsync;
        private static readonly MethodInfo s_singleWithPredicateAsync;
        private static readonly MethodInfo s_skipWithLong;
        private static readonly MethodInfo s_standardDeviationPopulationDecimal;
        private static readonly MethodInfo s_standardDeviationPopulationDecimalAsync;
        private static readonly MethodInfo s_standardDeviationPopulationDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationDecimalWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationDouble;
        private static readonly MethodInfo s_standardDeviationPopulationDoubleAsync;
        private static readonly MethodInfo s_standardDeviationPopulationDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationDoubleWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationInt32;
        private static readonly MethodInfo s_standardDeviationPopulationInt32Async;
        private static readonly MethodInfo s_standardDeviationPopulationInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationInt32WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationInt64;
        private static readonly MethodInfo s_standardDeviationPopulationInt64Async;
        private static readonly MethodInfo s_standardDeviationPopulationInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationInt64WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDecimal;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDecimalAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDecimalWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDouble;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDoubleAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableDoubleWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt32;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt32Async;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt32WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt64;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt64Async;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableInt64WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableSingle;
        private static readonly MethodInfo s_standardDeviationPopulationNullableSingleAsync;
        private static readonly MethodInfo s_standardDeviationPopulationNullableSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationNullableSingleWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationPopulationSingle;
        private static readonly MethodInfo s_standardDeviationPopulationSingleAsync;
        private static readonly MethodInfo s_standardDeviationPopulationSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationPopulationSingleWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleDecimal;
        private static readonly MethodInfo s_standardDeviationSampleDecimalAsync;
        private static readonly MethodInfo s_standardDeviationSampleDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleDecimalWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleDouble;
        private static readonly MethodInfo s_standardDeviationSampleDoubleAsync;
        private static readonly MethodInfo s_standardDeviationSampleDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleDoubleWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleInt32;
        private static readonly MethodInfo s_standardDeviationSampleInt32Async;
        private static readonly MethodInfo s_standardDeviationSampleInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleInt32WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleInt64;
        private static readonly MethodInfo s_standardDeviationSampleInt64Async;
        private static readonly MethodInfo s_standardDeviationSampleInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleInt64WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableDecimal;
        private static readonly MethodInfo s_standardDeviationSampleNullableDecimalAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableDecimalWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableDecimalWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableDouble;
        private static readonly MethodInfo s_standardDeviationSampleNullableDoubleAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableDoubleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableDoubleWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt32;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt32Async;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt32WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt32WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt64;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt64Async;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt64WithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableInt64WithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableSingle;
        private static readonly MethodInfo s_standardDeviationSampleNullableSingleAsync;
        private static readonly MethodInfo s_standardDeviationSampleNullableSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleNullableSingleWithSelectorAsync;
        private static readonly MethodInfo s_standardDeviationSampleSingle;
        private static readonly MethodInfo s_standardDeviationSampleSingleAsync;
        private static readonly MethodInfo s_standardDeviationSampleSingleWithSelector;
        private static readonly MethodInfo s_standardDeviationSampleSingleWithSelectorAsync;
        private static readonly MethodInfo s_sumDecimalAsync;
        private static readonly MethodInfo s_sumDecimalWithSelectorAsync;
        private static readonly MethodInfo s_sumDoubleAsync;
        private static readonly MethodInfo s_sumDoubleWithSelectorAsync;
        private static readonly MethodInfo s_sumInt32Async;
        private static readonly MethodInfo s_sumInt32WithSelectorAsync;
        private static readonly MethodInfo s_sumInt64Async;
        private static readonly MethodInfo s_sumInt64WithSelectorAsync;
        private static readonly MethodInfo s_sumNullableDecimalAsync;
        private static readonly MethodInfo s_sumNullableDecimalWithSelectorAsync;
        private static readonly MethodInfo s_sumNullableDoubleAsync;
        private static readonly MethodInfo s_sumNullableDoubleWithSelectorAsync;
        private static readonly MethodInfo s_sumNullableInt32Async;
        private static readonly MethodInfo s_sumNullableInt32WithSelectorAsync;
        private static readonly MethodInfo s_sumNullableInt64Async;
        private static readonly MethodInfo s_sumNullableInt64WithSelectorAsync;
        private static readonly MethodInfo s_sumNullableSingleAsync;
        private static readonly MethodInfo s_sumNullableSingleWithSelectorAsync;
        private static readonly MethodInfo s_sumSingleAsync;
        private static readonly MethodInfo s_sumSingleWithSelectorAsync;
        private static readonly MethodInfo s_takeWithLong;

        private static readonly IReadOnlyMethodInfoSet s_averageOverloads;
        private static readonly IReadOnlyMethodInfoSet s_averageWithSelectorOverloads;
        private static readonly IReadOnlyMethodInfoSet s_countOverloads;
        private static readonly IReadOnlyMethodInfoSet s_firstOverloads;
        private static readonly IReadOnlyMethodInfoSet s_firstWithPredicateOverloads;
        private static readonly IReadOnlyMethodInfoSet s_longCountOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lookupOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lookupWithDocumentsOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lookupWithDocumentsAndPipelineOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lookupWithFromOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lookupWithFromAndPipelineOverloads;
        private static readonly IReadOnlyMethodInfoSet s_lookupWithLocalFieldAndForeignFieldOverloads;
        private static readonly IReadOnlyMethodInfoSet s_maxOverloads;
        private static readonly IReadOnlyMethodInfoSet s_minOverloads;
        private static readonly IReadOnlyMethodInfoSet s_singleOverloads;
        private static readonly IReadOnlyMethodInfoSet s_singleOrDefaultOverloads;
        private static readonly IReadOnlyMethodInfoSet s_singleWithPredicateOverloads;
        private static readonly IReadOnlyMethodInfoSet s_skipOrTakeWithLong;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationNullableOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationPopulationOverloads;
        private static readonly IReadOnlyMethodInfoSet s_standardDeviationWithSelectorOverloads;
        private static readonly IReadOnlyMethodInfoSet s_sumOverloads;
        private static readonly IReadOnlyMethodInfoSet s_sumWithSelectorOverloads;

        static MongoQueryableMethod()
        {
            // initialize methods before sets of methods
            s_anyAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.AnyAsync(cancellationToken));
            s_anyWithPredicateAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate, CancellationToken cancellationToken) => source.AnyAsync(predicate, cancellationToken));
            s_appendStage = ReflectionInfo.Method((IQueryable<object> source, PipelineStageDefinition<object, object> stage, IBsonSerializer<object> resultSerializer) => source.AppendStage(stage, resultSerializer));
            s_as = ReflectionInfo.Method((IQueryable<object> source, IBsonSerializer<object> resultSerializer) => source.As(resultSerializer));
            s_averageDecimalAsync = ReflectionInfo.Method((IQueryable<decimal> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageDoubleAsync = ReflectionInfo.Method((IQueryable<double> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageInt32Async = ReflectionInfo.Method((IQueryable<int> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageInt64Async = ReflectionInfo.Method((IQueryable<long> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageNullableDecimalAsync = ReflectionInfo.Method((IQueryable<decimal?> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageNullableDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageNullableDoubleAsync = ReflectionInfo.Method((IQueryable<double?> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageNullableDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageNullableInt32Async = ReflectionInfo.Method((IQueryable<int?> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageNullableInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageNullableInt64Async = ReflectionInfo.Method((IQueryable<long?> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageNullableInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageNullableSingleAsync = ReflectionInfo.Method((IQueryable<float?> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageNullableSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_averageSingleAsync = ReflectionInfo.Method((IQueryable<float> source, CancellationToken cancellationToken) => source.AverageAsync(cancellationToken));
            s_averageSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector, CancellationToken cancellationToken) => source.AverageAsync(selector, cancellationToken));
            s_countAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.CountAsync(cancellationToken));
            s_countWithPredicateAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate, CancellationToken cancellationToken) => source.CountAsync(predicate, cancellationToken));
            s_densifyWithArrayPartitionByFields = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> field, DensifyRange range, Expression<Func<object, object>>[] partitionByFields) => source.Densify(field, range, partitionByFields));
            s_documents = ReflectionInfo.Method((IQueryable<NoPipelineInput> source, object[] documents) => source.Documents(documents));
            s_documentsWithSerializer = ReflectionInfo.Method((IQueryable<NoPipelineInput> source, IEnumerable<object> documents, IBsonSerializer<object> serializer) => source.Documents(documents, serializer));
            s_firstAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.FirstAsync(cancellationToken));
            s_firstOrDefaultAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.FirstOrDefaultAsync(cancellationToken));
            s_firstOrDefaultWithPredicateAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate, CancellationToken cancellationToken) => source.FirstOrDefaultAsync(predicate, cancellationToken));
            s_firstWithPredicateAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate, CancellationToken cancellationToken) => source.FirstAsync(predicate, cancellationToken));
            s_leftJoin = ReflectionInfo.Method((IQueryable<object> outer, IQueryable<object> inner, Expression<Func<object, object>> outerKeySelector, Expression<Func<object, object>> innerKeySelector, Expression<Func<object, object, object>> resultSelector) => MongoQueryable.LeftJoin(outer, inner, outerKeySelector, innerKeySelector, resultSelector));
            s_longCountAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.LongCountAsync(cancellationToken));
            s_longCountWithPredicateAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate, CancellationToken cancellationToken) => source.LongCountAsync(predicate, cancellationToken));
            s_lookupWithDocumentsAndLocalFieldAndForeignField = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, IEnumerable<object>>> documents, Expression<Func<object, object>> localField, Expression<Func<object, object>> foreignField) => source.Lookup(documents, localField, foreignField));
            s_lookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, IEnumerable<object>>> documents, Expression<Func<object, object>> localField, Expression<Func<object, object>> foreignField, Expression<Func<object, IQueryable<object>, IQueryable<object>>> pipeline) => source.Lookup(documents, localField, foreignField, pipeline));
            s_lookupWithDocumentsAndPipeline = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, IEnumerable<object>>> documents, Expression<Func<object, IQueryable<object>, IQueryable<object>>> pipeline) => source.Lookup(documents, pipeline));
            s_lookupWithFromAndLocalFieldAndForeignField = ReflectionInfo.Method((IQueryable<object> source, IMongoCollection<object> from, Expression<Func<object, object>> localField, Expression<Func<object, object>> foreignField) => source.Lookup(from, localField, foreignField));
            s_lookupWithFromAndLocalFieldAndForeignFieldAndPipeline = ReflectionInfo.Method((IQueryable<object> source, IMongoCollection<object> from, Expression<Func<object, object>> localField, Expression<Func<object, object>> foreignField, Expression<Func<object, IQueryable<object>, IQueryable<object>>> pipeline) => source.Lookup(from, localField, foreignField, pipeline));
            s_lookupWithFromAndPipeline = ReflectionInfo.Method((IQueryable<object> source, IMongoCollection<object> from, Expression<Func<object, IQueryable<object>, IQueryable<object>>> pipeline) => source.Lookup(from, pipeline));
            s_maxAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.MaxAsync(cancellationToken));
            s_maxWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> selector, CancellationToken cancellationToken) => source.MaxAsync(selector, cancellationToken));
            s_minAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.MinAsync(cancellationToken));
            s_minWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, object>> selector, CancellationToken cancellationToken) => source.MinAsync(selector, cancellationToken));
            s_sample = ReflectionInfo.Method((IQueryable<object> source, long size) => source.Sample(size));
            s_singleAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.SingleAsync(cancellationToken));
            s_singleOrDefaultAsync = ReflectionInfo.Method((IQueryable<object> source, CancellationToken cancellationToken) => source.SingleOrDefaultAsync(cancellationToken));
            s_singleOrDefaultWithPredicateAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate, CancellationToken cancellationToken) => source.SingleOrDefaultAsync(predicate, cancellationToken));
            s_singleWithPredicateAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, bool>> predicate, CancellationToken cancellationToken) => source.SingleAsync(predicate, cancellationToken));
            s_skipWithLong = ReflectionInfo.Method((IQueryable<object> source, long count) => source.Skip(count));
            s_standardDeviationPopulationDecimal = ReflectionInfo.Method((IQueryable<decimal> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationDecimalAsync = ReflectionInfo.Method((IQueryable<decimal> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationDouble = ReflectionInfo.Method((IQueryable<double> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationDoubleAsync = ReflectionInfo.Method((IQueryable<double> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationInt32 = ReflectionInfo.Method((IQueryable<int> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationInt32Async = ReflectionInfo.Method((IQueryable<int> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationInt64 = ReflectionInfo.Method((IQueryable<long> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationInt64Async = ReflectionInfo.Method((IQueryable<long> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationNullableDecimal = ReflectionInfo.Method((IQueryable<decimal?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableDecimalAsync = ReflectionInfo.Method((IQueryable<decimal?> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationNullableDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationNullableDouble = ReflectionInfo.Method((IQueryable<double?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableDoubleAsync = ReflectionInfo.Method((IQueryable<double?> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationNullableDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationNullableInt32 = ReflectionInfo.Method((IQueryable<int?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableInt32Async = ReflectionInfo.Method((IQueryable<int?> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationNullableInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationNullableInt64 = ReflectionInfo.Method((IQueryable<long?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableInt64Async = ReflectionInfo.Method((IQueryable<long?> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationNullableInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationNullableSingle = ReflectionInfo.Method((IQueryable<float?> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationNullableSingleAsync = ReflectionInfo.Method((IQueryable<float?> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationNullableSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationNullableSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationPopulationSingle = ReflectionInfo.Method((IQueryable<float> source) => source.StandardDeviationPopulation());
            s_standardDeviationPopulationSingleAsync = ReflectionInfo.Method((IQueryable<float> source, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(cancellationToken));
            s_standardDeviationPopulationSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector) => source.StandardDeviationPopulation(selector));
            s_standardDeviationPopulationSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector, CancellationToken cancellationToken) => source.StandardDeviationPopulationAsync(selector, cancellationToken));
            s_standardDeviationSampleDecimal = ReflectionInfo.Method((IQueryable<decimal> source) => source.StandardDeviationSample());
            s_standardDeviationSampleDecimalAsync = ReflectionInfo.Method((IQueryable<decimal> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleDouble = ReflectionInfo.Method((IQueryable<double> source) => source.StandardDeviationSample());
            s_standardDeviationSampleDoubleAsync = ReflectionInfo.Method((IQueryable<double> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleInt32 = ReflectionInfo.Method((IQueryable<int> source) => source.StandardDeviationSample());
            s_standardDeviationSampleInt32Async = ReflectionInfo.Method((IQueryable<int> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleInt64 = ReflectionInfo.Method((IQueryable<long> source) => source.StandardDeviationSample());
            s_standardDeviationSampleInt64Async = ReflectionInfo.Method((IQueryable<long> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleNullableDecimal = ReflectionInfo.Method((IQueryable<decimal?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableDecimalAsync = ReflectionInfo.Method((IQueryable<decimal?> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleNullableDecimalWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleNullableDouble = ReflectionInfo.Method((IQueryable<double?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableDoubleAsync = ReflectionInfo.Method((IQueryable<double?> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleNullableDoubleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleNullableInt32 = ReflectionInfo.Method((IQueryable<int?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableInt32Async = ReflectionInfo.Method((IQueryable<int?> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleNullableInt32WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleNullableInt64 = ReflectionInfo.Method((IQueryable<long?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableInt64Async = ReflectionInfo.Method((IQueryable<long?> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleNullableInt64WithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleNullableSingle = ReflectionInfo.Method((IQueryable<float?> source) => source.StandardDeviationSample());
            s_standardDeviationSampleNullableSingleAsync = ReflectionInfo.Method((IQueryable<float?> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleNullableSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleNullableSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_standardDeviationSampleSingle = ReflectionInfo.Method((IQueryable<float> source) => source.StandardDeviationSample());
            s_standardDeviationSampleSingleAsync = ReflectionInfo.Method((IQueryable<float> source, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(cancellationToken));
            s_standardDeviationSampleSingleWithSelector = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector) => source.StandardDeviationSample(selector));
            s_standardDeviationSampleSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector, CancellationToken cancellationToken) => source.StandardDeviationSampleAsync(selector, cancellationToken));
            s_sumDecimalAsync = ReflectionInfo.Method((IQueryable<decimal> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumDoubleAsync = ReflectionInfo.Method((IQueryable<double> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumInt32Async = ReflectionInfo.Method((IQueryable<int> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumInt64Async = ReflectionInfo.Method((IQueryable<long> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumNullableDecimalAsync = ReflectionInfo.Method((IQueryable<decimal?> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumNullableDecimalWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, decimal?>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumNullableDoubleAsync = ReflectionInfo.Method((IQueryable<double?> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumNullableDoubleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, double?>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumNullableInt32Async = ReflectionInfo.Method((IQueryable<int?> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumNullableInt32WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, int?>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumNullableInt64Async = ReflectionInfo.Method((IQueryable<long?> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumNullableInt64WithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, long?>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumNullableSingleAsync = ReflectionInfo.Method((IQueryable<float?> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumNullableSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float?>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_sumSingleAsync = ReflectionInfo.Method((IQueryable<float> source, CancellationToken cancellationToken) => source.SumAsync(cancellationToken));
            s_sumSingleWithSelectorAsync = ReflectionInfo.Method((IQueryable<object> source, Expression<Func<object, float>> selector, CancellationToken cancellationToken) => source.SumAsync(selector, cancellationToken));
            s_takeWithLong = ReflectionInfo.Method((IQueryable<object> source, long count) => source.Take(count));

            // initialize sets of methods after methods
            s_averageOverloads = MethodInfoSet.Create(
            [
                s_averageDecimalAsync,
                s_averageDecimalWithSelectorAsync,
                s_averageDoubleAsync,
                s_averageDoubleWithSelectorAsync,
                s_averageInt32Async,
                s_averageInt32WithSelectorAsync,
                s_averageInt64Async,
                s_averageInt64WithSelectorAsync,
                s_averageNullableDecimalAsync,
                s_averageNullableDecimalWithSelectorAsync,
                s_averageNullableDoubleAsync,
                s_averageNullableDoubleWithSelectorAsync,
                s_averageNullableInt32Async,
                s_averageNullableInt32WithSelectorAsync,
                s_averageNullableInt64Async,
                s_averageNullableInt64WithSelectorAsync,
                s_averageNullableSingleAsync,
                s_averageNullableSingleWithSelectorAsync,
                s_averageSingleAsync,
                s_averageSingleWithSelectorAsync
            ]);

            s_averageWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_averageDecimalWithSelectorAsync,
                s_averageDoubleWithSelectorAsync,
                s_averageInt32WithSelectorAsync,
                s_averageInt64WithSelectorAsync,
                s_averageNullableDecimalWithSelectorAsync,
                s_averageNullableDoubleWithSelectorAsync,
                s_averageNullableInt32WithSelectorAsync,
                s_averageNullableInt64WithSelectorAsync,
                s_averageNullableSingleWithSelectorAsync,
                s_averageSingleWithSelectorAsync
            ]);

            s_countOverloads = MethodInfoSet.Create(
            [
                s_countAsync,
                s_countWithPredicateAsync
            ]);

            s_firstOverloads = MethodInfoSet.Create(
            [
                s_firstAsync,
                s_firstOrDefaultAsync,
                s_firstOrDefaultWithPredicateAsync,
                s_firstWithPredicateAsync
            ]);

            s_firstWithPredicateOverloads = MethodInfoSet.Create(
            [
                s_firstOrDefaultWithPredicateAsync,
                s_firstWithPredicateAsync
            ]);

            s_longCountOverloads = MethodInfoSet.Create(
            [
                s_longCountAsync,
                s_longCountWithPredicateAsync
            ]);

            s_lookupOverloads = MethodInfoSet.Create(
            [
                s_lookupWithDocumentsAndLocalFieldAndForeignField,
                s_lookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline,
                s_lookupWithDocumentsAndPipeline,
                s_lookupWithFromAndLocalFieldAndForeignField,
                s_lookupWithFromAndLocalFieldAndForeignFieldAndPipeline,
                s_lookupWithFromAndPipeline
            ]);

            s_lookupWithDocumentsOverloads = MethodInfoSet.Create(
            [
                s_lookupWithDocumentsAndLocalFieldAndForeignField,
                s_lookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline,
                s_lookupWithDocumentsAndPipeline
            ]);

            s_lookupWithDocumentsAndPipelineOverloads = MethodInfoSet.Create(
            [
                s_lookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline,
                s_lookupWithDocumentsAndPipeline
            ]);

            s_lookupWithFromOverloads = MethodInfoSet.Create(
            [
                s_lookupWithFromAndLocalFieldAndForeignField,
                s_lookupWithFromAndLocalFieldAndForeignFieldAndPipeline,
                s_lookupWithFromAndPipeline
            ]);

            s_lookupWithFromAndPipelineOverloads = MethodInfoSet.Create(
            [
                s_lookupWithFromAndLocalFieldAndForeignFieldAndPipeline,
                s_lookupWithFromAndPipeline
            ]);

            s_lookupWithLocalFieldAndForeignFieldOverloads = MethodInfoSet.Create(
            [
                s_lookupWithDocumentsAndLocalFieldAndForeignField,
                s_lookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline,
                s_lookupWithFromAndLocalFieldAndForeignField,
                s_lookupWithFromAndLocalFieldAndForeignFieldAndPipeline
            ]);

            s_maxOverloads = MethodInfoSet.Create(
            [
                s_maxAsync,
                s_maxWithSelectorAsync
            ]);

            s_minOverloads = MethodInfoSet.Create(
            [
                s_minAsync,
                s_minWithSelectorAsync
            ]);

            s_singleOverloads = MethodInfoSet.Create(
            [
                s_singleAsync,
                s_singleOrDefaultAsync,
                s_singleOrDefaultWithPredicateAsync,
                s_singleWithPredicateAsync
            ]);

            s_singleOrDefaultOverloads = MethodInfoSet.Create(
            [
                s_singleOrDefaultAsync,
                s_singleOrDefaultWithPredicateAsync
            ]);

            s_singleWithPredicateOverloads = MethodInfoSet.Create(
            [
                s_singleOrDefaultWithPredicateAsync,
                s_singleWithPredicateAsync
            ]);

            s_skipOrTakeWithLong = MethodInfoSet.Create(
            [
                s_skipWithLong,
                s_takeWithLong
            ]);

            s_standardDeviationOverloads = MethodInfoSet.Create(
           [
               s_standardDeviationPopulationDecimal,
                s_standardDeviationPopulationDecimalAsync,
                s_standardDeviationPopulationDecimalWithSelector,
                s_standardDeviationPopulationDecimalWithSelectorAsync,
                s_standardDeviationPopulationDouble,
                s_standardDeviationPopulationDoubleAsync,
                s_standardDeviationPopulationDoubleWithSelector,
                s_standardDeviationPopulationDoubleWithSelectorAsync,
                s_standardDeviationPopulationInt32,
                s_standardDeviationPopulationInt32Async,
                s_standardDeviationPopulationInt32WithSelector,
                s_standardDeviationPopulationInt32WithSelectorAsync,
                s_standardDeviationPopulationInt64,
                s_standardDeviationPopulationInt64Async,
                s_standardDeviationPopulationInt64WithSelector,
                s_standardDeviationPopulationInt64WithSelectorAsync,
                s_standardDeviationPopulationNullableDecimal,
                s_standardDeviationPopulationNullableDecimalAsync,
                s_standardDeviationPopulationNullableDecimalWithSelector,
                s_standardDeviationPopulationNullableDecimalWithSelectorAsync,
                s_standardDeviationPopulationNullableDouble,
                s_standardDeviationPopulationNullableDoubleAsync,
                s_standardDeviationPopulationNullableDoubleWithSelector,
                s_standardDeviationPopulationNullableDoubleWithSelectorAsync,
                s_standardDeviationPopulationNullableInt32,
                s_standardDeviationPopulationNullableInt32Async,
                s_standardDeviationPopulationNullableInt32WithSelector,
                s_standardDeviationPopulationNullableInt32WithSelectorAsync,
                s_standardDeviationPopulationNullableInt64,
                s_standardDeviationPopulationNullableInt64Async,
                s_standardDeviationPopulationNullableInt64WithSelector,
                s_standardDeviationPopulationNullableInt64WithSelectorAsync,
                s_standardDeviationPopulationNullableSingle,
                s_standardDeviationPopulationNullableSingleAsync,
                s_standardDeviationPopulationNullableSingleWithSelector,
                s_standardDeviationPopulationNullableSingleWithSelectorAsync,
                s_standardDeviationPopulationSingle,
                s_standardDeviationPopulationSingleAsync,
                s_standardDeviationPopulationSingleWithSelector,
                s_standardDeviationPopulationSingleWithSelectorAsync,
                s_standardDeviationSampleDecimal,
                s_standardDeviationSampleDecimalAsync,
                s_standardDeviationSampleDecimalWithSelector,
                s_standardDeviationSampleDecimalWithSelectorAsync,
                s_standardDeviationSampleDouble,
                s_standardDeviationSampleDoubleAsync,
                s_standardDeviationSampleDoubleWithSelector,
                s_standardDeviationSampleDoubleWithSelectorAsync,
                s_standardDeviationSampleInt32,
                s_standardDeviationSampleInt32Async,
                s_standardDeviationSampleInt32WithSelector,
                s_standardDeviationSampleInt32WithSelectorAsync,
                s_standardDeviationSampleInt64,
                s_standardDeviationSampleInt64Async,
                s_standardDeviationSampleInt64WithSelector,
                s_standardDeviationSampleInt64WithSelectorAsync,
                s_standardDeviationSampleNullableDecimal,
                s_standardDeviationSampleNullableDecimalAsync,
                s_standardDeviationSampleNullableDecimalWithSelector,
                s_standardDeviationSampleNullableDecimalWithSelectorAsync,
                s_standardDeviationSampleNullableDouble,
                s_standardDeviationSampleNullableDoubleAsync,
                s_standardDeviationSampleNullableDoubleWithSelector,
                s_standardDeviationSampleNullableDoubleWithSelectorAsync,
                s_standardDeviationSampleNullableInt32,
                s_standardDeviationSampleNullableInt32Async,
                s_standardDeviationSampleNullableInt32WithSelector,
                s_standardDeviationSampleNullableInt32WithSelectorAsync,
                s_standardDeviationSampleNullableInt64,
                s_standardDeviationSampleNullableInt64Async,
                s_standardDeviationSampleNullableInt64WithSelector,
                s_standardDeviationSampleNullableInt64WithSelectorAsync,
                s_standardDeviationSampleNullableSingle,
                s_standardDeviationSampleNullableSingleAsync,
                s_standardDeviationSampleNullableSingleWithSelector,
                s_standardDeviationSampleNullableSingleWithSelectorAsync,
                s_standardDeviationSampleSingle,
                s_standardDeviationSampleSingleAsync,
                s_standardDeviationSampleSingleWithSelector,
                s_standardDeviationSampleSingleWithSelectorAsync
           ]);

            s_standardDeviationNullableOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationPopulationNullableDecimal,
                s_standardDeviationPopulationNullableDecimalAsync,
                s_standardDeviationPopulationNullableDecimalWithSelector,
                s_standardDeviationPopulationNullableDecimalWithSelectorAsync,
                s_standardDeviationPopulationNullableDouble,
                s_standardDeviationPopulationNullableDoubleAsync,
                s_standardDeviationPopulationNullableDoubleWithSelector,
                s_standardDeviationPopulationNullableDoubleWithSelectorAsync,
                s_standardDeviationPopulationNullableInt32,
                s_standardDeviationPopulationNullableInt32Async,
                s_standardDeviationPopulationNullableInt32WithSelector,
                s_standardDeviationPopulationNullableInt32WithSelectorAsync,
                s_standardDeviationPopulationNullableInt64,
                s_standardDeviationPopulationNullableInt64Async,
                s_standardDeviationPopulationNullableInt64WithSelector,
                s_standardDeviationPopulationNullableInt64WithSelectorAsync,
                s_standardDeviationPopulationNullableSingle,
                s_standardDeviationPopulationNullableSingleAsync,
                s_standardDeviationPopulationNullableSingleWithSelector,
                s_standardDeviationPopulationNullableSingleWithSelectorAsync,
                s_standardDeviationSampleNullableDecimal,
                s_standardDeviationSampleNullableDecimalAsync,
                s_standardDeviationSampleNullableDecimalWithSelector,
                s_standardDeviationSampleNullableDecimalWithSelectorAsync,
                s_standardDeviationSampleNullableDouble,
                s_standardDeviationSampleNullableDoubleAsync,
                s_standardDeviationSampleNullableDoubleWithSelector,
                s_standardDeviationSampleNullableDoubleWithSelectorAsync,
                s_standardDeviationSampleNullableInt32,
                s_standardDeviationSampleNullableInt32Async,
                s_standardDeviationSampleNullableInt32WithSelector,
                s_standardDeviationSampleNullableInt32WithSelectorAsync,
                s_standardDeviationSampleNullableInt64,
                s_standardDeviationSampleNullableInt64Async,
                s_standardDeviationSampleNullableInt64WithSelector,
                s_standardDeviationSampleNullableInt64WithSelectorAsync,
                s_standardDeviationSampleNullableSingle,
                s_standardDeviationSampleNullableSingleAsync,
                s_standardDeviationSampleNullableSingleWithSelector,
                s_standardDeviationSampleNullableSingleWithSelectorAsync
            ]);

            s_standardDeviationPopulationOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationPopulationDecimal,
                s_standardDeviationPopulationDecimalAsync,
                s_standardDeviationPopulationDecimalWithSelector,
                s_standardDeviationPopulationDecimalWithSelectorAsync,
                s_standardDeviationPopulationDouble,
                s_standardDeviationPopulationDoubleAsync,
                s_standardDeviationPopulationDoubleWithSelector,
                s_standardDeviationPopulationDoubleWithSelectorAsync,
                s_standardDeviationPopulationInt32,
                s_standardDeviationPopulationInt32Async,
                s_standardDeviationPopulationInt32WithSelector,
                s_standardDeviationPopulationInt32WithSelectorAsync,
                s_standardDeviationPopulationInt64,
                s_standardDeviationPopulationInt64Async,
                s_standardDeviationPopulationInt64WithSelector,
                s_standardDeviationPopulationInt64WithSelectorAsync,
                s_standardDeviationPopulationNullableDecimal,
                s_standardDeviationPopulationNullableDecimalAsync,
                s_standardDeviationPopulationNullableDecimalWithSelector,
                s_standardDeviationPopulationNullableDecimalWithSelectorAsync,
                s_standardDeviationPopulationNullableDouble,
                s_standardDeviationPopulationNullableDoubleAsync,
                s_standardDeviationPopulationNullableDoubleWithSelector,
                s_standardDeviationPopulationNullableDoubleWithSelectorAsync,
                s_standardDeviationPopulationNullableInt32,
                s_standardDeviationPopulationNullableInt32Async,
                s_standardDeviationPopulationNullableInt32WithSelector,
                s_standardDeviationPopulationNullableInt32WithSelectorAsync,
                s_standardDeviationPopulationNullableInt64,
                s_standardDeviationPopulationNullableInt64Async,
                s_standardDeviationPopulationNullableInt64WithSelector,
                s_standardDeviationPopulationNullableInt64WithSelectorAsync,
                s_standardDeviationPopulationNullableSingle,
                s_standardDeviationPopulationNullableSingleAsync,
                s_standardDeviationPopulationNullableSingleWithSelector,
                s_standardDeviationPopulationNullableSingleWithSelectorAsync,
                s_standardDeviationPopulationSingle,
                s_standardDeviationPopulationSingleAsync,
                s_standardDeviationPopulationSingleWithSelector,
                s_standardDeviationPopulationSingleWithSelectorAsync
            ]);

            s_standardDeviationWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_standardDeviationPopulationDecimalWithSelector,
                s_standardDeviationPopulationDecimalWithSelectorAsync,
                s_standardDeviationPopulationDoubleWithSelector,
                s_standardDeviationPopulationDoubleWithSelectorAsync,
                s_standardDeviationPopulationInt32WithSelector,
                s_standardDeviationPopulationInt32WithSelectorAsync,
                s_standardDeviationPopulationInt64WithSelector,
                s_standardDeviationPopulationInt64WithSelectorAsync,
                s_standardDeviationPopulationNullableDecimalWithSelector,
                s_standardDeviationPopulationNullableDecimalWithSelectorAsync,
                s_standardDeviationPopulationNullableDoubleWithSelector,
                s_standardDeviationPopulationNullableDoubleWithSelectorAsync,
                s_standardDeviationPopulationNullableInt32WithSelector,
                s_standardDeviationPopulationNullableInt32WithSelectorAsync,
                s_standardDeviationPopulationNullableInt64WithSelector,
                s_standardDeviationPopulationNullableInt64WithSelectorAsync,
                s_standardDeviationPopulationNullableSingleWithSelector,
                s_standardDeviationPopulationNullableSingleWithSelectorAsync,
                s_standardDeviationPopulationSingleWithSelector,
                s_standardDeviationPopulationSingleWithSelectorAsync,
                s_standardDeviationSampleDecimalWithSelector,
                s_standardDeviationSampleDecimalWithSelectorAsync,
                s_standardDeviationSampleDoubleWithSelector,
                s_standardDeviationSampleDoubleWithSelectorAsync,
                s_standardDeviationSampleInt32WithSelector,
                s_standardDeviationSampleInt32WithSelectorAsync,
                s_standardDeviationSampleInt64WithSelector,
                s_standardDeviationSampleInt64WithSelectorAsync,
                s_standardDeviationSampleNullableDecimalWithSelector,
                s_standardDeviationSampleNullableDecimalWithSelectorAsync,
                s_standardDeviationSampleNullableDoubleWithSelector,
                s_standardDeviationSampleNullableDoubleWithSelectorAsync,
                s_standardDeviationSampleNullableInt32WithSelector,
                s_standardDeviationSampleNullableInt32WithSelectorAsync,
                s_standardDeviationSampleNullableInt64WithSelector,
                s_standardDeviationSampleNullableInt64WithSelectorAsync,
                s_standardDeviationSampleNullableSingleWithSelector,
                s_standardDeviationSampleNullableSingleWithSelectorAsync,
                s_standardDeviationSampleSingleWithSelector,
                s_standardDeviationSampleSingleWithSelectorAsync
            ]);

            s_sumOverloads = MethodInfoSet.Create(
            [
                s_sumDecimalAsync,
                s_sumDecimalWithSelectorAsync,
                s_sumDoubleAsync,
                s_sumDoubleWithSelectorAsync,
                s_sumInt32Async,
                s_sumInt32WithSelectorAsync,
                s_sumInt64Async,
                s_sumInt64WithSelectorAsync,
                s_sumNullableDecimalAsync,
                s_sumNullableDecimalWithSelectorAsync,
                s_sumNullableDoubleAsync,
                s_sumNullableDoubleWithSelectorAsync,
                s_sumNullableInt32Async,
                s_sumNullableInt32WithSelectorAsync,
                s_sumNullableInt64Async,
                s_sumNullableInt64WithSelectorAsync,
                s_sumNullableSingleAsync,
                s_sumNullableSingleWithSelectorAsync,
                s_sumSingleAsync,
                s_sumSingleWithSelectorAsync
            ]);

            s_sumWithSelectorOverloads = MethodInfoSet.Create(
            [
                s_sumDecimalWithSelectorAsync,
                s_sumDoubleWithSelectorAsync,
                s_sumInt32WithSelectorAsync,
                s_sumInt64WithSelectorAsync,
                s_sumNullableDecimalWithSelectorAsync,
                s_sumNullableDoubleWithSelectorAsync,
                s_sumNullableInt32WithSelectorAsync,
                s_sumNullableInt64WithSelectorAsync,
                s_sumNullableSingleWithSelectorAsync,
                s_sumSingleWithSelectorAsync
            ]);
        }

        public static MethodInfo AnyAsync => s_anyAsync;
        public static MethodInfo AnyWithPredicateAsync => s_anyWithPredicateAsync;
        public static MethodInfo AppendStage => s_appendStage;
        public static MethodInfo As => s_as;
        public static MethodInfo AverageDecimalAsync => s_averageDecimalAsync;
        public static MethodInfo AverageDecimalWithSelectorAsync => s_averageDecimalWithSelectorAsync;
        public static MethodInfo AverageDoubleAsync => s_averageDoubleAsync;
        public static MethodInfo AverageDoubleWithSelectorAsync => s_averageDoubleWithSelectorAsync;
        public static MethodInfo AverageInt32Async => s_averageInt32Async;
        public static MethodInfo AverageInt32WithSelectorAsync => s_averageInt32WithSelectorAsync;
        public static MethodInfo AverageInt64Async => s_averageInt64Async;
        public static MethodInfo AverageInt64WithSelectorAsync => s_averageInt64WithSelectorAsync;
        public static MethodInfo AverageNullableDecimalAsync => s_averageNullableDecimalAsync;
        public static MethodInfo AverageNullableDecimalWithSelectorAsync => s_averageNullableDecimalWithSelectorAsync;
        public static MethodInfo AverageNullableDoubleAsync => s_averageNullableDoubleAsync;
        public static MethodInfo AverageNullableDoubleWithSelectorAsync => s_averageNullableDoubleWithSelectorAsync;
        public static MethodInfo AverageNullableInt32Async => s_averageNullableInt32Async;
        public static MethodInfo AverageNullableInt32WithSelectorAsync => s_averageNullableInt32WithSelectorAsync;
        public static MethodInfo AverageNullableInt64Async => s_averageNullableInt64Async;
        public static MethodInfo AverageNullableInt64WithSelectorAsync => s_averageNullableInt64WithSelectorAsync;
        public static MethodInfo AverageNullableSingleAsync => s_averageNullableSingleAsync;
        public static MethodInfo AverageNullableSingleWithSelectorAsync => s_averageNullableSingleWithSelectorAsync;
        public static MethodInfo AverageSingleAsync => s_averageSingleAsync;
        public static MethodInfo AverageSingleWithSelectorAsync => s_averageSingleWithSelectorAsync;
        public static MethodInfo CountAsync => s_countAsync;
        public static MethodInfo CountWithPredicateAsync => s_countWithPredicateAsync;
        public static MethodInfo DensifyWithArrayPartitionByFields => s_densifyWithArrayPartitionByFields;
        public static MethodInfo Documents => s_documents;
        public static MethodInfo DocumentsWithSerializer => s_documentsWithSerializer;
        public static MethodInfo FirstAsync => s_firstAsync;
        public static MethodInfo FirstOrDefaultAsync => s_firstOrDefaultAsync;
        public static MethodInfo FirstOrDefaultWithPredicateAsync => s_firstOrDefaultWithPredicateAsync;
        public static MethodInfo FirstWithPredicateAsync => s_firstWithPredicateAsync;
        public static MethodInfo LeftJoin => s_leftJoin;
        public static MethodInfo LongCountAsync => s_longCountAsync;
        public static MethodInfo LongCountWithPredicateAsync => s_longCountWithPredicateAsync;
        public static MethodInfo LookupWithDocumentsAndLocalFieldAndForeignField => s_lookupWithDocumentsAndLocalFieldAndForeignField;
        public static MethodInfo LookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline => s_lookupWithDocumentsAndLocalFieldAndForeignFieldAndPipeline;
        public static MethodInfo LookupWithDocumentsAndPipeline => s_lookupWithDocumentsAndPipeline;
        public static MethodInfo LookupWithFromAndLocalFieldAndForeignField => s_lookupWithFromAndLocalFieldAndForeignField;
        public static MethodInfo LookupWithFromAndLocalFieldAndForeignFieldAndPipeline => s_lookupWithFromAndLocalFieldAndForeignFieldAndPipeline;
        public static MethodInfo LookupWithFromAndPipeline => s_lookupWithFromAndPipeline;
        public static MethodInfo MaxAsync => s_maxAsync;
        public static MethodInfo MaxWithSelectorAsync => s_maxWithSelectorAsync;
        public static MethodInfo MinAsync => s_minAsync;
        public static MethodInfo MinWithSelectorAsync => s_minWithSelectorAsync;
        public static MethodInfo Sample => s_sample;
        public static MethodInfo SingleAsync => s_singleAsync;
        public static MethodInfo SingleOrDefaultAsync => s_singleOrDefaultAsync;
        public static MethodInfo SingleOrDefaultWithPredicateAsync => s_singleOrDefaultWithPredicateAsync;
        public static MethodInfo SingleWithPredicateAsync => s_singleWithPredicateAsync;
        public static MethodInfo SkipWithLong => s_skipWithLong;
        public static MethodInfo StandardDeviationPopulationDecimal => s_standardDeviationPopulationDecimal;
        public static MethodInfo StandardDeviationPopulationDecimalAsync => s_standardDeviationPopulationDecimalAsync;
        public static MethodInfo StandardDeviationPopulationDecimalWithSelector => s_standardDeviationPopulationDecimalWithSelector;
        public static MethodInfo StandardDeviationPopulationDecimalWithSelectorAsync => s_standardDeviationPopulationDecimalWithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationDouble => s_standardDeviationPopulationDouble;
        public static MethodInfo StandardDeviationPopulationDoubleAsync => s_standardDeviationPopulationDoubleAsync;
        public static MethodInfo StandardDeviationPopulationDoubleWithSelector => s_standardDeviationPopulationDoubleWithSelector;
        public static MethodInfo StandardDeviationPopulationDoubleWithSelectorAsync => s_standardDeviationPopulationDoubleWithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationInt32 => s_standardDeviationPopulationInt32;
        public static MethodInfo StandardDeviationPopulationInt32Async => s_standardDeviationPopulationInt32Async;
        public static MethodInfo StandardDeviationPopulationInt32WithSelector => s_standardDeviationPopulationInt32WithSelector;
        public static MethodInfo StandardDeviationPopulationInt32WithSelectorAsync => s_standardDeviationPopulationInt32WithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationInt64 => s_standardDeviationPopulationInt64;
        public static MethodInfo StandardDeviationPopulationInt64Async => s_standardDeviationPopulationInt64Async;
        public static MethodInfo StandardDeviationPopulationInt64WithSelector => s_standardDeviationPopulationInt64WithSelector;
        public static MethodInfo StandardDeviationPopulationInt64WithSelectorAsync => s_standardDeviationPopulationInt64WithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationNullableDecimal => s_standardDeviationPopulationNullableDecimal;
        public static MethodInfo StandardDeviationPopulationNullableDecimalAsync => s_standardDeviationPopulationNullableDecimalAsync;
        public static MethodInfo StandardDeviationPopulationNullableDecimalWithSelector => s_standardDeviationPopulationNullableDecimalWithSelector;
        public static MethodInfo StandardDeviationPopulationNullableDecimalWithSelectorAsync => s_standardDeviationPopulationNullableDecimalWithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationNullableDouble => s_standardDeviationPopulationNullableDouble;
        public static MethodInfo StandardDeviationPopulationNullableDoubleAsync => s_standardDeviationPopulationNullableDoubleAsync;
        public static MethodInfo StandardDeviationPopulationNullableDoubleWithSelector => s_standardDeviationPopulationNullableDoubleWithSelector;
        public static MethodInfo StandardDeviationPopulationNullableDoubleWithSelectorAsync => s_standardDeviationPopulationNullableDoubleWithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationNullableInt32 => s_standardDeviationPopulationNullableInt32;
        public static MethodInfo StandardDeviationPopulationNullableInt32Async => s_standardDeviationPopulationNullableInt32Async;
        public static MethodInfo StandardDeviationPopulationNullableInt32WithSelector => s_standardDeviationPopulationNullableInt32WithSelector;
        public static MethodInfo StandardDeviationPopulationNullableInt32WithSelectorAsync => s_standardDeviationPopulationNullableInt32WithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationNullableInt64 => s_standardDeviationPopulationNullableInt64;
        public static MethodInfo StandardDeviationPopulationNullableInt64Async => s_standardDeviationPopulationNullableInt64Async;
        public static MethodInfo StandardDeviationPopulationNullableInt64WithSelector => s_standardDeviationPopulationNullableInt64WithSelector;
        public static MethodInfo StandardDeviationPopulationNullableInt64WithSelectorAsync => s_standardDeviationPopulationNullableInt64WithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationNullableSingle => s_standardDeviationPopulationNullableSingle;
        public static MethodInfo StandardDeviationPopulationNullableSingleAsync => s_standardDeviationPopulationNullableSingleAsync;
        public static MethodInfo StandardDeviationPopulationNullableSingleWithSelector => s_standardDeviationPopulationNullableSingleWithSelector;
        public static MethodInfo StandardDeviationPopulationNullableSingleWithSelectorAsync => s_standardDeviationPopulationNullableSingleWithSelectorAsync;
        public static MethodInfo StandardDeviationPopulationSingle => s_standardDeviationPopulationSingle;
        public static MethodInfo StandardDeviationPopulationSingleAsync => s_standardDeviationPopulationSingleAsync;
        public static MethodInfo StandardDeviationPopulationSingleWithSelector => s_standardDeviationPopulationSingleWithSelector;
        public static MethodInfo StandardDeviationPopulationSingleWithSelectorAsync => s_standardDeviationPopulationSingleWithSelectorAsync;
        public static MethodInfo StandardDeviationSampleDecimal => s_standardDeviationSampleDecimal;
        public static MethodInfo StandardDeviationSampleDecimalAsync => s_standardDeviationSampleDecimalAsync;
        public static MethodInfo StandardDeviationSampleDecimalWithSelector => s_standardDeviationSampleDecimalWithSelector;
        public static MethodInfo StandardDeviationSampleDecimalWithSelectorAsync => s_standardDeviationSampleDecimalWithSelectorAsync;
        public static MethodInfo StandardDeviationSampleDouble => s_standardDeviationSampleDouble;
        public static MethodInfo StandardDeviationSampleDoubleAsync => s_standardDeviationSampleDoubleAsync;
        public static MethodInfo StandardDeviationSampleDoubleWithSelector => s_standardDeviationSampleDoubleWithSelector;
        public static MethodInfo StandardDeviationSampleDoubleWithSelectorAsync => s_standardDeviationSampleDoubleWithSelectorAsync;
        public static MethodInfo StandardDeviationSampleInt32 => s_standardDeviationSampleInt32;
        public static MethodInfo StandardDeviationSampleInt32Async => s_standardDeviationSampleInt32Async;
        public static MethodInfo StandardDeviationSampleInt32WithSelector => s_standardDeviationSampleInt32WithSelector;
        public static MethodInfo StandardDeviationSampleInt32WithSelectorAsync => s_standardDeviationSampleInt32WithSelectorAsync;
        public static MethodInfo StandardDeviationSampleInt64 => s_standardDeviationSampleInt64;
        public static MethodInfo StandardDeviationSampleInt64Async => s_standardDeviationSampleInt64Async;
        public static MethodInfo StandardDeviationSampleInt64WithSelector => s_standardDeviationSampleInt64WithSelector;
        public static MethodInfo StandardDeviationSampleInt64WithSelectorAsync => s_standardDeviationSampleInt64WithSelectorAsync;
        public static MethodInfo StandardDeviationSampleNullableDecimal => s_standardDeviationSampleNullableDecimal;
        public static MethodInfo StandardDeviationSampleNullableDecimalAsync => s_standardDeviationSampleNullableDecimalAsync;
        public static MethodInfo StandardDeviationSampleNullableDecimalWithSelector => s_standardDeviationSampleNullableDecimalWithSelector;
        public static MethodInfo StandardDeviationSampleNullableDecimalWithSelectorAsync => s_standardDeviationSampleNullableDecimalWithSelectorAsync;
        public static MethodInfo StandardDeviationSampleNullableDouble => s_standardDeviationSampleNullableDouble;
        public static MethodInfo StandardDeviationSampleNullableDoubleAsync => s_standardDeviationSampleNullableDoubleAsync;
        public static MethodInfo StandardDeviationSampleNullableDoubleWithSelector => s_standardDeviationSampleNullableDoubleWithSelector;
        public static MethodInfo StandardDeviationSampleNullableDoubleWithSelectorAsync => s_standardDeviationSampleNullableDoubleWithSelectorAsync;
        public static MethodInfo StandardDeviationSampleNullableInt32 => s_standardDeviationSampleNullableInt32;
        public static MethodInfo StandardDeviationSampleNullableInt32Async => s_standardDeviationSampleNullableInt32Async;
        public static MethodInfo StandardDeviationSampleNullableInt32WithSelector => s_standardDeviationSampleNullableInt32WithSelector;
        public static MethodInfo StandardDeviationSampleNullableInt32WithSelectorAsync => s_standardDeviationSampleNullableInt32WithSelectorAsync;
        public static MethodInfo StandardDeviationSampleNullableInt64 => s_standardDeviationSampleNullableInt64;
        public static MethodInfo StandardDeviationSampleNullableInt64Async => s_standardDeviationSampleNullableInt64Async;
        public static MethodInfo StandardDeviationSampleNullableInt64WithSelector => s_standardDeviationSampleNullableInt64WithSelector;
        public static MethodInfo StandardDeviationSampleNullableInt64WithSelectorAsync => s_standardDeviationSampleNullableInt64WithSelectorAsync;
        public static MethodInfo StandardDeviationSampleNullableSingle => s_standardDeviationSampleNullableSingle;
        public static MethodInfo StandardDeviationSampleNullableSingleAsync => s_standardDeviationSampleNullableSingleAsync;
        public static MethodInfo StandardDeviationSampleNullableSingleWithSelector => s_standardDeviationSampleNullableSingleWithSelector;
        public static MethodInfo StandardDeviationSampleNullableSingleWithSelectorAsync => s_standardDeviationSampleNullableSingleWithSelectorAsync;
        public static MethodInfo StandardDeviationSampleSingle => s_standardDeviationSampleSingle;
        public static MethodInfo StandardDeviationSampleSingleAsync => s_standardDeviationSampleSingleAsync;
        public static MethodInfo StandardDeviationSampleSingleWithSelector => s_standardDeviationSampleSingleWithSelector;
        public static MethodInfo StandardDeviationSampleSingleWithSelectorAsync => s_standardDeviationSampleSingleWithSelectorAsync;
        public static MethodInfo SumDecimalAsync => s_sumDecimalAsync;
        public static MethodInfo SumDecimalWithSelectorAsync => s_sumDecimalWithSelectorAsync;
        public static MethodInfo SumDoubleAsync => s_sumDoubleAsync;
        public static MethodInfo SumDoubleWithSelectorAsync => s_sumDoubleWithSelectorAsync;
        public static MethodInfo SumInt32Async => s_sumInt32Async;
        public static MethodInfo SumInt32WithSelectorAsync => s_sumInt32WithSelectorAsync;
        public static MethodInfo SumInt64Async => s_sumInt64Async;
        public static MethodInfo SumInt64WithSelectorAsync => s_sumInt64WithSelectorAsync;
        public static MethodInfo SumNullableDecimalAsync => s_sumNullableDecimalAsync;
        public static MethodInfo SumNullableDecimalWithSelectorAsync => s_sumNullableDecimalWithSelectorAsync;
        public static MethodInfo SumNullableDoubleAsync => s_sumNullableDoubleAsync;
        public static MethodInfo SumNullableDoubleWithSelectorAsync => s_sumNullableDoubleWithSelectorAsync;
        public static MethodInfo SumNullableInt32Async => s_sumNullableInt32Async;
        public static MethodInfo SumNullableInt32WithSelectorAsync => s_sumNullableInt32WithSelectorAsync;
        public static MethodInfo SumNullableInt64Async => s_sumNullableInt64Async;
        public static MethodInfo SumNullableInt64WithSelectorAsync => s_sumNullableInt64WithSelectorAsync;
        public static MethodInfo SumNullableSingleAsync => s_sumNullableSingleAsync;
        public static MethodInfo SumNullableSingleWithSelectorAsync => s_sumNullableSingleWithSelectorAsync;
        public static MethodInfo SumSingleAsync => s_sumSingleAsync;
        public static MethodInfo SumSingleWithSelectorAsync => s_sumSingleWithSelectorAsync;
        public static MethodInfo TakeWithLong => s_takeWithLong;

        public static IReadOnlyMethodInfoSet AverageOverloads => s_averageOverloads;
        public static IReadOnlyMethodInfoSet AverageWithSelectorOverloads => s_averageWithSelectorOverloads;
        public static IReadOnlyMethodInfoSet CountOverloads => s_countOverloads;
        public static IReadOnlyMethodInfoSet FirstOverloads => s_firstOverloads;
        public static IReadOnlyMethodInfoSet FirstWithPredicateOverloads => s_firstWithPredicateOverloads;
        public static IReadOnlyMethodInfoSet LongCountOverloads => s_longCountOverloads;
        public static IReadOnlyMethodInfoSet LookupOverloads => s_lookupOverloads;
        public static IReadOnlyMethodInfoSet LookupWithDocumentsOverloads => s_lookupWithDocumentsOverloads;
        public static IReadOnlyMethodInfoSet LookupWithDocumentsAndPipelineOverloads => s_lookupWithDocumentsAndPipelineOverloads;
        public static IReadOnlyMethodInfoSet LookupWithFromOverloads => s_lookupWithFromOverloads;
        public static IReadOnlyMethodInfoSet LookupWithFromAndPipelineOverloads => s_lookupWithFromAndPipelineOverloads;
        public static IReadOnlyMethodInfoSet LookupWithLocalFieldAndForeignFieldOverloads => s_lookupWithLocalFieldAndForeignFieldOverloads;
        public static IReadOnlyMethodInfoSet MaxOverloads => s_maxOverloads;
        public static IReadOnlyMethodInfoSet MinOverloads => s_minOverloads;
        public static IReadOnlyMethodInfoSet SingleOverloads => s_singleOverloads;
        public static IReadOnlyMethodInfoSet SingleOrDefaultOverloads => s_singleOrDefaultOverloads;
        public static IReadOnlyMethodInfoSet SingleWithPredicateOverloads => s_singleWithPredicateOverloads;
        public static IReadOnlyMethodInfoSet SkipOrTakeWithLong => s_skipOrTakeWithLong;
        public static IReadOnlyMethodInfoSet StandardDeviationOverloads => s_standardDeviationOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationNullableOverloads => s_standardDeviationNullableOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationPopulationOverloads => s_standardDeviationPopulationOverloads;
        public static IReadOnlyMethodInfoSet StandardDeviationWithSelectorOverloads => s_standardDeviationWithSelectorOverloads;
        public static IReadOnlyMethodInfoSet SumOverloads => s_sumOverloads;
        public static IReadOnlyMethodInfoSet SumWithSelectorOverloads => s_sumWithSelectorOverloads;
    }
}
