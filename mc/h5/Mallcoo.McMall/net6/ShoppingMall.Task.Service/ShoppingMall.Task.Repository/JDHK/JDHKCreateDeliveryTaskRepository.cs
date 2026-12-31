using ShoppingMall.Entity.JDHK;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.JDHK
{
    /// <summary>
    /// 京东海库创建发货单任务表 仓储
    /// </summary>
    public class JDHKCreateDeliveryTaskRepository : ShoppingMallBaseRepository_Mongo<JDHKCreateDeliveryTask, string>
    {
        /// <summary>
        /// 获取一条当前可处理的任务
        /// </summary>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public JDHKCreateDeliveryTask GetOneWait(int maxCount)
        {
            //获取最近一天内、待处理且可现在执行的任务
            var filter = Filter.Where(x => x.HandlingStatus == 1 && x.Count < maxCount && (!x.IsLock || (x.IsLock && x.LockTime <= DateTime.Now.AddMinutes(2)))
            && x.ExecuteTime <= DateTime.Now && x.CreateTime >= DateTime.Now.AddDays(-1));
            var update = Update.Inc(x => x.Count, 1).Set(x => x.IsLock, true).Set(x => x.LockTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 任务结束（成功/终结）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        public void Finish(string id, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = GetBaseUpdate(desc, 3);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 任务失败
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        public void Fail(string id, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = GetBaseUpdate(desc, 3).Set(x => x.ExecuteTime, DateTime.Now.AddMinutes(5));

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 获取基础修改对象
        /// </summary>
        /// <param name="desc"></param>
        /// <param name="handlingStatus"></param>
        /// <returns></returns>
        private UpdateDefinition<JDHKCreateDeliveryTask> GetBaseUpdate(string desc, int handlingStatus)
        {
            return Update.Set(x => x.HandlingStatus, handlingStatus).Set(x => x.ExecuteTime, DateTime.Now.AddMinutes(5))
                .Set(x => x.IsLock, false).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Desc, desc);
        }

    }
}
