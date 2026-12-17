using Autenticul.Gaming.Api.Middleware;
using Autenticul.Gaming.Api.Utility;
using Autenticul.Gaming.Application;
using Autenticul.Gaming.Persistence;
using Autenticul.Gaming.Persistence.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Security.Claims;
using System.Text.Json.Serialization;

namespace Autenticul.Gaming.Api
{
    public static class StartupExtensions
    {
        public const string AdminPolicy = "Admin";
        private const string CorsPolicy = "Frontend";

        public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services
                .AddApplicationServices()
                .AddPersistenceServices(builder.Configuration);

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy(AdminPolicy, policy => policy
                    .RequireAuthenticatedUser()
                    .RequireClaim(ClaimTypes.Role, UserRepository.AdminRole));
            });

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // camelCase e implicit; ciclurile (Category.Parent/Children) nu ajung în DTO-uri.
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                })
                .ConfigureApiBehaviorOptions(options =>
                {
                    // Erorile de model binding au aceeași formă ca restul erorilor: { error, errors }.
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Valoare invalidă." : e.ErrorMessage)
                            .ToList();
                        return new BadRequestObjectResult(new { error = "Cererea nu este validă.", errors });
                    };
                });

            var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
                ?? new[] { "https://autenticul.ro", "https://www.autenticul.ro" };
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(CorsPolicy, b => b
                    .WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod());
            });

            AddSwagger(builder.Services);

            builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

            return builder.Build();
        }

        public static WebApplication ConfigurePipeline(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Autenticul API"));
            }

            app.UseSerilogRequestLogging();
            app.UseCustomExceptionHandler();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

            app.UseCors(CorsPolicy);
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            return app;
        }

        private static void AddSwagger(IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Version = "v1", Title = "Autenticul API" });
                c.OperationFilter<FileResultContentTypeOperationFilter>();
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
                        Array.Empty<string>()
                    }
                });
            });
        }

        public static void ApplyMigrations(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<GamingDbContext>().Database.Migrate();
        }
    }
}
