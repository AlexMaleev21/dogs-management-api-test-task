using AutoFixture;
using CodebridgeTestTask.Contract.Responses;
using CodebridgeTestTask.Data.Context;
using CodebridgeTestTask.Data.Entities;
using CodebridgeTestTask.Service.Commands;

namespace CodebridgeTestTask.Service.Tests.Commands
{
    [TestFixture]
    public class InsertDogCommandHandlerTests
    {
        private readonly CodebridgeTestTaskContext _dbContext;
        private readonly CancellationTokenSource _cts = new();
        private readonly Fixture _fixture;

        public InsertDogCommandHandlerTests()
        {
            var options = Utilities.CreateInMemoryDbOptions<CodebridgeTestTaskContext>();
            _dbContext = new CodebridgeTestTaskContext(options);
            _fixture = new Fixture();
        }

        [SetUp]
        public void Init()
        {
            var initialDog = _fixture.Build<Dog>()
                .With(x => x.Name, "Olly")
                .With(x => x.TailLength, _fixture.Create<int>() % 50 + 1)
                .With(x => x.Weight, _fixture.Create<int>() % 100 + 1)
                .Create();
            _dbContext.Add(initialDog);
            _dbContext.SaveChanges();
        }

        [TearDown]
        public void Cleanup()
        {
            _dbContext.Database.EnsureDeleted();

        }

        [OneTimeTearDown]
        public void GeneralCleanup()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task InsertDogCommandHandler_CorrectlyAddsInfo()
        {
            //Arrange
            var dogToAdd = _fixture.Build<InsertDogCommand>()
                .Create();

            var handler = new InsertDogCommandHandler(_dbContext);

            //Act
            var result = await handler.Handle(dogToAdd, _cts.Token);

            //Assert
            Assert.That(result, Is.Not.Null);
            AssertDogResult(dogToAdd, result);
        }

        [Test]
        public void InsertDogCommandHandler_HandlesDuplicateDog()
        {
            //Arrange
            var dogCount = _dbContext.Dogs.Count();

            var duplicateDogToAdd = _fixture.Build<InsertDogCommand>()
                .With(x => x.Name, "Olly")
                .Create();

            var handler = new InsertDogCommandHandler(_dbContext);

            //Act
            var exception = Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(duplicateDogToAdd, _cts.Token));

            //Assert
            Assert.That(exception.Message, Does.Contain("already exists"));
            Assert.That(dogCount, Is.EqualTo(1));
        }

        private static void AssertDogResult(InsertDogCommand expected, DogResponse result)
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
