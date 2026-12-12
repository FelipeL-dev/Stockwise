using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stockwise.Api.Abstractions;
using Stockwise.Api.Dtos.Auth;

namespace Stockwise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusinessController : ControllerBase
{
    private readonly IBusinessService _businessService;

    public BusinessController(IBusinessService businessService)
    {
        _businessService = businessService;
    }

    [HttpGet]
    public async Task<ActionResult<ICollection<BusinessResponseDto>>> GetUserBusinesses()
    {
        var businesses = await _businessService.GetUserBusiness();
        return Ok(businesses);
    }

    [HttpPost]
    public async Task<ActionResult<TokenResponseDto>> CreateBusiness(
        RegisterBusinessRequestDto request)
    {
        var response = await _businessService.CreateBusinessAsync(request);
        return Ok(response);
    }

    [HttpPost("select")]
    public async Task<ActionResult<TokenResponseDto>> SelectBusiness(
        BusinessSelectRequestDto request)
    {
        var response = await _businessService.SelectBusinessAsync(request);
        return Ok(response);
    }
}