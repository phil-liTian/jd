using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 打印酒标、寄存标 仓储
    /// </summary>
    public class PrintWinTagTaskRepository : ShoppingMallCustomBaseRep_Mongo<PrintWinTagTask, long>
    {
        /// <summary>
        /// 重新处理 预生成酒标 任务
        /// </summary>
        /// <param name="cOrderId">定制单ID</param>
        /// <param name="mallID">商场ID</param>
        public void AgainReserveLable(long cOrderId, long mallID)
        {
            var filter = Filter.Where(x => x.OrderID == cOrderId && x.MallId == mallID && x.DeliverType == 5 && x.ExecuteStatus != 1);
            var update = Update.Set(x => x.ExecuteStatus, 1).Inc(x => x.ExecuteTotalCount, 1).Inc(x => x.ExecuteRemainCount, 1);

            UpdateOne(filter, update);
        }
    }
}
