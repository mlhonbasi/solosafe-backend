using MediatR;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Common;

namespace SoloSafe.Application.Features.Alarms.Queries.GetAlarms
{
    public record GetAlarmsQuery(
        Guid? DeviceId,
        int Page = 1,
        int PageSize = 20) :
        IRequest<PagedResult<AlarmDto>> { }
}
