using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.Task
{
    /// <summary>
    /// 佣金分账任务表 仓储
    /// </summary>
    public class BrokerageShareTaskRepository : ShoppingMallBaseRepository_Mongo<BrokerageShareTask, string>
    {
        /// <summary>
        /// 获取解冻时间已经到的任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<BrokerageShareTask> GetTaskList(int limit, int executeCount)
        {
            return base.GetList(filterExp: x => x.ShareStatus == 2 && x.ShareTime <= DateTime.Now && x.ExcuteCount < executeCount && !x.IsSuccess, limit: limit);
        }

        /// <summary>
        /// 全部失败
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        public void AllFail(string id, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.ExcuteCount, 1).Set(x => x.IsSuccess, false).Set(x => x.ShareStatus, 3)
                .Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 延迟一天执行
        /// </summary>
        /// <param name="id"></param>
        public void DelayOneDay(string id,string desc= "分账失败，重置任务执行次数为0，延迟一天执行此任务")
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.ExcuteCount, 0).Set(x => x.ShareTime, DateTime.Now.AddDays(1))
                .Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 任务结束
        /// </summary>
        /// <param name="id"></param>
        /// <param name="shareTeamList"></param>
        /// <param name="shareStatus"></param>
        /// <param name="isSuccess"></param>
        /// <param name="desc"></param>
        public void Finish(string id, List<ShareTeam> shareTeamList, int shareStatus, bool isSuccess, string desc)
        {
            var filter = Filter.Where(x => x.ID == id && x.ShareStatus == 2);
            var update = Update.Set(x => x.IsSuccess, isSuccess).Set(x => x.ShareStatus, shareStatus)
                .Inc(x => x.ExcuteCount, 1).Set(x => x.ShareTeamList, shareTeamList)
                .Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
