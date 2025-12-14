using Microsoft.EntityFrameworkCore;
using Zamin.Infra.Data.Sql.Queries;

namespace JobSearcher.Infra.Data.Sql.Queries.Common;

public class JobSearcherQueryDbContext : BaseQueryDbContext
{
    public JobSearcherQueryDbContext(DbContextOptions<JobSearcherQueryDbContext> options) : base(options)
    {
    }
}