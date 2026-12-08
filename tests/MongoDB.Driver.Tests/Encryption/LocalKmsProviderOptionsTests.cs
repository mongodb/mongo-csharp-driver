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
using MongoDB.Driver.Encryption;
using Xunit;

namespace MongoDB.Driver.Tests.Encryption;

public class LocalKmsProviderOptionsTests
{
    [Fact]
    public void Properties_should_default_to_null()
    {
        var subject = new LocalKmsProviderOptions();

        subject.Key.Should().BeNull();
        subject.Name.Should().BeNull();
        subject.Tls.Should().BeNull();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ToKmsProviderOptions_should_map_a_copy_of_the_key(bool isNamed)
    {
        var key = new byte[96];
        var subject = new LocalKmsProviderOptions { Key = key };

        var result = subject.ToKmsProviderOptions(isNamed);
        key[0] = 1;

        result.Keys.Should().Equal("key");
        result["key"].Should().BeOfType<byte[]>().Subject.Should().OnlyContain(b => b == 0);
    }

    [Fact]
    public void ToKmsProviderOptions_should_throw_when_the_key_is_not_set()
    {
        var subject = new LocalKmsProviderOptions();

        var exception = Record.Exception(() => subject.ToKmsProviderOptions(isNamed: false));

        exception.Should().BeOfType<MongoConfigurationException>()
            .Subject.Message.Should().Contain(nameof(LocalKmsProviderOptions.Key));
    }

    [Theory]
    [InlineData(null, "local")]
    [InlineData("name1", "local:name1")]
    public void GetRegisteredName_should_combine_the_provider_type_and_the_name(string name, string expectedName)
    {
        var subject = new LocalKmsProviderOptions { Name = name };

        subject.GetRegisteredName().Should().Be(expectedName);
    }

    [Fact]
    public void GetRegisteredName_should_throw_when_the_name_is_empty()
    {
        var subject = new LocalKmsProviderOptions { Name = "" };

        var exception = Record.Exception(() => subject.GetRegisteredName());

        exception.Should().BeOfType<MongoConfigurationException>();
    }
}
