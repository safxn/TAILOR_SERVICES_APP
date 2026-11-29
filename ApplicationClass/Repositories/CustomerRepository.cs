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

    public async Task<OperationResult> UpdateAsync(UserUpdateDto dto, CancellationToken ct)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(dto.Id);
            if (user is null) return OperationResult.Fail(UserMessage.NotFound);

            user.FullName = dto.FullName;
            user.Email = dto.Email;
            user.UserName = dto.Email;
            user.PhoneNumber = dto.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return OperationResult.Fail([.. result.Errors.Select(e => e.Description)]);

            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var reset = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
                if (!reset.Succeeded)
                    return OperationResult.Fail([.. reset.Errors.Select(e => e.Description)]);
            }

            return OperationResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update user failed");
            return OperationResult.Fail(UserMessage.Updated);
        }
    }

    public async Task<OperationResult> DeleteAsync(string id, string currentUserId, CancellationToken ct)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return OperationResult.Fail(UserMessage.NotFound);

            if (user.Id == currentUserId)
                return OperationResult.Fail(UserMessage.CannotDeleteSelf);

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                    return OperationResult.Fail(UserMessage.CannotDeleteLastAdmin);
            }

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded
                ? OperationResult.Ok()
                : OperationResult.Fail([.. result.Errors.Select(e => e.Description)]);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Delete user blocked by related records");
            return OperationResult.Fail("This user has related records (customers, orders, etc.) and cannot be deleted.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete user failed");
            return OperationResult.Fail(UserMessage.Deleted);
        }
    }
}

