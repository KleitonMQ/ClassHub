using ClassHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ClassHub.Infrastructure.Identity.Activation;

public sealed class AccountActivationService(
    UserManager<ApplicationUser> userManager)
{
    private const string InvalidActivationLinkMessage =
        "O link de ativação é inválido ou expirou.";

    private const string PasswordAlreadyExistsMessage =
        "Esta conta já possui uma senha cadastrada.";

    // Confirma o endereço de e-mail mediante apresentação
    // de um token de ativação válido.
    public async Task<AccountActivationResult> ConfirmEmailAsync(
        string? userId,
        string? code)
    {
        var user = await FindUserAsync(userId);

        if (user is null || string.IsNullOrWhiteSpace(code))
        {
            return AccountActivationResult.Failure(
                InvalidActivationLinkMessage);
        }

        if (await userManager.HasPasswordAsync(user))
        {
            return AccountActivationResult.Failure(
                PasswordAlreadyExistsMessage);
        }

        // Permite retomar uma ativação interrompida,
        // desde que o token continue válido.
        if (user.EmailConfirmed)
        {
            var isValidToken = await IsActivationTokenValidAsync(
                user,
                code);

            return isValidToken
                ? AccountActivationResult.Success
                : AccountActivationResult.Failure(
                    InvalidActivationLinkMessage);
        }

        // O próprio Identity valida o token antes
        // de confirmar o endereço de e-mail.
        var result = await userManager.ConfirmEmailAsync(
            user,
            code);

        return result.Succeeded
            ? AccountActivationResult.Success
            : AccountActivationResult.Failure(
                InvalidActivationLinkMessage);
    }

    // Cadastra exclusivamente a primeira senha da conta.
    // A confirmação do e-mail e a validade do token
    // são obrigatórias.
    public async Task<AccountActivationResult> SetPasswordAsync(
        string? userId,
        string? code,
        string? password)
    {
        var user = await FindUserAsync(userId);

        if (user is null || string.IsNullOrWhiteSpace(code))
        {
            return AccountActivationResult.Failure(
                InvalidActivationLinkMessage);
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return AccountActivationResult.Failure(
                "Informe uma senha.");
        }

        if (!user.EmailConfirmed)
        {
            return AccountActivationResult.Failure(
                "O endereço de e-mail ainda não foi confirmado.");
        }

        if (await userManager.HasPasswordAsync(user))
        {
            return AccountActivationResult.Failure(
                PasswordAlreadyExistsMessage);
        }

        // Valida novamente o token no momento da definição
        // da senha, inclusive em ativações retomadas.
        var isValidToken = await IsActivationTokenValidAsync(
            user,
            code);

        if (!isValidToken)
        {
            return AccountActivationResult.Failure(
                InvalidActivationLinkMessage);
        }

        // Delega ao Identity a aplicação das políticas
        // de senha e a persistência segura.
        var result = await userManager.AddPasswordAsync(
            user,
            password);

        return result.Succeeded
            ? AccountActivationResult.Success
            : AccountActivationResult.Failure(
                result.Errors.Select(error => error.Description));
    }

    // Utiliza o mesmo provedor e a mesma finalidade
    // empregados pelo Identity na confirmação de e-mail.
    private Task<bool> IsActivationTokenValidAsync(
        ApplicationUser user,
        string code)
    {
        return userManager.VerifyUserTokenAsync(
            user,
            userManager.Options.Tokens.EmailConfirmationTokenProvider,
            UserManager<ApplicationUser>.ConfirmEmailTokenPurpose,
            code);
    }

    private Task<ApplicationUser?> FindUserAsync(
        string? userId)
    {
        return string.IsNullOrWhiteSpace(userId)
            ? Task.FromResult<ApplicationUser?>(null)
            : userManager.FindByIdAsync(userId);
    }
}

public sealed record AccountActivationResult(
    bool Succeeded,
    IReadOnlyList<string> Errors)
{
    public static AccountActivationResult Success { get; } =
        new(true, []);

    public static AccountActivationResult Failure(string error) =>
        new(false, [error]);

    public static AccountActivationResult Failure(
        IEnumerable<string> errors) =>
        new(false, errors.ToArray());
}