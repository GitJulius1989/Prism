using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using NewsAgent.Application.UseCases;
using NewsAgent.Domain.Entities;
using NewsAgent.Domain.Enum;

namespace NewsAgent.Api.Endpoints;

public static class AnalyzeEndpoints
{
    public static IEndpointRouteBuilder MapAnalyzeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/analyze/url", async (AnalyzeUrlRequest req, AnalyzeUrlHandler handler, CancellationToken ct) =>
        {
            if (!Uri.IsWellFormedUriString(req.Url, UriKind.Absolute))
                return Results.BadRequest(new { error = "URL inválida" });

            var a = await handler.HandleAsync(req.Url, req.Scope, req.Window, ct);
            return Results.Ok(AnalysisResult.FromEntity(a));
        })
        .WithName("AnalyzeUrl")
        .Produces<AnalysisResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}

public sealed record AnalyzeUrlRequest(string Url, string Scope, string Window);

public sealed record AnalysisItemDto(string Classification, string Domain, DateTime? PublishedAt,
                                    string Quote, double Similarity, double Freshness, double DomainWeight, string Url);

public sealed record AnalysisResult(Guid Id, int Score, string? Conclusion, string? Summary10_20s, object Tally, List<AnalysisItemDto> Items)
{
    public static AnalysisResult FromEntity(Analysis a)
    {
        var tally = new
        {
            confirm = a.Items.Count(i => i.Classification == Classification.Confirm),
            contradict = a.Items.Count(i => i.Classification == Classification.Contradict),
            context = a.Items.Count(i => i.Classification == Classification.Context),
        };
        return new AnalysisResult(
            a.Id, a.Score, a.Conclusion, a.Summary1020s, tally,
            a.Items.Select(i => new AnalysisItemDto(
                i.Classification.ToString().ToLower(), i.Domain, i.PublishedAtUtc, i.Quote, i.Similarity, i.Freshness, i.DomainWeight, i.Url)).ToList()
        );
    }
}
