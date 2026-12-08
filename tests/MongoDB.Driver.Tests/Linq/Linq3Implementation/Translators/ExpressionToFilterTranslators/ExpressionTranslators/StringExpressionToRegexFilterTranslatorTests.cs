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
using System.Linq.Expressions;
using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver.Linq.Linq3Implementation.Ast.Filters;
using MongoDB.Driver.Linq.Linq3Implementation.Translators.ExpressionToFilterTranslators.MethodTranslators;
using Xunit;

namespace MongoDB.Driver.Tests.Linq.Linq3Implementation.Translators.ExpressionToFilterTranslators.ExpressionTranslators;

public class StringExpressionToRegexFilterTranslatorTests
{
    private const string Value = "650000000000000000000001";

    private static readonly IBsonSerializer<string> __objectIdStringSerializer = new StringSerializer(BsonType.ObjectId);

    [Theory]
    [MemberData(nameof(ComparisonsOnFieldsNotRepresentedAsString))]
    public void CanTranslateComparisonExpression_should_return_false_when_field_is_not_represented_as_a_string(Expression<Func<TestClass, bool>> predicate)
    {
        CanTranslateComparisonExpression(predicate).Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(ComparisonsOnFieldsRepresentedAsString))]
    public void CanTranslateComparisonExpression_should_return_true_when_field_is_represented_as_a_string(Expression<Func<TestClass, bool>> predicate)
    {
        CanTranslateComparisonExpression(predicate).Should().BeTrue();
    }

    public static IEnumerable<object[]> ComparisonsOnFieldsNotRepresentedAsString()
    {
        yield return [(Expression<Func<TestClass, bool>>)(x => x.ObjectIdString == Value)];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.Child.ObjectIdString == Value)];
        yield return [(Expression<Func<TestClass, bool>>)(x => Mql.Field(x, "Field", __objectIdStringSerializer) == Value)];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.SymbolString == Value)];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.CustomSerializedString == Value)];
    }

    public static IEnumerable<object[]> ComparisonsOnFieldsRepresentedAsString()
    {
        yield return [(Expression<Func<TestClass, bool>>)(x => x.Name == "abc")];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.Name.ToLower() == "abc")];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.Name.ToLowerInvariant() == "abc")];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.Name.ToUpper() == "ABC")];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.Name.ToUpperInvariant() == "ABC")];
        yield return [(Expression<Func<TestClass, bool>>)(x => x.Name.Trim() == "abc")];
    }

    private static bool CanTranslateComparisonExpression(Expression<Func<TestClass, bool>> predicate)
    {
        var lambda = TestHelpers.MakeLambda(predicate);
        var context = TestHelpers.CreateTranslationContext(lambda);
        var comparison = (BinaryExpression)lambda.Body;

        return StringExpressionToRegexFilterTranslator.CanTranslateComparisonExpression(context, comparison.Left, AstComparisonFilterOperator.Eq, comparison.Right);
    }

    public class ChildClass
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string ObjectIdString { get; set; }
    }

    public class CustomStringSerializer : SerializerBase<string>
    {
        public override string Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args) => context.Reader.ReadString();
        public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, string value) => context.Writer.WriteString(value);
    }

    public class TestClass
    {
        public string Name { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string ObjectIdString { get; set; }
        [BsonRepresentation(BsonType.Symbol)]
        public string SymbolString { get; set; }
        [BsonSerializer(typeof(CustomStringSerializer))]
        public string CustomSerializedString { get; set; }
        public ChildClass Child { get; set; }
    }
}
