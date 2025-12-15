using Zamin.Core.Domain.Events;

namespace JobSearcher.Core.Domain.Advertismenets.Events;

public sealed record AdvertisementUnPublished(Guid BusinessId, int Id) : IDomainEvent;