using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 平台佣金配置表 仓储
    /// </summary>
    public class PlatformBrokerageConfigRepository : ShoppingMallBaseRepository_Mongo<PlatformBrokerageConfig, long>
    {
        /// <summary>
        /// 获取指定店铺的分账配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="productChannelID"></param>
        /// <returns></returns>
        public PlatformBrokerageConfig GetByShopAndChannel(long mallID, long shopID, long productChannelID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductChannelID == productChannelID && x.Status == Mc.Mall.Enum.Status.Normal);
            //兼容部分没有商户的平台分账
            if (shopID > 0)
            {
                filter &= Filter.Where(x => x.ShopIDList.Contains(shopID));
            }
            return Get(filter, GetBaseProjection());
        }

        /// <summary>
        /// 基础查询返回字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<PlatformBrokerageConfig> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }


        /// <summary>
        /// 获取指定店铺的分账配置
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="productChannelID"></param>
        /// <returns></returns>
        public PlatformBrokerageConfig GetByChannel(long groupID, long mallID, long productChannelID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.GroupID== groupID && x.ProductChannelID == productChannelID && x.Status == Mc.Mall.Enum.Status.Normal);
            return Get(filter, GetBaseProjection());
        }
    }
}
