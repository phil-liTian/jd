using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace ShoppingMall.Service.Repository.EF
{
    /// <summary>
    /// 订单交易单流水Repository
    /// </summary>
    public class OrderTradeDetailRepository : EFRepository<OrderTradeDetail, long>
    {
        public OrderTradeDetailRepository(DbContext context) : base(context) { }

        /// <summary>
        /// 新增订单交易流水对象
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public OrderTradeDetail Add(OrderTradeDetail entity)
        {
            return base.Insert(entity);
        }
    }
}
