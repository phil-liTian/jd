using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class BCOrderPromotionDetailRepository : ShoppingMallCustomBaseRep_Mongo<BCOrderPromotionDetail, long>
    {
        /// <summary>
        /// 更新优惠明细的 OrderTime值
        /// </summary>
        /// <param name="orderIds"></param>
        public void UpdateOrderPromotion(List<long> orderIds)
        {
            UpdateMany(x => orderIds.Contains(x.OrderID) && x.Type == Enum.OrderPromotionDetailType.Order, x => x.Set(t => t.OrderTime, DateTime.Now));
        }

        /// <summary>
        /// 获取指定订单的所有下单优惠明细
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<BCOrderPromotionDetail> GetListByOrderId(long orderId)
        {
            var filter = Filter.Where(x => x.OrderID == orderId && x.Type == Enum.OrderPromotionDetailType.Order);
            return GetList(filter);
        }
    }
}
