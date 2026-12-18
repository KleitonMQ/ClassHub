using ClassHub.Application.Interfaces.Services;
using ClassHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Services;

public sealed class OrganizationCodeGenerator : IOrganizationCodeGenerator
{
    private readonly ClassHubDbContext _context;

    public OrganizationCodeGenerator(ClassHubDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateNextCodeAsync(
        CancellationToken cancellationToken = default)
    {
        var number = await _context.Database
            .SqlQueryRaw<long>(
                """SELECT nextval('"OrganizationCodeSequence"') AS "Value" """)
            .SingleAsync(cancellationToken);

        return $"ORG{number:D6}";
    }
}