using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Exceptions;

namespace Stockwise.Api.Services;

public class CurrentBusinessService : ICurrentBusiness
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICurrentUser _currentUser;
    private readonly StockwiseDbContext _context;

    public CurrentBusinessService(
        IHttpContextAccessor httpContextAccessor,
        ICurrentUser currentUser,
        StockwiseDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _currentUser = currentUser;
        _context = context;
    }

    public async Task<int> GetBusinessIdAsync()
    {
        var businessIdClaim = _httpContextAccessor.HttpContext?.User
            .FindFirst("BusinessId")?.Value;

        if (!int.TryParse(businessIdClaim, out var businessId))
        {
            throw new UnauthorizedAccessException(
                "Business context is missing or invalid.");
        }

        var userId = _currentUser.UserId;

        var isMember = await _context.BusinessMembers
            .AnyAsync(bm =>
                bm.UserId == userId &&
                bm.BusinessId == businessId);

        if (!isMember)
        {
            throw new AuthenticatedUserNotInBusinessException(
                "User does not belong to this business.");
        }

        return businessId;
    }
}