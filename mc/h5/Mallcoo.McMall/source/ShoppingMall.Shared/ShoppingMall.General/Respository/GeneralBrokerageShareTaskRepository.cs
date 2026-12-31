using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.General.Respository
{
    /// <summary>
    /// 佣金分账任务表 仓储
    /// </summary>
    public class GeneralBrokerageShareTaskRepository : ShoppingMallBaseRepository_Mongo<BrokerageShareTask, string>
    {
        /// <summary>
        /// 确认收货，或者全部核销时候，推进任务至开始执行节点
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="receiptTime"></param>
        public BrokerageShareTask ProcessTask(long orderId, DateTime receiptTime)
        {
            var filter = Filter.Where(x => x.OrderID == orderId && x.ShareStatus == 1);
            var update = Update.Set(x => x.ShareTime, receiptTime.AddDays(15))//取收货时间+15天（维权时间）
                               .Set(x => x.ShareStatus, 2)
                               .Set(x => x.Desc, "已确认收货或全部核销")
                               .Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }
    }
}
