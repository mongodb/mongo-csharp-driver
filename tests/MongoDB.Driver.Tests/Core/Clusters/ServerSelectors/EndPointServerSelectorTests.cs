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
using System.Net;
using FluentAssertions;
using MongoDB.Driver.Core.Helpers;
using MongoDB.Driver.Core.Servers;
using Xunit;

namespace MongoDB.Driver.Core.Clusters.ServerSelectors;

public class EndPointServerSelectorTests
{
    private static readonly ClusterId s_clusterId = new ClusterId();
    private static readonly ServerDescription s_primary = ServerDescriptionHelper.Connected(s_clusterId, new DnsEndPoint("localhost", 27017), ServerType.ReplicaSetPrimary, new TagSet(new[] { new Tag("a", "1") }));
    private static readonly ServerDescription s_secondary1 = ServerDescriptionHelper.Connected(s_clusterId, new DnsEndPoint("localhost", 27018), ServerType.ReplicaSetSecondary, new TagSet(new[] { new Tag("a", "1") }));
    private static readonly ServerDescription s_secondary2 = ServerDescriptionHelper.Connected(s_clusterId, new DnsEndPoint("localhost", 27019), ServerType.ReplicaSetSecondary, new TagSet(new[] { new Tag("a", "2") }));
    private static readonly ClusterDescription s_description = new ClusterDescription(
        s_clusterId,
        false,
        null,
        ClusterType.ReplicaSet,
        [s_primary, s_secondary1, s_secondary2]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public void SelectServers_should_return_expected_results(ServerDescription server, IEnumerable<ServerDescription> servers, ServerDescription[] expected)
    {
        var subject = new EndPointServerSelector(server.EndPoint);

        var result = subject.SelectServers(s_description, servers).ToList();

        result.ToArray().ShouldBeEquivalentTo(expected);
    }

    public static readonly object[][] TestCases =
    [
        [s_primary, new[] { s_primary, s_secondary1, s_secondary2 }, new[] { s_primary } ],
        [s_secondary2, new[] { s_primary, s_secondary1, s_secondary2 }, new[] { s_secondary2 } ],
        [s_secondary2, new[] { s_primary, s_secondary1 }, Array.Empty<ServerDescription>() ],
        [s_secondary2, Array.Empty<ServerDescription>(), Array.Empty<ServerDescription>() ],
    ];
}
