namespace NewsAgent.Application.Options;

public sealed class SearchOptions { public int MaxRelated { get; init; } = 12; public int TimeoutSeconds { get; init; } = 5; }
public sealed class ScoringOptions { public double C { get; init; } = .40; public double K { get; init; } = .25; public double F { get; init; } = .15; public double S { get; init; } = .15; public double L { get; init; } = .05; public double DomainWeightMin { get; init; } = .6; public double DomainWeightMax { get; init; } = 1.2; }
public sealed class CacheTtlHours { public int day { get; init; } = 6; public int week { get; init; } = 24; public int month { get; init; } = 72; public int year { get; init; } = 168; public int all { get; init; } = 720; }
public sealed class NewscatcherOptions { public string BaseUrl { get; init; } = "https://api.newscatcherapi.com/v2"; public string ApiKey { get; init; } = ""; }


