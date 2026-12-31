using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商户渠道支付账号仓储
    /// </summary>
    [DependencyIoc(typeof(ShopChannelPayAccountConfigRepository))]
    public class ShopChannelPayAccountConfigRepository : BaseRepositoryAsync<ShopChannelPayAccountConfig, string>
    {
        /// <summary>
        /// 根据id查询商户支付账号列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetConfigListByAccountId(long mchId)
        {
            var filter = Filter.Where(x => x.ShopAccountId == mchId);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 更新手续费相关信息
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeChargeInfo(ShopChannelPayAccountConfig config)
        {
            UpdateDefinitionBuilder<ShopChannelPayAccountConfig> Update = new UpdateDefinitionBuilder<ShopChannelPayAccountConfig>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.ChannelAccountExt, config.ChannelAccountExt)
                               .Set(x => x.Updator, config.Updator)
                               .Set(x => x.UpdatorId, config.UpdatorId);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == config.ID, update: update) != null;
        }

        /// <summary>
        /// 根据商户账号Ids获取商户渠道支付账号列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetConfigListByAccountIds(List<long> mchIds)
        {
            var filter = Filter.Where(x => mchIds.Contains(x.ShopAccountId));
            return await GetListAsync(filter);
        }



        /// <summary>
        /// 编辑商场支付渠道配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> EditShopChannelPayAccountConfig(ShopChannelPayAccountConfig config, bool isUpsert = true)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == config.ID, config, isUpsert, WriteConcern.Acknowledged)) != null;
        }

        /// <summary>
        /// 插入或新增
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="channelMerchantNum"></param>
        /// <param name="payChannel"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public async System.Threading.Tasks.Task InsertOrUpdateAsync(long shopAccountId, long mallID, long shopID, string channelMerchantNum, PayChannel payChannel, bool isNomal, long userId, string userName)
        {
            string payAccountConfigId = $"{shopAccountId}_{(int)payChannel}";

            var config = new ShopChannelPayAccountConfig();
            config.ID = payAccountConfigId;
            config.MallId = mallID;
            config.ShopID = shopID;
            config.ShopAccountId = shopAccountId;
            config.Channel = (int)payChannel;
            config.MchNum = channelMerchantNum;
            config.UpdateTime = DateTime.Now;
            config.Updator = userName;
            config.UpdatorId = userId;
            config.IsDel = !isNomal;
            await FindOneAndUpdateAsync(x => x.ID == payAccountConfigId, updateEntity:config, isUpsert: true, writeConcern:WriteConcern.Acknowledged);
        }
    }
}
