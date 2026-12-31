using MongoDB.Driver;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.BatchCustom
{
    /// <summary>
    /// 批量下单生成定制单任务
    /// </summary>
    public class CreateCustomOrderTaskRepository : ShoppingMallCustomBaseRep_Mongo<CreateCustomOrderTask, long>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <returns></returns>
        public CreateCustomOrderTask GetTask() {
            var startTime = DateTime.Now.AddDays(-1);
            var filter = Filter.Where(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteCount < 2 &&x.ExecuteTime<DateTime.Now && startTime<x.ExecuteTime);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            var update = Update.Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing);
            return this.FindOneAndUpdate(filter, sort: sort, update: update);
        }

        public void UpdTask(long id, ExecuteStatusEnum executeStatus, string msg) {

            this.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Inc(t => t.ExecuteCount, 1).Set(t => t.ExecuteTime, DateTime.Now));
        }

    }
}
