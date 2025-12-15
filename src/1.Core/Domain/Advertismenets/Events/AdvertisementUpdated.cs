using Zamin.Core.Domain.Events;

namespace JobSearcher.Core.Domain.Advertismenets.Events;

public sealed record AdvertisementUpdated(int Id, Guid BusinessId, string Title, string Description, int Salary, int CityId, bool IsRemote) : IDomainEvent;