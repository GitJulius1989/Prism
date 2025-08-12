using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NewsAgent.Domain.Enum;


namespace NewsAgent.Application.Abstractions
{
    public interface IAnalysisRepository
    {
        Task AddAsync(Analysis analysis, CancellationToken ct);
    }
}
