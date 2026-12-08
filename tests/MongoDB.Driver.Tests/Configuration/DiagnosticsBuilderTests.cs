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
using Microsoft.Extensions.Logging;
using MongoDB.Driver.Configuration;
using Moq;
using Xunit;

namespace MongoDB.Driver.Tests.Configuration;

public class DiagnosticsBuilderTests
{
    [Fact]
    public void Constructor_should_initialize_defaults()
    {
        var subject = new DiagnosticsBuilder();

        subject.LoggerFactory.Should().BeNull();
        subject.LogMaxDocumentSize.Should().Be(MongoInternalDefaults.Logging.MaxDocumentSize);
        subject.TracingEnabled.Should().BeTrue();
        subject.TracingQueryTextMaxLength.Should().Be(0);
        subject.Subscribers.Should().BeEmpty();
        subject.GetSubscribers().Should().BeEmpty();
    }

    [Fact]
    public void Logging_and_tracing_properties_should_be_settable()
    {
        var loggerFactory = Mock.Of<ILoggerFactory>();
        var subject = new DiagnosticsBuilder();

        subject.LoggerFactory = loggerFactory;
        subject.LogMaxDocumentSize = 0;
        subject.TracingEnabled = false;
        subject.TracingQueryTextMaxLength = 512;

        subject.LoggerFactory.Should().BeSameAs(loggerFactory);
        subject.LogMaxDocumentSize.Should().Be(0);
        subject.TracingEnabled.Should().BeFalse();
        subject.TracingQueryTextMaxLength.Should().Be(512);
    }

    [Fact]
    public void LogMaxDocumentSize_should_throw_when_value_is_negative()
    {
        var subject = new DiagnosticsBuilder();

        var exception = Record.Exception(() => subject.LogMaxDocumentSize = -1);

        exception.Should().BeOfType<ArgumentOutOfRangeException>()
            .Subject.ParamName.Should().Be("LogMaxDocumentSize");
        subject.LogMaxDocumentSize.Should().Be(MongoInternalDefaults.Logging.MaxDocumentSize);
    }

    [Fact]
    public void TracingQueryTextMaxLength_should_throw_when_value_is_negative()
    {
        var subject = new DiagnosticsBuilder();

        var exception = Record.Exception(() => subject.TracingQueryTextMaxLength = -1);

        exception.Should().BeOfType<ArgumentOutOfRangeException>()
            .Subject.ParamName.Should().Be("TracingQueryTextMaxLength");
        subject.TracingQueryTextMaxLength.Should().Be(0);
    }

    [Fact]
    public void CreateLoggingSettings_should_return_null_without_a_logger_factory()
    {
        var subject = new DiagnosticsBuilder { LogMaxDocumentSize = 10 };

        subject.CreateLoggingSettings().Should().BeNull();
    }

    [Fact]
    public void CreateLoggingSettings_should_use_the_logger_factory_and_max_document_size()
    {
        var loggerFactory = Mock.Of<ILoggerFactory>();
        var subject = new DiagnosticsBuilder { LoggerFactory = loggerFactory, LogMaxDocumentSize = 10 };

        var result = subject.CreateLoggingSettings();

        result.LoggerFactory.Should().BeSameAs(loggerFactory);
        result.MaxDocumentSize.Should().Be(10);
    }

    [Fact]
    public void CreateTracingOptions_should_return_null_for_the_default_configuration()
    {
        new DiagnosticsBuilder().CreateTracingOptions().Should().BeNull();
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 100)]
    [InlineData(false, 100)]
    public void CreateTracingOptions_should_reflect_a_non_default_configuration(bool enabled, int queryTextMaxLength)
    {
        var subject = new DiagnosticsBuilder { TracingEnabled = enabled, TracingQueryTextMaxLength = queryTextMaxLength };

        var result = subject.CreateTracingOptions();

        result.Disabled.Should().Be(!enabled);
        result.QueryTextMaxLength.Should().Be(queryTextMaxLength);
    }

    [Fact]
    public void Validate_should_throw_when_Subscribers_contains_null()
    {
        var subject = new DiagnosticsBuilder();
        subject.Subscribers.Add(null);

        var exception = Record.Exception(() => subject.Validate());

        exception.Should().BeOfType<MongoConfigurationException>();
        exception.Message.Should().Contain("Subscribers cannot contain null");
    }

    [Fact]
    public void Validate_should_accept_valid_configuration()
    {
        var subject = new DiagnosticsBuilder();
        subject.Subscribers.Add(Mock.Of<MongoDB.Driver.Core.Events.IEventSubscriber>());

        var exception = Record.Exception(() => subject.Validate());

        exception.Should().BeNull();
    }
}
