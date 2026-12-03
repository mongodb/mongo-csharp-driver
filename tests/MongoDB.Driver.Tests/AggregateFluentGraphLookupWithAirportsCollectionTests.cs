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
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.TestHelpers;
using MongoDB.Bson.TestHelpers.EqualityComparers;
using MongoDB.Driver.Core.TestHelpers.XunitExtensions;
using Xunit;

namespace MongoDB.Driver.Tests
{
    [Trait("Category", "Integration")]
    public class AggregateFluentGraphLookupWithAirportCollectionTests
    {
        #region static
        private static readonly IMongoCollection<Airport> s_airportsCollection;
        private static readonly IMongoDatabase s_database;
        private static readonly Lazy<bool> s_ensureTestData;
        private static readonly IMongoCollection<Traveler> s_travelersCollection;

        private static Airport s_jfk, s_bos, s_ord, s_pwm, s_lhr;
        private static Traveler s_dev, s_eliot, s_jeff;

        static AggregateFluentGraphLookupWithAirportCollectionTests()
        {
            var databaseNamespace = DriverTestConfiguration.DatabaseNamespace;
            s_database = DriverTestConfiguration.Client.GetDatabase(databaseNamespace.DatabaseName);
            s_airportsCollection = s_database.GetCollection<Airport>("airports");
            s_ensureTestData = new Lazy<bool>(CreateTestData);
            s_travelersCollection = s_database.GetCollection<Traveler>("travelers");
        }

        private static bool CreateTestData()
        {
            s_database.DropCollection(s_airportsCollection.CollectionNamespace.CollectionName);
            s_database.DropCollection(s_travelersCollection.CollectionNamespace.CollectionName);

            s_jfk = new Airport { Id = 0, Name = "JFK", Connects = new[] { "BOS", "ORD" } };
            s_bos = new Airport { Id = 1, Name = "BOS", Connects = new[] { "JFK", "PWM" } };
            s_ord = new Airport { Id = 2, Name = "ORD", Connects = new[] { "JFK" } };
            s_pwm = new Airport { Id = 3, Name = "PWM", Connects = new[] { "BOS", "LHR" } };
            s_lhr = new Airport { Id = 4, Name = "LHR", Connects = new[] { "PWM" } };
            s_airportsCollection.InsertMany(new[] { s_jfk, s_bos, s_ord, s_pwm, s_lhr });

            s_dev = new Traveler { Id = 1, Name = "Dev", NearestAirport = "JFK" };
            s_eliot = new Traveler { Id = 2, Name = "Eliot", NearestAirport = "JFK" };
            s_jeff = new Traveler { Id = 3, Name = "Jeff", NearestAirport = "BOS" };
            s_travelersCollection.InsertMany(new[] { s_dev, s_eliot, s_jeff });

            return true;
        }

        private static void EnsureTestData()
        {
            var _ = s_ensureTestData.Value;
        }

        #endregion

        [Fact]
        public void GraphLookup_should_add_expected_stage()
        {
            var subject = s_travelersCollection.Aggregate();
            var connectFromField = (FieldDefinition<Airport, string[]>)"Connects";
            var connectToField = (FieldDefinition<Airport, string>)"Name";
            var startWith = (AggregateExpressionDefinition<Traveler, string>)"$nearestAirport";
            var @as = (FieldDefinition<TravelerDestinations, Destination[]>)"Destinations";
            var depthField = (FieldDefinition<Destination, int>)"NumConnections";
            var options = new AggregateGraphLookupOptions<Airport, Destination, TravelerDestinations>
            {
                MaxDepth = 2
            };

            var result = subject.GraphLookup(s_airportsCollection, connectFromField, connectToField, startWith, @as, depthField, options);

            var stage = result.Stages.Single();
            var renderedStage = stage.Render(s_travelersCollection.DocumentSerializer, BsonSerializer.SerializerRegistry);

            renderedStage.Document.Should().Be(
                @"{
                    $graphLookup : {
                        from : 'airports',
                        connectFromField : 'connects',
                        connectToField : 'airport',
                        startWith : '$nearestAirport',
                        as : 'destinations',
                        depthField : 'numConnections',
                        maxDepth : 2
                    }
                }");
        }

