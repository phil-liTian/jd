using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IExportTaskRepository : IMongoRepository<ExportTask, long>
    {
        Task<List<ExportTask>> GetPreTasks(int limit);

        Task ExportInsertOrUpdateAsync(ExportTask exportTask, ExportRecord exportRecord, bool isUpsert = true);

    }
}
