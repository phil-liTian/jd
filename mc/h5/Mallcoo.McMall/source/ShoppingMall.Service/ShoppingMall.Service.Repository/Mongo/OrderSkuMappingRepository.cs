using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class OrderSkuMappingRepository : ShoppingMallBaseRepository_Mongo<OrderSkuMapping, long>
    {
        // <summary>
        /// 根据订单明细ID获取映射关系
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <returns></returns>
        public OrderSkuMapping GetByOrderDetailID(long orderDetailID)
        {
            return base.Get(x => x.OrderDetailID == orderDetailID);
        }
    }
}
