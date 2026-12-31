using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    public class DrpCustomerBindTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpCustomerBindTask, long>
    {
        public DrpCustomerBindTask GetOne() {
            var filter = Filter.Where(x => (x.ExecuteStatus == ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.ExecuteTime < DateTime.Now && x.ExecuteCount<3);
            var update = Update.Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return this.FindOneAndUpdate(filter: filter, update: update, sort: sort);
        }


        public List<DrpCustomerBindTask> GetTasks(int limit)
        {
            var filter = Filter.Where(x => (x.ExecuteStatus == ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.ExecuteTime < DateTime.Now && x.ExecuteCount < 3);
            //var update = Update.Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return this.GetList(filter: filter, sort: sort,limit: limit);
        }


        public void UpdateTask(long taskId, ExecuteStatusEnum executeStatus, string msg,DateTime now) {
            this.UpdateOne(t => t.ID == taskId, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.Msg, msg).Set(t=>t.ExecuteTime, now));
        }
    }
}
