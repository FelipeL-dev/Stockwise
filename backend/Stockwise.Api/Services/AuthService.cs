using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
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
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        StockwiseDbContext context,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _context = context;
        _configuration = configuration;
    }
    
    private string GenerateAccessToken(ApplicationUser user, DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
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

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new InvalidCredentialsException("Invalid credentials");
        
        bool isPasswordCorrect = await _userManager.CheckPasswordAsync(user, request.Password);
        
        if (!isPasswordCorrect)
            throw new InvalidCredentialsException("Invalid credentials");

        var expiresAt = DateTime.UtcNow.AddMinutes(15);

        LoginResponseDto loginResponse = new()
        {
            AccessToken = GenerateAccessToken(user, expiresAt),
            ExpiresAt = expiresAt
        };
            
            
        return loginResponse;
    }
    
}