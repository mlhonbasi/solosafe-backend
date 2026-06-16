using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoloSafe.API.Extensions;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Features.Auth.Commands.Login;
using SoloSafe.Application.Features.Auth.Commands.Refresh;
using SoloSafe.Application.Features.Auth.Commands.Register;

namespace SoloSafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IMediator mediator) : ControllerBase
    {

        /// <summary>POST /api/auth/register</summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            [FromBody] RegisterCommand req, CancellationToken ct)
        {
            var result = await mediator.Send(req, ct);
            return result.ToActionResult();
        }

        /// <summary>POST /api/auth/login</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginCommand req, CancellationToken ct)
        {
            var result = await mediator.Send(req, ct);
            return result.ToActionResult();
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(RefreshTokenCommand req, CancellationToken ct)
        {
            var result = await mediator.Send(req, ct);
            return result.ToActionResult();
        }
    }
}
