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
    /// <summary>
    /// 员工代下单回滚
    /// </summary>
    public class StaffSubmitRollbackTaskRepository : ShoppingMallCustomBaseRep_Mongo<StaffSubmitRollbackTask, long>
    {

        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxExecuteCount"></param>
        /// <returns></returns>
        public List<StaffSubmitRollbackTask> GetList(int limit,int maxExecuteCount=3) {
            var startTime = DateTime.Now.AddDays(-3);
            var filter = Filter.Where(x => x.ExecuteCount < maxExecuteCount && x.ExecuteStatus ==ExecuteStatusEnum.WaitExecute &&x.ExecuteTime> startTime && x.ExecuteTime < DateTime.Now);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            var project = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.TradeID).Include(x => x.CustomNbr).Include(x => x.UID).Include(x=>x.ExecuteCount);
            return GetList(filter: filter, sort: sort, projection: project, limit: limit);
        
        }

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, string msg) {
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus)
            .Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1).Set(t => t.Msg, msg));
        }
    }
}
