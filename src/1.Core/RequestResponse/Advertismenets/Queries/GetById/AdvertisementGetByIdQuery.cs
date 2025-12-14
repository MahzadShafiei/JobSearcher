using Zamin.Core.RequestResponse.Queries;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetById;

public sealed class AdvertisementGetByIdQuery : IQuery<AdvertisementQr?>
{
    public int Id { get; set; }
}