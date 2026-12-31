using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    /// <summary>
    /// 订单详情
    /// </summary>
    public class OrderDetailRepository : EFRepository<OrderDetail, long>
    {
        public OrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        { }
    }
}
