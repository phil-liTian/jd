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
    /// 猫酷券订单发券任务
    /// </summary>
    public class SendCouponTaskRepository : ShoppingMallBaseRepository_Mongo<SendCouponTask, string>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<SendCouponTask> GetTaskList(int limit, int executeCount)
        {
            return base.GetList(filterExp: x => x.ExcuteCount < executeCount && !x.IsSuccess, limit: limit);
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity"></param>
        public void FinishTask(SendCouponTask entity)
        {
            entity.UpdateTime = DateTime.Now;
            entity.ExcuteCount += 1;

            UpdateOne(x => x.ID == entity.ID
            , u => u.Set(m => m.IsSuccess, entity.IsSuccess).Set(m => m.FailMessage, entity.FailMessage)
            .Set(m => m.ExcuteCount, entity.ExcuteCount).Set(m => m.UpdateTime, entity.UpdateTime));
        }
    }
}
