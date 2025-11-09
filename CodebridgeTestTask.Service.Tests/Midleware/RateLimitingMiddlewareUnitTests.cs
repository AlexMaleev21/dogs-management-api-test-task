using AutoFixture;
using CodebridgeTestTask.Configuration;
using CodebridgeTestTask.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using System.Net;

namespace CodebridgeTestTask.Service.Tests.Midleware
{
    [TestFixture]
    public class RateLimitingMiddlewareUnitTests
    {
        private RateLimitingConfiguration _config;
        private readonly Fixture _fixture;
        private readonly Mock<RequestDelegate> _mockNext;
        private RateLimitingMiddleware _middleware;
        private string _ip;

        public RateLimitingMiddlewareUnitTests()
        {
            _fixture = new Fixture();
            _mockNext = new Mock<RequestDelegate>();
        }

        [SetUp]
        public void Init()
        {
            _config = new RateLimitingConfiguration
            {
                IsEnabled = true,
                MaxRequests = 10,
                TimeWindowSeconds = 1
            };

            _ip = "192.168.1.1";

            _middleware = new RateLimitingMiddleware(_mockNext.Object, Options.Create(_config));
        }

        [TearDown]
        public void Cleanup()
        {
            _middleware.ClearLogsForTesting();
        }

        [Test]
        public void GetClientIp_GivenCorrectIp_ReturnsCorrectIp()
        {
            //Arrange
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse(_ip);

            //Act
            var result = _middleware.GetClientIp(context);

            //Assert
            Assert.That(result, Is.EqualTo("192.168.1.1"));
        }

        [Test]
        public void GetClientIp_GivenNullIp_ReturnsUnknown()
        {
            //Arrange
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = null;

            //Act
            var result = _middleware.GetClientIp(context);

            //Assert
            Assert.That(result, Is.EqualTo("unknown IP"));
        }

        [Test]
        public void IsRateLimited_WhenMiddlewareDisabled_ReturnsFalse()
        {
            //Arrange
            _config.IsEnabled = false;

            //Act
            var result = _middleware.IsRateLimited(_ip);

            //Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void IsRateLimited_WhenMiddlewareEnabled_WithinLimit_ReturnsFalse()
        {
            for (int i = 0; i < _config.MaxRequests; i++)
            {
                //Assert
                Assert.That(_middleware.IsRateLimited(_ip), Is.False);
            }
        }

        [Test]
        public void IsRateLimited_WhenMiddlewareEnabled_ExceedsLimit_ReturnsTrue()
        {
            //Act
            for (int i = 0; i < _config.MaxRequests; i++)
            {
                _middleware.IsRateLimited(_ip);
            }

            //Assert
            Assert.That(_middleware.IsRateLimited(_ip), Is.True);
        }
    }
}
