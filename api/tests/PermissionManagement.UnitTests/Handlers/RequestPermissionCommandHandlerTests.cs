using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PermissionManagement.Application.Commands;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Handlers;
using PermissionManagement.Application.Interfaces;
using PermissionManagement.Domain.Entities;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.UnitTests.Handlers;

public class RequestPermissionCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IElasticsearchService> _elasticsearchMock;
    private readonly Mock<IKafkaProducer> _kafkaProducerMock;
    private readonly Mock<ILogger<RequestPermissionCommandHandler>> _loggerMock;
    private readonly RequestPermissionCommandHandler _handler;

    public RequestPermissionCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _elasticsearchMock = new Mock<IElasticsearchService>();
        _kafkaProducerMock = new Mock<IKafkaProducer>();
        _loggerMock = new Mock<ILogger<RequestPermissionCommandHandler>>();
        _handler = new RequestPermissionCommandHandler(
            _unitOfWorkMock.Object,
            _elasticsearchMock.Object,
            _kafkaProducerMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreatePermission_AndReturnId()
    {
        var command = new RequestPermissionCommand
        {
            NombreEmpleado = "Juan",
            ApellidoEmpleado = "Perez",
            TipoPermiso = 1,
            FechaPermiso = DateTime.Now
        };

        var permission = new Permission("Juan", "Perez", 1, DateTime.Now);
        typeof(Permission).GetProperty("Id")!.SetValue(permission, 1);

        _unitOfWorkMock.Setup(x => x.Permissions.AddAsync(It.IsAny<Permission>()))
            .ReturnsAsync(permission);
        
        _unitOfWorkMock.Setup(x => x.Permissions.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(permission);
        
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().Be(1);
        _unitOfWorkMock.Verify(x => x.Permissions.AddAsync(It.IsAny<Permission>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _elasticsearchMock.Verify(x => x.IndexPermissionAsync(It.IsAny<PermissionDto>()), Times.Once);
        _kafkaProducerMock.Verify(x => x.ProduceAsync(It.Is<KafkaOperationDto>(k => k.NombreOperacion == "request")), Times.Once);
    }
}
