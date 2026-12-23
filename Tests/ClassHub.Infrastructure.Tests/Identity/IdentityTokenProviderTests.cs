using ClassHub.Infrastructure.Identity;
using ClassHub.Infrastructure.Identity.Activation;
using ClassHub.Infrastructure.Identity.Tokens;
using ClassHub.Infrastructure.Persistence;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Tests.Identity;

[Collection(PostgreSqlCollection.Name)]
public sealed class IdentityTokenProviderTests(
    PostgreSqlFixture fixture)
{
    private const string Email =
        "identity-token-user@example.test";

    private const string ValidPassword =
        "StrongPass123!";

    [Fact]
    public async Task DefaultSettings_ShouldUseExpectedTokenLifetimes()
    {
        await using var provider = CreateProvider();

        var emailOptions = provider
            .GetRequiredService<
                IOptions<EmailConfirmationTokenProviderOptions>>()
            .Value;

        var passwordOptions = provider
            .GetRequiredService<
                IOptions<PasswordResetTokenProviderOptions>>()
            .Value;

        Assert.Equal(
            TimeSpan.FromHours(24),
            emailOptions.TokenLifespan);

        Assert.Equal(
            TimeSpan.FromMinutes(30),
            passwordOptions.TokenLifespan);
    }

    [Fact]
    public async Task Identity_ShouldUseClassHubTokenProviders()
    {
        await using var provider = CreateProvider();

        var options = provider
            .GetRequiredService<IOptions<IdentityOptions>>()
            .Value;

        Assert.Equal(
            EmailConfirmationTokenProvider.ProviderName,
            options.Tokens.EmailConfirmationTokenProvider);

        Assert.Equal(
            PasswordResetTokenProvider.ProviderName,
            options.Tokens.PasswordResetTokenProvider);
    }

    [Fact]
    public async Task CustomSettings_ShouldApplyIndependentTokenLifetimes()
    {
        await using var provider = CreateProvider(
            emailHours: 48,
            passwordMinutes: 15);

        var emailOptions = provider
            .GetRequiredService<
                IOptions<EmailConfirmationTokenProviderOptions>>()
            .Value;

        var passwordOptions = provider
            .GetRequiredService<
                IOptions<PasswordResetTokenProviderOptions>>()
            .Value;

        Assert.Equal(
            TimeSpan.FromHours(48),
            emailOptions.TokenLifespan);

        Assert.Equal(
            TimeSpan.FromMinutes(15),
            passwordOptions.TokenLifespan);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(169)]
    public async Task InvalidEmailLifetime_ShouldFailValidation(
        int emailHours)
    {
        await using var provider = CreateProvider(
            emailHours: emailHours);

        Assert.Throws<OptionsValidationException>(() =>
        {
            _ = provider
                .GetRequiredService<IOptions<IdentityTokenSettings>>()
                .Value;
        });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1441)]
    public async Task InvalidPasswordLifetime_ShouldFailValidation(
        int passwordMinutes)
    {
        await using var provider = CreateProvider(
            passwordMinutes: passwordMinutes);

        Assert.Throws<OptionsValidationException>(() =>
        {
            _ = provider
                .GetRequiredService<IOptions<IdentityTokenSettings>>()
                .Value;
        });
    }

    [Fact]
    public async Task ValidEmailToken_ShouldConfirmEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(
                user);

        var activationService =
            new AccountActivationService(userManager);

        var result =
            await activationService.ConfirmEmailAsync(
                user.Id,
                token);

        Assert.True(result.Succeeded);
        Assert.True(user.EmailConfirmed);
    }

    [Fact]
    public async Task ExpiredEmailToken_ShouldNotConfirmEmail()
    {
        await using var provider = CreateProvider(
            expireEmailTokens: true);

        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(
                user);

        var activationService =
            new AccountActivationService(userManager);

        var result =
            await activationService.ConfirmEmailAsync(
                user.Id,
                token);

        Assert.False(result.Succeeded);
        Assert.False(user.EmailConfirmed);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task ExpiredEmailToken_ShouldPreventInitialPasswordCreation()
    {
        await using var provider = CreateProvider(
            expireEmailTokens: true);

        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: true);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(
                user);

        var activationService =
            new AccountActivationService(userManager);

        var result =
            await activationService.SetPasswordAsync(
                user.Id,
                token,
                ValidPassword);

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task ValidPasswordResetToken_ShouldAllowPasswordCreation()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: true);

        var token =
            await userManager.GeneratePasswordResetTokenAsync(user);

        var result = await userManager.ResetPasswordAsync(
            user,
            token,
            ValidPassword);

        Assert.True(result.Succeeded);

        Assert.True(
            await userManager.CheckPasswordAsync(
                user,
                ValidPassword));
    }

    [Fact]
    public async Task ExpiredPasswordResetToken_ShouldPreventPasswordCreation()
    {
        await using var provider = CreateProvider(
            expirePasswordTokens: true);

        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: true);

        var token =
            await userManager.GeneratePasswordResetTokenAsync(user);

        var result = await userManager.ResetPasswordAsync(
            user,
            token,
            ValidPassword);

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task ExpiredEmailToken_ShouldNotAffectPasswordResetToken()
    {
        await using var provider = CreateProvider(
            expireEmailTokens: true);

        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: true);

        var emailToken =
            await userManager.GenerateEmailConfirmationTokenAsync(
                user);

        var passwordToken =
            await userManager.GeneratePasswordResetTokenAsync(
                user);

        var activationService =
            new AccountActivationService(userManager);

        var emailResult =
            await activationService.SetPasswordAsync(
                user.Id,
                emailToken,
                ValidPassword);

        Assert.False(emailResult.Succeeded);

        var passwordResult =
            await userManager.ResetPasswordAsync(
                user,
                passwordToken,
                ValidPassword);

        Assert.True(passwordResult.Succeeded);
    }

    [Fact]
    public async Task ExpiredPasswordToken_ShouldNotAffectEmailConfirmation()
    {
        await using var provider = CreateProvider(
            expirePasswordTokens: true);

        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var emailToken =
            await userManager.GenerateEmailConfirmationTokenAsync(
                user);

        var passwordToken =
            await userManager.GeneratePasswordResetTokenAsync(
                user);

        var passwordResult =
            await userManager.ResetPasswordAsync(
                user,
                passwordToken,
                ValidPassword);

        Assert.False(passwordResult.Succeeded);

        var activationService =
            new AccountActivationService(userManager);

        var confirmationResult =
            await activationService.ConfirmEmailAsync(
                user.Id,
                emailToken);

        Assert.True(confirmationResult.Succeeded);
        Assert.True(user.EmailConfirmed);
    }

    [Fact]
    public async Task EmailConfirmationToken_ShouldNotResetPassword()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: true);

        var token =
            await userManager.GenerateEmailConfirmationTokenAsync(
                user);

        var result = await userManager.ResetPasswordAsync(
            user,
            token,
            ValidPassword);

        Assert.False(result.Succeeded);
        Assert.False(await userManager.HasPasswordAsync(user));
    }

    [Fact]
    public async Task PasswordResetToken_ShouldNotConfirmEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var user = await CreateUserAsync(userManager);

        var token =
            await userManager.GeneratePasswordResetTokenAsync(
                user);

        var result = await userManager.ConfirmEmailAsync(
            user,
            token);

        Assert.False(result.Succeeded);
        Assert.False(user.EmailConfirmed);
    }

    private ServiceProvider CreateProvider(
        int? emailHours = null,
        int? passwordMinutes = null,
        bool expireEmailTokens = false,
        bool expirePasswordTokens = false)
    {
        var settings = new Dictionary<string, string?>();

        if (emailHours.HasValue)
        {
            settings[
                "IdentityTokenSettings:EmailConfirmationHours"]
                = emailHours.Value.ToString();
        }

        if (passwordMinutes.HasValue)
        {
            settings[
                "IdentityTokenSettings:PasswordResetMinutes"]
                = passwordMinutes.Value.ToString();
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        var services = new ServiceCollection();

        services.AddLogging();
        services.AddDataProtection();
        services.AddAuthentication();

        services.AddDbContext<ClassHubDbContext>(
            options => options.UseNpgsql(
                fixture.ConnectionString));

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Stores.SchemaVersion =
                IdentitySchemaVersions.Version3;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ClassHubDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders()
        .AddClassHubTokenProviders(configuration);

        // Exclusivamente para testes de expiração.
        // Simula um token cujo prazo já terminou.
        if (expireEmailTokens)
        {
            services.PostConfigure<
                EmailConfirmationTokenProviderOptions>(
                options =>
                {
                    options.TokenLifespan =
                        TimeSpan.FromMinutes(-1);
                });
        }

        if (expirePasswordTokens)
        {
            services.PostConfigure<
                PasswordResetTokenProviderOptions>(
                options =>
                {
                    options.TokenLifespan =
                        TimeSpan.FromMinutes(-1);
                });
        }

        return services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
    }

    private static async Task<UserManager<ApplicationUser>>
        ResetUsersAsync(AsyncServiceScope scope)
    {
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var user in await userManager.Users.ToListAsync())
        {
            Assert.True(
                (await userManager.DeleteAsync(user)).Succeeded);
        }

        return userManager;
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        bool emailConfirmed = false)
    {
        var user = new ApplicationUser
        {
            UserName = Email,
            Email = Email,
            EmailConfirmed = emailConfirmed
        };

        var result = await userManager.CreateAsync(user);

        Assert.True(result.Succeeded);

        return user;
    }
}