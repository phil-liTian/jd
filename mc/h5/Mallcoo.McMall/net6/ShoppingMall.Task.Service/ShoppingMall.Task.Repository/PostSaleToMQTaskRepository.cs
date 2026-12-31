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
    public class PostSaleToMQTaskRepository : ShoppingMallBaseRepository_Mongo<PostSaleToMQTask, string>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public List<PostSaleToMQTask> GetTaskList(int limit, int executeCount)
        {
            //任务重试间隔（单位：分钟）
            return base.GetList(x => x.ExcuteCount < executeCount && !x.IsSuccess);
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity"></param>
        public void FinishTask(PostSaleToMQTask entity)
        {
            UpdateOne(x => x.ID == entity.ID
            , u => u.Set(m => m.IsSuccess, entity.IsSuccess).Set(m => m.Request, entity.Request).Set(m => m.Response, entity.Response)
            .Set(m => m.ExcuteCount, entity.ExcuteCount).Set(m => m.UpdateTime, entity.UpdateTime));
        }
    }
}
