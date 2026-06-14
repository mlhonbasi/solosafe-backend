using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder; // <-- Add this using directive
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SoloSafe.API.Middleware;
using SoloSafe.Application;
using SoloSafe.Application.Common.Settings;
using SoloSafe.Infrastructure;
using SoloSafe.Infrastructure.Hubs;
using Swashbuckle.AspNetCore.SwaggerGen; // Add this if you use SwaggerGenOptions
using Swashbuckle.AspNetCore.SwaggerUI; // Add this if you use SwaggerUIOptions
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace SoloSafe
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddApplication();

            builder.Services.AddProblemDetails();

            builder.Services.AddTransient<ExceptionHandlingMiddleware>();

            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
            // ── JWT
            var jwtKey = builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key yapılandırması eksik.");

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                                                       Encoding.UTF8.GetBytes(jwtKey))
                    };

                    // SignalR WebSocket bağlantıları token'ı query string'den taşır
                    opt.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = ctx =>
                        {
                            var token = ctx.Request.Query["access_token"];
                            if (!string.IsNullOrEmpty(token)
                                && ctx.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                            {
                                ctx.Token = token;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });

            builder.Services.AddAuthorization();

            builder.Services.AddSignalR();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "SoloSafe API",
                    Version = "v1",
                    Description = "IoT deprem/afet algılama sistemi backend API'si"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT token giriniz: Bearer {token}"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id   = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            // ── CORS
            builder.Services.AddCors(opt =>
                opt.AddDefaultPolicy(policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod()));

            // ═══════════════════════════════════════════════════════════
            var app = builder.Build();

            // ── Middleware Pipeline
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint(
                    "/swagger/v1/swagger.json", "SoloSafe API v1"));
            }

            app.UseCors();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<AlarmHub>("/hubs/alarm");

            // ── DB Migration (başlangıçta otomatik) ────────────────────
            await app.Services.ApplyMigrationsAsync();

            await app.RunAsync();
        }
    }
}