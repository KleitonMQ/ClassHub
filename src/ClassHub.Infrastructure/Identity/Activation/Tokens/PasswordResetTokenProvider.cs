using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Identity.Tokens;

// Configurações específicas dos tokens de recuperação
// e definição de senha por link de recuperação.
public sealed class PasswordResetTokenProviderOptions
    : DataProtectionTokenProviderOptions
{
    public PasswordResetTokenProviderOptions()
    {
        TokenLifespan = TimeSpan.FromMinutes(30);
    }
}

// Utiliza a infraestrutura de proteção de dados do Identity.
public sealed class PasswordResetTokenProvider
    : DataProtectorTokenProvider<ApplicationUser>
{
    public const string ProviderName =
        "ClassHub.PasswordReset";

    public PasswordResetTokenProvider(
        IDataProtectionProvider dataProtectionProvider,
        IOptions<PasswordResetTokenProviderOptions> options,
        ILogger<DataProtectorTokenProvider<ApplicationUser>> logger)
        : base(
            dataProtectionProvider,
            options,
            logger)
    {
    }
}