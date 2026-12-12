using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Data;
using Stockwise.Api.Dtos.Auth;
using Stockwise.Api.Entities;
using Stockwise.Api.Enums;
using Stockwise.Api.Exceptions;

namespace Stockwise.Api.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly StockwiseDbContext _context;
    private readonly  ITokenService _tokenService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        StockwiseDbContext context,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _context = context;
        _tokenService = tokenService;
    }
    

    public async Task RegisterAsync(RegisterRequestDto request)
    {
        
        
        ApplicationUser user = new()
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        IdentityResult result = await _userManager.CreateAsync(
            user,
            request.Password
        );
        

        if (!result.Succeeded)
        {
            throw new IdentityOperationException(result.Errors.Select(error => error.Description));
        }

    }

    public async Task RegisterUserAndBusinessAsync(RegisterUserAndBusinessRequestDto request)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        
        ApplicationUser user = new()
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
        };
        
        

        IdentityResult result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
          throw new IdentityOperationException(result.Errors.Select(error => error.Description));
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
        await _context.SaveChangesAsync();
        
        await transaction.CommitAsync();
        
    }

    public async Task<TokenResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null ||
            !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new InvalidCredentialsException("Invalid credentials");
        }

        var memberships = await _context.BusinessMembers
            .Where(bm => bm.UserId == user.Id)
            .ToListAsync();

        if (memberships.Count == 1)
        {
            return _tokenService.GenerateAccessToken(
                user,
                memberships[0].BusinessId
            );
        }

        return _tokenService.GenerateAccessToken(user);
    }

    
}