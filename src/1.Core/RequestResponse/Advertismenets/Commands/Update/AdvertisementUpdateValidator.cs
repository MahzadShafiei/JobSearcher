using FluentValidation;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Commands.Update;

public sealed class AdvertisementUpdateValidator : AbstractValidator<AdvertisementUpdateCommand>
{
    public AdvertisementUpdateValidator()
    {
    }
}