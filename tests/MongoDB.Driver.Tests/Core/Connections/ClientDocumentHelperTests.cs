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
using System.Linq;
using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Driver.Core.Configuration;
using MongoDB.Driver.Core.Misc;
using MongoDB.Driver.TestHelpers.Core;
using MongoDB.TestHelpers.XunitExtensions;
using Moq;
using Xunit;

namespace MongoDB.Driver.Core.Connections
{
    public class ClientDocumentHelperTests
    {
        [Fact]
        public void CreateClientDocument_should_return_expected_result()
        {
            ClientDocumentHelper.Initialize();
            using var __ = new ClientDocumentHelperProvidersSetter(EnvironmentVariableProviderMock.Create().Object);

            var result = ClientDocumentHelper.CreateClientDocument(null, null);

            var names = result.Names.ToList();
            names.Count.Should().Be(3);
            names[0].Should().Be("driver");
            names[1].Should().Be("os");
            names[2].Should().Be("platform");
        }

        [Theory]
        [ParameterAttributeData]
        public void CreateClientDocument_with_args_should_return_expected_result(
            [Values(null, "app1", "app2")]
            string applicationName,
            [Values("{ name : 'mongo-csharp-driver', version : '3.6.0' }", "{ name : 'mongo-csharp-driver', version : '3.6.1' }")]
            string driverDocumentString,
            [Values(
                "{ type : 'Windows', name : 'Windows 10', architecture : 'x86_64', version : '10.0' }",
                "{ type : 'Windows', name : 'Windows 10', architecture : 'x86_64', version : '10.1' }")]
            string osDocumentString,
            [Values("net45", "net46")]
            string platformString,
            [Values(null, "aws.lambda", "versel")]
            string env,
            [Values(null, "libName;", "libName;1.0.0")]
            string libraryInfoString)
        {
            var driverDocument = BsonDocument.Parse(driverDocumentString);
            var osDocument = BsonDocument.Parse(osDocumentString);
            var (libraryInfo, driverDocumentStringCombined) = ParselibraryInfo();

            var envDocument = env != null ? new BsonDocument("name", env) : null;
            var libraryInfos = libraryInfo == null ? null : new[] { libraryInfo };
            var result = ClientDocumentHelper.CreateClientDocument(applicationName, driverDocument, osDocument, platformString, envDocument, libraryInfos);

            var applicationNameElement = applicationName == null ? null : $"application : {{ name : '{applicationName}' }},";
            var envElement = envDocument == null ? null : $", env : {{ name : '{env}' }}";
            var expectedResult = $"{{ {applicationNameElement} driver : {driverDocumentStringCombined}, os : {osDocumentString}, platform : '{platformString}'{envElement} }}";
            result.Should().Be(expectedResult);

            (LibraryInfo libraryInfo, string DriverDocument) ParselibraryInfo()
            {
                if (libraryInfoString == null)
                {
                    return (null, driverDocumentString);
                }

                var parts = libraryInfoString.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                var name = parts[0];
                var version = parts.Length > 1 ? parts[1] : null;

                var driverDocumentCombined = new BsonDocument()
                {
                    { "name", $"{driverDocument["name"]}|{name}" },
                    { "version", $"{driverDocument["version"]}|{version}" }
                };

                return new(new(name, version), driverDocumentCombined.ToString());
            }
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("lib1", "1.0")]
        [InlineData("lib2", null)]
        public void CreateClientDocument_with_library_info_should_return_expected_result(string libName, string libVersion)
        {
            var expectedDriverName = libName == null ? "mongo-csharp-driver" : $"mongo-csharp-driver|{libName}";

            var libraryInfo = libName != null ? new LibraryInfo(libName, libVersion) : null;

            ClientDocumentHelper.Initialize();
            var driverDocument = ClientDocumentHelper.CreateClientDocument(null, libraryInfo == null ? null : new[] { libraryInfo })["driver"];

            driverDocument["name"].AsString.Should().Be(expectedDriverName);

            if (libName == null)
            {
                driverDocument["version"].AsString.Should().NotContain("|");
            }
            else
            {
                driverDocument["version"].AsString.Should().EndWith($"|{libVersion}");
            }
        }

