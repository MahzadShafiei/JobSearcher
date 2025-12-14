using Zamin.Core.Domain.Events;

namespace JobSearcher.Core.Domain.Advertismenets.Events;

public sealed record AdvertisementUpdated(Guid BusinessId) : IDomainEvent;