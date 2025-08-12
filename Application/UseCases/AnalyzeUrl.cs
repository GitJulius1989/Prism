using Application.Abstractions;
using NewsAgent.Application.Abstractions;
using NewsAgent.Domain.Enum;

namespace NewsAgent.Application.UseCases
{ 
    public class AnalyzeUrlHandler(
        INewsSearchProvider search,
        IArticleFetcher fetcher,
        IClaimExtractor extractor,
        IComparerAgent comparer,
        IAnalysisRepository repo)   // <-- repo abstracto
    {
        public async Task<Analysis> HandleAsync(string url, string scope, string window, CancellationToken ct)
        {
            var main = await fetcher.FetchAsync(new Uri(url), ct);

            var relatedRefs = await search.SearchAsync(new SearchQuery(main.Title, scope, window), ct);
            var relatedTasks = relatedRefs.Take(12).Select(r => fetcher.FetchAsync(new Uri(r.Url), ct));
            var related = await Task.WhenAll(relatedTasks);

            var comp = await comparer.CompareAndScoreAsync(main, related, ct);

            var analysis = new Analysis
            {
                InputType = "url",
                UrlOrTopic = url,
                Scope = scope,
                Window = window,
                Score = comp.Score,
                Summary1020s = string.Join(" • ", comp.Summary1020s),
                Conclusion = comp.Conclusion,
                Items = comp.Items.Select(i => new AnalysisItem
                {
                    Url = i.Url,
                    Domain = i.Domain,
                    PublishedAtUtc = i.Published,
                    Classification = i.Label.ToLower() switch
                    {
                        "confirm" => Classification.Confirm,
                        "contradict" => Classification.Contradict,
                        _ => Classification.Context
                    },
                    Quote = i.Quote,
                    Similarity = i.Sim,
                    Freshness = i.Fresh,
                    DomainWeight = i.DomainW
                }).ToList()
            };

            await repo.AddAsync(analysis, ct);
            return analysis;
        }
    }

}