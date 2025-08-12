using Microsoft.EntityFrameworkCore;
using NewsAgent.Domain.Enum;

namespace NewsAgent.Infrastructure.Persistence;

public class NewsAgentDbContext(DbContextOptions<NewsAgentDbContext> options) : DbContext(options)
{
    public DbSet<Analysis> Analyses => Set<Analysis>();
    public DbSet<AnalysisItem> AnalysisItems => Set<AnalysisItem>();
    public DbSet<DomainReputation> Domains => Set<DomainReputation>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Analysis>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.InputType).HasMaxLength(16);
            e.Property(x => x.Scope).HasMaxLength(16);
            e.Property(x => x.Window).HasMaxLength(16);
            e.HasMany(x => x.Items).WithOne().HasForeignKey(x => x.AnalysisId);
            e.HasIndex(x => new { x.InputType, x.UrlOrTopic });
        });

        b.Entity<AnalysisItem>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.Domain).HasMaxLength(128);
            e.HasIndex(x => new { x.AnalysisId, x.Domain });
        });

        b.Entity<DomainReputation>(e => {
            e.HasKey(x => x.Domain);
            e.Property(x => x.Weight).HasPrecision(5, 2);
        });
    }
}
