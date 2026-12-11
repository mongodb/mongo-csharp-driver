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
using System.Linq;
using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Driver.Core.Bindings;
using MongoDB.Driver.Core.Clusters;
using MongoDB.Driver.Core.TestHelpers.XunitExtensions;
using MongoDB.TestHelpers.XunitExtensions;
using Xunit;

namespace MongoDB.Driver.Core.Operations
{
    public class CreateViewOperationTests : OperationTestBase
    {
        private readonly BsonDocument[] _pipeline = new[] { new BsonDocument("$match", new BsonDocument("x", 1)) };
        private readonly string _viewName = $"{nameof(CreateViewOperationTests)}-view";

        [Theory]
        [ParameterAttributeData]
        public void constructor_should_initialize_instance(
            [Values("a", "b")]
            string viewName)
        {
            var subject = new CreateViewOperation(_databaseNamespace, viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings);

            subject.Collation.Should().BeNull();
            subject.DatabaseNamespace.Should().BeSameAs(_databaseNamespace);
            subject.MessageEncoderSettings.Should().BeSameAs(_messageEncoderSettings);
            subject.Pipeline.Should().Equal(_pipeline);
            subject.ViewName.Should().Be(viewName);
            subject.ViewOn.Should().Be(_collectionNamespace.CollectionName);
            subject.WriteConcern.Should().BeNull();
        }

        [Fact]
        public void constructor_should_throw_when_databaseNamespace_is_null()
        {
            var exception = Record.Exception(() => new CreateViewOperation(null, _viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings));

            var argumentNullException = exception.Should().BeOfType<ArgumentNullException>().Subject;
            argumentNullException.ParamName.Should().Be("databaseNamespace");
        }

        [Fact]
        public void constructor_should_throw_when_viewName_is_null()
        {
            var exception = Record.Exception(() => new CreateViewOperation(_databaseNamespace, null, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings));

            var argumentNullException = exception.Should().BeOfType<ArgumentNullException>().Subject;
            argumentNullException.ParamName.Should().Be("viewName");
        }

        [Fact]
        public void constructor_should_throw_when_viewOn_is_null()
        {
            var exception = Record.Exception(() => new CreateViewOperation(_databaseNamespace, _viewName, null, _pipeline, _messageEncoderSettings));

            var argumentNullException = exception.Should().BeOfType<ArgumentNullException>().Subject;
            argumentNullException.ParamName.Should().Be("viewOn");
        }

        [Fact]
        public void constructor_should_throw_when_pipeline_is_null()
        {
            var exception = Record.Exception(() => new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, null, _messageEncoderSettings));

            var argumentNullException = exception.Should().BeOfType<ArgumentNullException>().Subject;
            argumentNullException.ParamName.Should().Be("pipeline");
        }

        [Fact]
        public void constructor_should_throw_when_messageEncoderSettings_is_null()
        {
            var exception = Record.Exception(() => new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, _pipeline, null));

