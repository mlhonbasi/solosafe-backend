using MediatR;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Common;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Alarms.Queries.GetAlarms
{
    public class GetAlarmsHandler(IAlarmRepository alarmRepository) : IRequestHandler<GetAlarmsQuery, PagedResult<AlarmDto>>
    {
        public async Task<PagedResult<AlarmDto>> Handle(GetAlarmsQuery query, CancellationToken ct = default)
        {
            var validPage = Math.Max(1, query.Page);
            var validPageSize = Math.Clamp(query.PageSize, 1, 100);

            var (items, total) = await alarmRepository.GetPagedAsync(query.DeviceId, validPage, validPageSize, ct);
            var dtos = items.Select(a => a.ToDto(a.Device.Name)).ToList();
            return new PagedResult<AlarmDto>(dtos, total, validPage, validPageSize);
        }
    }
}
