using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Identity.Tokens;

// Configurações específicas dos tokens de confirmação
// de e-mail e ativação de conta.
public sealed class EmailConfirmationTokenProviderOptions
    : DataProtectionTokenProviderOptions
{
    public EmailConfirmationTokenProviderOptions()
    {
        TokenLifespan = TimeSpan.FromHours(24);
    }
}

// Utiliza a infraestrutura de proteção de dados do Identity.
public sealed class EmailConfirmationTokenProvider
    : DataProtectorTokenProvider<ApplicationUser>
{
    public const string ProviderName =
        "ClassHub.EmailConfirmation";

    public EmailConfirmationTokenProvider(
        IDataProtectionProvider dataProtectionProvider,
        IOptions<EmailConfirmationTokenProviderOptions> options,
        ILogger<DataProtectorTokenProvider<ApplicationUser>> logger)
        : base(
            dataProtectionProvider,
            options,
            logger)
    {
    }
}