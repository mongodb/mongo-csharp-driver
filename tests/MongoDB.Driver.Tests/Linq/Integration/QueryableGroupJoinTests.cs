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
using System.Linq;
using FluentAssertions;
using MongoDB.Driver.Core.Misc;
using MongoDB.Driver.Core.TestHelpers.XunitExtensions;
using MongoDB.Driver.Linq;
using Xunit;

namespace MongoDB.Driver.Tests.Linq.Integration;

public class QueryableGroupJoinTests : LinqIntegrationTest<QueryableLeftJoinTests.ClassFixture>
{
    public QueryableGroupJoinTests(QueryableLeftJoinTests.ClassFixture fixture)
        : base(fixture)
    {
    }

    [Fact]
    public void GroupJoin_with_bare_inner_queryable_should_use_simple_lookup()
    {
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .GroupJoin(
                Fixture.CustomersCollection.AsQueryable(),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, Customers = cs });

        var stages = Translate(orders, queryable);
        AssertStages(
            stages,
            "{ $project : { _outer : '$$ROOT', _id : 0 } }",
            "{ $lookup : { from : 'customers', localField : '_outer.CustomerId', foreignField : '_id', as : '_inner' } }",
            "{ $project : { OrderId : '$_outer._id', Customers : '$_inner', _id : 0 } }");
    }

    [Fact]
    public void GroupJoin_with_filtered_inner_queryable_should_work()
    {
        RequireServer.Check().Supports(Feature.LookupConciseSyntax);
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .GroupJoin(
                Fixture.CustomersCollection.AsQueryable().Where(c => c.Name == "Alice"),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, CustomerNames = cs.Select(c => c.Name) });

        var stages = Translate(orders, queryable);
        AssertStages(
            stages,
            "{ $project : { _outer : '$$ROOT', _id : 0 } }",
            "{ $lookup : { from : 'customers', localField : '_outer.CustomerId', foreignField : '_id', pipeline : [{ $match : { Name : 'Alice' } }], as : '_inner' } }",
            "{ $project : { OrderId : '$_outer._id', CustomerNames : '$_inner.Name', _id : 0 } }");

        var results = queryable.ToList();
        results.Should().HaveCount(3);
        results.Single(r => r.OrderId == 1).CustomerNames.Should().Equal("Alice");
        results.Single(r => r.OrderId == 2).CustomerNames.Should().BeEmpty();
        results.Single(r => r.OrderId == 3).CustomerNames.Should().BeEmpty();
    }

    [Fact]
    public void GroupJoin_with_filtered_outer_and_inner_queryables_should_work()
    {
        RequireServer.Check().Supports(Feature.LookupConciseSyntax);
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .Where(o => o.Id < 3)
            .GroupJoin(
                Fixture.CustomersCollection.AsQueryable().Where(c => c.Name != "Alice"),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, CustomerNames = cs.Select(c => c.Name) });

        var stages = Translate(orders, queryable);
        AssertStages(
            stages,
            "{ $match : { _id : { $lt : 3 } } }",
            "{ $project : { _outer : '$$ROOT', _id : 0 } }",
            "{ $lookup : { from : 'customers', localField : '_outer.CustomerId', foreignField : '_id', pipeline : [{ $match : { Name : { $ne : 'Alice' } } }], as : '_inner' } }",
            "{ $project : { OrderId : '$_outer._id', CustomerNames : '$_inner.Name', _id : 0 } }");

        var results = queryable.ToList();
        results.Should().HaveCount(2);
        results.Single(r => r.OrderId == 1).CustomerNames.Should().BeEmpty();
        results.Single(r => r.OrderId == 2).CustomerNames.Should().Equal("Bob");
    }

    [Fact]
    public void GroupJoin_with_multiple_Where_on_inner_queryable_should_work()
    {
        RequireServer.Check().Supports(Feature.LookupConciseSyntax);
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .GroupJoin(
                Fixture.CustomersCollection.AsQueryable().Where(c => c.Id > 10).Where(c => c.Name == "Bob"),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, CustomerNames = cs.Select(c => c.Name) });

        var stages = Translate(orders, queryable);
        AssertStages(
            stages,
            "{ $project : { _outer : '$$ROOT', _id : 0 } }",
            "{ $lookup : { from : 'customers', localField : '_outer.CustomerId', foreignField : '_id', pipeline : [{ $match : { _id : { $gt : 10 } } }, { $match : { Name : 'Bob' } }], as : '_inner' } }",
            "{ $project : { OrderId : '$_outer._id', CustomerNames : '$_inner.Name', _id : 0 } }");

        var results = queryable.ToList();
        results.Single(r => r.OrderId == 2).CustomerNames.Should().Equal("Bob");
        results.Where(r => r.OrderId != 2).Should().OnlyContain(r => !r.CustomerNames.Any());
    }

    [Fact]
    public void GroupJoin_with_filtered_inner_queryable_using_captured_variable_should_work()
    {
        RequireServer.Check().Supports(Feature.LookupConciseSyntax);
        var orders = Fixture.OrdersCollection;
        var name = "Bob";

        var queryable = orders.AsQueryable()
            .GroupJoin(
                Fixture.CustomersCollection.AsQueryable().Where(c => c.Name == name),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, CustomerNames = cs.Select(c => c.Name) });

        var stages = Translate(orders, queryable);
        AssertStages(
            stages,
            "{ $project : { _outer : '$$ROOT', _id : 0 } }",
            "{ $lookup : { from : 'customers', localField : '_outer.CustomerId', foreignField : '_id', pipeline : [{ $match : { Name : 'Bob' } }], as : '_inner' } }",
            "{ $project : { OrderId : '$_outer._id', CustomerNames : '$_inner.Name', _id : 0 } }");

        var results = queryable.ToList();
        results.Single(r => r.OrderId == 2).CustomerNames.Should().Equal("Bob");
    }

    [Fact]
    public void GroupJoin_with_OfType_on_inner_queryable_should_work()
    {
        RequireServer.Check().Supports(Feature.LookupConciseSyntax);
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .GroupJoin(
                Fixture.AccountsCollection.AsQueryable().OfType<QueryableLeftJoinTests.PremiumAccount>(),
                o => o.CustomerId,
                a => a.Id,
                (o, accounts) => new { OrderId = o.Id, AccountNames = accounts.Select(a => a.Name) });

        var results = queryable.ToList();
        results.Single(r => r.OrderId == 2).AccountNames.Should().Equal("Bob");
        results.Where(r => r.OrderId != 2).Should().OnlyContain(r => !r.AccountNames.Any());
    }

    [Fact]
    public void GroupJoin_with_inner_queryable_not_rooted_on_a_collection_should_throw()
    {
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .GroupJoin(
                new List<QueryableLeftJoinTests.Customer>().AsQueryable().Where(c => c.Id > 0),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, Customers = cs });

        var exception = Record.Exception(() => Translate(orders, queryable));
        exception.Should().BeOfType<ExpressionNotSupportedException>();
    }

    [Fact]
    public void GroupJoin_with_ordered_and_limited_inner_queryable_should_throw()
    {
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .GroupJoin(
                Fixture.CustomersCollection.AsQueryable().OrderBy(c => c.Name).Take(1),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, Customers = cs });

        var exception = Record.Exception(() => Translate(orders, queryable));
        exception.Should().BeOfType<ExpressionNotSupportedException>();
    }

    [Fact]
    public void GroupJoin_with_filtered_and_limited_inner_queryable_should_throw()
    {
        var orders = Fixture.OrdersCollection;

        var queryable = orders.AsQueryable()
            .GroupJoin(
                Fixture.CustomersCollection.AsQueryable().Where(c => c.Id > 0).Take(1),
                o => o.CustomerId,
                c => c.Id,
                (o, cs) => new { OrderId = o.Id, Customers = cs });

        var exception = Record.Exception(() => Translate(orders, queryable));
        exception.Should().BeOfType<ExpressionNotSupportedException>();
    }
}
