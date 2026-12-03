using Microsoft.Extensions.Logging;
using ShopOnline.Ch05.Application.Dtos;
using ShopOnline.Ch05.Domain.Entities;
using ShopOnline.Ch05.Domain.Exceptions;
using ShopOnline.Ch05.Domain.Interfaces;

namespace ShopOnline.Ch05.Application.Customers;

public record CreateCustomerCommand(string FullName, string Email, string Phone);
public record GetCustomerByIdQuery(Guid Id);

public sealed class CreateCustomerCommandHandler(
    ICustomerRepository customers,
    IUnitOfWork uow,
    ILogger<CreateCustomerCommandHandler> logger)
{
    public async Task<CustomerDto> HandleAsync(
        CreateCustomerCommand command, CancellationToken ct = default)
    {
        var customer = Customer.Create(command.FullName, command.Email, command.Phone);
        customers.Add(customer);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation("Da tao khach hang {CustomerId} email {Email}",
            customer.Id, customer.Email);
        return customer.ToDto();
    }
}

public sealed class GetCustomerByIdQueryHandler(ICustomerRepository customers)
{
    public async Task<CustomerDto> HandleAsync(
        GetCustomerByIdQuery query, CancellationToken ct = default)
    {
        var customer = await customers.GetByIdAsync(query.Id, ct)
            ?? throw new NotFoundException("Khách hàng không tồn tại.");
        return customer.ToDto();
    }
}
