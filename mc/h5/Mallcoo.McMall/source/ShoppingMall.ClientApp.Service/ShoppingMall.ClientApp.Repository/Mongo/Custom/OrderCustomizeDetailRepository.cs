using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制单定制明细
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
        /// 获取指定订单对应的定制单明细集合
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderId(long orderId)
        {
            var filter = Filter.Where(x => x.COrderID == orderId && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取指定订单对应的定制单明细集合
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderItemId(List<long> orderItemIds)
        {
            var filter = Filter.Where(x => orderItemIds.Contains(x.COrderDetailID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取指定订单对应的定制单明细集合
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderId(long orderId, long orderDetailId)
        {
            var filter = Filter.Where(x => x.COrderID == orderId && x.COrderDetailID == orderDetailId && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return GetList(filter, GetBaseProjection());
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
        /// 变更定制的属性信息
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdatePropertyInfo(OrderCustomizeDetail detail, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == detail.ID);
            UpdateOne(filter, GetPropertyUpdate(detail, updateID, updateName));
        }

        /// <summary>
        /// 变更定制的属性信息和字体信息
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdatePropertyAndFont(OrderCustomizeDetail detail, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == detail.ID);
            var update = GetPropertyUpdate(detail, updateID, updateName);
            update = update.Set(x => x.FontAttr, detail.FontAttr);
            this.UpdateOne(filter, update);
        }

        /// <summary>
        /// 获取属性的修改对象
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        private UpdateDefinition<OrderCustomizeDetail> GetPropertyUpdate(OrderCustomizeDetail detail, long updateID, string updateName)
        {
            return Update.Set(x => x.Property1, detail.Property1).Set(x => x.Property2, detail.Property2).Set(x => x.Property3, detail.Property3)
                .Set(x => x.Photo1, detail.Photo1).Set(x => x.Photo2, detail.Photo2).Set(x => x.CustomConfigID, detail.CustomConfigID)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);
        }
    }
}
