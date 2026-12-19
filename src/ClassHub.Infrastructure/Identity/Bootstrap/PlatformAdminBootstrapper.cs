using Microsoft.Extensions.Options;
using ClassHub.Infrastructure.Identity.Roles;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Identity.Bootstrap;

public sealed class PlatformAdminBootstrapper
{
    private readonly BootstrapAdminOptions _options;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public PlatformAdminBootstrapper(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<BootstrapAdminOptions> options)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _options = options.Value;
    }

    public async Task RunAsync(
        CancellationToken cancellationToken = default)
    {
        // Verifica se o bootstrap está habilitado.
        if (!_options.Enabled)
            return;

        // Verifica se já existe algum usuário no sistema.
        var hasUsers = await _userManager.Users
            .AnyAsync(cancellationToken);

        // Se já existir algum usuário, não executa o bootstrap.
        if (hasUsers)
            return;

        // Garante que a função PlatformAdmin exista.
        await EnsurePlatformAdminRoleAsync();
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
            var errors = string.Join(
                "; ",
                result.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Não foi possível criar a função PlatformAdmin: {errors}");
        }
    }
}
