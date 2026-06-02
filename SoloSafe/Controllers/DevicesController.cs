using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoloSafe.API.Extensions;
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

        private Guid CurrentUserId => User.GetOwnerId();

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
        public async Task<ActionResult<DeviceDto>> Heartbeat(Guid id, [FromBody] DeviceHeartbeatRequest req, CancellationToken ct)
        {
            // Device token sadece kendi cihazını heartbeat edebilir
            if (User.IsDeviceToken() && User.GetSubjectId() != id)
                return Forbid();

            var ownerId = User.GetOwnerId();
            var result = await deviceService.UpdateHeartbeatAsync(id, ownerId, req, ct);
            await alarmNotifier.NotifyDeviceStatusAsync(ownerId.ToString(), result, ct);
            return Ok(result);
        }

        /// <summary>POST /api/devices/{id}/provision — Cihaz için long-lived JWT üret</summary>
        [HttpPost("{id:guid}/provision")]
        public async Task<ActionResult<DeviceProvisionResponse>> Provision(
            Guid id, CancellationToken ct)
        {
            // Sadece user token'lar provision edebilir, device token kendi token'ını üretemez
            if (!User.IsUserToken())
                return Forbid();

            var ownerId = User.GetSubjectId();
            var result = await deviceService.GenerateProvisionTokenAsync(id, ownerId, ct);
            return Ok(result);
        }
    }
}
