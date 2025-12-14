using Zamin.Infra.Data.Sql.Commands;
using JobSearcher.Core.Contracts.Advertismenets.Commands;
using JobSearcher.Core.Domain.Advertismenets.Entities;
using JobSearcher.Infra.Data.Sql.Commands.Common;

namespace JobSearcher.Infra.Data.Sql.Commands.Advertismenets;

public sealed class AdvertisementCommandRepository
    : BaseCommandRepository<Advertisement, JobSearcherCommandDbContextCommandDbContext, int>, IAdvertisementCommandRepository
{
    public AdvertisementCommandRepository(JobSearcherCommandDbContextCommandDbContext dbContext) : base(dbContext)
    {
    }
}