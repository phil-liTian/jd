using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.LaXin
{
    /// <summary>
    /// 拉新任务
    /// </summary>
    public class StaffLaXinTaskRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinTask, long>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="Count"></param>
        /// <param name="maxExecuteCount"></param>
        /// <returns></returns>
        public List<StaffLaXinTask> GetList(int limit, int maxExecuteCount)
        {
            var startTime= DateTime.Now.AddDays(-1);
            var filter = Filter.Where(x => (x.ExecuteStatus == ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.ExecuteCount < maxExecuteCount && x.ExecuteTime > startTime);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, sort: sort,limit: limit);
        }

    }
}
