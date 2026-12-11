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
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using Xunit;

namespace MongoDB.Bson.Tests.Serialization.Conventions
{
    public class ScalarDiscriminatorConventionTests
    {
        [Fact]
        public void GetDiscriminatorsForTypeAndSubTypes_should_return_expected_result_for_interface()
        {
            var subject = CreateSubject();

            var result = subject.GetDiscriminatorsForTypeAndSubTypes(typeof(IEvent));

            result.Should().Equal(new BsonValue[] { "SystemPing", "UserCreated", "UserDeleted" });
        }

        [Fact]
        public void GetDiscriminatorsForTypeAndSubTypes_should_return_expected_result_for_derived_interface()
        {
            var subject = CreateSubject();

            var result = subject.GetDiscriminatorsForTypeAndSubTypes(typeof(IAuditEvent));

            result.Should().Equal(new BsonValue[] { "UserCreated", "UserDeleted" });
        }

        [Fact]
        public void GetDiscriminatorsForTypeAndSubTypes_should_return_empty_array_for_interface_without_implementors()
        {
            var subject = CreateSubject();

            var result = subject.GetDiscriminatorsForTypeAndSubTypes(typeof(IUnimplementedEvent));

            result.Should().BeEmpty();
        }

        [Fact]
        public void GetDiscriminatorsForTypeAndSubTypes_should_return_expected_result_for_concrete_class()
        {
            var subject = CreateSubject();

            var result = subject.GetDiscriminatorsForTypeAndSubTypes(typeof(UserCreatedEvent));

            result.Should().Equal(new BsonValue[] { "UserCreated" });
        }

        private static ScalarDiscriminatorConvention CreateSubject()
        {
            var domain = BsonSerializationDomain.CreateWithDefaultConfiguration("Test");
            domain.ClassMapRegistry.RegisterClassMap<UserCreatedEvent>(cm =>
            {
                cm.AutoMap();
                cm.SetDiscriminator("UserCreated");
            });
            domain.ClassMapRegistry.RegisterClassMap<UserDeletedEvent>(cm =>
            {
                cm.AutoMap();
                cm.SetDiscriminator("UserDeleted");
            });
            domain.ClassMapRegistry.RegisterClassMap<SystemPingEvent>(cm =>
            {
                cm.AutoMap();
                cm.SetDiscriminator("SystemPing");
            });
            domain.ClassMapRegistry.RegisterClassMap<UnrelatedEvent>(cm =>
            {
                cm.AutoMap();
                cm.SetDiscriminator("Unrelated");
            });

            return new ScalarDiscriminatorConvention(domain, "_t");
        }

        private interface IEvent { }

        private interface IAuditEvent : IEvent { }

        private interface IUnimplementedEvent : IEvent { }

        private sealed class UserCreatedEvent : IAuditEvent { }

        private sealed class UserDeletedEvent : IAuditEvent { }

        private sealed class SystemPingEvent : IEvent { }

        private sealed class UnrelatedEvent { }
    }
}
