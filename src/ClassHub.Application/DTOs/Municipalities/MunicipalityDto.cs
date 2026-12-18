namespace ClassHub.Application.DTOs.Municipalities;

public sealed record MunicipalityDto(
    Guid Id,
    string IbgeCode,
    string Name,
    string StateCode,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);