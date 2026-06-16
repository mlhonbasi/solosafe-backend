using Microsoft.EntityFrameworkCore;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;
using SoloSafe.Infrastructure.Data;

namespace SoloSafe.Infrastructure.Repositories
{
    public class AlarmRepository(AppDbContext dbContext) : IAlarmRepository
    {
        public Task<Alarm?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => dbContext.Alarms.Include(a => a.Device)
                         .FirstOrDefaultAsync(a => a.Id == id, ct);

        public async Task<(IReadOnlyList<Alarm> Items, int Total)> GetPagedAsync(
            Guid ownerId, Guid? deviceId, int page, int pageSize, CancellationToken ct = default)
        {
            var query = dbContext.Alarms
                .Include(a => a.Device)
                .Where(a => a.Device.OwnerId == ownerId);

            if (deviceId.HasValue)
                query = query.Where(a => a.DeviceId == deviceId.Value);

            var total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(a => a.TriggeredAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task<Alarm> CreateAsync(Alarm alarm, CancellationToken ct = default)
        {
            await dbContext.Alarms.AddAsync(alarm, ct);
            await dbContext.SaveChangesAsync(ct);
            return alarm;
        }

        public async Task UpdateAsync(Alarm alarm, CancellationToken ct = default)
        {
            dbContext.Alarms.Update(alarm);
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
