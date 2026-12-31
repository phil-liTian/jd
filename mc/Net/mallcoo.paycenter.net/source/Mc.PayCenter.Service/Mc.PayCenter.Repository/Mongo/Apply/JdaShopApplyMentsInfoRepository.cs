using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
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
    /// 京东进件信息仓储
    /// </summary>
    [DependencyIoc(typeof(IJdaShopApplyMentsInfoRepository))]
    public class JdaShopApplyMentsInfoRepository : PayCenterBaseRepository<JdaShopApplyMentsInfo, long>, IJdaShopApplyMentsInfoRepository
    {
        /// <summary>
        /// 根据商户支付账号Id获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<JdaShopApplyMentsInfo> GetInfoByShopAccountId(long accountId)
        {
            var filter = Filter.Where(x => x.AccountId == accountId && x.IsDel == false);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 更新进件信息
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public async Task<bool> ModifyApplyMentInfo(JdaShopApplyMentsInfo info)
        {
            var filter = Filter.Where(x => x.ID==info.ID && x.IsDel == false);
            var update = Update.Set(nameof(JdaShopApplyMentsInfo.CustomerNum), info.CustomerNum)
                               .Set(nameof(JdaShopApplyMentsInfo.ShopNum), info.ShopNum)
                               .Set(nameof(JdaShopApplyMentsInfo.SettleNum), info.SettleNum)
                               .Set(nameof(JdaShopApplyMentsInfo.IsConFirmed), info.IsConFirmed)
                               .Set(nameof(JdaShopApplyMentsInfo.UpdateTime), DateTime.Now);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 获取京东所有进件信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<JdaShopApplyMentsInfo>> QueryJdaApplyMentsInfo()
        {
            var filter = Filter.Where(x =>x.IsDel == false);
            return await GetListAsync(filter);
        }


        /// <summary>
        /// 更新京东聚合进件渠道
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateJdaApplyChannels(JdaShopApplyMentsInfo model)
        {
            var filter = Filter.Eq(nameof(JdaShopApplyMentsInfo.ID), model.ID);
            var update = Update.Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.UpdatorId, model.UpdatorId)
                .Set(l => l.Updator, model.Updator);
            var propName = nameof(JdaShopApplyMentsInfo.ApplyChannelList);
            if (model.ApplyChannelList != null && model.ApplyChannelList.Count > 0)
            {
                List<ApplyChannelType> entityValue = model.ApplyChannelList as List<ApplyChannelType>;
                update = update.Set(propName, entityValue);
            }
            var result = await base.FindOneAndUpdateAsync(filter, update);
            return result != null;
        }

    }
}
