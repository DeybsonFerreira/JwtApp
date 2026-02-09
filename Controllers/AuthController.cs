using jwtApp.Models;
using jwtApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Security.Claims;

namespace jwtApp.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly ILogger<AuthController> _logger;
    private readonly IConfiguration _config;

    public AuthController(ILogger<AuthController> logger, IConfiguration config)
    {
        _logger = logger;
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest param)
    {
        UserJwt userFind = LoginServiceFakeData.FilterLogin(param);
        List<Claim> claims = TokenGeneratorService.CreateClaims(userFind);
        string tokenString = TokenGeneratorService.GenerateToken(_config, claims);
        return Ok(tokenString);
    }
}
