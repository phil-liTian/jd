using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 定制单
    /// </summary>
    public class CustomOrderRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrder, long>
    {
        #region 关闭订单
        /// <summary>
        /// 关闭订单
        /// </summary>
        /// <param name="orderId">Order.ID</param>
        public void Cancel(long orderTradeId)
        {
            var filter = Filter.Where(x => x.OrderTradeID == orderTradeId);
            var update = Update.Set(x => x.COrderStatus, Enum.Custom.COrderStatus.SystemClose).Set(x => x.UpdateTime, DateTime.Now);

            UpdateMany(filter, update);
        }


        #endregion

        /// <summary>
        /// 获取定制单列表（仅返回部分字段）
        /// </summary>
        /// <param name="corderIds"></param>
        /// <returns></returns>
        public List<CustomOrder> GetList(List<long> corderIds)
        {
            var filter = Filter.Where(x => corderIds.Contains(x.ID));
            var project = Projection.Include(x => x.ID).Include(x => x.OrderNo);
            return GetList(filter: filter, projection: project);
        }
    }
}
