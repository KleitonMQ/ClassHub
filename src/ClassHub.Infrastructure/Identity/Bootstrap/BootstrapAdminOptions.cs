namespace ClassHub.Infrastructure.Identity.Bootstrap;

public sealed class BootstrapAdminOptions
{
    public const string SectionName = "BootstrapAdmin";

    public bool Enabled { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PublicBaseUrl { get; set; } = string.Empty;
}