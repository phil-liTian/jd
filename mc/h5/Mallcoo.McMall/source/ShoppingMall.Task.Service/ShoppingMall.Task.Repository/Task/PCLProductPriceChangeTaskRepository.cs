using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class PCLProductPriceChangeTaskRepository : ShoppingMallBaseRepository_Mongo<PCLProductPriceChangeTask, long>
    {

        /// <summary>
        /// 获取一条可执行的任务
        /// </summary>
        /// <returns></returns>
        public PCLProductPriceChangeTask GetOne()
        {
            return Get(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing,sortExp:x=>x.ID,sortType:MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="executeStatus"></param>
        /// <param name="msg"></param>
        /// <param name="incPage"></param>
        public void UpdateTask(long taskId, ExecuteStatusEnum executeStatus, string msg, int incPage)
        {
            UpdateOne(x => x.ID == taskId, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.Msg, msg).Inc(t=>t.PageIndex,incPage).Set(t=>t.UpdateTime,DateTime.Now));
        }
    }
}
