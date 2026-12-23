using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Identity.Tokens;

public static class IdentityTokenExtensions
{
    public static IdentityBuilder AddClassHubTokenProviders(
        this IdentityBuilder identityBuilder,
        IConfiguration configuration)
    {
        var services = identityBuilder.Services;

        // Carrega e valida as configurações gerais
        // de validade dos tokens.
        services
            .AddOptions<IdentityTokenSettings>()
            .Bind(
                configuration.GetSection(
                    IdentityTokenSettings.SectionName))
            .Validate(
                settings =>
                    settings.EmailConfirmationHours > 0 &&
                    settings.EmailConfirmationHours <= 168,
                "A validade do token de confirmação de e-mail " +
                "deve estar entre 1 e 168 horas.")
            .Validate(
                settings =>
                    settings.PasswordResetMinutes > 0 &&
                    settings.PasswordResetMinutes <= 1440,
                "A validade do token de recuperação de senha " +
                "deve estar entre 1 e 1440 minutos.")
            .ValidateOnStart();

        // Configura a validade dos tokens de confirmação.
        services
            .AddOptions<EmailConfirmationTokenProviderOptions>()
            .Configure<IOptions<IdentityTokenSettings>>(
                (options, settings) =>
                {
                    options.TokenLifespan =
                        TimeSpan.FromHours(
                            settings.Value.EmailConfirmationHours);
                });

        // Configura a validade dos tokens de recuperação.
        services
            .AddOptions<PasswordResetTokenProviderOptions>()
            .Configure<IOptions<IdentityTokenSettings>>(
                (options, settings) =>
                {
                    options.TokenLifespan =
                        TimeSpan.FromMinutes(
                            settings.Value.PasswordResetMinutes);
                });

        // Registra os provedores especializados.
        identityBuilder
            .AddTokenProvider<EmailConfirmationTokenProvider>(
                EmailConfirmationTokenProvider.ProviderName)
            .AddTokenProvider<PasswordResetTokenProvider>(
                PasswordResetTokenProvider.ProviderName);

        // Define qual provedor será utilizado pelo Identity
        // para cada finalidade.
        services.Configure<IdentityOptions>(options =>
        {
            options.Tokens.EmailConfirmationTokenProvider =
                EmailConfirmationTokenProvider.ProviderName;

            options.Tokens.PasswordResetTokenProvider =
                PasswordResetTokenProvider.ProviderName;
        });

        return identityBuilder;
    }
}