using CustomerManagement.Application.Dto;
using MediatR;

namespace CustomerManagement.Application.Features.ListCustomers;

public sealed record ListCustomersQuery() : IRequest<IReadOnlyList<CustomerDto>>;
