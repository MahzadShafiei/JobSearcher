using AutoMapper;
using JobSearcher.Core.Domain.Advertismenets.Parameters;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Update;

namespace JobSearcher.Core.ApplicationService.Advertismenets.Commands.Update
{
    public class UpdateAdvertisementProfile:Profile
    {
        public UpdateAdvertisementProfile()
        {
            CreateMap<AdvertisementUpdateCommand, AdvertisementUpdateParameter>().ReverseMap();
        }
    }
}
