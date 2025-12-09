using AutoMapper;
using FluentAssertions;
using Moq;
using N5Challenge.Application.DTOs;
using N5Challenge.Application.Features.Permissions.Queries;
using N5Challenge.Domain.Entities;
using N5Challenge.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.Logging;

namespace N5Challenge.Tests.Unit
{
    public class GetPermissionsQueryHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IKafkaProducer> _kafkaProducerMock;
        private readonly Mock<ILogger<GetPermissionsQueryHandler>> _loggerMock;
        private readonly GetPermissionsQueryHandler _handler;

        public GetPermissionsQueryHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _kafkaProducerMock = new Mock<IKafkaProducer>();
            _loggerMock = new Mock<ILogger<GetPermissionsQueryHandler>>();

            _handler = new GetPermissionsQueryHandler(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _kafkaProducerMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnPermissions_WhenCalled()
        {
            var query = new GetPermissionsQuery();
            var permissions = new List<Permission>
            {
                new Permission { Id = 1, NombreEmpleado = "Test" },
                new Permission { Id = 2, NombreEmpleado = "Test2" }
            };
            var permissionDtos = new List<PermissionDto>
            {
                new PermissionDto { Id = 1, NombreEmpleado = "Test" },
                new PermissionDto { Id = 2, NombreEmpleado = "Test2" }
            };

            _unitOfWorkMock.Setup(u => u.Permissions.GetAllAsync()).ReturnsAsync(permissions);
            _mapperMock.Setup(m => m.Map<IEnumerable<PermissionDto>>(permissions)).Returns(permissionDtos);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            _kafkaProducerMock.Verify(k => k.ProduceAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()), Times.Once);
        }
    }
}
