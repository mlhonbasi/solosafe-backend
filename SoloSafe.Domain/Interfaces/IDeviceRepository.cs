using SoloSafe.Domain.Entities;
using SoloSafe.Domain.ValueObjects;

namespace SoloSafe.Domain.Interfaces
{
    public interface IDeviceRepository
    {
        Task<Device?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Device?> GetByIdentifierAsync(string identifier, CancellationToken ct = default);
        Task<IReadOnlyList<Device>> GetByOwnerAsync(Guid ownerId, CancellationToken ct = default);
        Task<Device> CreateAsync(Device device, CancellationToken ct = default);
        Task UpdateAsync(Device device, CancellationToken ct = default);
        Task<IReadOnlyList<Device>> GetDevicesWithinBoundsAsync(BoundingBox bounds, CancellationToken ct = default);
    }
}
