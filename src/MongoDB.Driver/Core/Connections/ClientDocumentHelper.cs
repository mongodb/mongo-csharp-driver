/* Copyright 2016-present MongoDB Inc.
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
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver.Core.Configuration;
using MongoDB.Driver.Core.Misc;

namespace MongoDB.Driver.Core.Connections
{
    internal class ClientDocumentHelper
    {
        #region static
        // private static fields
        private static Lazy<BsonDocument> __driverDocument;
        private static Lazy<BsonDocument> __envDocument;
        private static Lazy<BsonDocument> __osDocument;
        private static Lazy<string> __platformString;
        private static readonly KeyValuePair<string, string>[] __knownAgentVariables =
        {
            new("CLAUDECODE", "claude_code"),
            new("CLAUDE_CODE_ENTRYPOINT", "claude_code"),
            new("CURSOR_AGENT", "cursor"),
            new("CODEX_SANDBOX", "codex_cli"),
            new("CLINE_ACTIVE", "cline"),
            new("GEMINI_CLI", "gemini_cli"),
            new("AUGMENT_AGENT", "auggie_cli"),
            new("OPENCODE", "opencode_client"),
            new("OPENCODE_CLIENT", "opencode_client"),
            new("TRAE_AI_SHELL_ID", "trae_ai"),
            new("GOOSE_TERMINAL", "goose"),
            new("GOOSE_AGENT", "goose")
        };
        private static IEnvironmentVariableProvider __environmentVariableProvider;
        private static IFileSystemProvider __fileSystemProvider;

        internal static void Initialize()
        {
            __driverDocument = new Lazy<BsonDocument>(CreateDriverDocument);
            __envDocument = new Lazy<BsonDocument>(CreateEnvDocument);
            __osDocument = new Lazy<BsonDocument>(CreateOSDocument);
            __platformString = new Lazy<string>(GetPlatformString);
            __environmentVariableProvider = EnvironmentVariableProvider.Instance;
            __fileSystemProvider = FileSystemProvider.Instance;
        }

        static ClientDocumentHelper() => Initialize();

        internal static void SetEnvironmentVariableProvider(IEnvironmentVariableProvider environmentVariableProvider)
        {
            __environmentVariableProvider = environmentVariableProvider;
        }

        internal static void SetFileSystemProvider(IFileSystemProvider fileSystemProvider)
        {
            __fileSystemProvider = fileSystemProvider;
        }

        // private static methods
        internal static BsonDocument CreateClientDocument(string applicationName, IReadOnlyList<LibraryInfo> libraryInfos)
        {
            return CreateClientDocument(applicationName, __driverDocument.Value, __osDocument.Value, __platformString.Value, __envDocument.Value, libraryInfos);
        }

        internal static BsonDocument CreateClientDocument(string applicationName, BsonDocument driverDocument, BsonDocument osDocument, string platformString, BsonDocument envDocument, IReadOnlyList<LibraryInfo> libraryInfos)
        {
            driverDocument = AppendLibraryInfosToDriverDocument(driverDocument, libraryInfos);
            platformString = AppendLibraryPlatformsToPlatformString(platformString, libraryInfos);

            var clientDocument = new BsonDocument
            {
                { "application", () => new BsonDocument("name", applicationName), applicationName != null },
                { "driver", driverDocument },
                { "os", osDocument.Clone() }, // clone because we might be removing optional fields from this particular clientDocument
                { "platform", platformString },
                { "env", () => envDocument.Clone(), envDocument != null }
            };

            return RemoveOptionalFieldsUntilDocumentIsLessThan512Bytes(clientDocument);
        }

        internal static BsonDocument CreateDriverDocument()
        {
            var assembly = typeof(ConnectionInitializer).GetTypeInfo().Assembly;
            var driverVersion = GetAssemblyVersion(assembly);

            return CreateDriverDocument(driverVersion);
        }

        internal static BsonDocument CreateDriverDocument(string driverVersion)
        {
            var driverName = "mongo-csharp-driver";
            if (TryGetType("MongoDB.AspNetCore.OData.MongoEnableQueryAttribute, MongoDB.AspNetCore.OData", out var queryAttributeType))
            {
                var odataVersion = GetAssemblyVersion(queryAttributeType.Assembly);
                driverVersion = $"{driverVersion}|{odataVersion}";
                driverName = $"{driverName}|odata";
            }

            if (TryGetType("MongoDB.EntityFrameworkCore.Query.MongoQueryContext, MongoDB.EntityFrameworkCore", out var queryContextType))
            {
                var efVersion = GetAssemblyVersion(queryContextType.Assembly);
                driverVersion = $"{driverVersion}|{efVersion}";
                driverName = $"{driverName}|efcore";
            }

            return new BsonDocument
            {
                { "name", driverName },
                { "version", driverVersion }
            };
        }

        internal static BsonDocument CreateEnvDocument()
        {
            const string awsLambdaName = "aws.lambda";
            const string azureFuncName = "azure.func";
            const string gcpFuncName = "gcp.func";
            const string vercelName = "vercel";

            var name = GetName();
            var agent = GetAgent();

            if (name == null && agent == null)
            {
                return null;
            }

            var timeout = GetTimeoutSec(name);
            var memoryDb = GetMemoryMb(name);
            var region = GetRegion(name);
            var container = name != null ? GetContainerDocument() : null;

            return new BsonDocument
            {
                { "name", name, name != null },
                { "timeout_sec", timeout, timeout.HasValue },
                { "memory_mb", memoryDb, memoryDb.HasValue },
                { "region", region, region != null },
                { "agent", agent, agent != null },
                { "container", container, container != null }
            };

            string GetName()
            {
                string result = null;

                if ((__environmentVariableProvider.GetEnvironmentVariable("AWS_EXECUTION_ENV")?.StartsWith("AWS_Lambda_") ?? false) ||
                    __environmentVariableProvider.GetEnvironmentVariable("AWS_LAMBDA_RUNTIME_API") != null)
                {
                    result = awsLambdaName;
                }
                if (__environmentVariableProvider.GetEnvironmentVariable("FUNCTIONS_WORKER_RUNTIME") != null)
                {
                    if (result != null) return null;

                    result = azureFuncName;
                }
                if (__environmentVariableProvider.GetEnvironmentVariable("K_SERVICE") != null || __environmentVariableProvider.GetEnvironmentVariable("FUNCTION_NAME") != null)
                {
                    if (result != null) return null;

                    result = gcpFuncName;
                }
                if (__environmentVariableProvider.GetEnvironmentVariable("VERCEL") != null)
                {
                    if (result != null && result != awsLambdaName) return null;

                    result = vercelName;
                }

                return result;
            }

            string GetRegion(string name) =>
                name switch
                {
                    awsLambdaName => __environmentVariableProvider.GetEnvironmentVariable("AWS_REGION"),
                    gcpFuncName => __environmentVariableProvider.GetEnvironmentVariable("FUNCTION_REGION"),
                    vercelName => __environmentVariableProvider.GetEnvironmentVariable("VERCEL_REGION"),
                    _ => null
                };

            int? GetMemoryMb(string name) =>
                name switch
            {
                awsLambdaName => GetIntValue("AWS_LAMBDA_FUNCTION_MEMORY_SIZE"),
                gcpFuncName => GetIntValue("FUNCTION_MEMORY_MB"),
                _ => null,
            };

            int? GetTimeoutSec(string name) =>
                name switch
                {
                    gcpFuncName => GetIntValue("FUNCTION_TIMEOUT_SEC"),
                    _ => null,
                };

            BsonDocument GetContainerDocument()
            {
                var isExecutionContainerDocker = __fileSystemProvider.File.Exists("/.dockerenv");
                var isOrchestratorKubernetes = __environmentVariableProvider.GetEnvironmentVariable("KUBERNETES_SERVICE_HOST") != null;

                if (isExecutionContainerDocker || isOrchestratorKubernetes)
                {
                    return new()
                    {
                        { "runtime", "docker", isExecutionContainerDocker },
                        { "orchestrator", "kubernetes", isOrchestratorKubernetes }
                    };
                }

                return null;
            }

            int? GetIntValue(string environmentVariable) =>
                int.TryParse(__environmentVariableProvider.GetEnvironmentVariable(environmentVariable), out var value) ? value : null;
        }

        internal static BsonDocument CreateOSDocument()
        {
            string osType;
            string osName;
            string architecture;
            string osVersion;

            if (TryGetType("Mono.Runtime", out _))
            {
                switch (Environment.OSVersion.Platform)
                {
                    case PlatformID.Win32S:
                    case PlatformID.Win32Windows:
                    case PlatformID.Win32NT:
                    case PlatformID.WinCE:
                        osType = "Windows";
                        break;

                    case PlatformID.Unix:
                        osType = "Linux";
                        break;

                    case PlatformID.Xbox:
                        osType = "XBox";
                        break;

                    case PlatformID.MacOSX:
                        osType = "macOS";
                        break;

                    default:
                        osType = "unknown";
                        break;
                }

                osName = Environment.OSVersion.VersionString;

                PortableExecutableKinds peKind;
                ImageFileMachine machine;
                typeof(object).Module.GetPEKind(out peKind, out machine);
                switch (machine)
                {
                    case ImageFileMachine.I386:
                        architecture = "x86_32";
                        break;
                    case ImageFileMachine.IA64:
                    case ImageFileMachine.AMD64:
                        architecture = "x86_64";
                        break;
                    case ImageFileMachine.ARM:
                        architecture = "arm" + (Environment.Is64BitProcess ? "64" : "");
                        break;
                    default:
                        architecture = null;
                        break;
                }

                osVersion = Environment.OSVersion.Version.ToString();

                return CreateOSDocument(osType, osName, architecture, osVersion);
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                osType = "Windows";
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                osType = "Linux";
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                osType = "macOS";
            }
            else
            {
                osType = "unknown";
            }

            osName = RuntimeInformation.OSDescription.Trim();

            switch (RuntimeInformation.ProcessArchitecture)
            {
                case Architecture.Arm: architecture = "arm"; break;
                case Architecture.Arm64: architecture = "arm64"; break;
                case Architecture.X64: architecture = "x86_64"; break;
                case Architecture.X86: architecture = "x86_32"; break;
                default: architecture = null; break;
            }

            var match = Regex.Match(osName, @" (?<version>\d+\.\d[^ ]*)");
            if (match.Success)
            {
                osVersion = match.Groups["version"].Value;
            }
            else
            {
                osVersion = null;
            }

            return CreateOSDocument(osType, osName, architecture, osVersion);
        }

        internal static BsonDocument CreateOSDocument(string osType, string osName, string architecture, string osVersion)
        {
            return new BsonDocument
            {
                { "type", osType },
                { "name", osName },
                { "architecture", architecture, architecture != null },
                { "version", osVersion, osVersion != null }
            };
        }

        internal static string GetPlatformString()
        {
            return RuntimeInformation.FrameworkDescription;
        }

        internal static BsonDocument RemoveOneOptionalField(BsonDocument clientDocument)
        {
            var envDocument = clientDocument.TryGetValue("env", out var env) ? env.AsBsonDocument : null;

            if (envDocument != null && TryRemoveAllElementsExcept(envDocument, "name", "agent"))
            {
                return clientDocument;
            }

            if (envDocument != null && TryRemoveElement(envDocument, "agent"))
            {
                if (envDocument.ElementCount == 0)
                {
                    clientDocument.Remove("env");
                }

                return clientDocument;
            }

            if (clientDocument.TryGetValue("os", out var os) && TryRemoveAllElementsExcept(os.AsBsonDocument, "type"))
            {
                return clientDocument;
            }

            if (TryRemoveElement(clientDocument, "env"))
            {
                return clientDocument;
            }

            if (TryRemoveElement(clientDocument, "platform"))
            {
                return clientDocument;
            }

            return null;

            static bool TryRemoveElement(BsonDocument document, string elementName)
            {
                if (!document.Contains(elementName))
                {
                    return false;
                }

                document.Remove(elementName);
                return true;
            }

            static bool TryRemoveAllElementsExcept(BsonDocument document, params string[] protectedElementNames)
            {
                var removedAnyElement = false;
                for (int i = document.ElementCount - 1; i >= 0; i--)
                {
                    var element = document.GetElement(i);
                    if (Array.IndexOf(protectedElementNames, element.Name) == -1)
                    {
                        document.RemoveElement(element);
                        removedAnyElement = true;
                    }
                }

                return removedAnyElement;
            }
        }

        internal static BsonDocument RemoveOptionalFieldsUntilDocumentIsLessThan512Bytes(BsonDocument clientDocument)
        {
            while (clientDocument != null && clientDocument.ToBson().Length > 512)
            {
                clientDocument = RemoveOneOptionalField(clientDocument);
            }

            return clientDocument;
        }

        private static BsonDocument AppendLibraryInfosToDriverDocument(BsonDocument driverDocument, IReadOnlyList<LibraryInfo> libraryInfos)
        {
            if (libraryInfos == null || libraryInfos.Count == 0)
            {
                return driverDocument;
            }

            var driverName = driverDocument["name"].AsString;
            var driverVersion = driverDocument["version"].AsString;

            foreach (var libraryInfo in libraryInfos)
            {
                driverName = $"{driverName}|{libraryInfo.Name}";

                if (libraryInfo.Version != null)
                {
                    driverVersion = $"{driverVersion}|{libraryInfo.Version}";
                }
            }

            return new()
            {
                { "name", driverName },
                { "version", driverVersion }
            };
        }

        private static string AppendLibraryPlatformsToPlatformString(string platformString, IReadOnlyList<LibraryInfo> libraryInfos)
        {
            if (libraryInfos == null)
            {
                return platformString;
            }

            foreach (var libraryInfo in libraryInfos)
            {
                if (libraryInfo.Platform != null)
                {
                    platformString = string.IsNullOrEmpty(platformString) ? libraryInfo.Platform : $"{platformString}|{libraryInfo.Platform}";
                }
            }

            return platformString;
        }

        private static string GetAgent()
        {
            foreach (var knownAgentVariable in __knownAgentVariables)
            {
                if (GetNormalizedEnvironmentVariable(knownAgentVariable.Key) != null)
                {
                    return knownAgentVariable.Value;
                }
            }

            var genericValue = GetNormalizedEnvironmentVariable("AI_AGENT");
            if (genericValue == null)
            {
                return null;
            }

            return genericValue is "1" or "true" ? "ai_agent" : TruncateToUtf8ByteCount(genericValue, maxByteCount: 64);
        }

        private static string GetNormalizedEnvironmentVariable(string environmentVariable)
        {
            var value = __environmentVariableProvider.GetEnvironmentVariable(environmentVariable)?.Trim().ToLowerInvariant();
            return string.IsNullOrEmpty(value) ? null : value;
        }

        // Unpaired surrogates become U+FFFD because the BSON writer rejects invalid UTF-16.
        private static string TruncateToUtf8ByteCount(string value, int maxByteCount)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            var byteCount = bytes.Length;
            if (byteCount > maxByteCount)
            {
                byteCount = maxByteCount;
                while (byteCount > 0 && (bytes[byteCount] & 0xC0) == 0x80) // bytes[byteCount] continues a character that started earlier
                {
                    byteCount--;
                }
            }

            return Encoding.UTF8.GetString(bytes, 0, byteCount);
        }

        private static bool TryGetType(string typeName, out Type type)
        {
            try
            {
                type = Type.GetType(typeName);
                return type != null;
            }
            catch
            {
                // ignore any exceptions here.
                type = null;
                return false;
            }
        }

        internal static string GetAssemblyVersion(Assembly assembly)
        {
            var versionAttribute = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            var hashIndex = versionAttribute.InformationalVersion.IndexOf('+');
            if (hashIndex == -1)
            {
                return versionAttribute.InformationalVersion;
            }

            return versionAttribute.InformationalVersion.Substring(0, hashIndex);
        }

        #endregion
    }
}
