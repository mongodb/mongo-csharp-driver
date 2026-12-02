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
using FluentAssertions;
using MongoDB.Driver.Authentication.Oidc;
using MongoDB.Driver.Configuration;
using MongoDB.Driver.Core.Events;
using Moq;
using Xunit;

namespace MongoDB.Driver.Tests;

public class MongoClientBuilderExtensionsTests
{
    private static readonly CollectionNamespace __keyVaultNamespace = CollectionNamespace.FromFullName("encryption.__keyVault");

    // ---- AuthenticationBuilder ----

    [Fact]
    public void UseUsernamePassword_should_create_a_default_credential_in_the_admin_database()
    {
        var subject = new AuthenticationBuilder();

        var result = subject.UseUsernamePassword("user", "pass");

        result.Should().BeSameAs(subject);
        AssertPasswordCredential(subject.Credential, null, "admin", "user", "pass");
    }

    [Fact]
    public void UseUsernamePassword_with_auth_source_should_use_the_source()
    {
        var subject = new AuthenticationBuilder();

        subject.UseUsernamePassword("user", "pass", "other");

        AssertPasswordCredential(subject.Credential, null, "other", "user", "pass");
    }

    [Fact]
    public void UsePlainCredential_should_create_a_plain_credential_in_the_external_database()
    {
        var subject = new AuthenticationBuilder();

        var result = subject.UsePlainCredential("user", "pass");

        result.Should().BeSameAs(subject);
        AssertPasswordCredential(subject.Credential, "PLAIN", "$external", "user", "pass");
    }

    [Fact]
    public void UsePlainCredential_with_auth_source_should_use_the_source()
    {
        var subject = new AuthenticationBuilder();

        subject.UsePlainCredential("user", "pass", "other");

        AssertPasswordCredential(subject.Credential, "PLAIN", "other", "user", "pass");
    }

    [Fact]
    public void UseGssapiCredential_with_username_should_use_external_evidence()
    {
        var subject = new AuthenticationBuilder();

        var result = subject.UseGssapiCredential("user");

        result.Should().BeSameAs(subject);
        subject.Credential.Mechanism.Should().Be("GSSAPI");
        subject.Credential.Source.Should().Be("$external");
        subject.Credential.Username.Should().Be("user");
        subject.Credential.Evidence.Should().BeOfType<ExternalEvidence>();
    }

    [Fact]
    public void UseGssapiCredential_with_string_password_should_use_password_evidence()
    {
        var subject = new AuthenticationBuilder();

        subject.UseGssapiCredential("user", "pass");

        AssertPasswordCredential(subject.Credential, "GSSAPI", "$external", "user", "pass");
    }

    [Fact]
    public void UseOidcCallback_should_set_the_callback_property()
    {
        var callback = Mock.Of<IOidcCallback>();
        var subject = new AuthenticationBuilder();

        var result = subject.UseOidcCallback(callback);

        result.Should().BeSameAs(subject);
        subject.Credential.Mechanism.Should().Be("MONGODB-OIDC");
        subject.Credential.Username.Should().BeNull();
        subject.Credential.GetMechanismProperty<object>(OidcConfiguration.CallbackMechanismPropertyName, null).Should().BeSameAs(callback);
    }

    [Fact]
    public void UseOidcCallback_with_principal_name_should_set_the_username()
    {
        var callback = Mock.Of<IOidcCallback>();
        var subject = new AuthenticationBuilder();

        subject.UseOidcCallback(callback, "principal");

        subject.Credential.Username.Should().Be("principal");
        subject.Credential.GetMechanismProperty<object>(OidcConfiguration.CallbackMechanismPropertyName, null).Should().BeSameAs(callback);
    }

    [Fact]
    public void UseOidcEnvironment_should_set_the_environment_property()
    {
        var subject = new AuthenticationBuilder();

        var result = subject.UseOidcEnvironment("azure");

        result.Should().BeSameAs(subject);
        subject.Credential.Mechanism.Should().Be("MONGODB-OIDC");
        subject.Credential.Username.Should().BeNull();
        subject.Credential.GetMechanismProperty<string>(OidcConfiguration.EnvironmentMechanismPropertyName, null).Should().Be("azure");
    }

