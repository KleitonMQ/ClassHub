using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.DTOs.Organizations;

public sealed record OrganizationAddressInputDto(
    Guid MunicipalityId,
    OrganizationAddressType AddressType,
    string Street,
    string? Number = null,
    string? PostalCode = null,
    string? Complement = null,
    string? District = null,
    string? Label = null,
    bool IsPrimary = false);