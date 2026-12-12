using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos.Auth;
using Stockwise.Api.Entities;
using Stockwise.Api.Enums;
using Stockwise.Api.Exceptions;

namespace Stockwise.Api.Services;

public class BusinessService :  IBusinessService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly StockwiseDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly ITokenService _tokenService;

    public BusinessService(
        UserManager<ApplicationUser> userManager,
        StockwiseDbContext context,
        ICurrentUser currentUser,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _context = context;
        _currentUser = currentUser;
        _tokenService = tokenService;
    }
    
    public async Task<TokenResponseDto> CreateBusinessAsync(RegisterBusinessRequestDto request)
    {
        ApplicationUser? user = await _userManager.FindByIdAsync(
            _currentUser.UserId
        );

        if (user is null)
            throw new UnauthorizedAccessException("User not found.");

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
        await _context.SaveChangesAsync();

        return _tokenService.GenerateAccessToken(user, business.Id);
    }

    public async Task<TokenResponseDto> SelectBusinessAsync(
        BusinessSelectRequestDto request)
    {
        var user = await _userManager.FindByIdAsync(_currentUser.UserId);

        if (user is null)
            throw new UnauthorizedAccessException("User not found.");

        var membership = await _context.BusinessMembers
            .FirstOrDefaultAsync(bm =>
                bm.UserId == user.Id &&
                bm.BusinessId == request.BusinessId);

        if (membership is null)
        {
            throw new AuthenticatedUserNotInBusinessException(
                "User does not belong to this business.");
        }

        return _tokenService.GenerateAccessToken(user, membership.BusinessId);
    }
    
    public async Task<ICollection<BusinessResponseDto>> GetUserBusiness()
    {
        var businesses = await _context.BusinessMembers.Where(bm => bm.UserId == _currentUser.UserId).Select(bm => new BusinessResponseDto()
        {
            Id = bm.BusinessId,
            Name = bm.Business.Name,
            Role =  bm.Role
        }).ToListAsync();
        
        return businesses;
    }
}