    [Fact]
    public void UseOidcEnvironment_with_username_should_set_the_username()
    {
        var subject = new AuthenticationBuilder();

        subject.UseOidcEnvironment("azure", "user");

        subject.Credential.Username.Should().Be("user");
        subject.Credential.GetMechanismProperty<string>(OidcConfiguration.EnvironmentMechanismPropertyName, null).Should().Be("azure");
    }

    [Fact]
    public void UseX509Credential_should_not_set_a_username()
    {
        var subject = new AuthenticationBuilder();

        var result = subject.UseX509Credential();

        result.Should().BeSameAs(subject);
        subject.Credential.Mechanism.Should().Be("MONGODB-X509");
        subject.Credential.Source.Should().Be("$external");
        subject.Credential.Username.Should().BeNull();
        subject.Credential.Evidence.Should().BeOfType<ExternalEvidence>();
    }

    [Fact]
    public void UseX509Credential_with_username_should_set_the_username()
    {
        var subject = new AuthenticationBuilder();

        subject.UseX509Credential("CN=client");

        subject.Credential.Username.Should().Be("CN=client");
        subject.Credential.Source.Should().Be("$external");
    }

    [Fact]
    public void Authentication_methods_should_replace_the_credential_configured_earlier()
    {
        var subject = new AuthenticationBuilder();

        subject.UseUsernamePassword("first", "pass")
            .UsePlainCredential("second", "pass")
            .UseX509Credential("third");

        subject.Credential.Mechanism.Should().Be("MONGODB-X509");
        subject.Credential.Username.Should().Be("third");
    }

    public static IEnumerable<object[]> AuthenticationCallsWithNullBuilder =>
    [
        ["UseUsernamePassword", new Action(() => ((AuthenticationBuilder)null).UseUsernamePassword("u", "p"))],
        ["UseUsernamePassword(authSource)", new Action(() => ((AuthenticationBuilder)null).UseUsernamePassword("u", "p", "db"))],
        ["UseGssapiCredential(user)", new Action(() => ((AuthenticationBuilder)null).UseGssapiCredential("u"))],
        ["UseGssapiCredential(user, string)", new Action(() => ((AuthenticationBuilder)null).UseGssapiCredential("u", "p"))],
        ["UseOidcCallback", new Action(() => ((AuthenticationBuilder)null).UseOidcCallback(Mock.Of<IOidcCallback>()))],
        ["UseOidcEnvironment", new Action(() => ((AuthenticationBuilder)null).UseOidcEnvironment("azure"))],
        ["UseX509Credential", new Action(() => ((AuthenticationBuilder)null).UseX509Credential())],
        ["UsePlainCredential", new Action(() => ((AuthenticationBuilder)null).UsePlainCredential("u", "p"))],
        ["UsePlainCredential(authSource)", new Action(() => ((AuthenticationBuilder)null).UsePlainCredential("u", "p", "db"))]
    ];

    [Theory]
    [MemberData(nameof(AuthenticationCallsWithNullBuilder))]
    public void Authentication_methods_should_throw_when_builder_is_null(string method, Action call)
    {
        var exception = Record.Exception(call);

        exception.Should().BeOfType<ArgumentNullException>(because: method)
            .Subject.ParamName.Should().Be("builder");
    }

    public static IEnumerable<object[]> InvalidAuthenticationArguments =>
    [
        [typeof(ArgumentNullException), "authSource", new Action<AuthenticationBuilder>(b => b.UseUsernamePassword("u", "p", null))],
        [typeof(ArgumentException), "authSource", new Action<AuthenticationBuilder>(b => b.UseUsernamePassword("u", "p", ""))],
        [typeof(ArgumentNullException), "authSource", new Action<AuthenticationBuilder>(b => b.UsePlainCredential("u", "p", null))],
        [typeof(ArgumentException), "authSource", new Action<AuthenticationBuilder>(b => b.UsePlainCredential("u", "p", ""))],
        [typeof(ArgumentNullException), "callback", new Action<AuthenticationBuilder>(b => b.UseOidcCallback(null))],
        [typeof(ArgumentNullException), "callback", new Action<AuthenticationBuilder>(b => b.UseOidcCallback(null, "principal"))],
        [typeof(ArgumentNullException), "environment", new Action<AuthenticationBuilder>(b => b.UseOidcEnvironment(null))],
        [typeof(ArgumentNullException), "environment", new Action<AuthenticationBuilder>(b => b.UseOidcEnvironment(null, "user"))]
    ];

