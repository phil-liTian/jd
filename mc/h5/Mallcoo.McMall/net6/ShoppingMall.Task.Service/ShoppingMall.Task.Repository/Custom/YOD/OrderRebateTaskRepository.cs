using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository.Custom.YOD
{

    /// <summary>
    /// 积分返点任务
    /// </summary>
    public class OrderRebateTaskRepository : ShoppingMallCustomBaseRep_Mongo<OrderRebateTask, long>
    {
        public List<OrderRebateTask> GetList(int count)
        {
            return GetList(x => (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail)&& x.ExecuteCount<10,  sortExp: x => x.ExecuteTime, sortType: SortType.Ascending, limit: count);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="time"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, DateTime time, string msg)
        {
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.ExecuteTime, time).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, 1));
        }
    }
}
