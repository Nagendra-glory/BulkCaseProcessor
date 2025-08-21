using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BulkCaseProcessor.Data;
using BulkCaseProcessor.Models;
using Microsoft.EntityFrameworkCore;

namespace BulkCaseProcessor.Services
{
    public sealed class EfBulkCaseRepository : IBulkCaseRepository
    {
        private readonly BulkCaseDbContext _db;

        public EfBulkCaseRepository(BulkCaseDbContext db) => _db = db;

        public async Task<IReadOnlyList<BulkCaseRecord>> GetByBatchIdAsync(int batchId, bool onlyUnprocessed)
        {
            var query = _db.BulkCases.AsNoTracking().Where(b => b.BatchId == batchId);
            if (onlyUnprocessed)
                query = query.Where(b => !b.IsProcessed);

            return await query.ToListAsync();
        }

        public async Task MarkProcessedAsync(int bulkCaseId)
        {
            var entity = await _db.BulkCases.FirstOrDefaultAsync(b => b.BulkCaseId == bulkCaseId);
            if (entity != null)
            {
                entity.IsProcessed = true;
                await _db.SaveChangesAsync();
            }
        }
    }
}
