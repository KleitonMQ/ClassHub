using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.DTOs.Organizations;

public sealed record OrganizationContactInputDto(
    OrganizationContactType ContactType,
    string Value,
    string? Label = null,
    string? ContactPerson = null,
    string? Department = null,
    bool IsPrimary = false);