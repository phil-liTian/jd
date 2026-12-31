using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 券订单明细
    /// </summary>
    public class CouponOrderDetailRepository : ShoppingMallBaseRepository_Mongo<CouponOrderDetail, long>
    {
        /// <summary>
        /// 获取可以随意退或过期退的 订单Id
        /// </summary>
        /// <returns></returns>
        public List<CouponOrderDetail> GetCanRefundOrderIds(Expression<Func<CouponOrderDetail, bool>> filterExp)
        {
            var project = Projection.Include(t => t.OrderID).Include(t => t.OrderDetailID)
                .Include(t => t.AnyRefund).Include(t => t.ExpireAutoRefund).Include(x => x.VCode);
            return GetList(filterExp, project);
        }

        /// <summary>
        /// 根据订单明细id集合获取
        /// </summary>
        /// <param name="orderDetailIds"></param>
        /// <returns></returns>
        public List<CouponOrderDetail> GetByOrderDetailIds(List<long> orderDetailIds)
        {
            var filterExp = Filter.Where(x => orderDetailIds.Contains(x.OrderDetailID));
            var project = Projection.Include(t => t.OrderID).Include(t => t.OrderDetailID)
                   .Include(t => t.AnyRefund).Include(t => t.ExpireAutoRefund).Include(x => x.VCode);
            return GetList(filterExp, project, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
