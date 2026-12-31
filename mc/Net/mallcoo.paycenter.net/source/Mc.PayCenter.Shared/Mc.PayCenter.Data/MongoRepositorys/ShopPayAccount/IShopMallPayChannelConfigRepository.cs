using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商场支付渠道基础配置仓储(商户支付账号相关)
    /// </summary>
    public interface IShopMallPayChannelConfigRepository : IMongoRepository<ShopMallPayChannelConfig, String>
    {
        /// <summary>
        /// 根据mallId获取商场商户支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<ShopMallPayChannelConfig>> GetConfigByMallId(long mallId);

        /// <summary>
        /// 获取已启用商场支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<ShopMallPayChannelConfig>> GetEnabledConfigByMallId(long mallId);
        /// <summary>
        /// 根据mallId获取商场支付渠道基础配置
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        Task<List<ShopMallPayChannelConfig>> GetEnabledListByMallIds(List<long> mallIds);

        /// <summary>
        /// 根据mallId和类别获取已启用商场商户支付渠道配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="categories"></param>
        /// <returns></returns>
        Task<ShopMallPayChannelConfig> GetEnabledConfigByMallIdAndCategories(long mallId, ApplyCategories categories);
    }
}
