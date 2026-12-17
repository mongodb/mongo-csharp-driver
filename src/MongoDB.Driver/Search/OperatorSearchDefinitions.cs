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
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver.Core.Misc;
using MongoDB.Driver.GeoJsonObjectModel;
using MongoDB.Driver.Linq.Linq3Implementation.Misc;

namespace MongoDB.Driver.Search
{
    internal sealed class AutocompleteSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchFuzzyOptions _fuzzy;
        private readonly SearchQueryDefinition _query;
        private readonly SearchAutocompleteTokenOrder _tokenOrder;

        public AutocompleteSearchDefinition(
            SearchPathDefinition<TDocument> path,
            SearchQueryDefinition query,
            SearchAutocompleteTokenOrder tokenOrder,
            SearchFuzzyOptions fuzzy,
            SearchScoreDefinition<TDocument> score)
                : base(OperatorType.Autocomplete, path, score)
        {
            _query = Ensure.IsNotNull(query, nameof(query));
            _tokenOrder = tokenOrder;
            _fuzzy = fuzzy;
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) => new()
           {
                { "query", _query.Render() },
                { "tokenOrder", _tokenOrder.ToCamelCase(), _tokenOrder != SearchAutocompleteTokenOrder.Any },
                { "fuzzy", () => _fuzzy.Render(), _fuzzy != null },
           };
    }

    internal sealed class CompoundSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly List<SearchDefinition<TDocument>> _filter;
        private readonly int _minimumShouldMatch;
        private readonly List<SearchDefinition<TDocument>> _must;
        private readonly List<SearchDefinition<TDocument>> _mustNot;
        private readonly List<SearchDefinition<TDocument>> _should;
        private readonly string[] _doesNotAffect;

        public CompoundSearchDefinition(
            List<SearchDefinition<TDocument>> must,
            List<SearchDefinition<TDocument>> mustNot,
            List<SearchDefinition<TDocument>> should,
            List<SearchDefinition<TDocument>> filter,
            int minimumShouldMatch,
            IEnumerable<string> doesNotAffect,
            SearchScoreDefinition<TDocument> score)
                : base(OperatorType.Compound, score)
        {
            // This constructor should always be called from the compound search definition builder that ensures the arguments are valid.
            _must = must;
            _mustNot = mustNot;
            _should = should;
            _filter = filter;
            _minimumShouldMatch = minimumShouldMatch;
            _doesNotAffect = doesNotAffect?.ToArray();
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
        {
            return new()
            {
                { "must", Render(_must), _must != null },
                { "mustNot", Render(_mustNot), _mustNot != null },
                { "should", Render(_should), _should != null },
                { "filter", Render(_filter), _filter != null },
                { "minimumShouldMatch", _minimumShouldMatch, _minimumShouldMatch > 0 },
                { "doesNotAffect", () => new BsonArray(_doesNotAffect), _doesNotAffect is { Length: > 0 } }
            };

            Func<BsonArray> Render(List<SearchDefinition<TDocument>> searchDefinitions) =>
                () => new BsonArray(searchDefinitions.Select(clause => clause.Render(args)));
        }
    }

    internal sealed class EmbeddedDocumentSearchDefinition<TDocument, TField> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchDefinition<TField> _operator;

        public EmbeddedDocumentSearchDefinition(FieldDefinition<TDocument, IEnumerable<TField>> path, SearchDefinition<TField> @operator, SearchScoreDefinition<TDocument> score)
            : base(OperatorType.EmbeddedDocument,
                  new SingleSearchPathDefinition<TDocument>(path),
                  score)
        {
            _operator = Ensure.IsNotNull(@operator, nameof(@operator));
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
        {
            // Add base path to all nested operator paths
            var pathPrefix = _path.Render(args).AsString;
            var newArgs = args
                .WithNewDocumentType(args.SerializerRegistry.GetSerializer<TField>())
                with
            { PathRenderArgs = new(pathPrefix) };

            return new("operator", _operator.Render(newArgs));
        }
    }

    /// <summary>
    /// Options for the equals search operator.
    /// </summary>
    /// <typeparam name="TDocument">The type of the document.</typeparam>
    public struct EqualsSearchOperatorOptions<TDocument>
    {
        /// <summary>
        /// Gets or sets the names of the facets whose counts this operator should not restrict.
        /// Those facets reflect the full result set regardless of the operator's filter.
        /// </summary>
        public IEnumerable<string> DoesNotAffect { get; set; }

        /// <summary>
        /// Gets or sets the score modifier.
        /// </summary>
        public SearchScoreDefinition<TDocument> Score { get; set; }
    }

    internal sealed class EqualsSearchDefinition<TDocument, TField> : OperatorSearchDefinition<TDocument>
    {
        private readonly TField _value;
        private readonly string[] _doesNotAffect;

        public EqualsSearchDefinition(FieldDefinition<TDocument> path, TField value, EqualsSearchOperatorOptions<TDocument> options)
            : base(OperatorType.Equals, path, options.Score)
        {
            _value = value;
            _doesNotAffect = options.DoesNotAffect?.Select(f => Ensure.IsNotNullOrEmpty(f, "DoesNotAffect")).ToArray();
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
        {
            BsonValue serializedValue;
            if (_useConfiguredSerializers)
            {
                var valueSerializer = fieldSerializer switch
                {
                    null => args.SerializerRegistry.GetSerializer<TField>(),
                    IBsonArraySerializer => ArraySerializerHelper.GetItemSerializer(fieldSerializer),
                    _ => fieldSerializer
                };

                serializedValue = SerializationHelper.SerializeValue(valueSerializer, _value);
            }
            else
            {
                serializedValue = ToBsonValue(_value);
            }

            return new BsonDocument
            {
                { "value", serializedValue },
                { "doesNotAffect", () => new BsonArray(_doesNotAffect), _doesNotAffect is { Length: > 0 } }
            };
        }
    }

    internal sealed class ExistsSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        public ExistsSearchDefinition(FieldDefinition<TDocument> path)
            : base(OperatorType.Exists, path, null)
        {
        }
    }

    internal sealed class FacetSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchFacet<TDocument>[] _facets;
        private readonly SearchDefinition<TDocument> _operator;

        public FacetSearchDefinition(SearchDefinition<TDocument> @operator, IEnumerable<SearchFacet<TDocument>> facets)
            : base(OperatorType.Facet)
        {
            _operator = @operator;
            _facets = Ensure.IsNotNullOrEmpty(facets, nameof(facets)).ToArray();
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) =>
            new()
            {
                { "operator", () => _operator.Render(args), _operator != null },
                { "facets", new BsonDocument(_facets.Select(f => new BsonElement(f.Name, f.Render(args)))) }
            };
    }

    internal sealed class GeoShapeSearchDefinition<TDocument, TCoordinates> : OperatorSearchDefinition<TDocument>
        where TCoordinates : GeoJsonCoordinates
    {
        private readonly GeoJsonGeometry<TCoordinates> _geometry;
        private readonly GeoShapeRelation _relation;

        public GeoShapeSearchDefinition(
            SearchPathDefinition<TDocument> path,
            GeoShapeRelation relation,
            GeoJsonGeometry<TCoordinates> geometry,
            SearchScoreDefinition<TDocument> score)
                : base(OperatorType.GeoShape, path, score)
        {
            _geometry = Ensure.IsNotNull(geometry, nameof(geometry));
            _relation = relation;
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) =>
            new()
            {
                { "geometry", _geometry.ToBsonDocument() },
                { "relation", _relation.ToCamelCase() }
            };
    }

    internal sealed class GeoWithinSearchDefinition<TDocument, TCoordinates> : OperatorSearchDefinition<TDocument>
        where TCoordinates : GeoJsonCoordinates
    {
        private readonly GeoWithinArea<TCoordinates> _area;

        public GeoWithinSearchDefinition(
            SearchPathDefinition<TDocument> path,
            GeoWithinArea<TCoordinates> area,
            SearchScoreDefinition<TDocument> score)
                : base(OperatorType.GeoWithin, path, score)
        {
            _area = Ensure.IsNotNull(area, nameof(area));
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) =>
            new(_area.Render());
    }

    internal sealed class HasAncestorSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly FieldDefinition<TDocument> _ancestorPath;
        private readonly SearchDefinition<TDocument> _operator;

        public HasAncestorSearchDefinition(
            FieldDefinition<TDocument> ancestorPath,
            SearchDefinition<TDocument> @operator,
            SearchScoreDefinition<TDocument> score)
            : base(OperatorType.HasAncestor, score)
        {
            _ancestorPath = Ensure.IsNotNull(ancestorPath, nameof(ancestorPath));
            _operator = Ensure.IsNotNull(@operator, nameof(@operator));
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
            => new()
            {
                { "ancestorPath", _ancestorPath.Render(args).FieldName },
                { "operator", _operator.Render(args with { PathRenderArgs = args.PathRenderArgs with { PathPrefix = null } }) }
            };
    }

    internal sealed class HasRootSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchDefinition<TDocument> _operator;

        public HasRootSearchDefinition(
            SearchDefinition<TDocument> @operator,
            SearchScoreDefinition<TDocument> score)
            : base(OperatorType.HasRoot, score)
        {
            _operator = Ensure.IsNotNull(@operator, nameof(@operator));
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
            => new()
            {
                { "operator", _operator.Render(args with { PathRenderArgs = args.PathRenderArgs with { PathPrefix = null } }) }
            };
    }

    /// <summary>
    /// Options for the in search operator.
    /// </summary>
    /// <typeparam name="TDocument">The type of the document.</typeparam>
    public struct InSearchOperatorOptions<TDocument>
    {
        /// <summary>
        /// Gets or sets the names of the facets whose counts this operator should not restrict.
        /// Those facets reflect the full result set regardless of the operator's filter.
        /// </summary>
        public IEnumerable<string> DoesNotAffect { get; set; }

        /// <summary>
        /// Gets or sets the score modifier.
        /// </summary>
        public SearchScoreDefinition<TDocument> Score { get; set; }
    }

    internal sealed class InSearchDefinition<TDocument, TField> : OperatorSearchDefinition<TDocument>
    {
        private readonly TField[] _values;
        private readonly string[] _doesNotAffect;

        public InSearchDefinition(
           SearchPathDefinition<TDocument> path,
           IEnumerable<TField> values,
           InSearchOperatorOptions<TDocument> options)
                : base(OperatorType.In, path, options.Score)
        {
            Ensure.IsNotNullOrEmpty(values, nameof(values));
            _values = values.ToArray();
            _doesNotAffect = options.DoesNotAffect?.Select(f => Ensure.IsNotNullOrEmpty(f, "DoesNotAffect")).ToArray();
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
        {
            BsonValue serializedValues;
            if (_useConfiguredSerializers)
            {
                var arraySerializer = fieldSerializer switch
                {
                    null => new ArraySerializer<TField>(args.SerializerRegistry.GetSerializer<TField>()),
                    IBsonArraySerializer => fieldSerializer,
                    _ => new ArraySerializer<TField>((IBsonSerializer<TField>)fieldSerializer)
                };

                serializedValues = SerializationHelper.SerializeValue(arraySerializer, _values);
            }
            else
            {
                serializedValues = new BsonArray(_values.Select(ToBsonValue));
            }

            return new BsonDocument
            {
                { "value", serializedValues },
                { "doesNotAffect", () => new BsonArray(_doesNotAffect), _doesNotAffect is { Length: > 0 } }
            };
        }
    }

    internal sealed class MoreLikeThisSearchDefinition<TDocument, TLike> : OperatorSearchDefinition<TDocument>
    {
        private readonly TLike[] _like;

        public MoreLikeThisSearchDefinition(IEnumerable<TLike> like)
            : base(OperatorType.MoreLikeThis)
        {
            _like = Ensure.IsNotNull(like, nameof(like)).ToArray();
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
        {
            var likeSerializer = typeof(TLike) switch
            {
                var t when t == typeof(BsonDocument) => null,
                var t when t == typeof(TDocument) => (IBsonSerializer<TLike>)args.DocumentSerializer,
                _ => args.SerializerRegistry.GetSerializer<TLike>()
            };

            return new("like", new BsonArray(_like.Select(document => document.ToBsonDocument(likeSerializer))));
        }
    }

    internal sealed class NearSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly BsonValue _origin;
        private readonly BsonValue _pivot;

        public NearSearchDefinition(
            SearchPathDefinition<TDocument> path,
            BsonValue origin,
            BsonValue pivot,
            SearchScoreDefinition<TDocument> score = null)
                : base(OperatorType.Near, path, score)
        {
            _origin = origin;
            _pivot = pivot;
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) => new()
           {
                { "origin", _origin },
                { "pivot", _pivot }
           };
    }

    internal sealed class PhraseSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchQueryDefinition _query;
        private readonly int? _slop;
        private readonly string _synonyms;

        public PhraseSearchDefinition(
            SearchPathDefinition<TDocument> path,
            SearchQueryDefinition query,
            SearchPhraseOptions<TDocument> options)
                : base(OperatorType.Phrase, path, options?.Score)
        {
            _query = Ensure.IsNotNull(query, nameof(query));
            _slop = options?.Slop;
            _synonyms = options?.Synonyms;
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) => new()
            {
                { "query", _query.Render() },
                { "slop", _slop, _slop != null },
                { "synonyms", _synonyms, _synonyms != null }
            };
    }

    internal sealed class QueryStringSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly SingleSearchPathDefinition<TDocument> _defaultPath;
        private readonly string _query;

        public QueryStringSearchDefinition(FieldDefinition<TDocument> defaultPath, string query, SearchScoreDefinition<TDocument> score)
            : base(OperatorType.QueryString, score)
        {
            _defaultPath = new SingleSearchPathDefinition<TDocument>(defaultPath);
            _query = Ensure.IsNotNull(query, nameof(query));
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) => new()
            {
                { "defaultPath", _defaultPath.Render(args) },
                { "query", _query }
            };
    }

    /// <summary>
    /// Options for the range search operator.
    /// </summary>
    /// <typeparam name="TDocument">The type of the document.</typeparam>
    public struct RangeSearchOperatorOptions<TDocument>
    {
        /// <summary>
        /// Gets or sets the names of the facets whose counts this operator should not restrict.
        /// Those facets reflect the full result set regardless of the operator's filter.
        /// </summary>
        public IEnumerable<string> DoesNotAffect { get; set; }

        /// <summary>
        /// Gets or sets the score modifier.
        /// </summary>
        public SearchScoreDefinition<TDocument> Score { get; set; }
    }

    internal sealed class RangeSearchDefinition<TDocument, TField> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchRangeV2<TField> _range;
        private readonly string[] _doesNotAffect;

        public RangeSearchDefinition(
            SearchPathDefinition<TDocument> path,
            SearchRangeV2<TField> range,
            RangeSearchOperatorOptions<TDocument> options)
                : base(OperatorType.Range, path, options.Score)
        {
            _range = range;
            _doesNotAffect = options.DoesNotAffect?.Select(f => Ensure.IsNotNullOrEmpty(f, "DoesNotAffect")).ToArray();
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
        {
            BsonValue serializedMin;
            BsonValue serializedMax;
            if (_useConfiguredSerializers)
            {
                var valueSerializer = fieldSerializer switch
                {
                    null => args.SerializerRegistry.GetSerializer<TField>(),
                    IBsonArraySerializer => ArraySerializerHelper.GetItemSerializer(fieldSerializer),
                    _ => fieldSerializer
                };

                serializedMin = _range.Min == null ? null : SerializationHelper.SerializeValue(valueSerializer, _range.Min.Value);
                serializedMax = _range.Max == null ? null : SerializationHelper.SerializeValue(valueSerializer, _range.Max.Value);
            }
            else
            {
                serializedMin = _range.Min == null ? null : ToBsonValue(_range.Min.Value);
                serializedMax = _range.Max == null ? null : ToBsonValue(_range.Max.Value);
            }

            var minInclusive = _range.Min?.Inclusive ?? false;
            var maxInclusive = _range.Max?.Inclusive ?? false;

            return new BsonDocument
            {
                { minInclusive ? "gte" : "gt", serializedMin, serializedMin != null },
                { maxInclusive ? "lte" : "lt", serializedMax, serializedMax != null },
                { "doesNotAffect", () => new BsonArray(_doesNotAffect), _doesNotAffect is { Length: > 0 } }
            };
        }
    }

    internal sealed class RegexSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly bool _allowAnalyzedField;
        private readonly SearchQueryDefinition _query;

        public RegexSearchDefinition(
            SearchPathDefinition<TDocument> path,
            SearchQueryDefinition query,
            bool allowAnalyzedField,
            SearchScoreDefinition<TDocument> score)
                : base(OperatorType.Regex, path, score)
        {
            _query = Ensure.IsNotNull(query, nameof(query));
            _allowAnalyzedField = allowAnalyzedField;
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) => new()
            {
                { "query", _query.Render() },
                { "allowAnalyzedField", _allowAnalyzedField, _allowAnalyzedField },
            };
    }

    internal sealed class SpanSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchSpanDefinition<TDocument> _clause;

        public SpanSearchDefinition(SearchSpanDefinition<TDocument> clause)
            : base(OperatorType.Span)
        {
            _clause = Ensure.IsNotNull(clause, nameof(clause));
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) => _clause.Render(args);
    }

    internal sealed class TextSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly SearchFuzzyOptions _fuzzy;
        private readonly string _matchCriteria;
        private readonly SearchQueryDefinition _query;
        private readonly string _synonyms;

        public TextSearchDefinition(
            SearchPathDefinition<TDocument> path,
            SearchQueryDefinition query,
            SearchTextOptions<TDocument> options)
                : base(OperatorType.Text, path, options?.Score)
        {
            _query = Ensure.IsNotNull(query, nameof(query));
            _fuzzy = options?.Fuzzy;
            _synonyms = options?.Synonyms;
            _matchCriteria = options?.MatchCriteria switch
            {
                MatchCriteria.All => "all",
                MatchCriteria.Any => "any",
                null => null,
                _ => throw new ArgumentException("Invalid match criteria set for Atlas Search text operator.")
            };
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer)
        {
            return new BsonDocument
            {
                { "query", _query.Render() },
                { "fuzzy", () => _fuzzy.Render(), _fuzzy != null },
                { "synonyms", _synonyms, _synonyms != null },
                { "matchCriteria", _matchCriteria, _matchCriteria != null }
            };
        }
    }

    internal sealed class VectorSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly QueryVector _queryVector;
        private readonly int _limit;
        private readonly VectorSearchOperatorOptions<TDocument> _options;

        public VectorSearchDefinition(
            SearchPathDefinition<TDocument> path,
            QueryVector queryVector,
            int limit,
            VectorSearchOperatorOptions<TDocument> options,
            SearchScoreDefinition<TDocument> score)
            : base(OperatorType.VectorSearch, path, score)
        {
            Ensure.IsNotNull(path, nameof(path));
            Ensure.IsNotNull(queryVector, nameof(queryVector));
            Ensure.IsGreaterThanZero(limit, nameof(limit));
            Ensure.That(options?.NumberOfCandidates is null || !options.Exact, "Number of candidates must be omitted for exact nearest neighbor search (ENN).");

            _queryVector = queryVector;
            _limit = limit;
            _options = options;
        }

        private protected override BsonDocument RenderArguments(
            RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) =>
            new()
            {
                { "queryVector", _queryVector.Vector },
                { "limit", _limit },
                { "numCandidates", () => _options.NumberOfCandidates.Value, _options?.NumberOfCandidates != null },
                { "filter", () => _options?.Filter.Render(args), _options?.Filter != null },
                { "exact", true, _options?.Exact == true }
            };
    }

    internal sealed class WildcardSearchDefinition<TDocument> : OperatorSearchDefinition<TDocument>
    {
        private readonly bool _allowAnalyzedField;
        private readonly SearchQueryDefinition _query;

        public WildcardSearchDefinition(
            SearchPathDefinition<TDocument> path,
            SearchQueryDefinition query,
            bool allowAnalyzedField,
            SearchScoreDefinition<TDocument> score)
                : base(OperatorType.Wildcard, path, score)
        {
            _query = Ensure.IsNotNull(query, nameof(query));
            _allowAnalyzedField = allowAnalyzedField;
        }

        private protected override BsonDocument RenderArguments(RenderArgs<TDocument> args,
            IBsonSerializer fieldSerializer) => new()
           {
                { "query", _query.Render() },
                { "allowAnalyzedField", _allowAnalyzedField, _allowAnalyzedField },
           };
    }
}
