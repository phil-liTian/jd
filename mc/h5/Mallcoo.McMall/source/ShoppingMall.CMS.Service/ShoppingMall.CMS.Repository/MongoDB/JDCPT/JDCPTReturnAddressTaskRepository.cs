using ShoppingMall.Entity.JDCPT;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB.JDCPT
{
    /// <summary>
    /// 抖店订单发货任务表仓储
    /// </summary>
    public class JDCPTReturnAddressTaskRepository : ShoppingMallBaseRepository_Mongo<JDCPTReturnAddressTask, string>
    {
        /// <summary>
        /// 重置指定退单的任务
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="returnOrderID">退单ID</param>
        /// <returns></returns>
        public JDCPTReturnAddressTask ResetByReturnOrder(long orderID, long returnOrderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID && x.ReturnOrderID == returnOrderID);
            var update = Update.Set(x => x.Count, 0).Set(x => x.TaskStatus, Enum.Task.TaskStatus.Wait)
                .Set(x => x.PlannedTime, DateTime.Now).Set(x => x.CreateTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }
    }
}
