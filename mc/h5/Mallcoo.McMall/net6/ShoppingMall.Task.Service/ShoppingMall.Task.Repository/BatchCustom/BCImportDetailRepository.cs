using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.BatchCustom
{
    /// <summary>
    /// 批量定制单 订单取消任务
    /// </summary>
    public class BatchCustomOrderCancelTaskRepository : ShoppingMallCustomBaseRep_Mongo<BatchCustomOrderCancelTask, long>
    {

        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<BatchCustomOrderCancelTask> GetTaskList(int limit, int executeCount,DateTime timeout)
        {
            //batchCustomOrderCancelTaskRep.GetList(x => (x.OrderTime < timeout && !x.CancelTime.HasValue) || (x.CancelTime.HasValue && x.CancelTime.Value < DateTime.Now));

            var tasks = base.GetList(filterExp: x => (x.OrderTime < timeout && !x.CancelTime.HasValue) || (x.CancelTime.HasValue && x.CancelTime.Value < DateTime.Now) &&
            x.ExcuteCount < executeCount && !x.IsProcessing, limit: limit);

            var taskIDs = tasks.Select(r => r.ID).ToList();

            base.UpdateMany(x => taskIDs.Contains(x.ID), u => u.Set(x => x.IsProcessing, true));

            return tasks;
        }

        /// <summary>
        /// 订单取消后/订单支付成功后，需要删除任务
        /// </summary>
        /// <param name="orderIds"></param>
        public void FinishTask(List<long> orderIds)
        {
            if (orderIds == null || orderIds.Count == 0)
            {
                return;
            }
            DeleteMany(x => orderIds.Contains(x.OrderId));
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity"></param>
        public void FailTask(long orderId, string FailMessage)
        {
            UpdateOne(x => x.OrderId == orderId
            , u => u.Set(m => m.FailMessage, FailMessage)
            .Inc(m => m.ExcuteCount, 1).Set(m => m.UpdateTime, DateTime.Now)
            .Set(m => m.IsProcessing, false));
        }
    }
}
