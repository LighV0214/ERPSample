using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using ERPSample.Api.Auth;
using ERPSample.Api.Middlewares;
using ERPSample.Application;
using ERPSample.Infrastructure;
using ERPSample.Infrastructure.Auth;

namespace ERPSample.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.ClearProviders();
        builder.Logging.AddJsonConsole(options =>
        {
            options.IncludeScopes = true;
            options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffzzz ";
        });

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        builder.Services.AddProblemDetails();
        builder.Services.AddControllers();

        var jwtOptions = builder.Configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT configuration is missing.");
        if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
        {
            throw new InvalidOperationException("JWT secret key is missing.");
        }

        if (jwtOptions.SecretKey.Length < 32)
        {
            throw new InvalidOperationException("JWT secret key must be at least 32 characters.");
        }

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = JwtTokenValidationParametersFactory.Create(jwtOptions);
            });

        builder.Services.AddApiAuthorization();
        builder.Services.AddApiContextServices();
        builder.Services.AddDevelopmentAdminSeed(builder.Configuration, builder.Environment);

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ERPSample API",
                Version = "v1",
                Description = "Backend API for ERPSample."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste the access token only. Do not include the 'Bearer' prefix."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });

        var app = builder.Build();

        app.UseGlobalExceptionHandling();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapGet("/health", () => Results.Ok(new
            {
                Status = "Healthy",
                Timestamp = DateTimeOffset.UtcNow
            }))
            .AllowAnonymous()
            .WithName("HealthCheck")
            .WithTags("System");

        app.Run();
    }
}

