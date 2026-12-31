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
    /// 订单定制明细
    /// </summary>
    public class OrderCustomizeDetailRepository : ShoppingMallCustomBaseRep_Mongo<OrderCustomizeDetail, long>
    {
        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<OrderCustomizeDetail> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }

        /// <summary>
        /// 获取指定订单集合对应的所有定制单明细集合
        /// </summary>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            var filter = Filter.Where(x => orderIds.Contains(x.COrderID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取订单明细对应的全部定制信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cOrderID"></param>
        /// <param name="cOrderDetailID"></param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderDetail(long mallID, long cOrderID, long cOrderDetailID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.COrderID == cOrderID && x.COrderDetailID == cOrderDetailID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 变更定制信息
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdatePropertyInfo(OrderCustomizeDetail detail, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == detail.ID);
            var update = Update.Set(x => x.Property1, detail.Property1).Set(x => x.Property2, detail.Property2).Set(x => x.Property3, detail.Property3)
                .Set(x => x.Photo1, detail.Photo1).Set(x => x.Photo2, detail.Photo2).Set(x => x.CustomConfigID, detail.CustomConfigID)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
