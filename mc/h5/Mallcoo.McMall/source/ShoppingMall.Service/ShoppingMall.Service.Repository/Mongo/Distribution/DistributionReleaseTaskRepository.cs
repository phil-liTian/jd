using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class DistributionReleaseTaskRepository : ShoppingMallBaseRepository_Mongo<DistributionReleaseTask, string>
    {
        /// <summary>
        /// 新增一条任务
        /// </summary>
        /// <param name="orderID"></param>
        public void AddTask(long dTradeID, DateTime receiptTime)
        {
            DistributionReleaseTask task = new DistributionReleaseTask()
            {
                DTradeID = dTradeID,
                FreeTime = receiptTime.AddDays(15)//取收货时间+15天（维权时间）
            };

            base.Insert(task);
        }
    }
}
