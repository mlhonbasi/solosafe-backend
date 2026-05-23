using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SoloSafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DevicesController(IDeviceService deviceService, IAlarmNotifier alarmNotifier) : ControllerBase
    {

        private Guid CurrentUserId => Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
         ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        /// <summary>POST /api/devices — Cihaz kayıt</summary>
        [HttpPost]
        public async Task<ActionResult<DeviceDto>> Register(
            [FromBody] RegisterDeviceRequest req, CancellationToken ct)
        {
            var result = await deviceService.RegisterDeviceAsync(CurrentUserId, req, ct);
            return CreatedAtAction(nameof(GetMyDevices), result);
        }

        /// <summary>GET /api/devices — Kullanıcının cihazları</summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<DeviceDto>>> GetMyDevices(CancellationToken ct)
            => Ok(await deviceService.GetMyDevicesAsync(CurrentUserId, ct));

        /// <summary>POST /api/devices/{id}/heartbeat — NodeMCU durum güncellemesi</summary>
        [HttpPost("{id:guid}/heartbeat")]
        public async Task<ActionResult<DeviceDto>> Heartbeat(
            Guid id, [FromBody] DeviceHeartbeatRequest req, CancellationToken ct)
        {
            var result = await deviceService.UpdateHeartbeatAsync(id, CurrentUserId, req, ct);
            await alarmNotifier.NotifyDeviceStatusAsync(CurrentUserId.ToString(), result, ct);
            return Ok(result);
        }
    }
}
