using MongoDB.Driver;
using ShoppingMall.Entity.Group;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Group
{
    public class GroupImportMallProductRecordRepository : ShoppingMallBaseRepository_Mongo<GroupImportMallProductRecord, long>
    {
        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="maxExecatueCount"></param>
        /// <returns></returns>
        public GroupImportMallProductRecord GetTask(int maxExecatueCount)
        {
            DateTime startTime = DateTime.Now.AddDays(-2);
            DateTime endTime = DateTime.Now;
            var filter = Filter.Where(x => (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.ExecuteFail)
            && startTime < x.ExecuteTime && x.ExecuteTime < endTime && x.ExecuteCount < maxExecatueCount);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            var update = Update.Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.Executing);
            return this.FindOneAndUpdate(filter, sort: sort, update: update);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="msg"></param>
        public void UpdTask(long id, ExecuteStatusEnum executeStatus, string msg)
        {

            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Msg, msg).Set(x => x.ExecuteStatus, executeStatus).Set(x => x.ExecuteTime, DateTime.Now);
            this.UpdateOne(filter, update);
        }

    }
}
