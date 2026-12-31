using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IExportTaskRepository))]
    public class ExportTaskRepository: BaseRepository_Mongo<ExportTask,String>,IExportTaskRepository
    {
        public Task<List<ExportTask>> GetPreTasks(int limit)
        {
            var filter = Filter.And(Filter.Lte(nameof(ExportTask.NextExeTime), DateTime.Now),
                Filter.Eq(nameof(ExportTask.Status),TaskState.Watting));
            var sort = Sort.Ascending(nameof(ExportTask.ID));
            return GetListAsync(filter, null, sort, limit);
        }

        public Task UpdateTask(ExportTask task)
        {
            var filter = Filter.Eq(nameof(ExportTask.ID), task.ID);
            return UpdateOneAsync(filter, task);
        }
    }
}
