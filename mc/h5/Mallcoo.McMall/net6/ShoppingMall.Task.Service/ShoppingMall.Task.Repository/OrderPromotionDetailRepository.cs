using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class OrderPromotionDetailRepository : ShoppingMallBaseRepository_Mongo<OrderPromotionDetail, long>
    {

        public List<OrderPromotionDetail> GetListByOrderIds(List<long> orderIds)
        {
            var filter = Filter.Where(x => orderIds.Contains(x.OrderID) && x.Type == Enum.OrderPromotionDetailType.Order);
            var project = Projection.Include(x => x.OrderID).Include(x => x.PromotionItems);
            return GetList(filter: filter, projection: project, readPreference: ReadPreference.PrimaryPreferred);
        }


        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(OrderPromotionDetail entity)
        {
            Insert(entity);
        }

    }
}
