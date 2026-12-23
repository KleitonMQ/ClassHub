namespace ClassHub.Infrastructure.Identity.Tokens;

public sealed class IdentityTokenSettings
{
    public const string SectionName = "IdentityTokenSettings";

    // Validade dos tokens de confirmação de e-mail
    // e ativação inicial de conta.
    public int EmailConfirmationHours { get; set; } = 24;

    // Validade dos tokens de recuperação de senha
    // e retomada da definição da primeira senha.
    public int PasswordResetMinutes { get; set; } = 30;
}