            var argumentNullException = exception.Should().BeOfType<ArgumentNullException>().Subject;
            argumentNullException.ParamName.Should().Be("messageEncoderSettings");
        }

        [Theory]
        [ParameterAttributeData]
        public void Collation_get_and_set_should_work(
            [Values(null, "en_US", "fr_CA")]
            string locale)
        {
            var subject = new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings);
            var value = locale == null ? null : new Collation(locale);

            subject.Collation = value;
            var result = subject.Collation;

            result.Should().BeSameAs(value);
        }

        [Theory]
        [ParameterAttributeData]
        public void WriteConcern_get_and_set_should_work(
            [Values(null, 1, 2)]
            int? w)
        {
            var subject = new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings);
            var value = w.HasValue ? new WriteConcern(w.Value) : null;

            subject.WriteConcern = value;
            var result = subject.WriteConcern;

            result.Should().BeSameAs(value);
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_create_view(
            [Values("a", "b")]
            string viewName,
            [Values(false, true)]
            bool async)
        {
            RequireServer.Check();
            DropView(viewName);
            var subject = new CreateViewOperation(_databaseNamespace, viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings);

            BsonDocument info;
            using (var session = CreateSession())
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadWriteBinding())
            {
                ExecuteOperation(operationContext, subject, binding, async);
                info = GetViewInfo(operationContext, binding, viewName);
            }

            var options = info["options"].AsBsonDocument;
            options["viewOn"].AsString.Should().Be(_collectionNamespace.CollectionName);
            options["pipeline"].AsBsonArray.Cast<BsonDocument>().Should().Equal(_pipeline);
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_create_view_when_Collation_is_set(
            [Values(null, "en_US")]
            string locale,
            [Values(false, true)]
            bool async)
        {
            RequireServer.Check();
            DropView(_viewName);
            var collation = locale == null ? null : new Collation(locale);
            var subject = new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings)
            {
                Collation = collation
            };

            BsonDocument info;
            using (var session = CreateSession())
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadWriteBinding())
            {
                ExecuteOperation(operationContext, subject, binding, async);
                info = GetViewInfo(operationContext, binding, _viewName);
            }

            var options = info["options"].AsBsonDocument;
            options["viewOn"].AsString.Should().Be(_collectionNamespace.CollectionName);
            options["pipeline"].AsBsonArray.Cast<BsonDocument>().Should().Equal(_pipeline);
            if (collation == null)
            {
                options.Contains("collation").Should().BeFalse();
            }
            else
            {
                options["collation"].AsBsonDocument.Should().Equals(collation.ToBsonDocument());
            }
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_create_view_when_WriteConcern_is_set(
            [Values("a", "b")]
            string viewName,
            [Values(false, true)]
            bool async)
        {
            RequireServer.Check();
            DropView(viewName);
            var subject = new CreateViewOperation(_databaseNamespace, viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings)
            {
                WriteConcern = new WriteConcern(1)
            };

            BsonDocument info;
            using (var session = CreateSession())
            using (var operationContext = new OperationContext(session))
            using (var binding = CreateReadWriteBinding())
            {
                ExecuteOperation(operationContext, subject, binding, async);
                info = GetViewInfo(operationContext, binding, viewName);
            }

            var options = info["options"].AsBsonDocument;
            options["viewOn"].AsString.Should().Be(_collectionNamespace.CollectionName);
            options["pipeline"].AsBsonArray.Cast<BsonDocument>().Should().Equal(_pipeline);
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_throw_when_a_write_concern_error_occurs(
            [Values(false, true)]
            bool async)
        {
            RequireServer.Check().ClusterType(ClusterType.ReplicaSet).DisaggregatedStorage(false);
            DropView(_viewName);
            var subject = new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings)
            {
                WriteConcern = new WriteConcern(9)
            };

            var exception = Record.Exception(() => ExecuteOperation(subject, async));

            exception.Should().BeOfType<MongoWriteConcernException>();
        }

        [Theory]
        [ParameterAttributeData]
        public void Execute_should_send_session_id_when_supported(
            [Values(false, true)] bool async)
        {
            RequireServer.Check();
            var viewName = "view";
            DropView(viewName);
            var subject = new CreateViewOperation(_databaseNamespace, viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings);

            VerifySessionIdWasSentWhenSupported(subject, "create", async);
        }

        [Theory]
        [ParameterAttributeData]
        public void CreateCommand_should_return_expected_result(
            [Values("a", "b")]
            string viewName)
        {
            var subject = new CreateViewOperation(_databaseNamespace, viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings);
            var connectionDescription = OperationTestHelper.CreateConnectionDescription();
            using var session = OperationTestHelper.CreateSession();
            using var operationContext = new OperationContext(session);

            var result = subject.CreateCommand(operationContext, connectionDescription, transactionNumber: null);

            var expectedResult = new BsonDocument
            {
                { "create", viewName },
                { "viewOn", _collectionNamespace.CollectionName },
                { "pipeline", new BsonArray(_pipeline) }
            };
            result.Should().Be(expectedResult);
        }

        [Theory]
        [ParameterAttributeData]
        public void CreateCommand_should_return_expected_result_when_Collation_is_set(
            [Values(null, "en_US", "fr_CA")]
            string locale)
        {
            var collation = locale == null ? null : new Collation(locale);
            var subject = new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings)
            {
                Collation = collation
            };
            var connectionDescription = OperationTestHelper.CreateConnectionDescription();
            using var session = OperationTestHelper.CreateSession();
            using var operationContext = new OperationContext(session);

            var result = subject.CreateCommand(operationContext, connectionDescription, transactionNumber: null);

            var expectedResult = new BsonDocument
            {
                { "create", _viewName },
                { "viewOn", _collectionNamespace.CollectionName },
                { "pipeline", new BsonArray(_pipeline) },
                { "collation", () => collation.ToBsonDocument(), collation != null }
            };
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

            var subject = new CreateViewOperation(_databaseNamespace, _viewName, _collectionNamespace.CollectionName, _pipeline, _messageEncoderSettings)
            {
                WriteConcern = writeConcern
            };
            var connectionDescription = OperationTestHelper.CreateConnectionDescription();
            using var session = OperationTestHelper.CreateSession();
            using var operationContext = new OperationContext(session, timeout: hasOperationTimeout ? TimeSpan.FromSeconds(42) : null);

            var result = subject.CreateCommand(operationContext, connectionDescription, transactionNumber: null);

            var expectedConcern = writeConcern?.ToBsonDocument();
            if (hasOperationTimeout)
            {
                expectedConcern?.Remove("wtimeout");
            }

            var expectedResult = new BsonDocument
            {
                { "create", _viewName },
                { "viewOn", _collectionNamespace.CollectionName },
                { "pipeline", new BsonArray(_pipeline) },
                { "writeConcern", () => expectedConcern, w.HasValue || (wtimeout.HasValue && !hasOperationTimeout) }
            };
            result.Should().Be(expectedResult);
        }

        private void DropView(string viewName)
        {
            var collectionNamespace = new CollectionNamespace(_databaseNamespace, viewName);
            var operation = new DropCollectionOperation(collectionNamespace, _messageEncoderSettings);
            ExecuteOperation(operation);
        }

        private BsonDocument GetViewInfo(OperationContext operationContext, IReadBinding binding, string viewName)
        {
            var listCollectionsOperation = new ListCollectionsOperation(_collectionNamespace.DatabaseNamespace, _messageEncoderSettings)
            {
                Filter = new BsonDocument("name", viewName)
            };
            return listCollectionsOperation.Execute(operationContext, binding).Single();
        }
    }
}
