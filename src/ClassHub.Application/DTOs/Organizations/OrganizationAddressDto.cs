using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.DTOs.Organizations;

public sealed record OrganizationAddressDto(
    Guid Id,
    Guid MunicipalityId,
    string MunicipalityName,
    string MunicipalityStateCode,
    OrganizationAddressType AddressType,
    string Street,
    string? Number,
    string? PostalCode,
    string? Complement,
    string? District,
    string? Label,
    bool IsPrimary);