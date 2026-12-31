using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 商场支付渠道基础配置仓储(商户支付账号相关)
    /// </summary>
    [DependencyIoc(typeof(IShopMallPayChannelConfigRepository))]
    public class ShopMallPayChannelConfigRepository : PayCenterBaseRepository<ShopMallPayChannelConfig, String>, IShopMallPayChannelConfigRepository
    {
        /// <summary>
        /// 根据mallId获取商场商户支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetConfigByMallId(long mallId)
        {
            var filter = Filter.Where(l => l.MallId == mallId);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 获取已启用商场支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetEnabledConfigByMallId(long mallId)
        {
            var filter = Filter.Where(l => l.MallId == mallId && l.Enabled==true);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 根据mallId获取商场支付渠道基础配置
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public async Task<List<ShopMallPayChannelConfig>> GetEnabledListByMallIds(List<long> mallIds)
        {
            var filter = Filter.Where(l => mallIds.Contains(l.MallId)&& l.Enabled == true);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 根据mallId和类别获取已启用商场商户支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="categories"></param>
        /// <returns></returns>
        public async Task<ShopMallPayChannelConfig> GetEnabledConfigByMallIdAndCategories(long mallId, ApplyCategories categories)
        {
            var filter = Filter.Where(l => l.MallId == mallId && l.Enabled == true && l.ApplyCategories== categories);
            return await base.GetAsync(filter);
        }


    }
}
