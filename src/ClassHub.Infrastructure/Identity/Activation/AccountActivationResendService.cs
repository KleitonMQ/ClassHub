using System.Text;
using ClassHub.Infrastructure.Identity.Bootstrap;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Identity.Activation;

public sealed class AccountActivationResendService(
    UserManager<ApplicationUser> userManager,
    IEmailSender<ApplicationUser> emailSender,
    IOptions<BootstrapAdminOptions> options)
{
    // Identifica o estado da conta e solicita o envio
    // das instruções necessárias para concluir a ativação.
    public async Task ResendAsync(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        var user = await userManager.FindByEmailAsync(
            email.Trim());

        // Não revela a existência de usuários.
        if (user is null)
            return;

        // Contas que já possuem senha devem utilizar
        // o fluxo de recuperação de senha.
        if (await userManager.HasPasswordAsync(user))
            return;

        var storedEmail = await userManager.GetEmailAsync(user);

        if (string.IsNullOrWhiteSpace(storedEmail))
            return;

        // O e-mail ainda precisa ser confirmado.
        if (!await userManager.IsEmailConfirmedAsync(user))
        {
            await SendActivationLinkAsync(
                user,
                storedEmail);

            return;
        }

        // O e-mail foi confirmado, mas o cadastro
        // da primeira senha não foi concluído.
        await SendInitialPasswordLinkAsync(
            user,
            storedEmail);
    }

    private async Task SendActivationLinkAsync(
        ApplicationUser user,
        string email)
    {
        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(
                user);

        var activationUrl = QueryHelpers.AddQueryString(
            $"{GetPublicBaseUrl()}/Account/Activate",
            new Dictionary<string, string?>
            {
                ["userId"] = user.Id,
                ["code"] = token
            });

        await emailSender.SendConfirmationLinkAsync(
            user,
            email,
            activationUrl);
    }

    private async Task SendInitialPasswordLinkAsync(
        ApplicationUser user,
        string email)
    {
        var token =
            await userManager.GeneratePasswordResetTokenAsync(
                user);

        // O ResetPassword.razor existente espera receber
        // o token codificado em Base64Url.
        var encodedToken = WebEncoders.Base64UrlEncode(
            Encoding.UTF8.GetBytes(token));

        var resetUrl = QueryHelpers.AddQueryString(
            $"{GetPublicBaseUrl()}/Account/ResetPassword",
            "code",
            encodedToken);

        await emailSender.SendPasswordResetLinkAsync(
            user,
            email,
            resetUrl);
    }

    private string GetPublicBaseUrl()
    {
        var baseUrl = options.Value.PublicBaseUrl;

        if (!Uri.TryCreate(
                baseUrl,
                UriKind.Absolute,
                out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps
                && !(uri.Scheme == Uri.UriSchemeHttp
                    && uri.IsLoopback))
            || !string.IsNullOrEmpty(uri.UserInfo)
            || !string.IsNullOrEmpty(uri.Query)
            || !string.IsNullOrEmpty(uri.Fragment))
        {
            throw new InvalidOperationException(
                "A URL pública do ClassHub não está configurada corretamente.");
        }

        return uri.AbsoluteUri.TrimEnd('/');
    }
}