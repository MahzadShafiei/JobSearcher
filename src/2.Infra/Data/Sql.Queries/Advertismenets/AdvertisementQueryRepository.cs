using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;
using JobSearcher.Core.Contracts.Advertismenets.Queries;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetById;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetPagedFilter;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetSelectList;
using JobSearcher.Infra.Data.Sql.Queries.Common;
using JobSearcher.Infra.Data.Sql.Queries.Advertismenets.Entities;

namespace JobSearcher.Infra.Data.Sql.Queries.Advertismenets;

public class AdvertisementQueryRepository : BaseQueryRepository<JobSearcherCommandDbContextQueryDbContext>, IAdvertisementQueryRepository
{
    public AdvertisementQueryRepository(JobSearcherCommandDbContextQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<AdvertisementQr?> ExecuteAsync(AdvertisementGetByIdQuery query)
    {
        return await _dbContext.Set<Advertisement>()
            .Where(Advertisement => Advertisement.Id == query.Id)
            .Select(Advertisement => (AdvertisementQr)Advertisement)
            .FirstOrDefaultAsync();
    }

    public async Task<List<AdvertisementSelectItemQr>> ExecuteAsync(AdvertisementGetSelectListQuery query)
    {
        return await _dbContext.Set<Advertisement>().Select(Advertisement => (AdvertisementSelectItemQr)Advertisement).ToListAsync();
    }

    public async Task<PagedData<AdvertisementListItemQr>> ExecuteAsync(AdvertisementGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<Advertisement>().AsQueryable();

        return await filter.ToPagedData(query, Advertisement => (AdvertisementListItemQr)Advertisement);
    }
}