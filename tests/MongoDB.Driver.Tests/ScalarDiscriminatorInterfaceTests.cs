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
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver.Tests.Linq.Linq3Implementation;
using Moq;
using Xunit;

namespace MongoDB.Driver.Tests
{
    // Regression test for CSHARP-6340.
    public class ScalarDiscriminatorInterfaceTests
    {
        [Fact]
        public void BaseClass_Where_is_interface_with_multiple_implementors_should_translate_to_in()
        {
            var domain = CreateBaseClassDomain();
            var queryable = CreateQueryable<Animal>(domain)
                .Where(x => x is IPet);

            var stages = Linq3TestHelpers.Translate<Animal, Animal>(queryable);

            Linq3TestHelpers.AssertStages(stages, ["{ $match : { _t : { $in : ['Cat', 'Dog'] } } }"]);
        }

        [Fact]
        public void BaseClass_Where_is_interface_with_single_implementor_should_translate_to_eq()
        {
            var domain = CreateBaseClassDomain();
            var queryable = CreateQueryable<Animal>(domain)
                .Where(x => x is IFeline);

            var stages = Linq3TestHelpers.Translate<Animal, Animal>(queryable);

            Linq3TestHelpers.AssertStages(stages, ["{ $match : { _t : 'Cat' } }"]);
        }

        [Fact]
        public void BaseClass_Where_is_interface_with_zero_implementors_should_translate_to_empty_in()
        {
            var domain = CreateBaseClassDomain();
            var queryable = CreateQueryable<Animal>(domain)
                .Where(x => x is IUnimplemented);

            var stages = Linq3TestHelpers.Translate<Animal, Animal>(queryable);

            Linq3TestHelpers.AssertStages(stages, ["{ $match : { _t : { $in : [] } } }"]);
        }

        [Fact]
        public void BaseClass_Where_not_is_interface_with_multiple_implementors_should_translate_to_nin()
        {
            var domain = CreateBaseClassDomain();
            var queryable = CreateQueryable<Animal>(domain)
                .Where(x => !(x is IPet));

            var stages = Linq3TestHelpers.Translate<Animal, Animal>(queryable);

            Linq3TestHelpers.AssertStages(stages, ["{ $match : { _t : { $nin : ['Cat', 'Dog'] } } }"]);
        }

        [Fact]
        public void BaseClass_Where_not_is_interface_with_single_implementor_should_translate_to_ne()
        {
            var domain = CreateBaseClassDomain();
            var queryable = CreateQueryable<Animal>(domain)
                .Where(x => !(x is IFeline));

            var stages = Linq3TestHelpers.Translate<Animal, Animal>(queryable);

            Linq3TestHelpers.AssertStages(stages, ["{ $match : { _t : { $ne : 'Cat' } } }"]);
        }

        [Fact]
        public void BaseClass_Where_not_is_interface_with_zero_implementors_should_translate_to_empty_nin()
        {
            var domain = CreateBaseClassDomain();
            var queryable = CreateQueryable<Animal>(domain)
                .Where(x => !(x is IUnimplemented));

            var stages = Linq3TestHelpers.Translate<Animal, Animal>(queryable);

            Linq3TestHelpers.AssertStages(stages, ["{ $match : { _t : { $nin : [] } } }"]);
        }

        [Fact]
        public void BaseClass_Select_is_interface_should_translate_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateBaseClassDomain();

            var multipleStages = Linq3TestHelpers.Translate<Animal, bool>(CreateQueryable<Animal>(domain).Select(x => x is IPet));
            Linq3TestHelpers.AssertStages(multipleStages, ["{ $project : { _v : { $in : ['$_t', ['Cat', 'Dog']] }, _id : 0 } }"]);

            var singleStages = Linq3TestHelpers.Translate<Animal, bool>(CreateQueryable<Animal>(domain).Select(x => x is IFeline));
            Linq3TestHelpers.AssertStages(singleStages, ["{ $project : { _v : { $eq : ['$_t', 'Cat'] }, _id : 0 } }"]);

