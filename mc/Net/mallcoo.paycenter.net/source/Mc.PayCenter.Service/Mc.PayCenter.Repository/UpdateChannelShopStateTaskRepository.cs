using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Task;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 任务仓储
    /// </summary>
    [DependencyIoc(typeof(IUpdateChannelShopStateTaskRepository))]
    public class UpdateChannelShopStateTaskRepository : PayCenterBaseRepository<UpdateChannelShopStateTask, long>, IUpdateChannelShopStateTaskRepository
    {
        public Task<List<UpdateChannelShopStateTask>> GetPreTasks(int limit)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(UpdateChannelShopStateTask.Status), UpdateChannelShopStateTaskStatus.Queue));
            var sort = Sort.Ascending(nameof(UpdateChannelShopStateTask.CreateTime));
            var result = GetListAsync(filter, null, sort, limit);
            return result;
        }

        /// <summary>
        /// 修改下载任务
        /// </summary>
        /// <param name="exportTask"></param>
        /// <param name="exportRecord"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task ExecuteInsertOrUpdateAsync(UpdateChannelShopStateTask executeTask, ExecuteRecord executeRecord, bool isUpsert = true)
        {
            if (executeTask.ID > 0)
            {
                var filter = Filter.Eq("ID", executeTask.ID);
                if (executeRecord != null)
                {
                    var updateRecord = Update.Set(nameof(UpdateChannelShopStateTask.Status), executeTask.Status)
                 .Set(nameof(UpdateChannelShopStateTask.Desc), executeTask.Desc)
                 .Set(nameof(UpdateChannelShopStateTask.ExecuteInTime), executeTask.ExecuteInTime)
                 .Set(nameof(UpdateChannelShopStateTask.RetryCount), executeTask.RetryCount)
                 .AddToSet(nameof(UpdateChannelShopStateTask.ExecuteRecord), executeRecord);
                    await this.UpdateOneAsync(filter, updateRecord, isUpsert, WriteConcern.Acknowledged);
                }
                else
                {
                    var update = Update.Set(nameof(UpdateChannelShopStateTask.Status), executeTask.Status)
                              .Set(nameof(UpdateChannelShopStateTask.Desc), executeTask.Desc)
                              .Set(nameof(UpdateChannelShopStateTask.ExecuteInTime), executeTask.ExecuteInTime)
                              .Set(nameof(UpdateChannelShopStateTask.RetryCount), executeTask.RetryCount);
                    await this.UpdateOneAsync(filter, update, isUpsert, WriteConcern.Acknowledged);
                }
            }
            else
            {
                await base.InsertAsync(executeTask, WriteConcern.Acknowledged);
            }
        }
    }
}