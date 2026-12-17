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
using FluentAssertions;
using Xunit;

namespace MongoDB.Driver.Core.Misc;

public class EnsureTests
{
    [Fact]
    public void IsNotNull_should_capture_argument_name_when_paramName_is_omitted()
    {
        string value = null;

        var exception = Record.Exception(() => Ensure.IsNotNull(value));

        exception.Should().BeOfType<ArgumentNullException>().Subject.ParamName.Should().Be("value");
    }

    [Fact]
    public void IsNotNull_should_use_explicit_paramName_when_provided()
    {
        string value = null;

        var exception = Record.Exception(() => Ensure.IsNotNull(value, "other"));

        exception.Should().BeOfType<ArgumentNullException>().Subject.ParamName.Should().Be("other");
    }

    [Fact]
    public void IsGreaterThanZero_should_capture_argument_name_when_paramName_is_omitted()
    {
        var count = 0;

        var exception = Record.Exception(() => Ensure.IsGreaterThanZero(count));

        exception.Should().BeOfType<ArgumentOutOfRangeException>().Subject.ParamName.Should().Be("count");
    }

    [Fact]
    public void IsBetween_should_capture_first_argument_name_when_paramName_is_omitted()
    {
        var size = 11;

        var exception = Record.Exception(() => Ensure.IsBetween(size, 1, 10));

        exception.Should().BeOfType<ArgumentOutOfRangeException>().Subject.ParamName.Should().Be("size");
    }
}
