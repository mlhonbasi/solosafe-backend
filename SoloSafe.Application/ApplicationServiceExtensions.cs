using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SoloSafe.Application.Behaviours;
using SoloSafe.Application.Common.Auth;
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

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

            services.AddScoped<IAuthTokenIssuer, AuthTokenIssuer>();

            return services;
        }
    }
}
