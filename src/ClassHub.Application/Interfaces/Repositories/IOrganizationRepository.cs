using ClassHub.Application.DTOs.Common;
using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.Interfaces.Repositories;

public interface IOrganizationRepository
{
    Task<bool> ExistsByCnpjAsync(
        Guid tenantId,
        string cnpj,
        CancellationToken cancellationToken = default);

    Task<Organization?> GetByIdAsync(
        Guid tenantId,
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Organization>> GetPagedAsync(
        Guid tenantId,
        string? name,
        string? cnpj,
        OrganizationType? type,
        OrganizationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Organization organization,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Organization organization,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCnpjForOtherOrganizationAsync(
        Guid tenantId,
        string cnpj,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}