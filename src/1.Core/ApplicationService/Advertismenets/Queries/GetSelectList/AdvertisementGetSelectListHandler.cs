using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using JobSearcher.Core.Contracts.Advertismenets.Queries;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetSelectList;

namespace JobSearcher.Core.ApplicationService.Advertismenets.Queries.GetSelectList;

public sealed class AdvertisementGetSelectListHandler : QueryHandler<AdvertisementGetSelectListQuery, List<AdvertisementSelectItemQr>>
{
    private readonly IAdvertisementQueryRepository _queryRepository;

    public AdvertisementGetSelectListHandler(ZaminServices zaminServices, IAdvertisementQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<AdvertisementSelectItemQr>>> Handle(AdvertisementGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}