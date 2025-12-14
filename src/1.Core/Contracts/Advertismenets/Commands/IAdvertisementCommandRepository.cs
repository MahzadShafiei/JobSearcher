using Zamin.Core.Contracts.Data.Commands;
using JobSearcher.Core.Domain.Advertismenets.Entities;

namespace JobSearcher.Core.Contracts.Advertismenets.Commands;

public interface IAdvertisementCommandRepository : ICommandRepository<Advertisement, int>
{
}