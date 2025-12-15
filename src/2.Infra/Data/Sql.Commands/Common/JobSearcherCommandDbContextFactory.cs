using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace JobSearcher.Infra.Data.Sql.Commands.Common;

public class JobSearcherCommandDbContextFactory : IDesignTimeDbContextFactory<JobSearcherCommandDbContext>
{
    public JobSearcherCommandDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<JobSearcherCommandDbContext>();

        builder.UseSqlServer("Server =.; Database=JobSearcherDb;User Id = sa;Password=sa; MultipleActiveResultSets=true; Encrypt = false");

        return new JobSearcherCommandDbContext(builder.Options);
    }
}