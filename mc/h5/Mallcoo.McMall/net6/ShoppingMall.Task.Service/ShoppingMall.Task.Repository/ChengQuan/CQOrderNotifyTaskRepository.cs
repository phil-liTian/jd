using MongoDB.Driver;
using ShoppingMall.Entity.Fulu;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.ChengQuan
{
    /// <summary>
    /// 橙券通知任务
    /// </summary>
    public class CQOrderNotifyTaskRepository : ShoppingMallBaseRepository_Mongo<ChengQuanOrderNotifyTask, long>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">获取数量</param>
        /// <param name="maxCount">最大执行次数</param>
        /// <returns></returns>
        public List<ChengQuanOrderNotifyTask> GetBatchWait(int limit, int maxCount)
        {
            //获取最近24个小时内、未执行成功、未达到最大执行次数的任务
            var filter = Filter.Where(x => (x.ExecuteStatus == ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.ExecuteCount < maxCount && x.ExecuteTime >= DateTime.Now.AddHours(-24) && x.ExecuteTime < DateTime.Now);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter, limit: limit, sort: sort);
        }

        /// <summary>
        /// 更细任务状态
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="desc">描述</param>
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteStatus, executeStatus).Set(x => x.Msg, desc).Set(x => x.ExecuteTime, DateTime.Now);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