        [Theory]
        [InlineData(null, "net45")]
        [InlineData("", "net45")]
        [InlineData("lib-platform", "net45|lib-platform")]
        public void CreateClientDocument_should_append_library_info_platform_to_platform_field(string libraryPlatform, string expectedPlatform)
        {
            var driverDocument = BsonDocument.Parse("{ name : 'mongo-csharp-driver', version : '3.6.0' }");
            var osDocument = BsonDocument.Parse("{ type : 'Windows', name : 'Windows 10', architecture : 'x86_64', version : '10.0' }");
            var libraryInfo = new LibraryInfo("lib", "1.0", libraryPlatform);

            var result = ClientDocumentHelper.CreateClientDocument(null, driverDocument, osDocument, "net45", envDocument: null, new[] { libraryInfo });

            result["platform"].AsString.Should().Be(expectedPlatform);
        }

        [Fact]
        public void CreateDriverDocument_should_return_expected_result()
        {
            var result = ClientDocumentHelper.CreateDriverDocument();

            result["name"].AsString.Should().Be("mongo-csharp-driver");
            result["version"].BsonType.Should().Be(BsonType.String);
        }

        [Theory]
        [ParameterAttributeData]
        public void CreateDriverDocument_with_args_should_return_expected_result(
            [Values("3.6.0", "3.6.1")]
            string driverVersion)
        {
            var result = ClientDocumentHelper.CreateDriverDocument(driverVersion);

            result.Should().Be($"{{ name : 'mongo-csharp-driver', version : '{driverVersion}' }}");
        }

        [Theory]
        [InlineData(true, true, "{ name : 'vercel', container : { \"runtime\" : \"docker\", \"orchestrator\" : \"kubernetes\" }}")]
        [InlineData(false, true, "{ name : 'vercel', container : { \"orchestrator\" : \"kubernetes\" }}")]
        [InlineData(true, false, "{ name : 'vercel', container : { \"runtime\" : \"docker\" }}")]
        [InlineData(false, false, "{ name : 'vercel' }")]
        public void CreateEnvDocument_should_return_expected_result(bool isDockerToBeDetected, bool isKubernetesToBeDetected, string expected)
        {
            var fileSystemProviderMock = new Mock<IFileSystemProvider>();
            var env = new List<string> { "VERCEL" };
            if (isKubernetesToBeDetected)
            {
                env.Add("KUBERNETES_SERVICE_HOST");
            }

            var environmentVariableProviderMock = EnvironmentVariableProviderMock.Create(env.ToArray());

            fileSystemProviderMock.Setup(fileSystem => fileSystem.File.Exists("/.dockerenv")).Returns(isDockerToBeDetected);

            using var __ = new ClientDocumentHelperProvidersSetter(environmentVariableProviderMock.Object, fileSystemProviderMock.Object);

            var result = ClientDocumentHelper.CreateEnvDocument();
            result.Should().Be(expected);
        }

