using Zamin.Core.RequestResponse.Queries;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetById;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetPagedFilter;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetSelectList;

namespace JobSearcher.Core.Contracts.Advertismenets.Queries;

public interface IAdvertisementQueryRepository
{
    Task<AdvertisementQr?> ExecuteAsync(AdvertisementGetByIdQuery query);

    Task<List<AdvertisementSelectItemQr>> ExecuteAsync(AdvertisementGetSelectListQuery query);

    Task<PagedData<AdvertisementListItemQr>> ExecuteAsync(AdvertisementGetPagedFilterQuery query);
}