using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Task
{
    /// <summary>
    /// 订单生成事件任务
    /// </summary>
    public class OrderCreateEventTaskRepository : ShoppingMallBaseRepository_Mongo<OrderCreateEventTask, long>
    {
        /// <summary>
        /// 获取执行任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxTimes"></param>
        /// <returns></returns>
        public List<OrderCreateEventTask> GetList(int limit,int maxTimes) {
            var startTime = DateTime.Now.AddDays(-1);
            var filter = Filter.Where(x => (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.ExecuteFail)
            && x.ExecuteCount < maxTimes && x.ExecuteTime> startTime);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, sort: sort);
        }
    }
}
