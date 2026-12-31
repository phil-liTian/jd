using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 平台佣金配置表 仓储
    /// </summary>
    public class PlatformBrokerageConfigRepository : ShoppingMallBaseRepository_Mongo<PlatformBrokerageConfig, long>
    {
        /// <summary>
        /// 获取商场对应商品渠道的商户ID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="productChannelID">商品渠道ID</param>
        /// <returns></returns>
        public long GetShopIDByMallAndChannel(long mallID, long productChannelID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductChannelID == productChannelID && x.Status == Mc.Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ShopIDList);

            PlatformBrokerageConfig config = Get(filter, projection);
            if (config == null || config.ShopIDList == null || config.ShopIDList.Count == 0)
            {
                return 0;
            }
            return config.ShopIDList.First();
        }

        /// <summary>
        /// 获取商户渠道配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productChannelID"></param>
        /// <returns></returns>
        public PlatformBrokerageConfig GetOne(long mallID, long productChannelID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductChannelID == productChannelID && x.Status == Mc.Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ShopIDList).Include(x => x.AccountType).Include(x => x.MchID);

            return Get(filter, projection);
        }

        /// <summary>
        /// 获取集团下项目的同步商品渠道配置
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<long> GetChannelByGroupID(long groupId, long mallId)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.GroupID == groupId && x.Status == Mc.Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ProductChannelID);
            return GetList(filter, projection).Select(x => x.ProductChannelID).ToList();
        }

        /// <summary>
        /// 获取商户渠道配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productChannelID"></param>
        /// <returns></returns>
        public List<PlatformBrokerageConfig> GetByChannelIds(long groupId, long mallId, List<long> productChannelIDs)
        {
            var filter = Filter.Where(x => x.MallID == mallId && groupId == x.GroupID && productChannelIDs.Contains(x.ProductChannelID) && x.Status == Mc.Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.AccountType).Include(x => x.MchID).Include(x=>x.ProductChannelID);

            return GetList(filter, projection);
        }
    }
}
