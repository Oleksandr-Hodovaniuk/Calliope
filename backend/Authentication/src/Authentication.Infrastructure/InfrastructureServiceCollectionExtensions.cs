using Authentication.Application.Interfaces;
using Authentication.Infrastructure.Email;
using Authentication.Infrastructure.Persistence;
using Authentication.Infrastructure.Tokens;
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

        services.AddScoped<IEmailSender, SmtpMailSender>();

        services.AddHostedService<OutboxEmailSender>();

        return services;
    }
}
