using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Interfaces.Services;
using ClassHub.Infrastructure.Identity;
using ClassHub.Infrastructure.Identity.Email;
using ClassHub.Infrastructure.Persistence.Repositories;
using ClassHub.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Resend;
using System.Net.Mail;
using ClassHub.Infrastructure.Identity.Bootstrap;
using ClassHub.Infrastructure.Identity.Activation;

namespace ClassHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        // Repositórios e serviços da Infrastructure.
        services.AddScoped<
            IMunicipalityRepository,
            MunicipalityRepository>();

        services.AddScoped<
            IOrganizationRepository,
            OrganizationRepository>();

        services.AddScoped<
            IOrganizationCodeGenerator,
            OrganizationCodeGenerator>();

        // Configurações do Resend.
        services
            .AddOptions<ResendOptions>()
            .Bind(configuration.GetSection(ResendOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.ApiKey),
                "A configuração 'Resend:ApiKey' é obrigatória.")
            .Validate(
                options => IsValidEmailAddress(options.FromEmail),
                "A configuração 'Resend:FromEmail' deve conter um endereço de e-mail válido.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.FromName),
                "A configuração 'Resend:FromName' é obrigatória.")
            .ValidateOnStart();

        // Cliente oficial do Resend.
        var apiKey = configuration[
            $"{ResendOptions.SectionName}:ApiKey"];

        services.AddResend(options =>
        {
            options.ApiToken = apiKey ?? string.Empty;
        });

        // Serviço de envio de e-mails utilizado pelo Identity.
        services.AddScoped<
            IEmailSender<ApplicationUser>,
            ResendIdentityEmailSender>();

        // Serviço responsável pelo bootstrap do primeiro administrador.
        services.AddScoped<PlatformAdminBootstrapper>();

        // Serviços responsáveis pela ativação das contas.
        services.AddScoped<AccountActivationService>();
        services.AddScoped<AccountActivationResendService>();

        // Configurações do Bootstrap do primeiro administrador.
        services
            .AddOptions<BootstrapAdminOptions>()
            .Bind(configuration.GetSection(BootstrapAdminOptions.SectionName))
            .Validate(
                options =>
                    !options.Enabled ||
                    (!string.IsNullOrWhiteSpace(options.Email) &&
                     MailAddress.TryCreate(options.Email, out var address) &&
                     string.Equals(
                         address.Address,
                         options.Email,
                         StringComparison.OrdinalIgnoreCase)),
                "Quando o bootstrap estiver habilitado, BootstrapAdmin:Email deve conter um endereço de e-mail válido.")
            .Validate(
                options =>
                    !options.Enabled ||
                    (Uri.TryCreate(
                        options.PublicBaseUrl,
                        UriKind.Absolute,
                        out var uri) &&
                     (uri.Scheme == Uri.UriSchemeHttps ||
                      uri.Scheme == Uri.UriSchemeHttp)),
                "Quando o bootstrap estiver habilitado, BootstrapAdmin:PublicBaseUrl deve conter uma URL HTTP ou HTTPS válida.")
            .ValidateOnStart();

        return services;
    }

    private static bool IsValidEmailAddress(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        return MailAddress.TryCreate(email, out var address)
            && string.Equals(
                address.Address,
                email,
                StringComparison.OrdinalIgnoreCase);
    }
}
