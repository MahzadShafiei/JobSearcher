using FluentValidation;

namespace JobSearcher.Core.RequestResponse.Advertismenets.Commands.Delete;

public sealed class AdvertisementDeleteValidator : AbstractValidator<AdvertisementDeleteCommand>
{
    public AdvertisementDeleteValidator()
    {
    }
}