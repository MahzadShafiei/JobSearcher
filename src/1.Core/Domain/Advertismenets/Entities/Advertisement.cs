using Zamin.Core.Domain.Entities;
using JobSearcher.Core.Domain.Advertismenets.Events;
using JobSearcher.Core.Domain.Advertismenets.Parameters;

namespace JobSearcher.Core.Domain.Advertismenets.Entities;

public sealed class Advertisement : AggregateRoot<int>
{
    #region Properties

    #endregion

    #region Constructors
    private Advertisement()
    {

    }
    public Advertisement(AdvertisementCreateParameter parameter)
    {
        BusinessId = parameter.BusinessId;
        AddEvent(new AdvertisementCreated(BusinessId.Value));
    }
    #endregion

    #region Commands
    public void Update(AdvertisementUpdateParameter parameter)
    {
        AddEvent(new AdvertisementUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new AdvertisementDeleted(BusinessId.Value));
    }
    #endregion
}