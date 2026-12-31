using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商场支付渠道基础配置仓储(商户支付账号相关)
    /// </summary>
    [DependencyIoc(typeof(ShopMallPayChannelConfigRepository))]
    public class ShopMallPayChannelConfigRepository : BaseRepositoryAsync<ShopMallPayChannelConfig, string>
    {
        /// <summary>
        /// 根据mallId获取商场商户支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetConfigByMallId(long mallId)
        {
            var filter = Filter.Where(l => l.MallId==mallId);
            return await base.GetListAsync(filter);
        }


        public async Task<ShopMallPayChannelConfig> GetEnabledConfigByMallIdAndCategories(long mallId, ApplyCategories applyCategories)
        {
            var filter = Filter.Where(l => l.MallId == mallId && l.ApplyCategories== applyCategories && l.Enabled == true);
            return await base.GetAsync(filter);
        }


        /// <summary>
        /// 获取已启用商场支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetEnabledConfigByMallId(long mallId)
        {
            var filter = Filter.Where(l => l.MallId == mallId && l.Enabled == true);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 设置是否开启
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isEnabled"></param>
        /// <param name="updatorId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<bool> DoEditEnabled(string  id,bool isEnabled,long updatorId,string updator)
        {
            var update = Update.Set(nameof(ShopMallPayChannelConfig.Enabled), isEnabled)
              .Set(nameof(ShopMallPayChannelConfig.UpdatorId), updatorId)
              .Set(nameof(ShopMallPayChannelConfig.Updator), updator)
              .Set(nameof(ShopMallPayChannelConfig.UpdateTime), DateTime.Now);
            var filter = Filter.Eq(nameof(ShopMallPayChannelConfig.ID), id);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }


        /// <summary>
        /// 编辑商场支付渠道配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> EditShopMallPayChannelConfig(ShopMallPayChannelConfig config, bool isUpsert = true)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == config.ID, config, isUpsert, WriteConcern.Acknowledged)) != null;
        }
    }
}
