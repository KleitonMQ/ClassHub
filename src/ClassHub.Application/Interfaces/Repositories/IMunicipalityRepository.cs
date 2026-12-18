using ClassHub.Application.DTOs.Common;
using ClassHub.Domain.Entities.Administration;

namespace ClassHub.Application.Interfaces.Repositories;

public interface IMunicipalityRepository
{
    Task<bool> ExistsByIbgeCodeAsync(
        string ibgeCode,
        CancellationToken cancellationToken = default);

    Task<Municipality?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Municipality>> GetPagedAsync(
        string? name,
        string? stateCode,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Municipality municipality,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Municipality municipality,
        CancellationToken cancellationToken = default);
}