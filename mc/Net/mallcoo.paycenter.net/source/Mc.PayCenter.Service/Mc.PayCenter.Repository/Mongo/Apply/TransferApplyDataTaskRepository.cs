using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 迁移进件数据任务仓储
    /// </summary>
    [DependencyIoc(typeof(ITransferApplyDataTaskRepository))]
    public class TransferApplyDataTaskRepository : PayCenterBaseRepository<TransferApplyDataTask, long>, ITransferApplyDataTaskRepository
    {
        public Task<List<TransferApplyDataTask>> GetPreTasks(int limit)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(TransferApplyDataTask.Status), TaskExecuteStatus.Queue));
            var sort = Sort.Ascending(nameof(TransferApplyDataTask.CreateTime));
            var result = GetListAsync(filter, null, sort, limit);
            return result;
        }

        /// <summary>
        /// 修改任务
        /// </summary>
        /// <param name="exportTask"></param>
        /// <param name="exportRecord"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task ExecuteInsertOrUpdateAsync(TransferApplyDataTask executeTask, bool isUpsert = true)
        {
            if (executeTask.ID > 0)
            {
                var filter = Filter.Eq("ID", executeTask.ID);
                var update = Update.Set(nameof(TransferApplyDataTask.Status), executeTask.Status)
                  .Set(nameof(TransferApplyDataTask.Desc), executeTask.Desc)
                  .Set(nameof(TransferApplyDataTask.FailReason), executeTask.FailReason)
                  .Set(nameof(TransferApplyDataTask.ExecuteInTime), executeTask.ExecuteInTime)
                  .Set(nameof(TransferApplyDataTask.ExecuteEndTime), executeTask.ExecuteEndTime);
                await this.UpdateOneAsync(filter, update, isUpsert, WriteConcern.Acknowledged);
            }
            else
            {
                await base.InsertAsync(executeTask, WriteConcern.Acknowledged);
            }
        }
    }
}
