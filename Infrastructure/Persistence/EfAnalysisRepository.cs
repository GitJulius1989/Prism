using Application.Abstractions;
using NewsAgent.Application.Abstractions;
using NewsAgent.Domain.Enum;
using NewsAgent.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class EfAnalysisRepository : IAnalysisRepository
    {
        private readonly NewsAgentDbContext _db;
        public EfAnalysisRepository(NewsAgentDbContext db) => _db = db;

        public async Task AddAsync(Analysis analysis, CancellationToken ct)
        {
            _db.Analyses.Add(analysis);
            await _db.SaveChangesAsync(ct);
        }
    }
}
