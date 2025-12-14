using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using JobSearcher.Core.Contracts.Advertismenets.Commands;
using JobSearcher.Core.Domain.Advertismenets.Entities;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Delete;

namespace JobSearcher.Core.ApplicationService.Advertismenets.Commands.Delete;

public class AdvertisementDeleteHandler : CommandHandler<AdvertisementDeleteCommand>
{
    private readonly IAdvertisementCommandRepository _commandRepository;

    public AdvertisementDeleteHandler(ZaminServices zaminServices, IAdvertisementCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(AdvertisementDeleteCommand command)
    {
        Advertisement entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Delete();

        _commandRepository.Delete(entity);

        await _commandRepository.CommitAsync();

        return Ok();
    }
}