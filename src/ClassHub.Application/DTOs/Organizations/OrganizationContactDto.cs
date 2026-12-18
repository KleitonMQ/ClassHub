using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.DTOs.Organizations;

public sealed record OrganizationContactDto(
    Guid Id,
    OrganizationContactType ContactType,
    string Value,
    string? Label,
    string? ContactPerson,
    string? Department,
    bool IsPrimary);