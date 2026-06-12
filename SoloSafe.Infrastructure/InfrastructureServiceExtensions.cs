using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Interfaces;
using SoloSafe.Infrastructure.Data;
using SoloSafe.Infrastructure.Repositories;
using SoloSafe.Infrastructure.Services;

namespace SoloSafe.Infrastructure
{
    public static class InfrastructureServiceExtensions
    {
        /// <summary>
        /// Program.cs'te tek satır: builder.Services.AddInfrastructure(builder.Configuration);
        /// </summary>
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Veritabanı
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Repositories (Domain interface → Infrastructure impl)
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IAlarmRepository, AlarmRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

            // Infrastructure servisleri (Application interface → Infrastructure impl)
            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<IAlarmNotifier, SignalRAlarmNotifier>();

            return services;
        }

        /// <summary>Migration'ları başlangıçta otomatik uygula.</summary>
        public static async Task ApplyMigrationsAsync(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();
        }
    }
}