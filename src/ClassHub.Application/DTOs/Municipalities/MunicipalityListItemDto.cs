namespace ClassHub.Application.DTOs.Municipalities;

public sealed record MunicipalityListItemDto(
    Guid Id,
    string IbgeCode,
    string Name,
    string StateCode,
    bool IsActive);