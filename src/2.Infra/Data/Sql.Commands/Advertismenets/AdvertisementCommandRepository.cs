using Zamin.Infra.Data.Sql.Commands;
using JobSearcher.Core.Contracts.Advertismenets.Commands;
using JobSearcher.Core.Domain.Advertismenets.Entities;
using JobSearcher.Infra.Data.Sql.Commands.Common;

namespace JobSearcher.Infra.Data.Sql.Commands.Advertismenets;

public sealed class AdvertisementCommandRepository
    : BaseCommandRepository<Advertisement, JobSearcherCommandDbContext, int>, IAdvertisementCommandRepository
{
    public AdvertisementCommandRepository(JobSearcherCommandDbContext dbContext) : base(dbContext)
    {
    }
}