        [Theory]
        [InlineData("CLAUDECODE", "claude_code")]
        [InlineData("CLAUDE_CODE_ENTRYPOINT", "claude_code")]
        [InlineData("CURSOR_AGENT", "cursor")]
        [InlineData("CODEX_SANDBOX", "codex_cli")]
        [InlineData("CLINE_ACTIVE", "cline")]
        [InlineData("GEMINI_CLI", "gemini_cli")]
        [InlineData("AUGMENT_AGENT", "auggie_cli")]
        [InlineData("OPENCODE", "opencode_client")]
        [InlineData("OPENCODE_CLIENT", "opencode_client")]
        [InlineData("TRAE_AI_SHELL_ID", "trae_ai")]
        [InlineData("GOOSE_TERMINAL", "goose")]
        [InlineData("GOOSE_AGENT", "goose")]
        public void CreateEnvDocument_should_map_known_agent_variable_to_fixed_name(string variable, string expectedAgent)
        {
            var environmentVariableProviderMock = EnvironmentVariableProviderMock.Create($"{variable}=any-value");

            using var __ = new ClientDocumentHelperProvidersSetter(environmentVariableProviderMock.Object);

            var result = ClientDocumentHelper.CreateEnvDocument();

            result.Should().Be(new BsonDocument("agent", expectedAgent));
        }

        [Fact]
        public void CreateEnvDocument_should_return_agent_that_can_be_serialized_when_generic_agent_value_has_unpaired_surrogate()
        {
            var environmentVariableProviderMock = EnvironmentVariableProviderMock.Create("AI_AGENT=agent\uD800");

            using var __ = new ClientDocumentHelperProvidersSetter(environmentVariableProviderMock.Object);

            var result = ClientDocumentHelper.CreateEnvDocument();

            Record.Exception(() => result.ToBson()).Should().BeNull();
        }

        [Fact]
        public void CreateEnvDocument_should_report_agent_without_faas_fields_when_faas_names_conflict()
        {
            var environmentVariableProviderMock = EnvironmentVariableProviderMock.Create("AWS_EXECUTION_ENV=AWS_Lambda_java8", "FUNCTIONS_WORKER_RUNTIME=node", "CLAUDECODE");

            using var __ = new ClientDocumentHelperProvidersSetter(environmentVariableProviderMock.Object);

            var result = ClientDocumentHelper.CreateEnvDocument();

            result.Should().Be(new BsonDocument("agent", "claude_code"));
        }

        [Theory]
        [InlineData(60, "\U0001F600", true)] // 60 + 4 bytes fits exactly in 64 bytes
        [InlineData(61, "\U0001F600", false)] // limit falls inside the 4-byte character
        [InlineData(62, "\u20ac", false)] // limit falls inside the 3-byte character
        public void CreateEnvDocument_should_truncate_generic_agent_on_character_boundary(int prefixLength, string character, bool expectedToKeepCharacter)
        {
            var prefix = new string('a', prefixLength);
            var environmentVariableProviderMock = EnvironmentVariableProviderMock.Create($"AI_AGENT={prefix}{character}");

            using var __ = new ClientDocumentHelperProvidersSetter(environmentVariableProviderMock.Object);

            var result = ClientDocumentHelper.CreateEnvDocument();

            result["agent"].AsString.Should().Be(expectedToKeepCharacter ? prefix + character : prefix);
        }

        [Fact]
        public void RemoveOneOptionalField_should_remove_agent_after_other_env_fields_and_before_os_fields()
        {
            var clientDocument = BsonDocument.Parse(
                "{ os : { type : 'Windows', name : 'Windows 10' }, env : { name : 'aws.lambda', region : 'us-east-2', agent : 'claude_code' } }");
            var expectedClientDocuments = new[]
            {
                BsonDocument.Parse("{ os : { type : 'Windows', name : 'Windows 10' }, env : { name : 'aws.lambda', agent : 'claude_code' } }"),
                BsonDocument.Parse("{ os : { type : 'Windows', name : 'Windows 10' }, env : { name : 'aws.lambda' } }"),
                BsonDocument.Parse("{ os : { type : 'Windows' }, env : { name : 'aws.lambda' } }")
            };

            var result = clientDocument;
            foreach (var expectedClientDocument in expectedClientDocuments)
            {
                result = ClientDocumentHelper.RemoveOneOptionalField(result);

                result.Should().Be(expectedClientDocument);
            }
        }

