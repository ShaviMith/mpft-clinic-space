using ClinicSpace.Infrastructure.Email;
using ClinicSpace.Core.Interfaces;
using ClinicSpace.Infrastructure.Services;
using ClinicSpace.Core.Entities;
using Microsoft.AspNetCore.Identity;
using ClinicSpace.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicSpace.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ClinicSpace")
            ?? throw new InvalidOperationException("Connection string 'ClinicSpace' is missing.");

        services.AddDbContext<ClinicSpaceDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        services.AddScoped<IAuthService, AuthService>();

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IRequestService, RequestService>();

        services.AddScoped<IEmailSender, SmtpEmailSender>();

        return services;
    }
}