        [Fact]
        public void GraphLookup_should_return_expected_result()
        {
            RequireServer.Check();
            EnsureTestData();
            var subject = s_travelersCollection.Aggregate();
            var connectFromField = (FieldDefinition<Airport, string[]>)"Connects";
            var connectToField = (FieldDefinition<Airport, string>)"Name";
            var startWith = (AggregateExpressionDefinition<Traveler, string>)"$nearestAirport";
            var @as = (FieldDefinition<TravelerDestinations, Destination[]>)"Destinations";
            var depthField = (FieldDefinition<Destination, int>)"NumConnections";
            var options = new AggregateGraphLookupOptions<Airport, Destination, TravelerDestinations>
            {
                MaxDepth = 2
            };

            var result = subject
                .GraphLookup(s_airportsCollection, connectFromField, connectToField, startWith, @as, depthField, options)
                .ToList();

            var comparer = new TravelerDestinationsEqualityComparer();
            result.WithComparer(comparer).Should().Equal(
                new TravelerDestinations(s_dev, new[]
                {
                    new Destination(s_pwm, 2),
                    new Destination(s_ord, 1),
                    new Destination(s_bos, 1),
                    new Destination(s_jfk, 0)
                }),
                new TravelerDestinations(s_eliot, new[]
                {
                    new Destination(s_pwm, 2),
                    new Destination(s_ord, 1),
                    new Destination(s_bos, 1),
                    new Destination(s_jfk, 0)
                }),
                new TravelerDestinations(s_jeff, new[]
                {
                    new Destination(s_ord, 2),
                    new Destination(s_pwm, 1),
                    new Destination(s_lhr, 2),
                    new Destination(s_jfk, 1),
                    new Destination(s_bos, 0)
                }));
        }

        [Fact]
        public void GraphLookup_typed_should_add_expected_stage()
        {
            var subject = s_travelersCollection.Aggregate();
            var options = new AggregateGraphLookupOptions<Airport, Destination, TravelerDestinations>
            {
                MaxDepth = 2
            };

            var result = subject.GraphLookup(
                from: s_airportsCollection,
                connectFromField: x => x.Connects,
                connectToField: x => x.Name,
                startWith: x => x.NearestAirport,
                @as: (TravelerDestinations x) => x.Destinations,
                depthField: (Destination x) => x.NumConnections,
                options: options);

            var stage = result.Stages.Single();
            var renderedStage = stage.Render(s_travelersCollection.DocumentSerializer, BsonSerializer.SerializerRegistry);
            renderedStage.Document.Should().Be(
                @"{
                    $graphLookup : {
                        from : 'airports',
                        connectFromField : 'connects',
                        connectToField : 'airport',
                        startWith : '$nearestAirport',
                        as : 'destinations',
                        depthField : 'numConnections',
                        maxDepth : 2
                    }
                }");
        }

