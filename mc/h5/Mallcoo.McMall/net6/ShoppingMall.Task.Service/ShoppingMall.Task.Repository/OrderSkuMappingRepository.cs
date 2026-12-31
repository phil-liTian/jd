using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 猫酷订单与第三方订单关联表 仓储
    /// </summary>
    public class OrderSkuMappingRepository : ShoppingMallBaseRepository_Mongo<OrderSkuMapping, long>
    {
        /// <summary>
        /// 根据猫酷订单ID获取对应的关联集合
        /// </summary>
        /// <param name="orderIDs">猫酷订单ID集合</param>
        /// <param name="productSource3TP">第三方渠道</param>
        /// <returns></returns>
        public List<OrderSkuMapping> GetListByOrderIDs(IEnumerable<long> orderIDs, ProductSource3TP productSource3TP)
        {
            var filter = Filter.Where(x => orderIDs.Contains(x.OrderID) && x.ProductSource3TP == productSource3TP);
            return GetList(filter);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<OrderSkuMapping> GetListByOrderId(long orderId)
        {
            return GetList(x => x.OrderID == orderId);
        }

        /// <summary>
        /// 根据第三方订单编号获取对应的关联集合
        /// </summary>
        /// <param name="tpOrderNo"></param>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public List<OrderSkuMapping> GetListByTpNo(string tpOrderNo, ProductSource3TP productSource3TP)
        {
            var filter = Filter.Where(x => x.ThirdPartyOrderNo == tpOrderNo && x.ProductSource3TP == productSource3TP);
            return GetList(filter);
        }

        /// <summary>
        /// 根据第三方父订单编号获取对应的关联集合
        /// </summary>
        /// <param name="parentTpOrderNo"></param>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public List<OrderSkuMapping> GetListByParentTpNo(string parentTpOrderNo, ProductSource3TP productSource3TP)
        {
            var filter = Filter.Where(x => x.ParentTPOrderNo == parentTpOrderNo && x.ProductSource3TP == productSource3TP);
            return GetList(filter);
        }

        /// <summary>
        /// 批量删除指定的第三方订单关系
        /// </summary>
        /// <param name="tpOrderNo"></param>
        /// <param name="productSource3TP"></param>
        public void DeleteManyByTpNo(string tpOrderNo, ProductSource3TP productSource3TP)
        {
            var filter = Filter.Where(x => x.ThirdPartyOrderNo == tpOrderNo && x.ProductSource3TP == productSource3TP);

            DeleteMany(filter);
        }

        /// <summary>
        /// 更新对应的第三方订单编号
        /// </summary>
        /// <param name="parentTpNo"></param>
        /// <param name="productSource3TP"></param>
        /// <param name="newTpOrderNo"></param>
        /// <param name="tpSkuIds"></param>
        public void UpdateTpOrderNo(string parentTpNo, ProductSource3TP productSource3TP, string newTpOrderNo, List<long> tpSkuIds)
        {
            var filter = Filter.Where(x => x.ParentTPOrderNo == parentTpNo && x.ProductSource3TP == productSource3TP && tpSkuIds.Contains(x.ThirdPartySkuID));
            var update = Update.Set(x => x.ThirdPartyOrderNo, newTpOrderNo);

            UpdateMany(filter, update);
        }

        /// <summary>
        /// 更新为出库
        /// </summary>
        /// <param name="tpOrderNo"></param>
        /// <param name="productSource3TP"></param>
        public void UpdateToSend(string tpOrderNo, ProductSource3TP productSource3TP)
        {
            var filter = Filter.Where(x => x.ThirdPartyOrderNo == tpOrderNo && x.ProductSource3TP == productSource3TP && x.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Send);
            var update = Update.Set(x => x.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Send);

            UpdateMany(filter, update);
        }
    }
}
