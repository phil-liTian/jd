using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using Mallcoo.Lib.Entity;
using Mall.Entity;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 第三方订单关联关系
    /// </summary>
    public class OrderSkuMappingRepository : ShoppingMallBaseRepository_Mongo<OrderSkuMapping, long>
    {
        /// <summary>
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
