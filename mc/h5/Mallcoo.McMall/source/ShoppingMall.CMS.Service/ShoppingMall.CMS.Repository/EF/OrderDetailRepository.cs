using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    public class OrderDetailRepository : EFRepository<OrderDetail, long>
    {
        public OrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context,readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据订单ID获取该订单下的订单详情集合
        /// </summary>
        /// <param name="oid">OrderID</param>
        /// <returns></returns>
        public IEnumerable<OrderDetail> GetList(long oid)
        {
            IEnumerable<OrderDetail> orderDetailListMogoCursor = base.GetList(x => x.OrderID == oid && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && x.OrderMode == OrderMode.Order);

            orderDetailListMogoCursor = orderDetailListMogoCursor.OrderByDescending(o => o.ID);
            return orderDetailListMogoCursor.ToList();
        }
    }
}
