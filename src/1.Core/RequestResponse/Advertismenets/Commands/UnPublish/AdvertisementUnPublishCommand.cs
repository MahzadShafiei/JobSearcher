using Zamin.Core.RequestResponse.Commands;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Commands.UnPublish;

public sealed class AdvertisementUnPublishCommand : ICommand
{
    public int Id { get; set; }
}