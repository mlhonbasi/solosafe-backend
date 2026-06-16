using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using SoloSafe.API.Extensions;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Common;
using SoloSafe.Application.Features.Alarms.Commands.TriggerAlarm;
using SoloSafe.Application.Features.Alarms.Commands.UpdateStatus;
using SoloSafe.Application.Features.Alarms.Queries.GetAlarms;

namespace SoloSafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AlarmsController(IMediator mediator) : ControllerBase
    {
        /// <summary>POST /api/alarms — Cihaz veya kullanici alarm tetikler</summary>
        [HttpPost]
        public async Task<IActionResult> Trigger(
            [FromBody] TriggerAlarmRequest req, CancellationToken ct)
        {
            var ownerId = User.GetOwnerId();

            // Device token sadece kendi cihazi icin alarm gonderebilir
            Guid? authorizedDeviceId = User.IsDeviceToken() ? User.GetSubjectId() : null;

            var command = new TriggerAlarmCommand(
                req.DeviceIdentifier,
                req.ShakeIntensity,
                ownerId,
                authorizedDeviceId
            );

            var result = await mediator.Send(command, ct);
            
            return result.IsSuccess 
            ? CreatedAtAction(nameof(GetAlarms), result) :
            result.Error!.ToProblemDetailsResult();
        }

        /// <summary>GET /api/alarms — Kullanici alarm listesi (sadece user token)</summary>
        [HttpGet]
        public async Task<IActionResult> GetAlarms([FromQuery] GetAlarmsRequest req, CancellationToken ct)
        {
            if (!User.IsUserToken()) return Forbid();

            var query = new GetAlarmsQuery(
                OwnerId: User.GetOwnerId(),   // ← claim'den
                DeviceId: req.DeviceId,
                Page: req.Page,
                PageSize: req.PageSize
            );

            var result = await mediator.Send(query, ct);
            return result.ToActionResult();
        }

        /// <summary>PATCH /api/alarms/{id}/status — Statu guncelle (sadece user token)</summary>
        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(
            Guid id, [FromBody] UpdateAlarmStatusRequest req, CancellationToken ct)
        {
            if (!User.IsUserToken()) return Forbid();
            var userId = User.GetSubjectId();

            var updateCommand = new UpdateStatusCommand(id, userId, req.Status, req.Notes);

            var result = await mediator.Send(updateCommand, ct);

            return result.ToActionResult();
        }
    }
}
