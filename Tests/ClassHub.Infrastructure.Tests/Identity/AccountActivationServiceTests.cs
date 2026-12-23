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
        var password = await service.SetPasswordAsync(
            user.Id,
            token,
            "StrongPass123!");

        Assert.True(confirmation.Succeeded);
        Assert.True(password.Succeeded);
        Assert.True((await userManager.FindByIdAsync(user.Id))!.EmailConfirmed);
        Assert.True(await userManager.HasPasswordAsync(user));
    }
    [Fact]
    public async Task ResetPassword_AfterInterruptedActivation_AllowsInitialPasswordCreation()
    {
        await using var provider = CreateProvider();

        string userId;

        // Primeira etapa: o usuário confirma o e-mail,
        // mas não conclui o cadastro da senha.
        await using (var scope = provider.CreateAsyncScope())
        {
            var userManager = await ResetUsersAsync(scope);
            var user = await CreateUserAsync(userManager);

            userId = user.Id;

            var service = new AccountActivationService(userManager);

            var confirmationToken =
                await userManager.GenerateEmailConfirmationTokenAsync(user);

            var confirmation = await service.ConfirmEmailAsync(
                user.Id,
                confirmationToken);

            Assert.True(confirmation.Succeeded);
            Assert.True(user.EmailConfirmed);
            Assert.False(await userManager.HasPasswordAsync(user));
        }

        // Segunda etapa: simula uma nova requisição,
        // sem reutilizar o contexto anterior.
        await using (var scope = provider.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var user = await userManager.FindByIdAsync(userId);

            Assert.NotNull(user);
            Assert.True(user.EmailConfirmed);
            Assert.False(await userManager.HasPasswordAsync(user));

            var recoveryToken =
                await userManager.GeneratePasswordResetTokenAsync(user);

            var result = await userManager.ResetPasswordAsync(
                user,
                recoveryToken,
                "StrongPass123!");

            Assert.True(result.Succeeded);
            Assert.True(await userManager.HasPasswordAsync(user));

            Assert.True(
                await userManager.CheckPasswordAsync(
                    user,
                    "StrongPass123!"));
        }
    }

    [Fact]
    public async Task ResetPassword_AfterInterruptedActivation_WithInvalidToken_IsRejected()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var service = new AccountActivationService(userManager);

        var confirmationToken =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        var confirmation = await service.ConfirmEmailAsync(
            user.Id,
            confirmationToken);

        Assert.True(confirmation.Succeeded);
        Assert.True(user.EmailConfirmed);
        Assert.False(await userManager.HasPasswordAsync(user));

        var result = await userManager.ResetPasswordAsync(
            user,
            "invalid-token",
            "StrongPass123!");

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task ResetPassword_AfterInitialPasswordCreation_RejectsTokenReuse()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var service = new AccountActivationService(userManager);

        var confirmationToken =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        var confirmation = await service.ConfirmEmailAsync(
            user.Id,
            confirmationToken);

        Assert.True(confirmation.Succeeded);

        var recoveryToken =
            await userManager.GeneratePasswordResetTokenAsync(user);

        var firstResult = await userManager.ResetPasswordAsync(
            user,
            recoveryToken,
            "StrongPass123!");

        Assert.True(firstResult.Succeeded);

        var secondResult = await userManager.ResetPasswordAsync(
            user,
            recoveryToken,
            "AnotherPass123!");

        Assert.False(secondResult.Succeeded);

        Assert.True(
            await userManager.CheckPasswordAsync(
                user,
                "StrongPass123!"));

        Assert.False(
            await userManager.CheckPasswordAsync(
                user,
                "AnotherPass123!"));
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

        var service = new AccountActivationService(userManager);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        var result = await service.SetPasswordAsync(
            user.Id,
            token,
            "StrongPass123!");

        Assert.False(result.Succeeded);
        Assert.False(user.EmailConfirmed);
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

        var weakPassword = await service.SetPasswordAsync(
            user.Id,
            token,
            "weak");

        var firstPassword = await service.SetPasswordAsync(
            user.Id,
            token,
            "StrongPass123!");

        var secondPassword = await service.SetPasswordAsync(
            user.Id,
            token,
            "AnotherPass123!");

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

    [Fact]
    public async Task SetPassword_WithInvalidActivationToken_IsRejected()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var service = new AccountActivationService(userManager);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        var confirmation = await service.ConfirmEmailAsync(
            user.Id,
            token);

        Assert.True(confirmation.Succeeded);

        var result = await service.SetPasswordAsync(
            user.Id,
            "invalid-activation-token",
            "StrongPass123!");

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SetPassword_WithMissingActivationToken_IsRejected(
    string? invalidToken)
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var service = new AccountActivationService(userManager);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        Assert.True(
            (await service.ConfirmEmailAsync(user.Id, token)).Succeeded);

        var result = await service.SetPasswordAsync(
            user.Id,
            invalidToken,
            "StrongPass123!");

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task SetPassword_WithAnotherUsersToken_IsRejected()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var firstUser = await CreateUserAsync(userManager);

        var secondUser = new ApplicationUser
        {
            UserName = "second-user@example.test",
            Email = "second-user@example.test"
        };

        Assert.True(
            (await userManager.CreateAsync(secondUser)).Succeeded);

        var service = new AccountActivationService(userManager);

        var firstToken =
            await userManager.GenerateEmailConfirmationTokenAsync(
                firstUser);

        var secondToken =
            await userManager.GenerateEmailConfirmationTokenAsync(
                secondUser);

        Assert.True(
            (await service.ConfirmEmailAsync(
                firstUser.Id,
                firstToken)).Succeeded);

        var result = await service.SetPasswordAsync(
            firstUser.Id,
            secondToken,
            "StrongPass123!");

        Assert.False(result.Succeeded);

        Assert.False(
            await userManager.HasPasswordAsync(firstUser));

        Assert.False(
            await userManager.HasPasswordAsync(secondUser));
    }

    [Fact]
    public async Task ConfirmEmail_WhenAlreadyConfirmedAndTokenIsInvalid_IsRejected()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var service = new AccountActivationService(userManager);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        var firstConfirmation = await service.ConfirmEmailAsync(
            user.Id,
            token);

        Assert.True(firstConfirmation.Succeeded);

        var secondConfirmation = await service.ConfirmEmailAsync(
            user.Id,
            "invalid-token");

        Assert.False(secondConfirmation.Succeeded);
        Assert.True(user.EmailConfirmed);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task SetPassword_AfterInterruptedActivation_WithValidToken_Succeeds()
    {
        await using var provider = CreateProvider();

        string userId;
        string activationToken;

        // Primeira requisição: confirmação do e-mail.
        await using (var scope = provider.CreateAsyncScope())
        {
            var userManager = await ResetUsersAsync(scope);
            var user = await CreateUserAsync(userManager);

            userId = user.Id;

            var service = new AccountActivationService(userManager);

            activationToken =
                await userManager.GenerateEmailConfirmationTokenAsync(
                    user);

            var confirmation = await service.ConfirmEmailAsync(
                userId,
                activationToken);

            Assert.True(confirmation.Succeeded);
            Assert.True(user.EmailConfirmed);
            Assert.False(await userManager.HasPasswordAsync(user));
        }

        // Segunda requisição: retomada pelo link original.
        await using (var scope = provider.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var service = new AccountActivationService(userManager);

            var confirmation = await service.ConfirmEmailAsync(
                userId,
                activationToken);

            Assert.True(confirmation.Succeeded);

            var result = await service.SetPasswordAsync(
                userId,
                activationToken,
                "StrongPass123!");

            Assert.True(result.Succeeded);

            var user = await userManager.FindByIdAsync(userId);

            Assert.NotNull(user);
            Assert.True(user.EmailConfirmed);
            Assert.True(await userManager.HasPasswordAsync(user));

            Assert.True(
                await userManager.CheckPasswordAsync(
                    user,
                    "StrongPass123!"));
        }
    }

    [Fact]
    public async Task SetPassword_WithPasswordResetToken_IsRejected()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var service = new AccountActivationService(userManager);

        var activationToken =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        Assert.True(
            (await service.ConfirmEmailAsync(
                user.Id,
                activationToken)).Succeeded);

        var resetToken =
            await userManager.GeneratePasswordResetTokenAsync(user);

        var result = await service.SetPasswordAsync(
            user.Id,
            resetToken,
            "StrongPass123!");

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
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
