using NewsAgent.Application.Abstractions;

public sealed class StubClaimExtractor : IClaimExtractor
{
    public Task<IReadOnlyList<string>> ExtractFactsAsync(string text, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<string>>(new List<string>()); // pronto lo cambiamos
}

public sealed class StubComparerAgent : IComparerAgent
{
    public Task<(IReadOnlyList<(string Url, string Domain, DateTime? Published, string Quote, string Label, double Sim, double Fresh, double DomainW)> Items, int Score, string Summary1020s, string Conclusion)>
        CompareAndScoreAsync((string Title, string Text, DateTime? Published, string Domain) main,
            IReadOnlyList<(string Title, string Text, DateTime? Published, string Domain)> related, CancellationToken ct)
    {
        var items = related.Take(3).Select(r => (
            Url: $"https://{r.Domain}/...",
            Domain: r.Domain,
            Published: r.Published,
            Quote: "Fragmento relevante encontrado.",
            Label: "confirm",
            Sim: .85, Fresh: .9, DomainW: 1.0
        )).ToList();

        return Task.FromResult(((IReadOnlyList<(string, string, DateTime?, string, string, double, double, double)>)items,
            Score: 78,
            Summary1020s: "Hecho principal corroborado por varias fuentes; sin contradicciones claras.",
            Conclusion: "Conclusión preliminar: la noticia parece corroborada en el periodo indicado."));
    }
}
