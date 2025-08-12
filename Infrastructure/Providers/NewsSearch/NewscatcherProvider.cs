using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using NewsAgent.Application.Abstractions;
using NewsAgent.Application.Options;

namespace NewsAgent.Infrastructure.Providers.NewsSearch;

public sealed class NewscatcherProvider : INewsSearchProvider
{
    private readonly HttpClient _http;
    private readonly NewscatcherOptions _cfg;

    public NewscatcherProvider(HttpClient http, IOptions<NewscatcherOptions> opt)
    {
        _http = http;
        _cfg = opt.Value;
        if (!string.IsNullOrWhiteSpace(_cfg.BaseUrl))
            _http.BaseAddress = new Uri(_cfg.BaseUrl);
    }

    private sealed record Article(string? title, string? link, string? rights, string? published_date);
    private sealed record ApiResponse(List<Article> articles);

    public async Task<IReadOnlyList<(string Url, string Domain, DateTime? PublishedAtUtc)>>
        SearchAsync(SearchQuery q, CancellationToken ct)
    {
        var url = $"/search?q=\"{Uri.EscapeDataString(q.Text)}\"&lang=es,en&countries=ES,PT,FR&from_rank=1&to_rank=100&sort_by=date";

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Add("x-api-key", _cfg.ApiKey);

        using var res = await _http.SendAsync(req, ct);
        res.EnsureSuccessStatusCode();

        var data = await res.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: ct)
                   ?? new ApiResponse(new());

        static string DomainOf(string u) =>
            Uri.TryCreate(u, UriKind.Absolute, out var parsed) ? parsed.Host : "unknown";

        static DateTime? ParseDate(string? s) =>
            DateTime.TryParse(s, out var dt) ? DateTime.SpecifyKind(dt, DateTimeKind.Utc) : null;

        return data.articles
            .Where(a => !string.IsNullOrWhiteSpace(a.link))
            .Select(a => (a.link!, DomainOf(a.link!), ParseDate(a.published_date)))
            .ToList();
    }
}
