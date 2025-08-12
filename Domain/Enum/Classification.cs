namespace NewsAgent.Domain.Enum;

public enum Classification { Confirm, Contradict, Context }

public class Analysis
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string InputType { get; set; } = default!; // "url" | "topic"
    public string UrlOrTopic { get; set; } = default!;
    public string Scope { get; set; } = default!;      // country|continent|world
    public string Window { get; set; } = default!;     // day|week|month|year|all
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public int Score { get; set; }
    public string? Summary1020s { get; set; }
    public string? Conclusion { get; set; }
    public List<AnalysisItem> Items { get; set; } = new();
}

public class AnalysisItem
{
    public int Id { get; set; }
    public Guid AnalysisId { get; set; }
    public string Url { get; set; } = default!;
    public string Domain { get; set; } = default!;
    public DateTime? PublishedAtUtc { get; set; }
    public Classification Classification { get; set; }
    public string Quote { get; set; } = default!;
    public double Similarity { get; set; }
    public double Freshness { get; set; }
    public double DomainWeight { get; set; }
}

public class DomainReputation
{
    public string Domain { get; set; } = default!;
    public double Weight { get; set; } = 1.0; // 0.6–1.2
    public DateTime? LastReviewedUtc { get; set; }
}