        [Fact]
        public void GraphLookup_typed_should_return_expected_result()
        {
            RequireServer.Check();
            EnsureTestData();
            var subject = s_travelersCollection.Aggregate();
            var connectFromField = (FieldDefinition<Airport, string[]>)"Connects";
            var connectToField = (FieldDefinition<Airport, string>)"Name";
            var startWith = (AggregateExpressionDefinition<Traveler, string>)"$nearestAirport";
            var @as = (FieldDefinition<TravelerDestinations, Destination[]>)"Destinations";
            var depthField = (FieldDefinition<Destination, int>)"NumConnections";
            var options = new AggregateGraphLookupOptions<Airport, Destination, TravelerDestinations>
            {
                MaxDepth = 2
            };

            var result = subject
                .GraphLookup(s_airportsCollection, connectFromField, connectToField, startWith, @as, depthField, options)
                .ToList();

            var comparer = new TravelerDestinationsEqualityComparer();
            result.WithComparer(comparer).Should().Equal(
                new TravelerDestinations(s_dev, new[]
                {
                    new Destination(s_pwm, 2),
                    new Destination(s_ord, 1),
                    new Destination(s_bos, 1),
                    new Destination(s_jfk, 0)
                }),
                new TravelerDestinations(s_eliot, new[]
                {
                    new Destination(s_pwm, 2),
                    new Destination(s_ord, 1),
                    new Destination(s_bos, 1),
                    new Destination(s_jfk, 0)
                }),
                new TravelerDestinations(s_jeff, new[]
                {
                    new Destination(s_ord, 2),
                    new Destination(s_pwm, 1),
                    new Destination(s_lhr, 2),
                    new Destination(s_jfk, 1),
                    new Destination(s_bos, 0)
                }));
        }

        [Fact]
        public void GraphLookup_typed_with_array_valued_start_with_should_add_expected_stage()
        {
            var subject = s_airportsCollection.Aggregate();
            var options = new AggregateGraphLookupOptions<Airport, Airport, AirportDestinationsIncludingStops>
            {
                MaxDepth = 2
            };

            var result = subject.GraphLookup(
                from: s_airportsCollection,
                connectFromField: x => x.Connects,
                connectToField: x => x.Name,
                startWith: x => x.Connects,
                @as: (AirportDestinationsIncludingStops x) => x.Destinations,
                options: options);

            var stage = result.Stages.Single();
            var renderedStage = stage.Render(s_airportsCollection.DocumentSerializer, BsonSerializer.SerializerRegistry);
            renderedStage.Document.Should().Be(
                @"{
                    $graphLookup : {
                        from : 'airports',
                        connectFromField : 'connects',
                        connectToField : 'airport',
                        startWith : '$connects',
                        as : 'destinations',
                        maxDepth : 2
                    }
                }");
        }

        [Fact]
        public void GraphLookup_typed_with_array_valued_start_with_should_return_expected_result()
        {
            RequireServer.Check();
            EnsureTestData();
            var subject = s_airportsCollection.Aggregate();
            var options = new AggregateGraphLookupOptions<Airport, Airport, AirportDestinationsIncludingStops>
            {
                MaxDepth = 2
            };

            var result = subject
                .GraphLookup(
                    from: s_airportsCollection,
                    connectFromField: x => x.Connects,
                    connectToField: x => x.Name,
                    startWith: x => x.Connects,
                    @as: (AirportDestinationsIncludingStops x) => x.Destinations,
                    options: options)
                .ToList();

            var comparer = new AirportDestinationsIncludingStopsEqualityComparer();
            result.WithComparer(comparer).Should().Equal(
                new AirportDestinationsIncludingStops(s_jfk, new[] { s_jfk, s_ord, s_bos, s_pwm, s_lhr }),
                new AirportDestinationsIncludingStops(s_bos, new[] { s_bos, s_ord, s_jfk, s_pwm, s_lhr }),
                new AirportDestinationsIncludingStops(s_ord, new[] { s_ord, s_jfk, s_bos, s_pwm }),
                new AirportDestinationsIncludingStops(s_pwm, new[] { s_pwm, s_ord, s_jfk, s_bos, s_lhr }),
                new AirportDestinationsIncludingStops(s_lhr, new[] { s_lhr, s_jfk, s_bos, s_pwm }));
        }

        private class Airport
        {
            public int Id { get; set; }
            [BsonElement("airport")]
            public string Name { get; set; }
            [BsonElement("connects")]
            public string[] Connects { get; set; }
        }

