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
    public class ModifyPermissionCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IKafkaProducer> _kafkaProducerMock;
        private readonly Mock<IElasticSearchService> _elasticSearchServiceMock;
        private readonly Mock<ILogger<ModifyPermissionCommandHandler>> _loggerMock;
        private readonly ModifyPermissionCommandHandler _handler;

        public ModifyPermissionCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _kafkaProducerMock = new Mock<IKafkaProducer>();
            _elasticSearchServiceMock = new Mock<IElasticSearchService>();
            _loggerMock = new Mock<ILogger<ModifyPermissionCommandHandler>>();

            _handler = new ModifyPermissionCommandHandler(_unitOfWorkMock.Object, _mapperMock.Object, _kafkaProducerMock.Object, _elasticSearchServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldModifyPermission_WhenValidRequest()
        {
            var updateDto = new UpdatePermissionDto
            {
                Id = 1,
                NombreEmpleado = "Modified",
                ApellidoEmpleado = "User",
                TipoPermiso = 2,
                FechaPermiso = DateTime.Now
            };
            var command = new ModifyPermissionCommand(updateDto);
            var existingPermission = new Permission { Id = 1, NombreEmpleado = "Original" };
            var permissionDto = new PermissionDto { Id = 1, NombreEmpleado = "Modified" };

            _unitOfWorkMock.Setup(u => u.Permissions.GetByIdAsync(1)).ReturnsAsync(existingPermission);
            _mapperMock.Setup(m => m.Map<PermissionDto>(existingPermission)).Returns(permissionDto);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            result.NombreEmpleado.Should().Be("Modified");
            _unitOfWorkMock.Verify(u => u.Permissions.Update(existingPermission), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
            _kafkaProducerMock.Verify(k => k.ProduceAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()), Times.Once);
            _elasticSearchServiceMock.Verify(e => e.IndexPermissionAsync(existingPermission), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowKeyNotFoundException_WhenPermissionNotFound()
        {
            var updateDto = new UpdatePermissionDto { Id = 99 };
            var command = new ModifyPermissionCommand(updateDto);

            _unitOfWorkMock.Setup(u => u.Permissions.GetByIdAsync(99)).ReturnsAsync((Permission?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
            
            _unitOfWorkMock.Verify(u => u.Permissions.Update(It.IsAny<Permission>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Never);
            _kafkaProducerMock.Verify(k => k.ProduceAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()), Times.Never);
            _elasticSearchServiceMock.Verify(e => e.IndexPermissionAsync(It.IsAny<Permission>()), Times.Never);
        }
    }
}
