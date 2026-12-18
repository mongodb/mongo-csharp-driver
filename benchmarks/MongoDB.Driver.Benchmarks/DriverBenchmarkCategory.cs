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

using System.Collections.Generic;

namespace MongoDB.Benchmarks;

public static class DriverBenchmarkCategory
{
    public const string BulkWriteBench = "BulkWriteBench";
    public const string BsonBench = "BSONBench";
    public const string DriverBench = "DriverBench";
    public const string ExcludeFromComposite = "ExcludeFromComposite";
    public const string LinqBench = "LinqBench";
    public const string LoggingBench = "LoggingBench";
    public const string MultiBench = "MultiBench";
    public const string ParallelBench = "ParallelBench";
    public const string ReadBench = "ReadBench";
    public const string SingleBench = "SingleBench";
    public const string WriteBench = "WriteBench";

    // Categories that get a composite score. LoggingBench is omitted on purpose: its arms mix small
    // and large documents, so an average would be dominated by the cheapest. Its benchmarks are
    // still exported individually.
    public static readonly IEnumerable<string> AllCategories = [BsonBench, ReadBench, WriteBench, MultiBench, SingleBench, ParallelBench, DriverBench, BulkWriteBench, LinqBench];
}
