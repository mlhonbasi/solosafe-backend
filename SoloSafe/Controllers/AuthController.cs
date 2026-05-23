using Microsoft.AspNetCore.Mvc;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Interfaces;
using LoginRequest = SoloSafe.Application.DTOs.Auth.LoginRequest;
using RegisterRequest = SoloSafe.Application.DTOs.Auth.RegisterRequest;

namespace SoloSafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {

        /// <summary>POST /api/auth/register</summary>
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(
            [FromBody] RegisterRequest req, CancellationToken ct)
        {
            var result = await authService.RegisterAsync(req, ct);
            return Ok(result);
        }

        /// <summary>POST /api/auth/login</summary>
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(
            [FromBody] LoginRequest req, CancellationToken ct)
        {
            var result = await authService.LoginAsync(req, ct);
            return Ok(result);
        }
    }
}
