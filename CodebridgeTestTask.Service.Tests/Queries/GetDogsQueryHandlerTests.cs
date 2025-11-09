using AutoFixture;
using CodebridgeTestTask.Contract.Responses;
using CodebridgeTestTask.Data.Context;
using CodebridgeTestTask.Data.Entities;
using CodebridgeTestTask.Service.Commands;
using CodebridgeTestTask.Service.Queries;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodebridgeTestTask.Service.Tests.Queries
{
    [TestFixture]
    public class GetDogsQueryHandlerTests
    {
        private readonly CodebridgeTestTaskContext _dbContext;
        private readonly CancellationTokenSource _cts = new();
        private readonly Fixture _fixture = new Fixture();
        private readonly List<Dog> _initialDogs = new List<Dog>();

        public GetDogsQueryHandlerTests()
        {
            var options = Utilities.CreateInMemoryDbOptions<CodebridgeTestTaskContext>();
            _dbContext = new CodebridgeTestTaskContext(options);
        }

        [SetUp]
        public void Init()
        {
            var dog1 = _fixture.Build<Dog>()
                .With(x => x.DogId, 1)
                .With(x => x.Name, "Rex")
                .With(x => x.TailLength, _fixture.Create<int>() % 50 + 1)
                .With(x => x.Weight, _fixture.Create<int>() % 100 + 1)
                .Create();
            _initialDogs.Add(dog1);

            var dog2 = _fixture.Build<Dog>()
                .With(x => x.DogId, 2)
                .With(x => x.Name, "Colly")
                .With(x => x.TailLength, _fixture.Create<int>() % 50 + 1)
                .With(x => x.Weight, _fixture.Create<int>() % 100 + 1)
                .Create();
            _initialDogs.Add(dog2);

            var dog3 = _fixture.Build<Dog>()
                .With(x => x.DogId, 3)
                .With(x => x.Name, "Alik")
                .With(x => x.TailLength, _fixture.Create<int>() % 50 + 1)
                .With(x => x.Weight, _fixture.Create<int>() % 100 + 1)
                .Create();
            _initialDogs.Add(dog3);

            var dog4 = _fixture.Build<Dog>()
                .With(x => x.DogId, 4)
                .With(x => x.Name, "Doggy")
                .With(x => x.TailLength, _fixture.Create<int>() % 50 + 1)
                .With(x => x.Weight, _fixture.Create<int>() % 100 + 1)
                .Create();
            _initialDogs.Add(dog4);

            var dog5 = _fixture.Build<Dog>()
                .With(x => x.DogId, 5)
                .With(x => x.Name, "Colm")
                .With(x => x.TailLength, _fixture.Create<int>() % 50 + 1)
                .With(x => x.Weight, _fixture.Create<int>() % 100 + 1)
                .Create();
            _initialDogs.Add(dog5);

            _dbContext.AddRange(new List<Dog> { dog1, dog2, dog3, dog4, dog5});
            _dbContext.SaveChanges();
        }

        [TearDown]
        public void Cleanup()
        {
            _dbContext.ChangeTracker.Clear();
            _dbContext.Database.EnsureDeleted();
            _initialDogs.Clear();
        }

        [OneTimeTearDown]
        public void GeneralCleanup()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task GetDogsQueryHandler_ReturnsCorrectInfoWithoutFilters()
        {
            //Arrange
            var emptyFilterRequest = new GetDogsQuery();

            var handler = new GetDogsQueryHandler(_dbContext);

            //Act
            var result = await handler.Handle(emptyFilterRequest, _cts.Token);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(_initialDogs.Count));

            var firstDog = result.First();
            AssertDogResult(_initialDogs.First(), firstDog);
        }

        [Test]
        public async Task GetDogsQueryHandler_ReturnsCorrectInfoWithAllFilters()
        {
            //Arrange
            var sortingFilterRequest = _fixture.Build<GetDogsQuery>()
                .With(x => x.Attribute, "name")
                .With(x => x.Order, "asc")
                .With(x => x.PageNumber, 2)
                .With(x => x.PageSize, 1)
                .Create();

            var handler = new GetDogsQueryHandler(_dbContext);

            //Act
            var result = await handler.Handle(sortingFilterRequest, _cts.Token);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1)); //page 1-5 - 1; page 6+ - 0

            var neededDog = result.First();
            var pageFirstDogIndex = (sortingFilterRequest.PageNumber - 1) * sortingFilterRequest.PageSize; //Equals to index of first element on the page
            var sortedDogs = _initialDogs.OrderBy(x => x.Name).ToList();
            AssertDogResult(sortedDogs[pageFirstDogIndex], neededDog);
        }

        [Test]
        public async Task GetDogsQueryHandler_ReturnsCorrectInfo_WithSortingFilters_WithoutPaging()
        {
            //Arrange
            var sortingFilterRequest = _fixture.Build<GetDogsQuery>()
                .With(x => x.Attribute, "weight")
                .With(x => x.Order, "desc")
                .With(x => x.PageNumber, 0) //default int
                .With(x => x.PageSize, 0)
                .Create();

            var handler = new GetDogsQueryHandler(_dbContext);

            //Act
            var result = await handler.Handle(sortingFilterRequest, _cts.Token);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(_initialDogs.Count));

            var neededDog = result.First();
            var sortedDogs = _initialDogs.OrderByDescending(x => x.Weight).ToList();
            AssertDogResult(sortedDogs.First(), neededDog);
        }

        [Test]
        public async Task GetDogsQueryHandler_ReturnsCorrectInfo_WithSortingFilters_WithoutAttribute_WithoutPaging()
        {
            //Arrange
            var sortingFilterRequest = _fixture.Build<GetDogsQuery>()
                .With(x => x.Attribute, string.Empty)
                .With(x => x.Order, "desc")
                .With(x => x.PageNumber, 0) //default int
                .With(x => x.PageSize, 0)
                .Create();

            var handler = new GetDogsQueryHandler(_dbContext);

            //Act
            var result = await handler.Handle(sortingFilterRequest, _cts.Token);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(_initialDogs.Count));

            var neededDog = result.First();
            var sortedDogs = _initialDogs.OrderByDescending(x => x.DogId).ToList();
            AssertDogResult(sortedDogs.First(), neededDog);
        }

        [Test]
        public async Task GetDogsQueryHandler_ReturnsCorrectInfo_WithoutSortingFilters_WithPaging()
        {
            //Arrange
            var sortingFilterRequest = _fixture.Build<GetDogsQuery>()
                .With(x => x.Attribute, string.Empty)
                .With(x => x.Order, string.Empty)
                .With(x => x.PageNumber, 2)
                .With(x => x.PageSize, 2)
                .Create();

            var handler = new GetDogsQueryHandler(_dbContext);

            //Act
            var result = await handler.Handle(sortingFilterRequest, _cts.Token);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2)); //page 1 - 2; page 2 - 2; page 3 - 1; page 4+ - 0

            var neededDog = result.Last();
            var pageLastDogIndex = (sortingFilterRequest.PageNumber - 1) * sortingFilterRequest.PageSize + sortingFilterRequest.PageSize - 1; //equals to index of last element on the page
            AssertDogResult(_initialDogs[pageLastDogIndex], neededDog);
        }


        [Test]
        public async Task GetDogsQueryHandler_ReturnsCorrectInfo_WithoutSortingFilters_WithPaging_EmptyPage()
        {
            //Arrange
            var sortingFilterRequest = _fixture.Build<GetDogsQuery>()
                .With(x => x.Attribute, string.Empty)
                .With(x => x.Order, string.Empty)
                .With(x => x.PageNumber, 10)
                .With(x => x.PageSize, 2)
                .Create();

            var handler = new GetDogsQueryHandler(_dbContext);

            //Act
            var result = await handler.Handle(sortingFilterRequest, _cts.Token);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }

        private static void AssertDogResult(Dog expected, DogResponse result)
        {
            Assert.Multiple(() =>
            {
                Assert.That(result.Name, Is.EqualTo(expected.Name));
                Assert.That(result.Color, Is.EqualTo(expected.Color));
                Assert.That(result.TailLength, Is.EqualTo(expected.TailLength));
                Assert.That(result.Weight, Is.EqualTo(expected.Weight));
            });
        }
    }
}
