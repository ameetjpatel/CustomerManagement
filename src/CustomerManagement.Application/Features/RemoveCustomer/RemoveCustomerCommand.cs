using MediatR;

namespace CustomerManagement.Application.Features.RemoveCustomer;

public sealed record RemoveCustomerCommand(Guid Id) : IRequest<bool>;
