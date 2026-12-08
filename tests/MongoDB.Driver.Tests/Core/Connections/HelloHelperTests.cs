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

using System.Linq;
using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Bson.TestHelpers;
using MongoDB.Driver.Compression;
using MongoDB.Driver.Configuration;
using MongoDB.Driver.Core.Configuration;
using MongoDB.Driver.Core.Misc;
using MongoDB.Driver.TestHelpers.Core;
using MongoDB.TestHelpers.XunitExtensions;
using Xunit;

namespace MongoDB.Driver.Core.Connections
{
    public class HelloHelperTests
    {
        [Theory]
        [InlineData(true, false, false, "{ hello : 1, helloOk : true, backpressure: '2' }")]
        [InlineData(false, false, false, "{ " + OppressiveLanguageConstants.LegacyHelloCommandName + " : 1, helloOk : true, backpressure: '2' }")]
        [InlineData(false, true, false, "{ hello : 1, helloOk : true, backpressure: '2' }")]
        [InlineData(true, true, false, "{ hello : 1, helloOk : true, backpressure: '2' }")]
        [InlineData(false, false, true, "{ hello : 1, helloOk : true, loadBalanced : true, backpressure: '2' }")]
        public void CreateCommand_should_return_correct_hello_command(bool useServerApiVersion, bool helloOk, bool loadBalanced, string expectedResult)
        {
            var serverApi = useServerApiVersion ? new ServerApi(ServerApiVersion.V1) : null;
            var command = HelloHelper.CreateCommand(serverApi, helloOk, loadBalanced: loadBalanced);
            command.Should().Be(expectedResult);
        }

        [Theory]
        [ParameterAttributeData]
        public void AddClientDocumentToCommand_with_custom_document_should_return_expected_result(
            [Values("{ client : { driver : 'dotnet', version : '4.2.0' }, os : { type : 'Windows' } }")]
            string clientDocumentString)
        {
            var clientDocument = BsonDocument.Parse(clientDocumentString);
            var command = HelloHelper.CreateCommand(null);
            var result = HelloHelper.AddClientDocumentToCommand(command, clientDocument);

            result.Should().Be($"{{ {OppressiveLanguageConstants.LegacyHelloCommandName} : 1, helloOk : true, backpressure: '2', client : {clientDocumentString} }}");
        }

        [Fact]
        public void AddClientDocumentToCommand_with_ConnectionInitializer_client_document_should_return_expected_result()
        {
            ClientDocumentHelperReflector.Initialize();
            using var __ = new ClientDocumentHelperProvidersSetter(EnvironmentVariableProviderMock.Create().Object);

            var command = HelloHelper.CreateCommand(null);
            var libraryInfo = new LibraryInfo("lib", "1.0.0");
            var connectionInitializer = new ConnectionInitializer(new ClientMetadata("test", libraryInfo), new CompressorConfiguration[0], serverApi: null);
            var clientMetadata = (ClientMetadata)Reflector.GetFieldValue(connectionInitializer, "_clientMetadata");
            var subjectClientDocument = clientMetadata.GetClientDocument();
            var result = HelloHelper.AddClientDocumentToCommand(command, subjectClientDocument);

            var names = result.Names.ToList();
            names.Count.Should().Be(4);
            names[0].Should().Be(OppressiveLanguageConstants.LegacyHelloCommandName);
            names[1].Should().Be("helloOk");
            names[2].Should().Be("backpressure");
            names[3].Should().Be("client");
            result[0].Should().Be(1);
            var clientDocument = result[3].AsBsonDocument;
            var clientDocumentNames = clientDocument.Names.ToList();
            clientDocumentNames.Count.Should().Be(4);
            clientDocumentNames[0].Should().Be("application");
            clientDocumentNames[1].Should().Be("driver");
            clientDocumentNames[2].Should().Be("os");
            clientDocumentNames[3].Should().Be("platform");
            clientDocument["application"]["name"].AsString.Should().Be("test");
            clientDocument["driver"]["name"].AsString.Should().Be("mongo-csharp-driver|lib");
            clientDocument["driver"]["version"].BsonType.Should().Be(BsonType.String);
        }

        [Theory]
        [ParameterAttributeData]
        public void AddCompressorsToCommand_with_compressors_should_return_expected_result(
            [Values(
                new CompressorType[] { },
                new [] { CompressorType.Zlib },
                new [] { CompressorType.Snappy},
                new [] { CompressorType.Zlib, CompressorType.Snappy },
                new [] { CompressorType.ZStandard, CompressorType.Snappy })]
            CompressorType[] compressorsParameters)
        {
            var command = HelloHelper.CreateCommand(null);
            var compressors =
                compressorsParameters
                    .Select(c => new CompressorConfiguration(c))
                    .ToArray();
            var result = HelloHelper.AddCompressorsToCommand(command, compressors);

            var expectedCompressions = string.Join(",", compressorsParameters.Select(c => $"'{CompressorTypeMapper.ToServerName(c)}'"));
            result.Should().Be(BsonDocument.Parse($"{{ {OppressiveLanguageConstants.LegacyHelloCommandName} : 1, helloOk : true, backpressure: '2', compression: [{expectedCompressions}] }}"));
        }
    }
}
