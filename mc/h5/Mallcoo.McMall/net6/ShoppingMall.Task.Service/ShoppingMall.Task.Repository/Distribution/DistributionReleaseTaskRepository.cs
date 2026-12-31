using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class DistributionReleaseTaskRepository : ShoppingMallBaseRepository_Mongo<DistributionReleaseTask, string>
    {
        /// <summary>
        /// 获取解冻时间已经到的任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<DistributionReleaseTask> GetTaskList(int limit, int executeCount)
        {
            return base.GetList(filterExp: x => x.FreeTime<=DateTime.Now && x.ExcuteCount < executeCount && !x.IsSuccess, limit: limit);
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity"></param>
        public void FinishTask(DistributionReleaseTask entity)
        {
            entity.ExcuteCount += 1;
            entity.UpdateTime = DateTime.Now;
            UpdateOne(x => x.ID == entity.ID, u => u
            .Set(m => m.IsSuccess, entity.IsSuccess)
            .Set(m => m.Request, entity.Request)
            .Set(m => m.Response, entity.Response)
            .Set(m => m.ExcuteCount, entity.ExcuteCount)
            .Set(m=>m.FreeTime,entity.FreeTime)
            .Set(m => m.UpdateTime, entity.UpdateTime));
        }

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
