using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商品标签活动
    /// </summary>
    public class ProductLabelActivityRepository : ShoppingMallBaseLogRepository_Mongo<ProductLabelActivity, long>
    {
        public ProductLabelActivity GetFilter(long id, long mallId, long shopId, List<long> itemIds, DateTime startTime, DateTime endTime)
        {
            var filter = Filter.Where(x => x.MallId == mallId && x.ShopId == shopId && x.Status != Status.Deleted);
            filter = Filter.And(filter, Filter.Where(
                x =>
            (startTime <= x.StartTime && x.StartTime <= endTime) ||
            (x.EndTime >= startTime && x.EndTime <= endTime) ||
             (startTime >= x.StartTime && startTime <= x.EndTime) || (endTime >= x.StartTime && endTime <= x.EndTime)));
            if (id != 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ID != id));
            }

            filter = Filter.And(filter, Filter.AnyIn(x => x.ItemIds, itemIds));
            var project = Projection.Include(x => x.ID);
            return Get(filter, project);
        }
    }
}
