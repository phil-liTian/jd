using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 积分抵现预算退还任务
    /// </summary>
    public class PointsCashBudgetReturnTaskRepository : ShoppingMallBaseRepository_Mongo<PointsCashBudgetReturnTask, long>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="count"></param>
        /// <param name="maxExecuteCount"></param>
        /// <returns></returns>
        public List<PointsCashBudgetReturnTask> GetList(int count, int maxExecuteCount)
        {
            //获取最近12个小时内、未执行成功、未达到最大执行次数的任务
            var filter = Filter.Where(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ExecuteCount < maxExecuteCount && x.ExecuteTime >= DateTime.Now.AddHours(-12));
            return GetList(filter, limit: count, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 结束任务执行
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="isSuccess">是否成功（true：成功，false：失败）</param>
        /// <param name="desc">描述</param>
        public void Finish(long id, ExecuteStatusEnum executeStatus, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteStatus, executeStatus).Set(x => x.Msg, desc).Set(x => x.ExecuteTime, DateTime.Now);
            UpdateOne(filter, update);
        }
    }
}