        private class AirportDestinationsIncludingStops
        {
            public AirportDestinationsIncludingStops(Airport airport, Airport[] destinations)
            {
                Id = airport.Id;
                Name = airport.Name;
                Connects = airport.Connects;
                Destinations = destinations;
            }

            public int Id { get; set; }
            [BsonElement("airport")]
            public string Name { get; set; }
            [BsonElement("connects")]
            public string[] Connects { get; set; }
            [BsonElement("destinations")]
            public Airport[] Destinations { get; set; }
        }

        private class Destination
        {
            public Destination(Airport airport, int numConnections)
            {
                Id = airport.Id;
                AirportName = airport.Name;
                Connects = airport.Connects;
                NumConnections = numConnections;
            }

            public int Id { get; set; }
            [BsonElement("airport")]
            public string AirportName { get; set; }
            [BsonElement("connects")]
            public string[] Connects { get; set; }
            [BsonElement("numConnections")]
            public int NumConnections { get; set; }
        }

        private class Traveler
        {
            public int Id { get; set; }
            [BsonElement("name")]
            public string Name { get; set; }
            [BsonElement("nearestAirport")]
            public string NearestAirport { get; set; }
        }

        private class TravelerDestinations
        {
            public TravelerDestinations(Traveler traveler, Destination[] destinations)
            {
                Id = traveler.Id;
                Name = traveler.Name;
                NearestAirport = traveler.NearestAirport;
                Destinations = destinations;
            }

            public int Id { get; set; }
            [BsonElement("name")]
            public string Name { get; set; }
            [BsonElement("nearestAirport")]
            public string NearestAirport { get; set; }
            [BsonElement("destinations")]
            public Destination[] Destinations { get; set; }
        }

        private class AirportEqualityComparer : IEqualityComparer<Airport>
        {
            public bool Equals(Airport x, Airport y)
            {
                return
                    x.Id == y.Id &&
                    x.Name == y.Name &&
                    x.Connects.SequenceEqual(y.Connects);
            }

            public int GetHashCode(Airport obj)
            {
                throw new NotImplementedException();
            }
        }

        private class AirportDestinationsIncludingStopsEqualityComparer : IEqualityComparer<AirportDestinationsIncludingStops>
        {
            private readonly IEqualityComparer<Airport[]> _destinationsEqualityComparer = new EnumerableSetEqualityComparer<Airport>(new AirportEqualityComparer());

            public bool Equals(AirportDestinationsIncludingStops x, AirportDestinationsIncludingStops y)
            {
                return
                    x.Id == y.Id &&
                    x.Name == y.Name &&
                    x.Connects.SequenceEqual(y.Connects) &&
                    _destinationsEqualityComparer.Equals(x.Destinations, y.Destinations);
            }

            public int GetHashCode(AirportDestinationsIncludingStops obj)
            {
                throw new NotImplementedException();
            }
        }

        private class DestinationEqualityComparer : IEqualityComparer<Destination>
        {
            public bool Equals(Destination x, Destination y)
            {
                return
                    x.Id == y.Id &&
                    x.AirportName == y.AirportName &&
                    x.Connects.SequenceEqual(y.Connects) &&
                    x.NumConnections == y.NumConnections;
            }

            public int GetHashCode(Destination obj)
            {
                throw new NotImplementedException();
            }
        }

        private class TravelerDestinationsEqualityComparer : IEqualityComparer<TravelerDestinations>
        {
            private readonly IEqualityComparer<Destination[]> _destinationsComparer = new EnumerableSetEqualityComparer<Destination>(new DestinationEqualityComparer());

            public bool Equals(TravelerDestinations x, TravelerDestinations y)
            {
                return
                    x.Id == y.Id &&
                    x.Name == y.Name &&
                    x.NearestAirport == y.NearestAirport &&
                    _destinationsComparer.Equals(x.Destinations, y.Destinations);
            }

            public int GetHashCode(TravelerDestinations obj)
            {
                throw new NotImplementedException();
            }
        }
    }
}
