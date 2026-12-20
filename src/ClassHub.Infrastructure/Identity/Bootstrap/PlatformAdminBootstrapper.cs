using ClassHub.Infrastructure.Identity.Email;
using ClassHub.Infrastructure.Identity.Roles;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Identity.Bootstrap;

public sealed class PlatformAdminBootstrapper
{
    private readonly BootstrapAdminOptions _options;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IEmailSender<ApplicationUser> _emailSender;

    public PlatformAdminBootstrapper(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IEmailSender<ApplicationUser> emailSender,
        IOptions<BootstrapAdminOptions> options)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _emailSender = emailSender;
        _options = options.Value;
    }

    public async Task RunAsync(
        CancellationToken cancellationToken = default)
    {
        // Não executa o provisionamento quando estiver desabilitado.
        if (!_options.Enabled)
            return;

        // Garante que a role PlatformAdmin exista.
        await EnsurePlatformAdminRoleAsync();

        // Verifica se já existe algum administrador da plataforma.
        var administrators = await _userManager.GetUsersInRoleAsync(
            ClassHubRoles.PlatformAdmin);

        var existingAdmin = administrators.FirstOrDefault();

        if (existingAdmin is not null)
        {
            // Se já confirmou o e-mail, o bootstrap está concluído.
            if (existingAdmin.EmailConfirmed)
                return;

            // Se ainda não confirmou, reenvia a ativação.
            await SendActivationEmailAsync(existingAdmin);
            return;
        }

        // Procura uma conta com o e-mail configurado.
        var existingUser = await _userManager.FindByEmailAsync(
            _options.Email);

        // Não devemos transformar automaticamente uma conta existente
        // em administrador da plataforma.
        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                $"Já existe uma conta com o e-mail '{_options.Email}', " +
                "mas ela não possui a função PlatformAdmin. " +
                "O bootstrap foi interrompido por segurança.");
        }

        // Cria o usuário sem senha.
        // A senha será definida pelo próprio administrador na ativação.
        var user = new ApplicationUser
        {
            UserName = _options.Email,
            Email = _options.Email,
            EmailConfirmed = false
        };

        var createResult = await _userManager.CreateAsync(user);

        if (!createResult.Succeeded)
        {
            throw CreateIdentityException(
                "Não foi possível criar o usuário PlatformAdmin",
                createResult);
        }

        // Vincula o novo usuário à função de administrador global.
        var roleResult = await _userManager.AddToRoleAsync(
            user,
            ClassHubRoles.PlatformAdmin);

        if (!roleResult.Succeeded)
        {
            // Evita deixar uma conta incompleta no banco.
            await _userManager.DeleteAsync(user);

            throw CreateIdentityException(
                "Não foi possível atribuir a função PlatformAdmin",
                roleResult);
        }

        // Gera e envia o link para ativação da conta.
        await SendActivationEmailAsync(user);
    }

    private async Task EnsurePlatformAdminRoleAsync()
    {
        var roleExists = await _roleManager.RoleExistsAsync(
            ClassHubRoles.PlatformAdmin);

        if (roleExists)
            return;

        var result = await _roleManager.CreateAsync(
            new IdentityRole(ClassHubRoles.PlatformAdmin));

        if (!result.Succeeded)
        {
            throw CreateIdentityException(
                "Não foi possível criar a função PlatformAdmin",
                result);
        }
    }

    private async Task SendActivationEmailAsync(ApplicationUser user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new InvalidOperationException(
                "O usuário PlatformAdmin não possui um endereço de e-mail.");
        }

        // Gera o token de confirmação usando os provedores do ASP.NET Identity.
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(
            user);

        // Constrói a URL que será recebida pela página de ativação.
        var activationUrl = BuildActivationUrl(user.Id, token);

        // Utiliza o serviço de e-mail já implementado com Resend.
        await _emailSender.SendConfirmationLinkAsync(
            user,
            user.Email,
            activationUrl);
    }

    private string BuildActivationUrl(string userId, string token)
    {
        var baseUrl = _options.PublicBaseUrl.TrimEnd('/');

        var activationEndpoint = $"{baseUrl}/Account/Activate";

        // Codifica os parâmetros para transporte seguro na URL.
        return QueryHelpers.AddQueryString(
            activationEndpoint,
            new Dictionary<string, string?>
            {
                ["userId"] = userId,
                ["code"] = token
            });
    }

    private static InvalidOperationException CreateIdentityException(
        string message,
        IdentityResult result)
    {
        var errors = string.Join(
            "; ",
            result.Errors.Select(error => error.Description));

        return new InvalidOperationException(
            $"{message}: {errors}");
    }
}