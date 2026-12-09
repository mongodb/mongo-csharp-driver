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
using System.Threading.Tasks;
using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Driver.Core.Clusters;
using MongoDB.Driver.Core.TestHelpers.XunitExtensions;
using MongoDB.TestHelpers.XunitExtensions;
using Xunit;

namespace MongoDB.Driver.Core.Operations
{
    public class DropDatabaseOperationTests : OperationTestBase
    {
        [Fact]
        public void constructor_should_initialize_subject()
        {
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);

            subject.DatabaseNamespace.Should().BeSameAs(_databaseNamespace);
            subject.MessageEncoderSettings.Should().BeSameAs(_messageEncoderSettings);
        }

        [Fact]
        public void constructor_should_throw_when_databaseNamespace_is_null()
        {
            var exception = Record.Exception(() => { new DropDatabaseOperation(null, _messageEncoderSettings); });

            exception.Should().BeOfType<ArgumentNullException>().Subject
                .ParamName.Should().Be("databaseNamespace");
        }

        [Fact]
        public void CreateCommand_should_return_expected_result()
        {
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);
            var expectedResult = new BsonDocument
            {
                { "dropDatabase", 1 }
            };
            var connectionDescription = OperationTestHelper.CreateConnectionDescription();
            using var session = OperationTestHelper.CreateSession();
            using var operationContext = new OperationContext(session);

            var result = subject.CreateCommand(operationContext, connectionDescription, null);

            result.Should().Be(expectedResult);
        }

        [Theory]
        [ParameterAttributeData]
        public void CreateCommand_should_return_expected_result_when_WriteConcern_is_set(
            [Values(null, 1, 2)] int? w,
            [Values(null, 100)] int? wtimeout,
            [Values(true, false)] bool hasOperationTimeout)
        {
            var writeConcern = w.HasValue ? new WriteConcern(w.Value) : null;
            if (wtimeout.HasValue)
            {
                writeConcern ??= WriteConcern.Acknowledged;
                writeConcern = writeConcern.With(wTimeout: TimeSpan.FromMilliseconds(wtimeout.Value));
            }

            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings)
            {
                WriteConcern = writeConcern
            };

            var connectionDescription = OperationTestHelper.CreateConnectionDescription();
            using var operationContext = new OperationContext(OperationTestHelper.CreateSession(), timeout: hasOperationTimeout ? TimeSpan.FromSeconds(42) : null);

            var result = subject.CreateCommand(operationContext, connectionDescription, null);

            var expectedWriteConcern = writeConcern?.ToBsonDocument();
            if (hasOperationTimeout)
            {
                expectedWriteConcern?.Remove("wtimeout");
            }

            var expectedResult = new BsonDocument
            {
                { "dropDatabase", 1 },
                { "writeConcern", () => expectedWriteConcern, w.HasValue || (wtimeout.HasValue && !hasOperationTimeout) }
            };
            result.Should().Be(expectedResult);
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_return_expected_result(
            [Values(false, true)]
            bool async)
        {
            RequireServer.Check();
            EnsureDatabaseExists();

            using (var session = CreateSession())
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadWriteBinding())
            {
                var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);

                var result = ExecuteOperation(operationContext, subject, binding, async);

                result["ok"].ToBoolean().Should().BeTrue();
            }
        }

        [Theory]
        [ParameterAttributeData]
        public async Task Execute_should_set_operation_name([Values(false, true)] bool async)
        {
            RequireServer.Check();
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);

            await VerifyOperationNameIsSet(subject, async, "dropDatabase");
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_throw_when_binding_is_null(
            [Values(false, true)]
            bool async)
        {
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);
            using var session = CreateSession();
            using var operationContext = new OperationContext(session);

            Action action = () => ExecuteOperation(operationContext, subject, null, async);

            action.ShouldThrow<ArgumentNullException>().And.ParamName.Should().Be("binding");
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_throw_when_a_write_concern_error_occurs(
            [Values(false, true)]
            bool async)
        {
            RequireServer.Check().ClusterType(ClusterType.ReplicaSet).DisaggregatedStorage(false);
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings)
            {
                WriteConcern = new WriteConcern(9)
            };

            var exception = Record.Exception(() =>
            {
                using (var session = CreateSession())
                using (var operationContext = new OperationContext(session))
                using (var binding = CreateReadWriteBinding())
                {
                    ExecuteOperation(operationContext, subject, binding, async);
                }
            });

            exception.Should().BeOfType<MongoWriteConcernException>();
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_send_session_id_when_supported(
            [Values(false, true)] bool async)
        {
            RequireServer.Check();
            EnsureDatabaseExists();
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);

            VerifySessionIdWasSentWhenSupported(subject, "dropDatabase", async);
        }

        [Fact]
        public void DatabaseNamespace_get_should_return_expected_result()
        {
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);

            var result = subject.DatabaseNamespace;

            result.Should().BeSameAs(_databaseNamespace);
        }

        [Fact]
        public void MessageEncoderSettings_get_should_return_expected_result()
        {
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);

            var result = subject.MessageEncoderSettings;

            result.Should().BeSameAs(_messageEncoderSettings);
        }

        [Theory]
        [ParameterAttributeData]
        public void WriteConcern_get_and_set_should_work(
            [Values(null, 1, 2)]
            int? w)
        {
            var subject = new DropDatabaseOperation(_databaseNamespace, _messageEncoderSettings);
            var value = w.HasValue ? new WriteConcern(w.Value) : null;

            subject.WriteConcern = value;
            var result = subject.WriteConcern;

            result.Should().BeSameAs(value);
        }
    }
}
