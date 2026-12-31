using MongoDB.Driver;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository.JD
{
    /// <summary>
    /// 京东菁选订单查询结果任务
    /// </summary>
    public class JDJXOrderQueryTaskRepository : ShoppingMallBaseRepository_Mongo<JDJingXuanOrderQueryTask, long>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">获取数量</param>
        /// <param name="maxCount">最大执行次数</param>
        /// <returns></returns>
        public List<JDJingXuanOrderQueryTask> GetBatchWait(int limit, int maxCount)
        {
            //获取最近24个小时内、未执行成功、未达到最大执行次数的任务
            var filter = Filter.Where(x => (x.ExecuteStatus == ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.ExecuteCount < maxCount && x.ExecuteTime >= DateTime.Now.AddHours(-24) && x.ExecuteTime < DateTime.Now);
            var sort = Sort.Ascending(x => x.ID);
            return GetList(filter, limit: limit, sort: sort);
        }

        /// <summary>
        /// 更细任务状态
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="desc">描述</param>
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, string desc, int ecount = 1, DateTime? executeTime = null)
        {
            if (!executeTime.HasValue)
            {
                executeTime = DateTime.Now;
            }
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.ExecuteCount, ecount).Set(x => x.ExecuteStatus, executeStatus).Set(x => x.Msg, desc).Set(x => x.ExecuteTime, executeTime);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
