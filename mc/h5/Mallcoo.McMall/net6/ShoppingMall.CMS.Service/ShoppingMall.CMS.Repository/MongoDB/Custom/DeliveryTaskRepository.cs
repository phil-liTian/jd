using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 发货任务
    /// </summary>
    public class DeliveryTaskRepository : ShoppingMallCustomBaseRep_Mongo<DeliveryTask, long>
    {
        /// <summary>
        /// 获取指定订单的发货任务
        /// </summary>
        /// <param name="cOrderId"></param>
        /// <returns></returns>
        public DeliveryTask GetByOrderAndMail(long cOrderId)
        {
            var filter = Filter.Where(x => x.OrderID == cOrderId && x.OrderType == 1);
            return Get(filter);
        }
		#region 查询发货数据
        /// <summary>
        /// 获取最新的一条记录
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderType"></param>
        /// <returns></returns>
        public DeliveryTask GetByOrderID(long orderID,int orderType)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID, orderID),
                                Filter.Eq(x => x.OrderType,orderType)
                );
            return base.Get(filter: filter,sort:Sort.Descending(x => x.ID));
        }
        #endregion
    }
}
