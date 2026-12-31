using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ExportTaskRepository))]
    public class ExportTaskRepository : BaseRepositoryAsync<ExportTask, long>
    {
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertAsync(ExportTask entity)
        {
            await base.InsertAsync(entity);
        }

        /// <summary>
        /// 查询是否已经下载过
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="exportType">下载类型</param>
        /// <param name="minute">排除多少分钟内下载过的</param>
        /// <param name="FilterExp">下载条件</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long mallid, long uid, ExportTaskType exportType,int minute, string FilterExp)
        {
           var filter = Filter.Eq(nameof(ExportTask.MallID), mallid) & Filter.Eq(nameof(ExportTask.UID), uid) & Filter.Eq(nameof(ExportTask.ExportTaskType), exportType) & Filter.Eq(nameof(ExportTask.FilterExp), FilterExp) & Filter.Gte(nameof(ExportTask.CreateTime), DateTime.Now.AddMinutes(-minute)) & Filter.Where(x => x.Status != ExportTaskStatus.Failure);

            var list = await base.GetListAsync(filter: filter);
            if(list!=null && list.Count>0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 查询记录
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="UID">用户ID</param>
        /// <param name="type">导出任务类型</param>
        /// <param name="status">导出任务状态</param>
        /// <param name="startExportTime">导出开始时间</param>
        /// <param name="endExportTime">导出结束时间</param>
        /// <param name="skip">跳过</param>
        /// <param name="limit">查询记录数</param>
        /// <returns></returns>
        public async Task<Tuple<List<ExportTask>, long>> GetList(long mallId, long UID, ExportTaskType type, ExportTaskStatus status, DateTime? startExportTime, DateTime? endExportTime, int skip = 0,int limit=10)
        {
            var filter = Filter.Eq(nameof(ExportTask.MallID), mallId) & Filter.Eq(nameof(ExportTask.UID), UID);
            if ((int)type > 0)
            {
                filter = filter & Filter.Eq(nameof(ExportTask.ExportTaskType), type);
            }
            if ((int)status > 0)
            {
                filter = filter & Filter.Eq(nameof(ExportTask.Status), status);
            }
            if (startExportTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(ExportTask.ExportInTime), startExportTime.Value);
            }
            if (endExportTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(ExportTask.ExportInTime), endExportTime.Value);
            }
            long count= await base.CountAsync(filter: filter);

            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(ExportTask.ID)), limit: limit, skip: skip);
            return new Tuple<List<ExportTask>, long>(list, count);
        }       

    }
}
