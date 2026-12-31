using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP
{
    /// <summary>
    /// 发货任务
    /// </summary>
    public class DeliveryTaskRepository : ShoppingMallCustomBaseRep_Mongo<DeliveryTask, long>
    {
        /// <summary>
        /// 获取指定订单的未失败的发货任务
        /// </summary>
        /// <param name="cOrderId"></param>
        /// <param name="orderType"></param>
        /// <returns></returns>
        public bool ExistsNotFailByOrderAndMail(long cOrderId, int orderType)
        {
            var filter = Filter.Where(x => x.OrderID == cOrderId && x.OrderType == orderType && x.ExecuteStatus != 15);
            return Exists(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}
