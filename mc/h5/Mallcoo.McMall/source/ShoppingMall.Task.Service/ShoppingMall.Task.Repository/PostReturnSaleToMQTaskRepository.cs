using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class PostReturnSaleToMQTaskRepository : ShoppingMallBaseRepository_Mongo<PostReturnSaleToMQTask, string>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<PostReturnSaleToMQTask> GetTaskList(int limit, int executeCount)
        {
            return base.GetList(x => x.ExcuteCount < executeCount && !x.IsSuccess);
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity"></param>
        public void FinishTask(PostReturnSaleToMQTask entity)
        {
            UpdateOne(x => x.ID == entity.ID
            , u => u.Set(m => m.IsSuccess, entity.IsSuccess).Set(m => m.Request, entity.Request).Set(m => m.Response, entity.Response)
            .Set(m => m.ExcuteCount, entity.ExcuteCount).Set(m => m.UpdateTime, entity.UpdateTime));
        }
    }
}
