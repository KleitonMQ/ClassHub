using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.DTOs.Organizations;

public sealed record OrganizationDto(
    Guid Id,
    Guid TenantId,
    string Code,
    string Name,
    string? LegalName,
    string? Cnpj,
    OrganizationType Type,
    GovernmentLevel? GovernmentLevel,
    OrganizationStatus Status,
    string? Email,
    string? Website,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    IReadOnlyList<OrganizationAddressDto> Addresses,
    IReadOnlyList<OrganizationContactDto> Contacts);