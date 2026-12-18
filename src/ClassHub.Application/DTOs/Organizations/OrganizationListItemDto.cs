using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.DTOs.Organizations;

public sealed record OrganizationListItemDto(
    Guid Id,
    string Code,
    string Name,
    string? Cnpj,
    OrganizationType Type,
    GovernmentLevel? GovernmentLevel,
    OrganizationStatus Status);