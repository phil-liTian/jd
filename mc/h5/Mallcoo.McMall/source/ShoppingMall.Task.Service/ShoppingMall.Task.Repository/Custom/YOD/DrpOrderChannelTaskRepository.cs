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
    /// 分销单渠道生成任务
    /// </summary>
    public class DrpOrderChannelTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpOrderChannelTask, long>
    {
        public List<DrpOrderChannelTask> GetList(int count,int maxExecute)
        {
            var startTime=DateTime.Now.AddDays(-1);
            return GetList(x =>x.ExecuteTime>= startTime &&x.ExecuteCount<= maxExecute && (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail), sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: count);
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
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus)
            .Set(t => t.ExecuteTime, time).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, 1));

        }
    }
}
