using Microsoft.AspNetCore.Identity;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos.Auth;
using Stockwise.Api.Entities;
using Stockwise.Api.Enums;

namespace Stockwise.Api.Services;

public class BusinessService :  IBusinessService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly StockwiseDbContext _context;
    private readonly ICurrentUser _currentUser;

    public BusinessService(
        UserManager<ApplicationUser> userManager,
        StockwiseDbContext context,
        ICurrentUser currentUser)
    {
        _userManager = userManager;
        _context = context;
        _currentUser = currentUser;
    }

    public async Task CreateBusinessAsync(RegisterBusinessRequestDto request)
    {
        ApplicationUser? user = await _userManager.FindByIdAsync(
            _currentUser.UserId
        );

        if (user is null)
        {
            throw new UnauthorizedAccessException("User not found.");
        }

        Business business = new()
        {
            Name = request.BusinessName
        };

        business.BusinessMembers.Add(new()
        {
            User = user,
            Role = BusinessRole.Owner
        });

        _context.Businesses.Add(business);
    }
}