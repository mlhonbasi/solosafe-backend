using Microsoft.EntityFrameworkCore;
using SoloSafe.Application.Common.Geo;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;
using SoloSafe.Domain.ValueObjects;
using SoloSafe.Infrastructure.Data;

namespace SoloSafe.Infrastructure.Repositories
{
    public class DeviceRepository(AppDbContext dbContext) : IDeviceRepository
    {
        public Task<Device?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => dbContext.Devices.Include(d => d.Owner)
                          .FirstOrDefaultAsync(d => d.Id == id, ct);

        public Task<Device?> GetByIdentifierAsync(string identifier, CancellationToken ct = default)
            => dbContext.Devices.Include(d => d.Owner)
                          .FirstOrDefaultAsync(d => d.DeviceIdentifier == identifier, ct);

        public async Task<IReadOnlyList<Device>> GetByOwnerAsync(Guid ownerId, CancellationToken ct = default)
            => await dbContext.Devices.Where(d => d.OwnerId == ownerId).ToListAsync(ct);

        public async Task<Device> CreateAsync(Device device, CancellationToken ct = default)
        {
            await dbContext.Devices.AddAsync(device, ct);
            await dbContext.SaveChangesAsync(ct);
            return device;
        }

        public async Task UpdateAsync(Device device, CancellationToken ct = default)
        {
            dbContext.Devices.Update(device);
            await dbContext.SaveChangesAsync(ct);
        }

        public async Task<IReadOnlyList<Device>> GetDevicesWithinBoundsAsync(BoundingBox bounds, CancellationToken ct)
        {
            return await dbContext.Devices
                .Include(d => d.Owner)
                .Where(d => d.Latitude != null && d.Longitude != null)
                .Where(d => d.Latitude >= bounds.MinLat && d.Latitude <= bounds.MaxLat)
                .Where(d => d.Longitude >= bounds.MinLng && d.Longitude <= bounds.MaxLng).ToListAsync(ct);

        }
    }
}
