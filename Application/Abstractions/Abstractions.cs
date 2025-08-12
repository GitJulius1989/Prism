using NewsAgent.Domain.Entities;

namespace NewsAgent.Application.Abstractions;

public record SearchQuery(string Text, string Scope, string Window);

public interface INewsSearchProvider
{
    Task<IReadOnlyList<(string Url, string Domain, DateTime? PublishedAtUtc)>> SearchAsync(
        SearchQuery q, CancellationToken ct);
}

public interface IArticleFetcher
{
    Task<(string Title, string Text, DateTime? PublishedAtUtc, string Domain)> FetchAsync(
        Uri url, CancellationToken ct);
}

public interface IClaimExtractor
{
    Task<IReadOnlyList<string>> ExtractFactsAsync(string text, CancellationToken ct);
}

public interface IComparerAgent
{
    Task<(IReadOnlyList<(string Url, string Domain, DateTime? Published, string Quote, string Label, double Sim, double Fresh, double DomainW)> Items,
          int Score,
          string Summary1020s,
          string Conclusion)> CompareAndScoreAsync(
        (string Title, string Text, DateTime? Published, string Domain) main,
        IReadOnlyList<(string Title, string Text, DateTime? Published, string Domain)> related,
        CancellationToken ct);
}
