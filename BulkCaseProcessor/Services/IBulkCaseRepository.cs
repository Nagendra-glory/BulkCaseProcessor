using System.Collections.Generic;
using System.Threading.Tasks;
using BulkCaseProcessor.Models;

namespace BulkCaseProcessor.Services
{
    public interface IBulkCaseRepository
    {
        Task<IReadOnlyList<BulkCaseRecord>> GetByBatchIdAsync(int batchId, bool onlyUnprocessed);
        Task MarkProcessedAsync(int bulkCaseId);
    }
}
