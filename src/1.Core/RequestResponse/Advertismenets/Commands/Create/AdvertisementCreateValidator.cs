using FluentValidation;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Commands.Create;

public sealed class AdvertisementCreateValidator : AbstractValidator<AdvertisementCreateCommand>
{
    public AdvertisementCreateValidator()
    {
    }
}