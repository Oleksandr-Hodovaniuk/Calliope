using Authentication.Application.Common.Interfaces;
using Authentication.Infrastructure.Email;
using Authentication.Infrastructure.Persistence;
using Authentication.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Authentication.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddPersistence();

        services.AddSingleton<ITokenGenerator, TokenGenerator>();

        services.AddOptions<SmtpOptions>()
            .BindConfiguration("Smtp")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddScoped<IMailSender, SmtpMailSender>();

        return services;
    }
}
