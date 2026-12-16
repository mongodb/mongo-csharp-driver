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

using System.Linq;
using System.Linq.Expressions;
using MongoDB.Bson.Serialization;
using MongoDB.Driver.Linq.Linq3Implementation.Ast;
using MongoDB.Driver.Linq.Linq3Implementation.Ast.Stages;
using MongoDB.Driver.Linq.Linq3Implementation.ExtensionMethods;
using MongoDB.Driver.Linq.Linq3Implementation.Translators;
using MongoDB.Driver.Linq.Linq3Implementation.Translators.ExpressionToPipelineTranslators;

namespace MongoDB.Driver.Linq.Linq3Implementation.Misc;

internal static class JoinInnerSequenceHelper
{
    private const string UnsupportedInnerMessage = "inner expression must be a MongoDB IQueryable against a collection optionally followed by Where or OfType";

    public static AstStage CreateLookupStage(
        string innerCollectionName,
        string localField,
        string foreignField,
        AstPipeline innerFilterPipeline,
        string @as)
    {
        // A filtered inner sequence needs the concise $lookup syntax (MongoDB 5.0+); a bare collection works on all servers.
        return innerFilterPipeline == null
            ? AstStage.Lookup(innerCollectionName, localField, foreignField, @as)
            : AstStage.Lookup(innerCollectionName, localField, foreignField, [], innerFilterPipeline, @as);
    }

    public static (string CollectionName, IBsonSerializer Serializer, AstPipeline FilterPipeline) Translate(
        TranslationContext context,
        Expression innerExpression,
        Expression containerExpression)
    {
        if (innerExpression is ConstantExpression)
        {
            var (collectionName, serializer) = innerExpression.GetCollectionInfoFromQueryable(containerExpression);
            return (collectionName, serializer, null);
        }

        if (!TranslationContext.TryGetUltimateSource(innerExpression, out var rootExpression))
        {
            throw new ExpressionNotSupportedException(innerExpression, containerExpression, because: UnsupportedInnerMessage);
        }

        var (rootCollectionName, _) = rootExpression.GetCollectionInfoFromQueryable(containerExpression);
        var innerTranslation = ExpressionToPipelineTranslator.Translate(context, innerExpression);

        // Only filters can be applied inside the correlated $lookup. Cardinality operators (Take/Skip/Distinct)
        // would apply per outer document instead of once globally. See CSHARP-6118.
        if (!innerTranslation.Ast.Stages.All(stage => stage is AstMatchStage))
        {
            throw new ExpressionNotSupportedException(innerExpression, containerExpression, because: UnsupportedInnerMessage);
        }

        var filterPipeline = innerTranslation.Ast.Stages.Count > 0 ? innerTranslation.Ast : null;
        return (rootCollectionName, innerTranslation.OutputSerializer, filterPipeline);
    }
}
