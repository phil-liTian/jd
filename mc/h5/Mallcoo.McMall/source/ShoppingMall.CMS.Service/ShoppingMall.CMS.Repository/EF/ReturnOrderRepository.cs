using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF
{
    public class ReturnOrderRepository : EFRepository<ReturnOrder, long>
    {
        public ReturnOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context,readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据订单Id集合获取对应的退单集合
        /// </summary>
        /// <param name="orderIds">订单Id集合</param>
        /// <returns></returns>
        public IQueryable<ReturnOrder> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            return base.GetList(x => orderIds.Contains(x.OrderID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 更具订单明细表ID获取对应的退单集合
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public IQueryable<ReturnOrder> GetListByOrderDetailId(long orderDetailId)
        {
            return base.GetList(x => x.OrderDetailID == orderDetailId);
        }
    }
}
