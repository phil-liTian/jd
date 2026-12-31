using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{

    [DependencyIoc(typeof(ExportTaskRepository))]
    public class ExportTaskRepository: BaseRepository_Mongo<ExportTask,String>
    {
        public Task<ExportTask> GetByCreatorAndQuery(long mallId,long cretorId, string queryModel, ExportEnum exportType,DateTime lastTime)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ExportTask.MallId),mallId),
                Filter.Eq(nameof(ExportTask.CreatorId),cretorId),
                Filter.Eq(nameof(ExportTask.QueryModel),queryModel),
                Filter.Eq(nameof(ExportTask.ExportType),exportType),
                Filter.Not(Filter.Eq(nameof(ExportTask.Status),TaskState.OutOfRetry)),
                Filter.Gt(nameof(ExportTask.CreateTime),lastTime)
                );
            return GetAsync(filter);
        }

        public Task Insert(ExportTask task)
        {
            return InsertAsync(task);
        }

        public async Task<Tuple<List<ExportTask>, int>> GetList(long mallId, long uid, ExportEnum type, TaskState status,
            DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            var filter = Filter.And(Filter.Eq(nameof(ExportTask.MallId), mallId),
                Filter.Eq(nameof(ExportTask.CreatorId),uid));
            if (type != ExportEnum.None)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ExportTask.ExportType), type));
            }
            if (status != TaskState.None)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ExportTask.Status), status));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Gt(nameof(ExportTask.CreateTime), startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ExportTask.CreateTime), endTime));
            }
            var sort = Sort.Descending(nameof(ExportTask.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1)*pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<ExportTask>, int>(list, (int) count);
        }
    }
}
