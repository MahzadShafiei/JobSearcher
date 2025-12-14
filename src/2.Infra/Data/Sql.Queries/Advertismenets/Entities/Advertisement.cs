using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetById;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetPagedFilter;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetSelectList;

namespace JobSearcher.Infra.Data.Sql.Queries.Advertismenets.Entities;

public sealed class Advertisement
{
    public int Id { get; set; }
    public Guid BusinessId { get; set; }


    public static explicit operator AdvertisementQr(Advertisement entity) => new()
    {
        Id = entity.Id
    };

    public static explicit operator AdvertisementSelectItemQr(Advertisement entity) => new()
    {
        Id = entity.Id
    };

    public static explicit operator AdvertisementListItemQr(Advertisement entity) => new()
    {
        Id = entity.Id
    };
}
