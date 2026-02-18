using CustomerManagement.Application.Features.RemoveCustomer;
using CustomerManagement.Application.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace CustomerManagement.Tests.Handlers;

public sealed class RemoveCustomerHandlerTests
{
    [Test]
    public async Task Handle_should_return_true_when_service_returns_true()
    {
        var service = new Mock<ICustomerService>();
        service.Setup(s => s.RemoveAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new RemoveCustomerHandler(service.Object, NullLogger<RemoveCustomerHandler>.Instance);

        var result = await handler.Handle(new RemoveCustomerCommand(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeTrue();
    }
}
