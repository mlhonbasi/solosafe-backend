using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SoloSafe.Application.Interfaces;
using SoloSafe.Application.Services;

namespace SoloSafe.Application
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication (this IServiceCollection services)
        {
            services.AddScoped<IAlarmService, AlarmService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDeviceService, DeviceService>();

            return services;
        }
    }
}
