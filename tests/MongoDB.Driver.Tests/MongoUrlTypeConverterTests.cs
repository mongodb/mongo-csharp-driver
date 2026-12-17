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
using System.ComponentModel;
using System.Globalization;
using FluentAssertions;
using Xunit;

namespace MongoDB.Driver.Tests
{
    public class MongoUrlTypeConverterTests
    {
        [Fact]
        public void MongoUrl_should_be_decorated_with_MongoUrlTypeConverter()
        {
            var converter = TypeDescriptor.GetConverter(typeof(MongoUrl));

            converter.Should().BeOfType<MongoUrlTypeConverter>();
        }

        [Theory]
        [InlineData(typeof(string), true)]
        [InlineData(typeof(int), false)]
        public void CanConvertFrom_should_return_expected_result(Type sourceType, bool expectedResult)
        {
            var subject = new MongoUrlTypeConverter();

            subject.CanConvertFrom(sourceType).Should().Be(expectedResult);
        }

        [Theory]
        [InlineData(typeof(string), true)]
        [InlineData(typeof(int), false)]
        public void CanConvertTo_should_return_expected_result(Type destinationType, bool expectedResult)
        {
            var subject = new MongoUrlTypeConverter();

            subject.CanConvertTo(destinationType).Should().Be(expectedResult);
        }

        [Fact]
        public void ConvertFrom_should_throw_for_unsupported_value()
        {
            var subject = new MongoUrlTypeConverter();

            var exception = Record.Exception(() => subject.ConvertFrom(null, CultureInfo.InvariantCulture, 1));

            exception.Should().BeOfType<NotSupportedException>();
        }

        [Fact]
        public void ConvertTo_should_throw_for_unsupported_destination_type()
        {
            var subject = new MongoUrlTypeConverter();

            var exception = Record.Exception(() => subject.ConvertTo(new MongoUrl("mongodb://localhost"), typeof(int)));

            exception.Should().BeOfType<NotSupportedException>();
        }

        [Theory]
        [InlineData("mongodb://localhost")]
        [InlineData("mongodb://user:secret@localhost/?authSource=admin")]
        [InlineData("mongodb://user:p%40ss%3Aword@host1:27017,host2:27018/db?replicaSet=rs0&authSource=admin")]
        public void String_roundtrip_should_preserve_unredacted_url(string connectionString)
        {
            var converter = TypeDescriptor.GetConverter(typeof(MongoUrl));
            var url = new MongoUrl(connectionString);

            var text = (string)converter.ConvertTo(url, typeof(string));
            var result = (MongoUrl)converter.ConvertFrom(text);

            text.Should().Be(url.Url);
            result.Should().Be(url);
            result.Username.Should().Be(url.Username);
            result.Password.Should().Be(url.Password);
        }
    }
}
