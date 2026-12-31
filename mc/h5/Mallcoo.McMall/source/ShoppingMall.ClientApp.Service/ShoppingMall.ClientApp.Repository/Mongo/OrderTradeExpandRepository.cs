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
    /// 交易单拓展表
    /// </summary>
    public class OrderTradeExpandRepository : ShoppingMallBaseRepository_Mongo<OrderTradeExpand, long>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(OrderTradeExpand entity)
        {
            Insert(entity);
        }
    }
}
