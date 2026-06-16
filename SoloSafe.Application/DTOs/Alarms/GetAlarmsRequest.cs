namespace SoloSafe.Application.DTOs.Alarms
{
    public record GetAlarmsRequest(
        Guid? DeviceId,
        int Page = 1,
        int PageSize = 20);
}
