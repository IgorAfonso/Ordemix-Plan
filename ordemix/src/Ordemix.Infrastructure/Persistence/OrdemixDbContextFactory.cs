using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Ordemix.Application.Common;

namespace Ordemix.Infrastructure.Persistence;

public sealed class OrdemixDbContextFactory : IDesignTimeDbContextFactory<OrdemixDbContext>
{
    public OrdemixDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<OrdemixDbContext>()
            .UseSqlite("Data Source=ordemix.design.db")
            .Options;
        return new OrdemixDbContext(options, new DesignTimeUser());
    }

    private sealed class DesignTimeUser : ICurrentUser
    {
        public Guid UserId => Guid.Empty;
        public Guid CompanyId => Guid.Empty;
    }
}
