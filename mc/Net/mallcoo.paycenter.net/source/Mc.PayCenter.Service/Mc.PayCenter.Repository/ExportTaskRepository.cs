using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 任务仓储
    /// </summary>
    [DependencyIoc(typeof(IExportTaskRepository))]
    public class ExportTaskRepository : PayCenterBaseRepository<ExportTask, long>, IExportTaskRepository
    {
        public Task<List<ExportTask>> GetPreTasks(int limit)
        {
            var filter = Filter.And(Filter.In(nameof(ExportTask.ExportTaskType),
                new List<ExportTaskType> { ExportTaskType.OfflineOrder, ExportTaskType.OfflineRefund }),
                Filter.Eq(nameof(ExportTask.Status), ExportTaskStatus.Queue));
            var sort = Sort.Ascending(nameof(ExportTask.CreateTime));
            var result= GetListAsync(filter, null, sort, limit);
            return result;
        }

        /// <summary>
        /// 修改下载任务
        /// </summary>
        /// <param name="exportTask"></param>
        /// <param name="exportRecord"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
       public async Task ExportInsertOrUpdateAsync(ExportTask exportTask, ExportRecord exportRecord, bool isUpsert = true)
        {
            if (exportTask.ID>0)
            {
              var filter = Filter.Eq("ID", exportTask.ID);

                if (exportRecord != null)
                {
                    var updateRecord = Update.Set(nameof(ExportTask.Status), exportTask.Status)
                 .Set(nameof(ExportTask.DownloadUrl), exportTask.DownloadUrl)
                 .Set(nameof(ExportTask.Desc), exportTask.Desc)
                 .Set(nameof(ExportTask.ExportInTime), exportTask.ExportInTime)
                 .Set(nameof(ExportTask.RetriedTimes), exportTask.RetriedTimes)
                 .AddToSet(nameof(ExportTask.DownloadRecord), exportRecord);
                   await this.UpdateOneAsync(filter, updateRecord, isUpsert, WriteConcern.Acknowledged);
                }
                else
                {
                    var update = Update.Set(nameof(ExportTask.Status), exportTask.Status)
                              .Set(nameof(ExportTask.DownloadUrl), exportTask.DownloadUrl)
                              .Set(nameof(ExportTask.Desc), exportTask.Desc)
                              .Set(nameof(ExportTask.ExportInTime), exportTask.ExportInTime)
                              .Set(nameof(ExportTask.RetriedTimes), exportTask.RetriedTimes);
                    await this.UpdateOneAsync(filter, update, isUpsert, WriteConcern.Acknowledged);
                }              
            }
            else
            {
                await base.InsertAsync(exportTask, WriteConcern.Acknowledged);
            }
        }
    }
}
