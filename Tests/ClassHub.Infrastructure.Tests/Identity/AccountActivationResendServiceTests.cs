using System.Text;
using ClassHub.Infrastructure.Identity;
using ClassHub.Infrastructure.Identity.Activation;
using ClassHub.Infrastructure.Identity.Bootstrap;
using ClassHub.Infrastructure.Persistence;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Tests.Identity;

[Collection(PostgreSqlCollection.Name)]
public sealed class AccountActivationResendServiceTests(
    PostgreSqlFixture fixture)
{
    private const string Email =
        "resend-user@example.test";

    private const string BaseUrl =
        "https://classhub.example.test/";

    [Fact]
    public async Task Resend_WhenUserDoesNotExist_DoesNotSendEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var sender = new RecordingEmailSender();

        var service = CreateService(userManager, sender);

        await service.ResendAsync(Email);

        Assert.Empty(sender.ConfirmationMessages);
        Assert.Empty(sender.PasswordResetMessages);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Resend_WhenEmailIsMissing_DoesNotSendEmail(
        string? email)
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);
        var sender = new RecordingEmailSender();

        var service = CreateService(userManager, sender);

        await service.ResendAsync(email);

        Assert.Empty(sender.ConfirmationMessages);
        Assert.Empty(sender.PasswordResetMessages);
    }

    [Fact]
    public async Task Resend_WhenEmailIsNotConfirmed_SendsActivationLink()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: false);

        var sender = new RecordingEmailSender();
        var service = CreateService(userManager, sender);

        await service.ResendAsync(Email);

        var message = Assert.Single(
            sender.ConfirmationMessages);

        Assert.Empty(sender.PasswordResetMessages);
        Assert.Equal(Email, message.Email);

        var uri = new Uri(message.Link);

        Assert.Equal("https", uri.Scheme);
        Assert.Equal("classhub.example.test", uri.Host);
        Assert.Equal("/Account/Activate", uri.AbsolutePath);

        var query = QueryHelpers.ParseQuery(uri.Query);

        Assert.Equal(
            user.Id,
            query["userId"].ToString());

        var token = query["code"].ToString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        var activationService =
            new AccountActivationService(userManager);

        var confirmation =
            await activationService.ConfirmEmailAsync(
                user.Id,
                token);

        Assert.True(confirmation.Succeeded);
        Assert.True(user.EmailConfirmed);
    }

    [Fact]
    public async Task Resend_WhenEmailIsConfirmedWithoutPassword_SendsPasswordLink()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: true);

        var sender = new RecordingEmailSender();
        var service = CreateService(userManager, sender);

        await service.ResendAsync(Email);

        Assert.Empty(sender.ConfirmationMessages);

        var message = Assert.Single(
            sender.PasswordResetMessages);

        Assert.Equal(Email, message.Email);

        var uri = new Uri(message.Link);

        Assert.Equal("https", uri.Scheme);
        Assert.Equal("classhub.example.test", uri.Host);
        Assert.Equal("/Account/ResetPassword", uri.AbsolutePath);

        var query = QueryHelpers.ParseQuery(uri.Query);

        var encodedToken = query["code"].ToString();

        Assert.False(
            string.IsNullOrWhiteSpace(encodedToken));

        var token = Encoding.UTF8.GetString(
            WebEncoders.Base64UrlDecode(encodedToken));

        var result = await userManager.ResetPasswordAsync(
            user,
            token,
            "StrongPass123!");

        Assert.True(result.Succeeded);

        Assert.True(
            await userManager.HasPasswordAsync(user));

        Assert.True(
            await userManager.CheckPasswordAsync(
                user,
                "StrongPass123!"));
    }

    [Fact]
    public async Task Resend_WhenAccountAlreadyHasPassword_DoesNotSendEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: true);

        var passwordResult =
            await userManager.AddPasswordAsync(
                user,
                "StrongPass123!");

        Assert.True(passwordResult.Succeeded);

        var sender = new RecordingEmailSender();
        var service = CreateService(userManager, sender);

        await service.ResendAsync(Email);

        Assert.Empty(sender.ConfirmationMessages);
        Assert.Empty(sender.PasswordResetMessages);
    }

    [Fact]
    public async Task Resend_WhenEmailContainsSpaces_UsesStoredEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        await CreateUserAsync(
            userManager,
            emailConfirmed: false);

        var sender = new RecordingEmailSender();
        var service = CreateService(userManager, sender);

        await service.ResendAsync($"  {Email}  ");

        var message = Assert.Single(
            sender.ConfirmationMessages);

        Assert.Equal(Email, message.Email);
        Assert.Empty(sender.PasswordResetMessages);
    }

    [Fact]
    public async Task Resend_WhenPublicBaseUrlIsInvalid_ThrowsException()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        await CreateUserAsync(
            userManager,
            emailConfirmed: false);

        var sender = new RecordingEmailSender();

        var service = CreateService(
            userManager,
            sender,
            "invalid-url");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ResendAsync(Email));

        Assert.Empty(sender.ConfirmationMessages);
        Assert.Empty(sender.PasswordResetMessages);
    }

    [Fact]
    public async Task Resend_DoesNotChangeAccountState()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();

        var userManager = await ResetUsersAsync(scope);

        var user = await CreateUserAsync(
            userManager,
            emailConfirmed: false);

        var sender = new RecordingEmailSender();
        var service = CreateService(userManager, sender);

        await service.ResendAsync(Email);

        var storedUser = await userManager.Users
            .AsNoTracking()
            .SingleAsync(existing => existing.Id == user.Id);

        Assert.False(storedUser.EmailConfirmed);

        Assert.True(
            string.IsNullOrEmpty(storedUser.PasswordHash));

        Assert.Single(await userManager.Users.ToListAsync());
        Assert.Single(sender.ConfirmationMessages);
    }

    private ServiceProvider CreateProvider()
    {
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
        .AddDefaultTokenProviders();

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
        bool emailConfirmed)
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

    private static AccountActivationResendService CreateService(
        UserManager<ApplicationUser> userManager,
        RecordingEmailSender sender,
        string baseUrl = BaseUrl)
    {
        return new AccountActivationResendService(
            userManager,
            sender,
            Options.Create(
                new BootstrapAdminOptions
                {
                    Enabled = false,
                    PublicBaseUrl = baseUrl
                }));
    }

    private sealed class RecordingEmailSender
        : IEmailSender<ApplicationUser>
    {
        public List<(string Email, string Link)>
            ConfirmationMessages
        { get; } = [];

        public List<(string Email, string Link)>
            PasswordResetMessages
        { get; } = [];

        public Task SendConfirmationLinkAsync(
            ApplicationUser user,
            string email,
            string confirmationLink)
        {
            ConfirmationMessages.Add(
                (email, confirmationLink));

            return Task.CompletedTask;
        }

        public Task SendPasswordResetLinkAsync(
            ApplicationUser user,
            string email,
            string resetLink)
        {
            PasswordResetMessages.Add(
                (email, resetLink));

            return Task.CompletedTask;
        }

        public Task SendPasswordResetCodeAsync(
            ApplicationUser user,
            string email,
            string resetCode)
        {
            throw new NotSupportedException(
                "O reenvio de ativação não utiliza códigos de recuperação.");
        }
    }
}