using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        private Guid CurrentUserId => Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
         ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        /// <summary>POST /api/alarms — NodeMCU alarm tetikler</summary>
        [HttpPost]
        public async Task<ActionResult<AlarmDto>> Trigger(
            [FromBody] TriggerAlarmRequest req, CancellationToken ct)
        {
            var result = await alarmService.TriggerAlarmAsync(req, ct);
            await alarmNotifier.NotifyAlarmTriggeredAsync(CurrentUserId.ToString(), result, ct);
            return CreatedAtAction(nameof(GetAlarms), result);
        }

        /// <summary>GET /api/alarms?deviceId=&page=1&pageSize=20</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AlarmDto>>> GetAlarms(
            [FromQuery] Guid? deviceId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
            => Ok(await alarmService.GetAlarmsAsync(deviceId, page, pageSize, ct));

        /// <summary>PATCH /api/alarms/{id}/status — Alarm statüsünü güncelle</summary>
        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<AlarmDto>> UpdateStatus(
            Guid id, [FromBody] UpdateAlarmStatusRequest req, CancellationToken ct)
            => Ok(await alarmService.UpdateStatusAsync(id, CurrentUserId, req, ct));
    }
}
