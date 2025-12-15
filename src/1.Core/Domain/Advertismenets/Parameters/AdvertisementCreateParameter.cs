namespace JobSearcher.Core.Domain.Advertismenets.Parameters;

public sealed record class AdvertisementCreateParameter(string Title, string Description, int Salary, int CityId, bool IsRemote);