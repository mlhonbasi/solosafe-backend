using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoloSafe.API.Extensions;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Features.Devices.Commands.Heartbeat;
using SoloSafe.Application.Features.Devices.Commands.Provision;
using SoloSafe.Application.Features.Devices.Commands.RegisterDevice;
using SoloSafe.Application.Features.Devices.Commands.UpdateDevice;
using SoloSafe.Application.Features.Devices.Queries.GetMyDevices;
using SoloSafe.Application.Features.Devices.Queries.GetNearbyDevices;
using SoloSafe.Domain.Enums;

namespace SoloSafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DevicesController(IMediator mediator) : ControllerBase
    {

        private Guid CurrentUserId => User.GetOwnerId();

        /// <summary>POST /api/devices — Cihaz kayıt</summary>
        [HttpPost]
        public async Task<ActionResult<DeviceDto>> Register(
            [FromBody] RegisterDeviceRequest req, CancellationToken ct)
        {
            var command = new RegisterDeviceCommand(
                CurrentUserId,
                req.DeviceIdentifier,
                req.Name,
                req.AddressText,
                req.Latitude,
                req.Longitude,
                req.AccessNotes
            );
            var result = await mediator.Send(command, ct);
            return CreatedAtAction(nameof(GetMyDevices), result);
        }

        /// <summary>GET /api/devices — Kullanıcının cihazları</summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<DeviceDto>>> GetMyDevices(CancellationToken ct)
        {
            var query = new GetMyDevicesQuery(CurrentUserId);

            return Ok(await mediator.Send(query, ct));
        }


        /// <summary>POST /api/devices/{id}/heartbeat — NodeMCU durum güncellemesi</summary>
        [HttpPost("{id:guid}/heartbeat")]
        public async Task<ActionResult<DeviceDto>> Heartbeat(Guid id, [FromBody] DeviceHeartbeatRequest req, CancellationToken ct)
        {
            // Device token sadece kendi cihazını heartbeat edebilir
            if (User.IsDeviceToken() && User.GetSubjectId() != id)
                return Forbid();

            var ownerId = User.GetOwnerId();

            var command = new HeartbeatCommand(id, ownerId, req.BatteryLevel, req.IsPhoneConnected, req.IsAlarmActive);

            var result = await mediator.Send(command, ct);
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

            var command = new GenerateProvisionTokenCommand(id, ownerId);
            var result = await mediator.Send(command, ct);
            return Ok(result);
        }

        /// <summary>PATCH /api/devices/{id}</summary>
        [HttpPatch("{id:guid}")]
        public async Task<ActionResult<DeviceDto>> UpdateDevice(Guid id, [FromBody] UpdateDeviceDto req, CancellationToken ct)
        {
            if (!User.IsUserToken())
                return Forbid();

            var ownerId = User.GetOwnerId();

            var command = new UpdateDeviceCommand(
                id,
                ownerId,
                req.Name,
                req.AddressText,
                req.Latitude,
                req.Longitude,
                req.AccessNotes);

            var result = await mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpGet("nearby")]
        [Authorize(Roles = "SearchAndRescue")]
        public async Task<ActionResult<IReadOnlyList<NearbyDeviceDto>>> Nearby([FromQuery] GetNearbyDevicesQuery req, CancellationToken ct)
        {
            var result = await mediator.Send(req, ct);

            return Ok(result);
        }
    }
}