            var zeroStages = Linq3TestHelpers.Translate<Animal, bool>(CreateQueryable<Animal>(domain).Select(x => x is IUnimplemented));
            Linq3TestHelpers.AssertStages(zeroStages, ["{ $project : { _v : { $in : ['$_t', []] }, _id : 0 } }"]);
        }

        [Fact]
        public void BaseClass_array_Where_is_interface_in_Select_should_translate_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateBaseClassDomain();

            var multipleStages = Linq3TestHelpers.Translate<Zoo, Animal[]>(
                CreateQueryable<Zoo>(domain).Select(z => z.Animals.Where(a => a is IPet).ToArray()));
            Linq3TestHelpers.AssertStages(
                multipleStages,
                ["{ $project : { _v : { $filter : { input : '$Animals', as : 'a', cond : { $in : ['$$a._t', ['Cat', 'Dog']] } } }, _id : 0 } }"]);

            var singleStages = Linq3TestHelpers.Translate<Zoo, Animal[]>(
                CreateQueryable<Zoo>(domain).Select(z => z.Animals.Where(a => a is IFeline).ToArray()));
            Linq3TestHelpers.AssertStages(
                singleStages,
                ["{ $project : { _v : { $filter : { input : '$Animals', as : 'a', cond : { $eq : ['$$a._t', 'Cat'] } } }, _id : 0 } }"]);

