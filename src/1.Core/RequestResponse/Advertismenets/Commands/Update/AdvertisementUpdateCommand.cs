using Zamin.Core.RequestResponse.Commands;
using JobSearcher.Core.Domain.Advertismenets.Parameters;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Commands.Update;

public sealed class AdvertisementUpdateCommand : ICommand
{
    public int Id { get; set; }

    public AdvertisementUpdateParameter ToParameter() => new();
}