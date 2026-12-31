using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 分销活动内容表
    /// </summary>
    public class DistributionItemRepository : ShoppingMallBaseRepository_Mongo<DistributionItem, long>
    {
        /// <summary>
        /// 获取指定商品sku集合对应的可用分销活动集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public List<DistributionItem> GetListBySkus(long mallID, IEnumerable<string> propertyValueIds, DisActivityType disActivityType)
        {
            var filter = Filter.Where(x => x.MallID == mallID && propertyValueIds.Contains(x.PropertyValueIds)
            && x.STime <= DateTime.Now && x.ETime > DateTime.Now && x.IsOnLine && x.Status == Status.Normal);
            if (disActivityType != DisActivityType.None)
            {
                filter &= Filter.Where(x => x.DisActivityType == disActivityType);
            }

            return GetList(filter, GetBaseProjection());
        }

        private ProjectionDefinition<DistributionItem> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
