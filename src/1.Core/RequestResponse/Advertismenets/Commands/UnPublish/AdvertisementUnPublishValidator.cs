using FluentValidation;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Commands.UnPublish;

public sealed class AdvertisementUnPublishValidator : AbstractValidator<AdvertisementUnPublishCommand>
{
    public AdvertisementUnPublishValidator()
    {
    }
}