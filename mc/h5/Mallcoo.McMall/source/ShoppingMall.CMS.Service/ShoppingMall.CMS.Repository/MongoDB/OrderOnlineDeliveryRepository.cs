using MongoDB.Driver;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 订单线上发货记录
    /// </summary>
    public class OrderOnlineDeliveryRepository : ShoppingMallBaseLogRepository_Mongo<OrderOnlineDelivery, long>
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
    }
}
