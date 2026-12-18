namespace ClassHub.Application.Interfaces.Services;

public interface IOrganizationCodeGenerator
{
    Task<string> GenerateNextCodeAsync(
        CancellationToken cancellationToken = default);
}