        [Fact]
        public void RemoveOneOptionalField_should_remove_env_when_agent_is_its_only_field()
        {
            var clientDocument = BsonDocument.Parse("{ os : { type : 'Windows', name : 'Windows 10' }, env : { agent : 'claude_code' } }");

            var result = ClientDocumentHelper.RemoveOneOptionalField(clientDocument);

            result.Should().Be(BsonDocument.Parse("{ os : { type : 'Windows', name : 'Windows 10' } }"));
        }

        [Fact]
        public void CreateOSDocument_should_return_expected_result()
        {
            var result = ClientDocumentHelper.CreateOSDocument();

            var names = result.Names.ToList();
            names.Should().Contain("type");
        }

        [Theory]
        [ParameterAttributeData]
        public void CreateOSDocument_with_args_should_return_expected_result(
            [Values("Windows", "Linux")]
            string osType,
            [Values("Windows 10", "macOS")]
            string osName,
            [Values("x86_32", "x86_64")]
            string architecture,
            [Values("8.1", "10.0")]
            string osVersion)
        {
            var result = ClientDocumentHelper.CreateOSDocument(osType, osName, architecture, osVersion);

            result.Should().Be($"{{ type : '{osType}', name : '{osName}', architecture : '{architecture}', version : '{osVersion}' }}");
        }

        [Fact]
        public void GetPlatformString_should_return_expected_result()
        {
            var result = ClientDocumentHelper.GetPlatformString();

            result.Should().NotBeNull();
        }

        [Theory]
        [ParameterAttributeData]
        public void RemoveOneOptionalField_should_return_expected_result(
            [Range(0, 5)]
            int timesCalled)
        {
            var clientDocument = CreateClientDocument();

            var result = clientDocument;
            for (var i = 0; i < timesCalled; i++)
            {
                result = ClientDocumentHelper.RemoveOneOptionalField(result);
            }

            var expectedResult = CreateClientDocument();
            if (timesCalled < 5)
            {
                var optionalFieldNames = new[] { "!env.name", "!os.type", "env.name", "platform" };
                for (var i = 0; i < timesCalled; i++)
                {
                    var dottedFieldName = optionalFieldNames[i];
                    RemoveField(expectedResult, dottedFieldName);
                }
            }
            else
            {
                expectedResult = null;
            }
            result.Should().Be(expectedResult);
        }

        private const string AwsEnv = "AWS_EXECUTION_ENV=AWS_Lambda_java8";
        private const string AzureEnv = "FUNCTIONS_WORKER_RUNTIME";
        private const string GcpEnv = "K_SERVICE";
        private const string VercelEnv = "VERCEL";

        private const string AwsLambdaName = "aws.lambda";
        private const string AzureFuncName = "azure.func";
        private const string GcpFuncName = "gcp.func";
        private const string VercelName = "vercel";

        [Theory]
        [ParameterAttributeData]
        public void Prefer_vercel_over_aws_env_name_when_both_specified(
            [Values(AwsEnv, AzureEnv, GcpEnv, VercelEnv)] string left,
            [Values(AwsEnv, AzureEnv, GcpEnv, VercelEnv)] string right)
        {
            var environmentVariableProviderMock = EnvironmentVariableProviderMock.Create(left, right);

            using var __ = new ClientDocumentHelperProvidersSetter(environmentVariableProviderMock.Object);

            var clientEnvDocument = ClientDocumentHelper.CreateEnvDocument();
            if (left == right)
            {
                var expectedName = left switch
                {
                    AwsEnv => AwsLambdaName,
                    AzureEnv => AzureFuncName,
                    GcpEnv => GcpFuncName,
                    VercelEnv => VercelName,
                    _ => throw new Exception($"Unexpected env {left}."),
                };
                clientEnvDocument["name"].Should().Be(BsonValue.Create(expectedName));
            }
            else if ((left == AwsEnv && right == VercelEnv) || (left == VercelEnv && right == AwsEnv)) // exception
            {
                clientEnvDocument["name"].Should().Be(BsonValue.Create(VercelName));
            }
            else
            {
                clientEnvDocument.Should().BeNull();
            }
        }

