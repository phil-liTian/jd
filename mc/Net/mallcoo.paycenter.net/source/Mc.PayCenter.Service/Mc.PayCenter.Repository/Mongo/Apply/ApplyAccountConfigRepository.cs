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

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 进件账号配置仓储
    /// </summary>
    [DependencyIoc(typeof(IApplyAccountConfigRepository))]
    public class ApplyAccountConfigRepository : PayCenterBaseRepository<ApplyAccountConfig, long>, IApplyAccountConfigRepository
    {
        /// <summary>
        /// 更新进件账号配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task InsertOrUpdateApplyAccountConfig(ApplyAccountConfig config, bool isUpsert = true)
        {
            var filter = Filter.Where(x => x.ChannelMerchantNum == config.ChannelMerchantNum && x.ApplyCategories == config.ApplyCategories);
            var origin=  await GetAsync(filter);
            if (origin == null)
            {
                await InsertAsync(config);
            }
        }

        /// <summary>
        /// 获取进件账号配置
        /// </summary>
        /// <param name="merchantNum"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<ApplyAccountConfig> GetApplyAccountConfig(string merchantNum, ApplyCategories type)
        {
            var filter = Filter.Where(x => x.ChannelMerchantNum == merchantNum && x.ApplyCategories == type);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 更新进件账号配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOneAsyncApplyAccountConfig(ApplyAccountConfig config)
        {
            return await (UpdateOneAsync(filterExp: x => x.ChannelMerchantNum == config.ChannelMerchantNum && x.ApplyCategories == config.ApplyCategories, config, true)) != null;
        }


        /// <summary>
        /// 更新扩展信息
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> UploadExtendInfo(ApplyAccountConfig config)
        {
            //JdaMerchantState
            var filter = Filter.Eq(t => t.ID, config.ID);
            var update = Update.Set(nameof(ApplyAccountConfig.ApplyAccountExtend), config.ApplyAccountExtend)
                .Set(nameof(ApplyAccountConfig.Updator), config.Updator)
                .Set(nameof(ApplyAccountConfig.UpdatorId), config.UpdatorId)
                .Set(nameof(ApplyAccountConfig.UpdateTime), DateTime.Now);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
    }
}
