using MongoDB.Driver;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.JDHK
{
    public class JDPOPNotifyTaskRepository : ShoppingMallBaseRepository_Mongo<JDPOPNotifyTask, string>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">获取数量</param>
        /// <param name="maxCount">最大执行次数</param>
        /// <returns></returns>
        public List<JDPOPNotifyTask> GetBatchWait(int limit, int maxCount)
        {
            //获取最近24个小时内、未执行成功、未达到最大执行次数的任务
            var filter = Filter.Where(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteCount < maxCount && x.ExecuteTime >= DateTime.Now.AddHours(-24));
            return GetList(filter, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 更新任务状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="msg"></param>
        public void UpdTask(string id, ExecuteStatusEnum executeStatus, string msg)
        {
            this.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Inc(t => t.ExecuteCount, 1).Set(t => t.ExecuteTime, DateTime.Now));
        }
    }
}
