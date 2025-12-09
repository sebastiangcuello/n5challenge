using AutoMapper;
using FluentAssertions;
using Moq;
using N5Challenge.Application.DTOs;
using N5Challenge.Application.Features.Permissions.Commands;
using N5Challenge.Domain.Entities;
using N5Challenge.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.Logging;

namespace N5Challenge.Tests.Unit
{
    public class RequestPermissionCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IKafkaProducer> _kafkaProducerMock;
        private readonly Mock<IElasticSearchService> _elasticSearchServiceMock;
        private readonly Mock<ILogger<RequestPermissionCommandHandler>> _loggerMock;
        private readonly RequestPermissionCommandHandler _handler;

        public RequestPermissionCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _kafkaProducerMock = new Mock<IKafkaProducer>();
            _elasticSearchServiceMock = new Mock<IElasticSearchService>();
            _loggerMock = new Mock<ILogger<RequestPermissionCommandHandler>>();

            // Setup mock for Permissions repository
            _unitOfWorkMock.Setup(u => u.Permissions.AddAsync(It.IsAny<Permission>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

            _handler = new RequestPermissionCommandHandler(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _kafkaProducerMock.Object,
                _elasticSearchServiceMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldCreatePermission_WhenValidRequest()
        {
            var createDto = new CreatePermissionDto
            {
                NombreEmpleado = "John",
                ApellidoEmpleado = "Doe",
                TipoPermiso = 1,
                FechaPermiso = DateTime.Now
            };
            var command = new RequestPermissionCommand(createDto);
            var permission = new Permission { Id = 1, NombreEmpleado = "John" };
            var permissionDto = new PermissionDto { Id = 1, NombreEmpleado = "John" };

            _mapperMock.Setup(m => m.Map<Permission>(createDto)).Returns(permission);
            _mapperMock.Setup(m => m.Map<PermissionDto>(permission)).Returns(permissionDto);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            _unitOfWorkMock.Verify(u => u.Permissions.AddAsync(It.IsAny<Permission>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
            _kafkaProducerMock.Verify(k => k.ProduceAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()), Times.Once);
            _elasticSearchServiceMock.Verify(e => e.IndexPermissionAsync(It.IsAny<Permission>()), Times.Once);
        }
    }
}
