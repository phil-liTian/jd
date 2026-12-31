using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制单 明细 
    /// </summary>
    public class CustomOrderDetailRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderDetail, long>
    {
        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<CustomOrderDetail> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
        /// <summary>
        /// 获取指定订单集合下 对应的订单明细集合
        /// </summary>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            var filter = Filter.Where(x => orderIds.Contains(x.COrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取指定订单对应的明细集合
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetListByOrderId(List<long> orderIds)
        {
            var filter = Filter.Where(x => orderIds.Contains(x.COrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取指定订单集合下 对应的售后订单明细集合
        /// </summary>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetRefundListByOrderIds(IEnumerable<long> orderIds)
        {
            var baseFilter = Filter.Where(x => orderIds.Contains(x.COrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var refundFilter = Filter.Where(x => x.COrderDetailStatus == COrderDetailStatus.Refunding || x.COrderDetailStatus == COrderDetailStatus.Refunded
            || x.COrderDetailStatus == COrderDetailStatus.SaleAftering || x.COrderDetailStatus == COrderDetailStatus.SaleAftered);
            var filter = Filter.And(baseFilter, refundFilter);

            return GetList(filter, GetBaseProjection());
        }


        /// <summary>
        /// 根据原orderID查找
        /// </summary>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetListByOrlOrderId(long orderId)
        {
            var filter = Filter.Where(x => x.OrderID==orderId && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取指定定制单明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cOrderID"></param>
        /// <param name="cOrderDetailId"></param>
        /// <returns></returns>
        public CustomOrderDetail GetDetailById(long mallID, long cOrderID, long cOrderDetailId)
        {
            var filter = Filter.Where(x => x.ID == cOrderDetailId && x.MallID == mallID && x.COrderID == cOrderID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return Get(filter, GetBaseProjection());

        }
    }
}
