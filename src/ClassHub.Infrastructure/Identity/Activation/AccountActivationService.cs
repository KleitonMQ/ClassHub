using ClassHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ClassHub.Infrastructure.Identity.Activation;

public sealed class AccountActivationService(UserManager<ApplicationUser> userManager)
{
    public async Task<AccountActivationResult> ConfirmEmailAsync(
        string? userId,
        string? code)
    {
        var user = await FindUserAsync(userId);
        if (user is null || string.IsNullOrWhiteSpace(code))
            return AccountActivationResult.Failure("O link de ativação é inválido ou expirou.");

        if (await userManager.HasPasswordAsync(user))
            return AccountActivationResult.Failure("Esta conta já possui uma senha cadastrada.");

        if (user.EmailConfirmed)
            return AccountActivationResult.Success;

        var result = await userManager.ConfirmEmailAsync(user, code);
        return result.Succeeded
            ? AccountActivationResult.Success
            : AccountActivationResult.Failure("Não foi possível confirmar o e-mail. O link pode ter expirado ou ser inválido.");
    }

    public async Task<AccountActivationResult> SetPasswordAsync(
        string? userId,
        string? password)
    {
        var user = await FindUserAsync(userId);
        if (user is null || string.IsNullOrWhiteSpace(password))
            return AccountActivationResult.Failure("Não foi possível validar a conta.");

        if (!user.EmailConfirmed)
            return AccountActivationResult.Failure("O endereço de e-mail ainda não foi confirmado.");

        if (await userManager.HasPasswordAsync(user))
            return AccountActivationResult.Failure("Esta conta já possui uma senha cadastrada.");

        var result = await userManager.AddPasswordAsync(user, password);
        return result.Succeeded
            ? AccountActivationResult.Success
            : AccountActivationResult.Failure(result.Errors.Select(error => error.Description));
    }

    private Task<ApplicationUser?> FindUserAsync(string? userId) =>
        string.IsNullOrWhiteSpace(userId)
            ? Task.FromResult<ApplicationUser?>(null)
            : userManager.FindByIdAsync(userId);
}

public sealed record AccountActivationResult(bool Succeeded, IReadOnlyList<string> Errors)
{
    public static AccountActivationResult Success { get; } = new(true, []);

    public static AccountActivationResult Failure(string error) =>
        new(false, [error]);

    public static AccountActivationResult Failure(IEnumerable<string> errors) =>
        new(false, errors.ToArray());
}