    [Theory]
    [MemberData(nameof(InvalidAuthenticationArguments))]
    public void Authentication_methods_should_throw_for_invalid_arguments(Type expectedException, string expectedParamName, Action<AuthenticationBuilder> call)
    {
        var subject = new AuthenticationBuilder();

        var exception = Record.Exception(() => call(subject));

        exception.Should().BeOfType(expectedException);
        ((ArgumentException)exception).ParamName.Should().Be(expectedParamName);
    }

    // ---- DiagnosticsBuilder ----

    [Fact]
    public void Subscribe_with_handler_should_return_the_same_builder_and_subscribe_the_handler()
    {
        var subject = new DiagnosticsBuilder();
        var events = new List<ClusterOpeningEvent>();

        var result = subject.Subscribe<ClusterOpeningEvent>(events.Add);

        result.Should().BeSameAs(subject);
        var subscribers = subject.GetSubscribers();
        subscribers.Should().HaveCount(1);
        subscribers[0].TryGetEventHandler<ClusterOpeningEvent>(out var handler).Should().BeTrue();
        handler(default);
        events.Should().HaveCount(1);
        subscribers[0].TryGetEventHandler<ClusterClosingEvent>(out _).Should().BeFalse();
    }

    [Fact]
    public void Subscribe_with_handler_should_accumulate_handlers_for_the_same_event_type()
    {
        var subject = new DiagnosticsBuilder();
        var calls = new List<string>();

        subject
            .Subscribe<ClusterOpeningEvent>(_ => calls.Add("first"))
            .Subscribe<ClusterOpeningEvent>(_ => calls.Add("second"));

        var subscribers = subject.GetSubscribers();
        subscribers.Should().HaveCount(2);
        foreach (var subscriber in subscribers)
        {
            subscriber.TryGetEventHandler<ClusterOpeningEvent>(out var handler).Should().BeTrue();
            handler(default);
        }
        calls.Should().Equal("first", "second");
    }

    [Fact]
    public void Subscribe_with_subscriber_should_return_the_same_builder_and_add_the_subscriber()
    {
        var first = Mock.Of<IEventSubscriber>();
        var second = Mock.Of<IEventSubscriber>();
        var subject = new DiagnosticsBuilder();

        var result = subject.Subscribe(first).Subscribe(second);

        result.Should().BeSameAs(subject);
        subject.GetSubscribers().Should().Equal(first, second);
    }

    [Fact]
    public void Subscribe_should_keep_the_order_of_handlers_and_subscribers()
    {
        var subscriber = Mock.Of<IEventSubscriber>();
        var subject = new DiagnosticsBuilder();

        subject.Subscribe<ClusterOpeningEvent>(_ => { }).Subscribe(subscriber).Subscribe<ClusterClosingEvent>(_ => { });

        var subscribers = subject.GetSubscribers();
        subscribers.Should().HaveCount(3);
        subscribers[1].Should().BeSameAs(subscriber);
    }

    [Fact]
    public void Subscribe_with_handler_should_throw_when_handler_is_null()
    {
        var subject = new DiagnosticsBuilder();

        var exception = Record.Exception(() => subject.Subscribe<ClusterOpeningEvent>(null));

        exception.Should().BeOfType<ArgumentNullException>()
            .Subject.ParamName.Should().Be("handler");
    }

    [Fact]
    public void Subscribe_with_subscriber_should_throw_when_subscriber_is_null()
    {
        var subject = new DiagnosticsBuilder();

        var exception = Record.Exception(() => subject.Subscribe((IEventSubscriber)null));

        exception.Should().BeOfType<ArgumentNullException>()
            .Subject.ParamName.Should().Be("subscriber");
    }

    private static void AssertPasswordCredential(
        MongoCredential credential,
        string expectedMechanism,
        string expectedSource,
        string expectedUsername,
        string expectedPassword)
    {
        credential.Mechanism.Should().Be(expectedMechanism);
        credential.Source.Should().Be(expectedSource);
        credential.Username.Should().Be(expectedUsername);
        credential.Evidence.Should().BeOfType<PasswordEvidence>()
            .Subject.ToInsecureString().Should().Be(expectedPassword);
    }
}
