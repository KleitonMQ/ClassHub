using ClassHub.Infrastructure.Identity;
using ClassHub.Infrastructure.Identity.Activation;
using ClassHub.Infrastructure.Persistence;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClassHub.Infrastructure.Tests.Identity;

[Collection(PostgreSqlCollection.Name)]
public sealed class AccountActivationServiceTests(PostgreSqlFixture fixture)
{
    private const string Email = "activation-user@example.test";

    [Fact]
    public async Task ConfirmAndSetPassword_WithValidToken_CompletesAccountLifecycle()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);
        var service = new AccountActivationService(userManager);
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

        var confirmation = await service.ConfirmEmailAsync(user.Id, token);
        var password = await service.SetPasswordAsync(user.Id, "StrongPass123!");

        Assert.True(confirmation.Succeeded);
        Assert.True(password.Succeeded);
        Assert.True((await userManager.FindByIdAsync(user.Id))!.EmailConfirmed);
        Assert.True(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task ConfirmEmail_WithInvalidToken_DoesNotConfirmEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var result = await new AccountActivationService(userManager)
            .ConfirmEmailAsync(user.Id, "expired-or-invalid-token");

        Assert.False(result.Succeeded);
        Assert.False((await userManager.FindByIdAsync(user.Id))!.EmailConfirmed);
    }

    [Fact]
    public async Task SetPassword_BeforeEmailConfirmation_IsRejected()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var result = await new AccountActivationService(userManager)
            .SetPasswordAsync(user.Id, "StrongPass123!");

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task SetPassword_EnforcesIdentityPolicyAndRejectsSecondPassword()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);
        var service = new AccountActivationService(userManager);
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        Assert.True((await service.ConfirmEmailAsync(user.Id, token)).Succeeded);

        var weakPassword = await service.SetPasswordAsync(user.Id, "weak");
        var firstPassword = await service.SetPasswordAsync(user.Id, "StrongPass123!");
        var secondPassword = await service.SetPasswordAsync(user.Id, "AnotherPass123!");

        Assert.False(weakPassword.Succeeded);
        Assert.True(firstPassword.Succeeded);
        Assert.False(secondPassword.Succeeded);
    }

    [Fact]
    public async Task ConfirmEmail_WithUnknownUserOrMissingToken_IsRejected()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var userManager = await ResetUsersAsync(scope);
        var service = new AccountActivationService(userManager);

        var unknownUser = await service.ConfirmEmailAsync("missing-user", "some-token");
        var missingToken = await service.ConfirmEmailAsync(null, null);

        Assert.False(unknownUser.Succeeded);
        Assert.False(missingToken.Succeeded);
    }

    private ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddAuthentication();
        services.AddDbContext<ClassHubDbContext>(options => options.UseNpgsql(fixture.ConnectionString));
        services.AddIdentityCore<ApplicationUser>(options =>
            options.Stores.SchemaVersion = IdentitySchemaVersions.Version3)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ClassHubDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();
        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
    }

    private static async Task<UserManager<ApplicationUser>> ResetUsersAsync(AsyncServiceScope scope)
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var user in await userManager.Users.ToListAsync())
            Assert.True((await userManager.DeleteAsync(user)).Succeeded);
        return userManager;
    }

    private static async Task<ApplicationUser> CreateUserAsync(UserManager<ApplicationUser> userManager)
    {
        var user = new ApplicationUser { UserName = Email, Email = Email };
        Assert.True((await userManager.CreateAsync(user)).Succeeded);
        return user;
    }
}
