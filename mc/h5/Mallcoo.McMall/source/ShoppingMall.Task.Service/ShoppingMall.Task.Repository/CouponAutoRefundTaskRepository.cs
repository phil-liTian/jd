using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 订单券自动过期退款任务
    /// </summary>
    public class CouponAutoRefundTaskRepository : ShoppingMallBaseRepository_Mongo<CouponAutoRefundTask, long>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<CouponAutoRefundTask> GetTaskList(int limit, int executeCount)
        {
            var tasks= base.GetList(filterExp: x => x.ExcuteCount < executeCount&& x.UpdateTime<DateTime.Now && !x.IsSuccess && !x.IsProcessing, sortType:MongoDB.Repository.SortType.Ascending,sortExp:x=>x.UpdateTime,limit: limit);

            var taskIDs = tasks.Select(r => r.ID).ToList();

            base.UpdateMany(x => taskIDs.Contains(x.ID), u => u.Set(x => x.IsProcessing, true));

            return tasks;
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity"></param>
        public void FinishTask(CouponAutoRefundTask entity,string FailMessage, bool isSuccess,DateTime? updateTime=null,int excuteCount=1)
        {
            entity.UpdateTime = DateTime.Now;
            if (updateTime.HasValue) {
                entity.UpdateTime =updateTime.Value;
            }
            entity.ExcuteCount += excuteCount;

            UpdateOne(x => x.ID == entity.ID
            , u => u.Set(m => m.IsSuccess, isSuccess).Set(m => m.FailMessage, FailMessage)
            .Set(m => m.ExcuteCount, entity.ExcuteCount).Set(m => m.UpdateTime, entity.UpdateTime)
            .Set(m => m.IsProcessing, false));
        }
    }
}
