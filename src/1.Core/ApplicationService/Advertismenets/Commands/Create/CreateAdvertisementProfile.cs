using AutoMapper;
using JobSearcher.Core.Domain.Advertismenets.Parameters;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Create;

namespace JobSearcher.Core.ApplicationService.Advertismenets.Commands.Create
{
    public class CreateAdvertisementProfile:Profile
    {
        public CreateAdvertisementProfile()
        { 
            CreateMap<AdvertisementCreateCommand, AdvertisementCreateParameter>().ReverseMap();
        }
    }
}
