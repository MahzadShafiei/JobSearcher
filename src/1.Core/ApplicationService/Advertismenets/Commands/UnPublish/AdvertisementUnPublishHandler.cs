using JobSearcher.Core.Contracts.Advertismenets.Commands;
using JobSearcher.Core.Domain.Advertismenets.Entities;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.UnPublish;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;

namespace JobSearcher.Core.ApplicationService.Advertismenets.Commands.UnPublish;

public class AdvertisementUnPublishHandler : CommandHandler<AdvertisementUnPublishCommand>
{
    private readonly IAdvertisementCommandRepository _commandRepository;

    public AdvertisementUnPublishHandler(ZaminServices zaminServices, IAdvertisementCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(AdvertisementUnPublishCommand command)
    {
        Advertisement entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.UnPublish();        

        await _commandRepository.CommitAsync();

        return Ok();
    }
}