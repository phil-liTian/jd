using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 定制单 明细 
    /// </summary>
    public class CustomOrderDetailRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderDetail, long>
    {

        public List<CustomOrderDetail> GetDetailByOrderId(long mallID, long cOrderID, List<long> cOrderDetailIds)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.COrderID == cOrderID);
            if (cOrderDetailIds != null && cOrderDetailIds.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => cOrderDetailIds.Contains(x.ID)));
            }
            return GetList(filter: filter, projection: GetBaseProjection());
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
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<CustomOrderDetail> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
