using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 秒杀活动
    /// </summary>
    public class SeckillRepository : ShoppingMallBaseRepository_Mongo<Seckill, long>
    {
        /// <summary>
        /// 获取商品参与的秒杀活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<Seckill> GetListByProductIds(long mallId, List<long> productIds)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(t => t.MallID == mallId && t.Status == Status.Normal && t.IsOnline == true);
            filter = Filter.And(filter, Filter.Where(t => now >= t.BeginTime && now < t.EndTime));
            filter = Filter.And(filter, Filter.Where(t => t.Items != null));
            filter = Filter.And(filter, Filter.ElemMatch(t => t.Items, s => productIds.Contains(s.ProductID)));

            var project = Projection.Include(x => x.Items).Include(x => x.ID).Include(x => x.MallID);
            return GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取商户活动列表 仅查找开始与未开始活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public List<Seckill> GetList(long mallId, long shopId)
        {
            var filter = Filter.Where(t => t.MallID == mallId &&t.ActivityType==Enum.SeckillType.ValidityPeriod&& t.Status == Status.Normal && t.ShopID == shopId && t.IsOnline && t.EndTime>DateTime.Now);

            var sort = Sort.Combine(new List<SortDefinition<Seckill>> {
            Sort.Descending(x=>x.Rank),
            Sort.Descending(x=>x.ID)
            });
            var project = Projection.Exclude(t => t.CreateTime).Exclude(t => t.Creator).Exclude(t => t.CreatorID)
                .Exclude(t => t.UpdateTime).Exclude(t => t.Updator).Exclude(t => t.UpdatorID).Exclude(t => t.Status);
            return GetList(filter: filter, projection: project, sort: sort);
        }

    }
}
