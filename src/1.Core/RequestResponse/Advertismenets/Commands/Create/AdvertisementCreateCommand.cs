using Zamin.Core.RequestResponse.Commands;
using JobSearcher.Core.Domain.Advertismenets.Parameters;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Commands.Create;

public sealed class AdvertisementCreateCommand : ICommand<int>
{
    public Guid BusinessId { get; set; }

    public AdvertisementCreateParameter ToParameter() => new(BusinessId);
}