using Microsoft.AspNetCore.Mvc;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Dtos.Auth;

namespace Stockwise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        await _authService.RegisterAsync(request);
        return Ok();
    }

    [HttpPost("register-with-business")]
    public async Task<IActionResult> RegisterUserAndBusiness(
        RegisterUserAndBusinessRequestDto request)
    {
        await _authService.RegisterUserAndBusinessAsync(request);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(
        LoginRequestDto request)
    {
        LoginResponseDto response = await _authService.LoginAsync(request);
        return Ok(response);
    }
}