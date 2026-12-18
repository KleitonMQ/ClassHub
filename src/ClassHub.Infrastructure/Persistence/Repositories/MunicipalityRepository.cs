
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Domain.Entities.Administration;
using ClassHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ClassHub.Application.DTOs.Common;

namespace ClassHub.Infrastructure.Persistence.Repositories;

public sealed class MunicipalityRepository : IMunicipalityRepository
{
    private readonly ClassHubDbContext _context;

    public MunicipalityRepository(ClassHubDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByIbgeCodeAsync(
        string ibgeCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Municipalities
            .AnyAsync(
                x => x.IbgeCode == ibgeCode,
                cancellationToken);
    }

    public async Task<Municipality?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Municipalities
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<PagedResult<Municipality>> GetPagedAsync(
        string? name,
        string? stateCode,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Municipalities.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, $"%{name.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(stateCode))
        {
            var normalizedStateCode = stateCode.Trim().ToUpperInvariant();

            query = query.Where(x =>
                x.StateCode == normalizedStateCode);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Municipality>(
            items,
            page,
            pageSize,
            totalCount);
    }

    public async Task AddAsync(
        Municipality municipality,
        CancellationToken cancellationToken = default)
    {
        await _context.Municipalities.AddAsync(
            municipality,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Municipality municipality,
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
