
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using ClassHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ClassHub.Application.DTOs.Common;

namespace ClassHub.Infrastructure.Persistence.Repositories;

public sealed class OrganizationRepository : IOrganizationRepository
{
    private readonly ClassHubDbContext _context;

    public OrganizationRepository(ClassHubDbContext context)
    {
        _context = context;
    }

    // Verificações de existência e unicidade.

    public async Task<bool> ExistsByCodeAsync(
        Guid tenantId,
        string code,
        CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .AnyAsync(
                x => x.TenantId == tenantId && x.Code == code,
                cancellationToken);
    }

    public async Task<bool> ExistsByCnpjAsync(
        Guid tenantId,
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .AnyAsync(
                x => x.TenantId == tenantId && x.Cnpj == cnpj,
                cancellationToken);
    }

    // Consultas individuais.
    public async Task<Organization?> GetByIdAsync(
        Guid tenantId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Include(x => x.Addresses)
                .ThenInclude(x => x.Municipality)
            .Include(x => x.Contacts)
            .FirstOrDefaultAsync(
                x => x.Id == id && x.TenantId == tenantId,
                cancellationToken);
    }

    public async Task<Organization?> GetByCodeAsync(
        Guid tenantId,
        string code,
        CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.Code == code,
                cancellationToken);
    }

    public async Task<Organization?> GetByCnpjAsync(
        Guid tenantId,
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.Cnpj == cnpj,
                cancellationToken);
    }

    // Persistência.

    public async Task AddAsync(
        Organization organization,
        CancellationToken cancellationToken = default)
    {
        await _context.Organizations.AddAsync(
            organization,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Organization organization,
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<Organization>> GetPagedAsync(
        Guid tenantId,
        string? name,
        string? cnpj,
        OrganizationType? type,
        OrganizationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Organizations
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, $"%{name.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(cnpj))
        {
            var normalizedCnpj = cnpj.Trim();

            query = query.Where(x =>
                x.Cnpj == normalizedCnpj);
        }

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Organization>(
            items,
            page,
            pageSize,
            totalCount);
    }


    public async Task<bool> ExistsByCnpjForOtherOrganizationAsync(
        Guid tenantId,
        string cnpj,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.Cnpj == cnpj &&
                     x.Id != organizationId,
                cancellationToken);
    }
}
