using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using JobSearcher.Core.Contracts.Advertismenets.Commands;
using JobSearcher.Core.Domain.Advertismenets.Entities;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Create;
using JobSearcher.Core.Domain.Advertismenets.Parameters;

namespace JobSearcher.Core.ApplicationService.Advertismenets.Commands.Create;

public class AdvertisementCreateHandler : CommandHandler<AdvertisementCreateCommand, int>
{
    private readonly IAdvertisementCommandRepository _commandRepository;

    public AdvertisementCreateHandler(ZaminServices zaminServices, IAdvertisementCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult<int>> Handle(AdvertisementCreateCommand command)
    {
        var parameter = _zaminServices.MapperFacade.Map<AdvertisementCreateCommand, AdvertisementCreateParameter>(command);
        Advertisement entity = new(parameter);

        await _commandRepository.InsertAsync(entity);

        await _commandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}