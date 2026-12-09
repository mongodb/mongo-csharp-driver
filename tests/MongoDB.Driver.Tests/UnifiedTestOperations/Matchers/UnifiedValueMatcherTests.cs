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

using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Driver.Tests.UnifiedTestOperations.Matchers;
using MongoDB.TestHelpers.XunitExtensions;
using Xunit;

namespace MongoDB.Driver.Tests.UnifiedTestOperations;

public class UnifiedValueMatcherTests
{
    [Theory]
    [InlineData("{ n : 5 }", "{ n : { $$gte : 1 } }")]
    [InlineData("{ n : 5 }", "{ n : { $$gte : 5 } }")]
    [InlineData("{ n : 5.5 }", "{ n : { $$gte : 5 } }")]
    [InlineData("{ n : { $numberLong : '5' } }", "{ n : { $$gte : 5 } }")]
    public void AssertValuesMatch_with_gte_should_pass_when_actual_is_greater_or_equal(string actualJson, string expectedJson)
    {
        var subject = new UnifiedValueMatcher(entityMap: null);

        var exception = Record.Exception(() => subject.AssertValuesMatch(BsonDocument.Parse(actualJson), BsonDocument.Parse(expectedJson)));

        exception.Should().BeNull();
    }

    [Theory]
    [InlineData("{ n : 5 }", "{ n : { $$gte : 6 } }")]
    [InlineData("{ n : 4.5 }", "{ n : { $$gte : 5 } }")]
    [InlineData("{ n : 'text' }", "{ n : { $$gte : 1 } }")]
    public void AssertValuesMatch_with_gte_should_fail_when_actual_is_lower_or_not_numeric(string actualJson, string expectedJson)
    {
        var subject = new UnifiedValueMatcher(entityMap: null);

        var exception = Record.Exception(() => subject.AssertValuesMatch(BsonDocument.Parse(actualJson), BsonDocument.Parse(expectedJson)));

        exception.Should().BeOfType<AssertionException>();
    }

    [Theory]
    [InlineData("{ n : 5 }", "{ n : { $$lte : 5 } }")]
    [InlineData("{ n : 4 }", "{ n : { $$lte : 5 } }")]
    public void AssertValuesMatch_with_lte_should_pass_when_actual_is_lower_or_equal(string actualJson, string expectedJson)
    {
        var subject = new UnifiedValueMatcher(entityMap: null);

        var exception = Record.Exception(() => subject.AssertValuesMatch(BsonDocument.Parse(actualJson), BsonDocument.Parse(expectedJson)));

        exception.Should().BeNull();
    }
}