            var zeroStages = Linq3TestHelpers.Translate<Zoo, Animal[]>(
                CreateQueryable<Zoo>(domain).Select(z => z.Animals.Where(a => a is IUnimplemented).ToArray()));
            Linq3TestHelpers.AssertStages(
                zeroStages,
                ["{ $project : { _v : { $filter : { input : '$Animals', as : 'a', cond : { $in : ['$$a._t', []] } } }, _id : 0 } }"]);
        }

        [Fact]
        public void BaseClass_array_Any_is_interface_in_Where_should_translate_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateBaseClassDomain();

            var multipleStages = Linq3TestHelpers.Translate<Zoo, Zoo>(
                CreateQueryable<Zoo>(domain).Where(z => z.Animals.Any(a => a is IPet)));
            Linq3TestHelpers.AssertStages(
                multipleStages,
                ["{ $match : { Animals : { $elemMatch : { _t : { $in : ['Cat', 'Dog'] } } } } }"]);

            var singleStages = Linq3TestHelpers.Translate<Zoo, Zoo>(
                CreateQueryable<Zoo>(domain).Where(z => z.Animals.Any(a => a is IFeline)));
            Linq3TestHelpers.AssertStages(
                singleStages,
                ["{ $match : { Animals : { $elemMatch : { _t : 'Cat' } } } }"]);

            var zeroStages = Linq3TestHelpers.Translate<Zoo, Zoo>(
                CreateQueryable<Zoo>(domain).Where(z => z.Animals.Any(a => a is IUnimplemented)));
            Linq3TestHelpers.AssertStages(
                zeroStages,
                ["{ $match : { Animals : { $elemMatch : { _t : { $in : [] } } } } }"]);
        }

        [Fact]
        public void BaseClass_FilterBuilder_Where_is_interface_should_render_expected_filters()
        {
            var domain = CreateBaseClassDomain();

            RenderFilter(domain, Builders<Animal>.Filter.Where(x => x is IPet))
                .Should().Be("{ _t : { $in : ['Cat', 'Dog'] } }");
            RenderFilter(domain, Builders<Animal>.Filter.Where(x => x is IFeline))
                .Should().Be("{ _t : 'Cat' }");
            RenderFilter(domain, Builders<Animal>.Filter.Where(x => x is IUnimplemented))
                .Should().Be("{ _t : { $in : [] } }");
        }

        [Fact]
        public void Interface_FilterBuilder_OfType_document_should_render_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateInterfaceDomain();

            RenderFilter(domain, Builders<IEvent>.Filter.OfType<IAuditEvent>())
                .Should().Be("{ _t : { $in : ['UserCreated', 'UserDeleted'] } }");
            RenderFilter(domain, Builders<IEvent>.Filter.OfType<IUserDeletionEvent>())
                .Should().Be("{ _t : 'UserDeleted' }");
            RenderFilter(domain, Builders<IEvent>.Filter.OfType<IUnimplementedEvent>())
                .Should().Be("{ _t : { $in : [] } }");
        }

        [Fact]
        public void Interface_FilterBuilder_OfType_field_should_render_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateInterfaceDomain();

            RenderFilter(domain, Builders<Envelope>.Filter.OfType<IEvent, IAuditEvent>(e => e.Payload))
                .Should().Be("{ 'Payload._t' : { $in : ['UserCreated', 'UserDeleted'] } }");
            RenderFilter(domain, Builders<Envelope>.Filter.OfType<IEvent, IUserDeletionEvent>(e => e.Payload))
                .Should().Be("{ 'Payload._t' : 'UserDeleted' }");
            RenderFilter(domain, Builders<Envelope>.Filter.OfType<IEvent, IUnimplementedEvent>(e => e.Payload))
                .Should().Be("{ 'Payload._t' : { $in : [] } }");
        }

        [Fact]
        public void Interface_FilterBuilder_Where_is_field_should_render_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateInterfaceDomain();

            RenderFilter(domain, Builders<Envelope>.Filter.Where(e => e.Payload is IAuditEvent))
                .Should().Be("{ 'Payload._t' : { $in : ['UserCreated', 'UserDeleted'] } }");
            RenderFilter(domain, Builders<Envelope>.Filter.Where(e => e.Payload is IUserDeletionEvent))
                .Should().Be("{ 'Payload._t' : 'UserDeleted' }");
            RenderFilter(domain, Builders<Envelope>.Filter.Where(e => e.Payload is IUnimplementedEvent))
                .Should().Be("{ 'Payload._t' : { $in : [] } }");
        }

        [Fact]
        public void Interface_PipelineStageBuilder_OfType_should_render_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateInterfaceDomain();
            var renderArgs = new RenderArgs<IEvent>(domain.LookupSerializer<IEvent>(), domain.SerializerRegistry);

            PipelineStageDefinitionBuilder.OfType<IEvent, IAuditEvent>().Render(renderArgs).Document
                .Should().Be("{ $match : { _t : { $in : ['UserCreated', 'UserDeleted'] } } }");
            PipelineStageDefinitionBuilder.OfType<IEvent, IUserDeletionEvent>().Render(renderArgs).Document
                .Should().Be("{ $match : { _t : 'UserDeleted' } }");
            PipelineStageDefinitionBuilder.OfType<IEvent, IUnimplementedEvent>().Render(renderArgs).Document
                .Should().Be("{ $match : { _t : { $in : [] } } }");
        }

        [Fact]
        public void Interface_Queryable_OfType_and_Where_is_should_translate_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateInterfaceDomain();

            var multipleOfTypeStages = Linq3TestHelpers.Translate<IEvent, IAuditEvent>(CreateQueryable<IEvent>(domain).OfType<IAuditEvent>());
            Linq3TestHelpers.AssertStages(multipleOfTypeStages, ["{ $match : { _t : { $in : ['UserCreated', 'UserDeleted'] } } }"]);

            var singleOfTypeStages = Linq3TestHelpers.Translate<IEvent, IUserDeletionEvent>(CreateQueryable<IEvent>(domain).OfType<IUserDeletionEvent>());
            Linq3TestHelpers.AssertStages(singleOfTypeStages, ["{ $match : { _t : 'UserDeleted' } }"]);

            var zeroOfTypeStages = Linq3TestHelpers.Translate<IEvent, IUnimplementedEvent>(CreateQueryable<IEvent>(domain).OfType<IUnimplementedEvent>());
            Linq3TestHelpers.AssertStages(zeroOfTypeStages, ["{ $match : { _t : { $in : [] } } }"]);

            var whereIsStages = Linq3TestHelpers.Translate<IEvent, IEvent>(CreateQueryable<IEvent>(domain).Where(e => e is IAuditEvent));
            Linq3TestHelpers.AssertStages(whereIsStages, ["{ $match : { _t : { $in : ['UserCreated', 'UserDeleted'] } } }"]);

            var whereNotIsStages = Linq3TestHelpers.Translate<IEvent, IEvent>(CreateQueryable<IEvent>(domain).Where(e => !(e is IAuditEvent)));
            Linq3TestHelpers.AssertStages(whereNotIsStages, ["{ $match : { _t : { $nin : ['UserCreated', 'UserDeleted'] } } }"]);
        }

        [Fact]
        public void Interface_Select_is_and_array_OfType_should_translate_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateInterfaceDomain();

            var selectMultipleStages = Linq3TestHelpers.Translate<Envelope, bool>(
                CreateQueryable<Envelope>(domain).Select(e => e.Payload is IAuditEvent));
            Linq3TestHelpers.AssertStages(selectMultipleStages, ["{ $project : { _v : { $in : ['$Payload._t', ['UserCreated', 'UserDeleted']] }, _id : 0 } }"]);

            var selectSingleStages = Linq3TestHelpers.Translate<Envelope, bool>(
                CreateQueryable<Envelope>(domain).Select(e => e.Payload is IUserDeletionEvent));
            Linq3TestHelpers.AssertStages(selectSingleStages, ["{ $project : { _v : { $eq : ['$Payload._t', 'UserDeleted'] }, _id : 0 } }"]);

            var selectZeroStages = Linq3TestHelpers.Translate<Envelope, bool>(
                CreateQueryable<Envelope>(domain).Select(e => e.Payload is IUnimplementedEvent));
            Linq3TestHelpers.AssertStages(selectZeroStages, ["{ $project : { _v : { $in : ['$Payload._t', []] }, _id : 0 } }"]);

            var arrayOfTypeMultipleStages = Linq3TestHelpers.Translate<Envelope, IAuditEvent[]>(
                CreateQueryable<Envelope>(domain).Select(e => e.Payloads.OfType<IAuditEvent>().ToArray()));
            Linq3TestHelpers.AssertStages(
                arrayOfTypeMultipleStages,
                ["{ $project : { _v : { $filter : { input : '$Payloads', as : 'item', cond : { $in : ['$$item._t', ['UserCreated', 'UserDeleted']] } } }, _id : 0 } }"]);

            var arrayOfTypeSingleStages = Linq3TestHelpers.Translate<Envelope, IUserDeletionEvent[]>(
                CreateQueryable<Envelope>(domain).Select(e => e.Payloads.OfType<IUserDeletionEvent>().ToArray()));
            Linq3TestHelpers.AssertStages(
                arrayOfTypeSingleStages,
                ["{ $project : { _v : { $filter : { input : '$Payloads', as : 'item', cond : { $eq : ['$$item._t', 'UserDeleted'] } } }, _id : 0 } }"]);

            var arrayOfTypeZeroStages = Linq3TestHelpers.Translate<Envelope, IUnimplementedEvent[]>(
                CreateQueryable<Envelope>(domain).Select(e => e.Payloads.OfType<IUnimplementedEvent>().ToArray()));
            Linq3TestHelpers.AssertStages(
                arrayOfTypeZeroStages,
                ["{ $project : { _v : { $filter : { input : '$Payloads', as : 'item', cond : { $in : ['$$item._t', []] } } }, _id : 0 } }"]);
        }

        [Fact]
        public void Interface_array_OfType_Any_in_Where_should_translate_for_multiple_single_and_zero_implementors()
        {
            var domain = CreateInterfaceDomain();

            var multipleStages = Linq3TestHelpers.Translate<Envelope, Envelope>(
                CreateQueryable<Envelope>(domain).Where(e => e.Payloads.OfType<IAuditEvent>().Any()));
            Linq3TestHelpers.AssertStages(
                multipleStages,
                ["{ $match : { Payloads : { $elemMatch : { _t : { $in : ['UserCreated', 'UserDeleted'] } } } } }"]);

            var singleStages = Linq3TestHelpers.Translate<Envelope, Envelope>(
                CreateQueryable<Envelope>(domain).Where(e => e.Payloads.OfType<IUserDeletionEvent>().Any()));
            Linq3TestHelpers.AssertStages(
                singleStages,
                ["{ $match : { Payloads : { $elemMatch : { _t : 'UserDeleted' } } } }"]);

            var zeroStages = Linq3TestHelpers.Translate<Envelope, Envelope>(
                CreateQueryable<Envelope>(domain).Where(e => e.Payloads.OfType<IUnimplementedEvent>().Any()));
            Linq3TestHelpers.AssertStages(
                zeroStages,
                ["{ $match : { Payloads : { $elemMatch : { _t : { $in : [] } } } } }"]);
        }

        private static IBsonSerializationDomain CreateBaseClassDomain()
        {
            var domain = BsonSerializationDomain.CreateWithDefaultConfiguration("BaseClassTest");
            domain.LookupSerializer<Animal>();
            return domain;
        }

        private static IBsonSerializationDomain CreateInterfaceDomain()
        {
            var domain = BsonSerializationDomain.CreateWithDefaultConfiguration("InterfaceTest");
            var convention = new ScalarDiscriminatorConvention(domain, "_t");
            domain.RegisterDiscriminatorConvention(typeof(IEvent), convention);
            domain.RegisterDiscriminatorConvention(typeof(IAuditEvent), convention);
            domain.RegisterDiscriminatorConvention(typeof(IUserDeletionEvent), convention);
            domain.RegisterDiscriminatorConvention(typeof(IUnimplementedEvent), convention);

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

            return domain;
        }

        private static IQueryable<TDocument> CreateQueryable<TDocument>(IBsonSerializationDomain domain)
        {
            var clientSettings = new MongoClientSettings { SerializationDomain = domain };
            var databaseSettings = new MongoDatabaseSettings();
            databaseSettings.ApplyDefaultValues(clientSettings);
            var collectionSettings = new MongoCollectionSettings();
            collectionSettings.ApplyDefaultValues(databaseSettings);

            var mockCollection = new Mock<IMongoCollection<TDocument>>();
            mockCollection.SetupGet(c => c.DocumentSerializer).Returns(domain.LookupSerializer<TDocument>());
            mockCollection.SetupGet(c => c.Settings).Returns(collectionSettings);
            return mockCollection.Object.AsQueryable();
        }

        private static BsonDocument RenderFilter<TDocument>(IBsonSerializationDomain domain, FilterDefinition<TDocument> filter)
        {
            var serializer = domain.LookupSerializer<TDocument>();
            return filter.Render(new RenderArgs<TDocument>(serializer, domain.SerializerRegistry));
        }

        public interface IPet { }

        public interface IFeline : IPet { }

        public interface IUnimplemented { }

        [BsonKnownTypes(typeof(Cat), typeof(Dog), typeof(Snake))]
        public abstract class Animal
        {
            public int Id { get; set; }
        }

        public class Cat : Animal, IFeline { }

        public class Dog : Animal, IPet { }

        public class Snake : Animal { }

        public class Zoo
        {
            public int Id { get; set; }
            public Animal[] Animals { get; set; }
        }

        public interface IEvent { }

        public interface IAuditEvent : IEvent { }

        public interface IUserDeletionEvent : IAuditEvent { }

        public interface IUnimplementedEvent : IEvent { }

        public sealed class UserCreatedEvent : IAuditEvent { }

        public sealed class UserDeletedEvent : IUserDeletionEvent { }

        public sealed class SystemPingEvent : IEvent { }

        public sealed class Envelope
        {
            public int Id { get; set; }
            public IEvent Payload { get; set; }
            public IEvent[] Payloads { get; set; }
        }
    }
}
