using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 订单线上发货记录
    /// </summary>
    public class OrderOnlineDeliveryRepository : ShoppingMallBaseRepository_Mongo<OrderOnlineDelivery, long>
    {

        /// <summary>
        /// 获取订单线上物流运单信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public OrderOnlineDelivery GetOne(long orderId)
        {
            return this.Get(x => x.OrderID == orderId && x.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
        }
        /// <summary>
        /// 获取订单线上物流运单信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<OrderOnlineDelivery> GetByOrderIds(List<long> orderIds)
        {
            return this.GetList(x => orderIds.Contains(x.OrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
