using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoloSafe.API.Extensions;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Common;
using SoloSafe.Application.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SoloSafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AlarmsController(IAlarmService alarmService, IAlarmNotifier alarmNotifier) : ControllerBase
    {
        /// <summary>POST /api/alarms — Cihaz veya kullanici alarm tetikler</summary>
        [HttpPost]
        public async Task<ActionResult<AlarmDto>> Trigger(
            [FromBody] TriggerAlarmRequest req, CancellationToken ct)
        {
            var ownerId = User.GetOwnerId();

            // Device token sadece kendi cihazi icin alarm gonderebilir
            Guid? authorizedDeviceId = User.IsDeviceToken() ? User.GetSubjectId() : null;

            var result = await alarmService.TriggerAlarmAsync(req, ownerId, authorizedDeviceId, ct);
            await alarmNotifier.NotifyAlarmTriggeredAsync(ownerId.ToString(), result, ct);
            return CreatedAtAction(nameof(GetAlarms), result);
        }

        /// <summary>GET /api/alarms — Kullanici alarm listesi (sadece user token)</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AlarmDto>>> GetAlarms(
            [FromQuery] Guid? deviceId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            if (!User.IsUserToken()) return Forbid();
            return Ok(await alarmService.GetAlarmsAsync(deviceId, page, pageSize, ct));
        }

        /// <summary>PATCH /api/alarms/{id}/status — Statu guncelle (sadece user token)</summary>
        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<AlarmDto>> UpdateStatus(
            Guid id, [FromBody] UpdateAlarmStatusRequest req, CancellationToken ct)
        {
            if (!User.IsUserToken()) return Forbid();
            var userId = User.GetSubjectId();
            return Ok(await alarmService.UpdateStatusAsync(id, userId, req, ct));
        }
    }
}
