using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.LaXin;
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
    /// 商户秒杀活动上线通知任务
    /// </summary>
    public class ShopSeckillMessageTaskRepository : ShoppingMallBaseRepository_Mongo<ShopSeckillMessageTask, long>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="Count"></param>
        /// <param name="maxExecuteCount"></param>
        /// <returns></returns>
        public List<ShopSeckillMessageTask> GetList(int limit, int maxExecuteCount)
        {
            var startTime = DateTime.Now.AddDays(-1);
            var filter = Filter.Where(x => (x.ExecuteStatus == ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.ExecuteCount < maxExecuteCount && x.ExecuteTime > startTime);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, sort: sort, limit: limit);
        }

    }
}
