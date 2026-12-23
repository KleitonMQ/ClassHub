using ClassHub.Application;
using ClassHub.Components;
using ClassHub.Components.Account;
using ClassHub.Infrastructure;
using ClassHub.Infrastructure.Identity;
using ClassHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ClassHub.Infrastructure.Identity.Bootstrap;
using ClassHub.Infrastructure.Identity.Tokens;
using Microsoft.AspNetCore.DataProtection;


var builder = WebApplication.CreateBuilder(args);

// Proteção de dados utilizados pelo Identity,
// cookies, tokens de ativação e antiforgery.
var dataProtectionKeysPath =
    builder.Configuration["DataProtection:KeysPath"];

if (!string.IsNullOrWhiteSpace(dataProtectionKeysPath))
{
    if (!Path.IsPathFullyQualified(dataProtectionKeysPath))
    {
        throw new InvalidOperationException(
            "O diretório das chaves de Data Protection " +
            "deve possuir um caminho absoluto.");
    }

    var keysDirectory = Directory.CreateDirectory(
        dataProtectionKeysPath);

    builder.Services
        .AddDataProtection()
        .SetApplicationName("ClassHub")
        .PersistKeysToFileSystem(keysDirectory);
}

// Componentes Razor e Blazor.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<
    AuthenticationStateProvider,
    IdentityRevalidatingAuthenticationStateProvider>();

// Camadas da aplicação.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Configuração do banco de dados.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ClassHubDbContext>(options =>
    options.UseNpgsql(connectionString));

// Identity.
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.User.RequireUniqueEmail = true;

    options.SignIn.RequireConfirmedAccount = true;

    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);

    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ClassHubDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders()
    .AddClassHubTokenProviders(builder.Configuration);

// Cookies de autenticação.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "ClassHub.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/AccessDenied";
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
    .AddIdentityCookies();

var app = builder.Build();

// Executa o provisionamento inicial do PlatformAdmin.
await using (var scope = app.Services.CreateAsyncScope())
{
    var bootstrapper = scope.ServiceProvider
        .GetRequiredService<PlatformAdminBootstrapper>();

    await bootstrapper.RunAsync();
}
// Pipeline HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Valida os tokens antifalsificação dos formulários.
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Endpoints adicionais do Identity.
app.MapAdditionalIdentityEndpoints();

app.Run();
