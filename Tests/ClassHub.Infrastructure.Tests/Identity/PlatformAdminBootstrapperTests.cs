using ClassHub.Infrastructure.Identity;
using ClassHub.Infrastructure.Identity.Bootstrap;
using ClassHub.Infrastructure.Identity.Email;
using ClassHub.Infrastructure.Identity.Roles;
using ClassHub.Infrastructure.Persistence;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ClassHub.Infrastructure.Tests.Identity;

[Collection(PostgreSqlCollection.Name)]
public sealed class PlatformAdminBootstrapperTests(PostgreSqlFixture fixture)
{
    private const string AdminEmail = "first-admin@example.test";
    private const string BaseUrl = "https://classhub.example.test/";

    [Fact]
    public async Task RunAsync_WhenDisabled_DoesNotCreateRoleUserOrSendEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var (userManager, roleManager, sender) = await ResetIdentityAsync(scope);
        var bootstrapper = CreateBootstrapper(userManager, roleManager, sender, enabled: false);

        await bootstrapper.RunAsync();

        Assert.Empty(await userManager.Users.ToListAsync());
        Assert.False(await roleManager.RoleExistsAsync(ClassHubRoles.PlatformAdmin));
        Assert.Empty(sender.Messages);
    }

    [Fact]
    public async Task RunAsync_WhenDatabaseHasNoUsers_CreatesFirstAdminAndSendsActivationLink()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var (userManager, roleManager, sender) = await ResetIdentityAsync(scope);
        var bootstrapper = CreateBootstrapper(userManager, roleManager, sender);

        await bootstrapper.RunAsync();

        var admin = Assert.Single(await userManager.GetUsersInRoleAsync(ClassHubRoles.PlatformAdmin));
        Assert.Equal(AdminEmail, admin.Email);
        Assert.False(admin.EmailConfirmed);
        Assert.False(await userManager.HasPasswordAsync(admin));
        Assert.True(await roleManager.RoleExistsAsync(ClassHubRoles.PlatformAdmin));

        var message = Assert.Single(sender.Messages);
        Assert.Equal(AdminEmail, message.Email);
        var uri = new Uri(message.Link);
        Assert.Equal("https", uri.Scheme);
        Assert.Equal("classhub.example.test", uri.Host);
        Assert.Equal("/Account/Activate", uri.AbsolutePath);
        Assert.Equal(admin.Id, Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(uri.Query)["userId"]);
        Assert.False(string.IsNullOrWhiteSpace(Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(uri.Query)["code"]));
    }

    [Fact]
    public async Task RunAsync_WhenAdminIsPending_ResendsActivationWithoutCreatingAnotherUser()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var (userManager, roleManager, sender) = await ResetIdentityAsync(scope);
        await roleManager.CreateAsync(new IdentityRole(ClassHubRoles.PlatformAdmin));
        var admin = new ApplicationUser { UserName = AdminEmail, Email = AdminEmail };
        Assert.True((await userManager.CreateAsync(admin)).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(admin, ClassHubRoles.PlatformAdmin)).Succeeded);

        await CreateBootstrapper(userManager, roleManager, sender).RunAsync();

        Assert.Single(await userManager.Users.ToListAsync());
        Assert.Single(sender.Messages);
        Assert.Contains("/Account/Activate", sender.Messages[0].Link);
    }

    [Fact]
    public async Task RunAsync_WhenAdminIsConfirmed_DoesNotSendAnotherEmail()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var (userManager, roleManager, sender) = await ResetIdentityAsync(scope);
        await roleManager.CreateAsync(new IdentityRole(ClassHubRoles.PlatformAdmin));
        var admin = new ApplicationUser
        {
            UserName = AdminEmail,
            Email = AdminEmail,
            EmailConfirmed = true
        };
        Assert.True((await userManager.CreateAsync(admin)).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(admin, ClassHubRoles.PlatformAdmin)).Succeeded);

        await CreateBootstrapper(userManager, roleManager, sender).RunAsync();

        Assert.Single(await userManager.Users.ToListAsync());
        Assert.Empty(sender.Messages);
    }

    [Fact]
    public async Task RunAsync_WhenAnyOtherUserExists_DoesNotProvisionPlatformAdmin()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var (userManager, roleManager, sender) = await ResetIdentityAsync(scope);
        var existing = new ApplicationUser
        {
            UserName = "existing-user@example.test",
            Email = "existing-user@example.test"
        };
        Assert.True((await userManager.CreateAsync(existing)).Succeeded);

        await CreateBootstrapper(userManager, roleManager, sender).RunAsync();

        Assert.Single(await userManager.Users.ToListAsync());
        Assert.False(await roleManager.RoleExistsAsync(ClassHubRoles.PlatformAdmin));
        Assert.Empty(sender.Messages);
    }

    [Fact]
    public async Task RunAsync_WhenActivationEmailFails_LeavesPendingAdminForRetry()
    {
        await using var provider = CreateProvider();
        await using var scope = provider.CreateAsyncScope();
        var (userManager, roleManager, sender) = await ResetIdentityAsync(scope);
        sender.Failure = new InvalidOperationException("Email provider unavailable.");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateBootstrapper(userManager, roleManager, sender).RunAsync());

        var admin = Assert.Single(await userManager.GetUsersInRoleAsync(ClassHubRoles.PlatformAdmin));
        Assert.False(admin.EmailConfirmed);
        Assert.False(await userManager.HasPasswordAsync(admin));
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
        services.AddScoped<RecordingEmailSender>();
        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
    }

    private static async Task<(UserManager<ApplicationUser>, RoleManager<IdentityRole>, RecordingEmailSender)>
        ResetIdentityAsync(AsyncServiceScope scope)
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var user in await userManager.Users.ToListAsync())
            Assert.True((await userManager.DeleteAsync(user)).Succeeded);
        foreach (var role in await roleManager.Roles.ToListAsync())
            Assert.True((await roleManager.DeleteAsync(role)).Succeeded);
        return (userManager, roleManager, new RecordingEmailSender());
    }

    private static PlatformAdminBootstrapper CreateBootstrapper(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        RecordingEmailSender sender,
        bool enabled = true) => new(userManager, roleManager, sender,
            Options.Create(new BootstrapAdminOptions
            {
                Enabled = enabled,
                Email = AdminEmail,
                PublicBaseUrl = BaseUrl
            }));

    private sealed class RecordingEmailSender : IEmailSender<ApplicationUser>
    {
        public List<(string Email, string Link)> Messages { get; } = [];
        public Exception? Failure { get; set; }

        public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)
        {
            Messages.Add((email, confirmationLink));
            return Failure is null ? Task.CompletedTask : Task.FromException(Failure);
        }

        public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
            Task.CompletedTask;

        public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode) =>
            Task.CompletedTask;
    }
}
