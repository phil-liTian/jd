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
    /// 渠道商户状态更新任务仓储
    /// </summary>
    [DependencyIoc(typeof(IChannelMerchantStateRenewTaskRepository))]
    public class ChannelMerchantStateRenewTaskRepository : PayCenterBaseRepository<ChannelMerchantStateRenewTask, long>, IChannelMerchantStateRenewTaskRepository
    {
        public Task<List<ChannelMerchantStateRenewTask>> GetPreTasks(int limit)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ChannelMerchantStateRenewTask.Status), ChannelMerchantRenewStatus.Queue));
            var sort = Sort.Ascending(nameof(ChannelMerchantStateRenewTask.CreateTime));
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
        public async Task ExecuteInsertOrUpdateAsync(ChannelMerchantStateRenewTask executeTask, bool isUpsert = true)
        {
            if (executeTask.ID > 0)
            {
                var filter = Filter.Eq("ID", executeTask.ID);
                var update = Update.Set(nameof(ChannelMerchantStateRenewTask.Status), executeTask.Status)
                  .Set(nameof(ChannelMerchantStateRenewTask.Desc), executeTask.Desc)
                  .Set(nameof(ChannelMerchantStateRenewTask.FailReason), executeTask.FailReason)
                  .Set(nameof(ChannelMerchantStateRenewTask.ExecuteInTime), executeTask.ExecuteInTime)
                  .Set(nameof(ChannelMerchantStateRenewTask.RetryCount), executeTask.RetryCount)
                  .Set(nameof(ChannelMerchantStateRenewTask.ExecuteEndTime), executeTask.ExecuteEndTime);
                await this.UpdateOneAsync(filter, update, isUpsert, WriteConcern.Acknowledged);
            }
            else
            {
                await base.InsertAsync(executeTask, WriteConcern.Acknowledged);
            }
        }
    }
}
