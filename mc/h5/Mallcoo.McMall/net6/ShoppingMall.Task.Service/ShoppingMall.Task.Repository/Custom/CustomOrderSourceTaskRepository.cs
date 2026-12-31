using MongoDB.Driver;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 定制订单来源任务
    /// </summary>
    public class CustomOrderSourceTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderSourceTask, long>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">获取数量</param>
        /// <param name="maxCount">最大执行次数</param>
        /// <returns></returns>
        public List<CustomOrderSourceTask> GetBatchWait(int limit, int maxCount)
        {
            //获取最近24个小时内、未执行成功、未达到最大执行次数的任务
            var filter = Filter.Where(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ExecuteCount < maxCount && x.ExecuteTime >= DateTime.Now.AddHours(-24));
            return GetList(filter, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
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

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
