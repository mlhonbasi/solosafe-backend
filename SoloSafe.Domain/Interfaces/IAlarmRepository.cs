using SoloSafe.Domain.Entities;

namespace SoloSafe.Domain.Interfaces
{
    public interface IAlarmRepository
    {
        Task<Alarm?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<(IReadOnlyList<Alarm> Items, int Total)> GetPagedAsync(
            Guid ownerId, Guid? deviceId, int page, int pageSize, CancellationToken ct = default);
        Task<Alarm> CreateAsync(Alarm alarm, CancellationToken ct = default);
        Task UpdateAsync(Alarm alarm, CancellationToken ct = default);
    }
}