        [Theory]
        [ParameterAttributeData]
        public void RemoveOptionalFieldsUntilDocumentIsLessThan512Bytes_should_return_expected_result(
            [Range(-1, 3)]
            int largeOptionalFieldNameIndex)
        {
            var optionalFieldNames = new[] { "env.region", "os.version", "env.name", "platform" };
            var removingOrder = new[] { "!env.name", "!os.type", "env.name", "platform", };
            var clientDocument = CreateClientDocument();
            if (largeOptionalFieldNameIndex != -1)
            {
                var largeOptionalFieldName = optionalFieldNames[largeOptionalFieldNameIndex];
                SetField(clientDocument, largeOptionalFieldName, new string('x', 512));
            }

            var result = ClientDocumentHelper.RemoveOptionalFieldsUntilDocumentIsLessThan512Bytes(clientDocument);

            var expectedResult = CreateClientDocument();
            if (largeOptionalFieldNameIndex != -1)
            {
                for (var i = 0; i <= largeOptionalFieldNameIndex; i++)
                {
                    RemoveField(expectedResult, removingOrder[i]);
                }
            }
            result.Should().Be(expectedResult);
        }

        // private methods
        private BsonDocument CreateClientDocument() =>
            new BsonDocument
            {
                { "application", new BsonDocument("name", "app") },
                {
                    "driver",
                    new BsonDocument
                    {
                        { "name", "mongo-csharp-driver" },
                        { "version", "3.6.x" }
                    }
                },
                {
                    "os",
                    new BsonDocument
                    {
                        { "type", "Windows" },
                        { "name", "Windows 10.0" },
                        { "architecture", "x86_64" },
                        { "version", "10.0" }
                    }
                },
                { "platform", ".NET Framework" },
                {
                    "env",
                    new BsonDocument
                    {
                        { "name", "aws.lambda" },
                        { "region", "us-east-2" }
                    }
                }
            };

        private BsonDocument NavigateDots(BsonDocument document, string dottedFieldName, out string fieldName)
        {
            fieldName = dottedFieldName;
            while (fieldName.Contains("."))
            {
                var dotIndex = fieldName.IndexOf('.');
                var prefixName = fieldName.Substring(0, dotIndex);
                document = document[prefixName].AsBsonDocument;
                fieldName = fieldName.Substring(dotIndex + 1);
            }
            return document;
        }

        private void RemoveField(BsonDocument document, string dottedFieldName)
        {
            string fieldName;
            var leaveOnlyMode = dottedFieldName[0] == '!';
            if (leaveOnlyMode)
            {
                dottedFieldName = dottedFieldName.TrimStart('!');
            }
            var initialDocument = document;
            document = NavigateDots(document, dottedFieldName, out fieldName);
            if (leaveOnlyMode)
            {
                RemoveAll(document, protectedField: fieldName);
            }
            else
            {
                document.Remove(fieldName);
                if (document.ElementCount == 0)
                {
                    var dotIndex = dottedFieldName.IndexOf('.');
                    if (dotIndex != -1)
                    {
                        var prefix = dottedFieldName.Substring(0, dotIndex);
                        initialDocument.Remove(prefix);
                    }
                }
            }

            static void RemoveAll(BsonDocument document, string protectedField = null)
            {
                for (int i = document.ElementCount - 1; i >= 0; i--)
                {
                    var element = document.GetElement(i);
                    if (protectedField == null || element.Name != protectedField)
                    {
                        document.RemoveElement(element);
                    }
                }
            }
        }

        private void SetField(BsonDocument document, string dottedFieldName, BsonValue value)
        {
            string fieldName;
            document = NavigateDots(document, dottedFieldName, out fieldName);
            document[fieldName] = value;
        }
    }
}
