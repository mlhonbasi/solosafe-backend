using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SoloSafe.Application.Behaviours;
using SoloSafe.Application.Interfaces;
using SoloSafe.Application.Services;
using System.Reflection;

namespace SoloSafe.Application
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication (this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            return services;
        }
    }
}
