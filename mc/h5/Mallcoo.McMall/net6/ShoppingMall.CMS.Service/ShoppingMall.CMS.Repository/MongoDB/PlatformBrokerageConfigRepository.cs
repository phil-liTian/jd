using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 平台佣金配置 仓储
    /// </summary>
    public class PlatformBrokerageConfigRepository : ShoppingMallBaseRepository_Mongo<PlatformBrokerageConfig, long>
    {
        ///// <summary>
        ///// 获取商场对应商品渠道的配置集合
        ///// </summary>
        ///// <param name="mallIDs">商场ID集合</param>
        ///// <param name="productChannelIDs">商品渠道ID集合</param>
        ///// <returns></returns>
        //public List<PlatformBrokerageConfig> GetListByMallsAndChannels(IEnumerable<long> mallIDs, IEnumerable<long> productChannelIDs)
        //{
        //    var filter = Filter.Where(x => mallIDs.Contains(x.MallID) && productChannelIDs.Contains(x.ProductChannelID) && x.Status == Mc.Mall.Enum.Status.Normal);
        //    var projection = Projection.Include(x => x.ShopIDList);

        //    return GetList(filter, projection);
        //}

        /// <summary>
        /// 获取平台佣金配置列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="mallName"></param>
        /// <param name="shopIDs"></param>
        /// <param name="productChannelID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<PlatformBrokerageConfig> GetListByMallID(out long count, long groupID, long? mallID, string mallName, List<long> shopIDs, long? productChannelID, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.Status != Status.Deleted && x.GroupID == groupID);

            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID.Value));
            }

            //商场名
            if (!string.IsNullOrWhiteSpace(mallName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallName == mallName));
            }

            //商户Id
            if (shopIDs != null && shopIDs.Count > 0)
            {
                filter = Filter.And(filter, Filter.AnyIn(t => t.ShopIDList, shopIDs));
            }

            if (productChannelID.HasValue && productChannelID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ProductChannelID == productChannelID.Value));
            }

            var projection = Projection
                .Include(x => x.MallID).Include(x => x.MallName).Include(x => x.ShopIDList).Include(x => x.ProductChannelID)
                .Include(x => x.BrokerageScale).Include(x => x.Status).Include(x => x.MchID).Include(x => x.MchName).Include(x => x.AccountType)
                .Include(x => x.OpenBudgetControl);

            count = Count(filter);

            int skipCount = (pageIndex - 1) * pageSize;

            var sort = Sort.Descending(r => r.ID);

            return GetList(filter, projection, limit: pageSize, skip: skipCount, sort: sort);
        }

        /// <summary>
        /// 获取商场下商户ID集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<long> GetShopIdListByMallID(long mallID, long? id = null)
        {
            List<long> result = new List<long>();

            var filter = Filter.Where(x => x.MallID == mallID && x.ShopIDList != null && x.Status == Status.Normal);
            if (id.HasValue && id.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ID != id.Value));
            }
            var projection = Projection.Include(x => x.ShopIDList);
            var list = GetList(filter, projection);

            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    result.AddRange(item.ShopIDList);
                }
            }

            return result;
        }


        /// <summary>
        /// 根据商场和指定渠道集合获取对应的平台配置集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="channelIDs">渠道ID集合</param>
        /// <returns></returns>
        public List<PlatformBrokerageConfig> GetListByMallAndChannels(long mallID, List<long> channelIDs)
        {
            var filter = Filter.Where(x => x.MallID == mallID && channelIDs.Contains(x.ProductChannelID));

            return GetList(filter);
        }

        /// <summary>
        /// 获取指定渠道对应的所有正常配置集合
        /// </summary>
        /// <param name="channelID"></param>
        /// <returns></returns>
        public List<PlatformBrokerageConfig> GetListByChannel(long channelID)
        {
            var filter = Filter.Where(x => x.ProductChannelID == channelID && x.Status == Status.Normal);
            var projection = GetBaseProjection();

            return GetList(filter, projection);
        }

        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<PlatformBrokerageConfig> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }


        /// <summary>
        /// 获取商场同步的 集团商品渠道
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<PlatformBrokerageConfig> GetListByMallID(long groupID, long mallID)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.GroupID == groupID && x.MallID == mallID);
            var projection = GetBaseProjection();
            return GetList(filter, projection);
        }

        /// <summary>
        /// 获取商场是否有该渠道的权限
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="channelID"></param>
        /// <returns></returns>
        public long GetCountByChannelId(long groupID, long mallID, long channelID)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.GroupID == groupID && x.MallID == mallID && x.ProductChannelID==channelID);
            return Count(filter);
        }


        
    }
}
