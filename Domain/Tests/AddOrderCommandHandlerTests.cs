using AL.Commands;

using Domain.Abstraction;
using Domain.Aggregates;
using Domain.Entities;
using Domain.Repositories;

using FluentAssertions;

using Moq;

namespace Tests;

public sealed class AddOrderCommandHandlerTests
{
    private readonly Mock<IClientRepository> _clientRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private readonly AddOrderCommandHandler _handler;

    public AddOrderCommandHandlerTests()
    {
        _handler = new AddOrderCommandHandler(
            _clientRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_ClientExists_AddsOrderAndSaves()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var seatId = Guid.NewGuid();
        var client = Client.Create(clientId, "test@test.com", "John", new List<Order>()); // або new Client()

        _clientRepositoryMock
            .Setup(x => x.GetById(clientId))
            .Returns(client);

        var command = new AddOrderCommand(
            clientId,
            DateTime.UtcNow,
            seatId);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        client.Orders.Should().HaveCount(1);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ClientNotFound_DoesNothing()
    {
        // Arrange
        var command = new AddOrderCommand(
            Guid.NewGuid(),
            DateTime.UtcNow,
            Guid.NewGuid());

        _clientRepositoryMock
            .Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns((Client?)null);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }
}
