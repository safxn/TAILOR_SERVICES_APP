using DomainLayer.Common;
using DomainLayer.Dtos;
using DomainLayer.Dtos.Users;
using DomainLayer.Models;
using InfrastructureLayer;
using InfrastructureLayer.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Dynamic.Core;
using System.Net;

namespace DomainLayer;

internal sealed class CustomerRepository(AppDbContext _dbContext, 
    ILogger<CustomerRepository> _logger) : ICustomerRepository
{
    public async Task<DataSourceResult> GetGridAsync(DataSourceRequest request, CancellationToken ct)
    => await _dbContext.Customers
        .AsNoTracking()
        .Select(x => new CustomerGridDto { Id = x.Id, Name = x.Name, Phone = x.Phone, Address = x.Address, CreatedAt = x.CreatedAt })
        .ToDataSourceResultAsync(request, ct);



    public async Task<OperationResult<CustomerDetailDto>> GetByIdAsync(string id, CancellationToken ct)
    {
        var user = await _dbContext.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, ct);

        if (user is null) return OperationResult<CustomerDetailDto>.Fail(UserMessage.NotFound);
        return OperationResult<CustomerDetailDto>.Ok(new CustomerDetailDto
        {
            Id = user.Id,
            Name = user.Name ?? "",
            Phone = user.Phone,
            Address = user.Address,
            Notes = user.Notes,
            ConcurrencyToken = EF.Property<byte[]>(user, nameof(InputVersionField.ConcurrencyToken))
        });
    }

    public async Task<OperationResult> CreateAsync(CustomerCreateDto dto, CancellationToken ct)
    {
        try
        {
            var customer = Customer.Create( dto.Name,dto.Phone, dto.Address, dto.Notes);
            await _dbContext.Customers.AddAsync(customer, ct);
            await _dbContext.SaveChangesAsync(ct);

            return OperationResult.Success(UserMessage.Created);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create customer failed");
            return OperationResult.Fail(UserMessage.CreateFailed);
        }
    }

    public async Task<OperationResult> UpdateAsync(CustomerUpdateDto dto,string id, CancellationToken ct)
    {
        try
        {
            var customer = await _dbContext.Customers.FindAsync([id], ct);
            if (customer is null) return OperationResult.Fail(UserMessage.NotFound);

            customer.Update(dto.Name, dto.Phone, dto.Address, dto.Notes);
            await _dbContext.SaveChangesAsync(ct);
            return OperationResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update Customer failed");
            return OperationResult.Fail(UserMessage.Updated);
        }
    }

    public async Task<OperationResult> DeleteAsync(string id, CancellationToken ct)
    {
        try
        {
            var customer = await _dbContext.Customers.FindAsync([id], ct);
            if (customer is null) return OperationResult.Fail(UserMessage.NotFound);

            _dbContext.Customers.Remove(customer);
            await _dbContext.SaveChangesAsync(ct);
            return OperationResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete Customer failed");
            return OperationResult.Fail(UserMessage.Deleted);
        }
    }
}


