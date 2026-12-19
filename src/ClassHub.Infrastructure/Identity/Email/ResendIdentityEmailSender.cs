using Microsoft.Extensions.Options;
using Resend;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;

namespace ClassHub.Infrastructure.Identity.Email;

public sealed class ResendIdentityEmailSender
    : IEmailSender<ApplicationUser>
{
    private readonly IResend _resend;
    private readonly ResendOptions _options;

    public ResendIdentityEmailSender(
        IResend resend,
        IOptions<ResendOptions> options)
    {
        _resend = resend;
        _options = options.Value;
    }

    public Task SendConfirmationLinkAsync(
        ApplicationUser user,
        string email,
        string confirmationLink)
    {
        var safeLink = HtmlEncoder.Default.Encode(confirmationLink);

        var htmlBody = $"""
            <h2>Confirme seu endereço de e-mail</h2>

            <p>Olá!</p>

            <p>
                Recebemos uma solicitação para ativar sua conta no ClassHub.
                Para confirmar seu endereço de e-mail, clique no botão abaixo.
            </p>

            <p>
                <a href="{safeLink}"
                   style="
                       display: inline-block;
                       padding: 12px 24px;
                       background-color: #2563eb;
                       color: #ffffff;
                       text-decoration: none;
                       border-radius: 6px;
                   ">
                    Ativar minha conta
                </a>
            </p>

            <p>
                Se o botão não funcionar, copie e cole o endereço abaixo
                no navegador:
            </p>

            <p>{safeLink}</p>

            <p>
                Se você não solicitou essa ativação, ignore esta mensagem.
            </p>

            <p>Equipe ClassHub</p>
            """;

        var textBody = $"""
            Confirme seu endereço de e-mail

            Recebemos uma solicitação para ativar sua conta no ClassHub.

            Acesse o link abaixo para confirmar seu endereço:

            {confirmationLink}

            Se você não solicitou essa ativação, ignore esta mensagem.

            Equipe ClassHub
            """;

        return SendEmailAsync(
            email,
            "Ative sua conta no ClassHub",
            htmlBody,
            textBody);
    }

    public Task SendPasswordResetLinkAsync(
        ApplicationUser user,
        string email,
        string resetLink)
    {
        var safeLink = HtmlEncoder.Default.Encode(resetLink);

        var htmlBody = $"""
            <h2>Redefinição de senha</h2>

            <p>Olá!</p>

            <p>
                Recebemos uma solicitação para redefinir a senha
                da sua conta no ClassHub.
            </p>

            <p>
                <a href="{safeLink}"
                   style="
                       display: inline-block;
                       padding: 12px 24px;
                       background-color: #2563eb;
                       color: #ffffff;
                       text-decoration: none;
                       border-radius: 6px;
                   ">
                    Redefinir minha senha
                </a>
            </p>

            <p>
                Se o botão não funcionar, copie e cole o endereço abaixo
                no navegador:
            </p>

            <p>{safeLink}</p>

            <p>
                Se você não solicitou a redefinição, ignore esta mensagem.
                Sua senha atual continuará válida.
            </p>

            <p>Equipe ClassHub</p>
            """;

        var textBody = $"""
            Redefinição de senha

            Recebemos uma solicitação para redefinir a senha
            da sua conta no ClassHub.

            Acesse o link abaixo para continuar:

            {resetLink}

            Se você não solicitou a redefinição, ignore esta mensagem.

            Equipe ClassHub
            """;

        return SendEmailAsync(
            email,
            "Redefinição de senha - ClassHub",
            htmlBody,
            textBody);
    }

    public Task SendPasswordResetCodeAsync(
        ApplicationUser user,
        string email,
        string resetCode)
    {
        var safeCode = HtmlEncoder.Default.Encode(resetCode);

        var htmlBody = $"""
            <h2>Código para redefinição de senha</h2>

            <p>Olá!</p>

            <p>
                Utilize o código abaixo para redefinir a senha
                da sua conta no ClassHub:
            </p>

            <p style="
                font-size: 24px;
                font-weight: bold;
                letter-spacing: 4px;
            ">
                {safeCode}
            </p>

            <p>
                Se você não solicitou a redefinição, ignore esta mensagem.
            </p>

            <p>Equipe ClassHub</p>
            """;

        var textBody = $"""
            Código para redefinição de senha

            Utilize o código abaixo para redefinir sua senha no ClassHub:

            {resetCode}

            Se você não solicitou a redefinição, ignore esta mensagem.

            Equipe ClassHub
            """;

        return SendEmailAsync(
            email,
            "Código de redefinição de senha - ClassHub",
            htmlBody,
            textBody);
    }

    private async Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody,
        string textBody)
    {
        var message = new EmailMessage
        {
            From = $"{_options.FromName} <{_options.FromEmail}>",
            Subject = subject,
            HtmlBody = htmlBody,
            TextBody = textBody
        };

        message.To.Add(recipient);

        await _resend.EmailSendAsync(message);
    }
}
