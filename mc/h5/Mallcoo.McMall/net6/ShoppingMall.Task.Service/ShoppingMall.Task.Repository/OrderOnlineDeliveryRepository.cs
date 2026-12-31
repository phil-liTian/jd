using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 订单线上发货记录
    /// </summary>
    public class OrderOnlineDeliveryRepository : ShoppingMallBaseRepository_Mongo<OrderOnlineDelivery, long>
    {
    }
}
