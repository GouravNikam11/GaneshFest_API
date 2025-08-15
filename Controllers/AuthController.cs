using GaneshFestivalAPI.DTOs.Auth;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaneshFestivalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("admin/login")]
    public async Task<ActionResult<AuthResponse>> AdminLogin([FromBody] AdminLoginRequest request)
    {
        var response = await _authService.AuthenticateAdminAsync(request);
        
        if (response == null)
            return Unauthorized(new { message = "Invalid email or password" });

        return Ok(response);
    }

    [HttpPost("advertiser/login")]
    public async Task<ActionResult<AuthResponse>> AdvertiserLogin([FromBody] AdvertiserLoginRequest request)
    {
        var response = await _authService.AuthenticateAdvertiserAsync(request);
        
        if (response == null)
            return Unauthorized(new { message = "Invalid email or password" });

        return Ok(response);
    }
} 