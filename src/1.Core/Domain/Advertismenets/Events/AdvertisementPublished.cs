using Zamin.Core.Domain.Events;

namespace JobSearcher.Core.Domain.Advertismenets.Events;

public sealed record AdvertisementPublished(Guid BusinessId, int Id, DateTime publishDate) : IDomainEvent;
