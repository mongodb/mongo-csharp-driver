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
using MongoDB.TestHelpers.XunitExtensions;
using Xunit;

namespace MongoDB.Driver.Tests.UnifiedTestOperations.Matchers;

public class UnifiedValueMatcherTests
{
    [Theory]
    [InlineData(5, "{ $$gte : 5 }")]
    [InlineData(6, "{ $$gte : 5 }")]
    [InlineData(5, "{ $$lte : 5 }")]
    [InlineData(4, "{ $$lte : 5 }")]
    public void AssertValuesMatch_with_root_numeric_bound_should_pass_when_within_bound(int actual, string expected)
    {
        var subject = new UnifiedValueMatcher(entityMap: null);

        var exception = Record.Exception(() => subject.AssertValuesMatch(new BsonInt32(actual), BsonDocument.Parse(expected)));

        exception.Should().BeNull();
    }

    [Theory]
    [InlineData(4, "{ $$gte : 5 }")]
    [InlineData(6, "{ $$lte : 5 }")]
    public void AssertValuesMatch_with_root_numeric_bound_should_fail_when_outside_bound(int actual, string expected)
    {
        var subject = new UnifiedValueMatcher(entityMap: null);

        var exception = Record.Exception(() => subject.AssertValuesMatch(new BsonInt32(actual), BsonDocument.Parse(expected)));

        exception.Should().BeOfType<AssertionException>();
    }

    [Theory]
    [InlineData("{ n : { $$gte : 1 } }")]
    [InlineData("{ n : { $$lte : 1 } }")]
    public void AssertValuesMatch_with_numeric_bound_should_fail_when_field_is_missing(string expected)
    {
        var subject = new UnifiedValueMatcher(entityMap: null);

        var exception = Record.Exception(() => subject.AssertValuesMatch(new BsonDocument(), BsonDocument.Parse(expected)));

        exception.Should().BeOfType<AssertionException>();
    }
}
