using ClassHub.Domain.Entities.Administration;
using ClassHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Persistence;

public class ClassHubDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public ClassHubDbContext(
        DbContextOptions<ClassHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Municipality> Municipalities => Set<Municipality>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationAddress> OrganizationAddresses => Set<OrganizationAddress>();
    public DbSet<OrganizationContact> OrganizationContacts => Set<OrganizationContact>();
    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasSequence<long>("OrganizationCodeSequence")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ClassHubDbContext).Assembly);
    }
}
