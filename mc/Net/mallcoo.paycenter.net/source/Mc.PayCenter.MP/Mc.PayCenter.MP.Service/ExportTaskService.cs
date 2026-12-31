using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 下载任务
    /// </summary>
    public class ExportTaskService
    {
        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskRepository ExportTaskRep = new ExportTaskRepository();

        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task InsertAsync(ExportTask entity)
        {
            await ExportTaskRep.InsertAsync(entity: entity);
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
        public async Task<bool> IsExists(long mallid, long uid, ExportTaskType exportType, int minute, string FilterExp)
        {
            return await ExportTaskRep.IsExists(mallid: mallid, uid: uid, exportType: exportType, minute: minute, FilterExp: FilterExp);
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
        public async Task<Tuple<List<ExportTask>, long>> GetList_Async(long mallId, long UID, ExportTaskType type, ExportTaskStatus status, DateTime? startExportTime, DateTime? endExportTime, int skip = 0, int limit = 10)
        {
            try
            {
                var result = await ExportTaskRep.GetList(mallId: mallId, UID: UID, type: type, status: status, startExportTime: startExportTime, endExportTime: endExportTime, skip: skip, limit: limit);

                result.Item1.ForEach(a =>
                {
                    if (a.Status == ExportTaskStatus.Failure)
                    {
                        if (string.IsNullOrEmpty(a.Desc))
                        {
                            a.Desc = a?.DownloadRecord?.LastOrDefault()?.FailReason;
                        }
                    }
                    else if (a.Status == ExportTaskStatus.Queue)
                    {
                        if (a.DownloadRecord != null && a.DownloadRecord.Count > 0)
                        {
                            a.Desc = a.DownloadRecord.LastOrDefault()?.FailReason;
                        }
                    }

                    //切换下载链接为https，后续调整会在数据库中调整
                    if (!string.IsNullOrEmpty(a.DownloadUrl))
                    {
                        a.DownloadUrl = a.DownloadUrl.Replace("http://", "https://");
                    }
                });
                return result;
            }
            catch (Exception ex)
            {

                return null;
            }
        }
    }
}
