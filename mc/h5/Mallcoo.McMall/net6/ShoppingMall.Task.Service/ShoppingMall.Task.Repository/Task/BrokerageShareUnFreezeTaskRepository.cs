using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.Task
{
    /// <summary>
    /// 佣金分账解冻任务表 仓储
    /// </summary>
    public class BrokerageShareUnFreezeTaskRepository : ShoppingMallBaseRepository_Mongo<BrokerageShareUnFreezeTask, string>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public List<BrokerageShareUnFreezeTask> GetWaitList(int limit, int maxCount)
        {
            var filter = Filter.Where(x => !x.IsSuccess && x.ExcuteCount < maxCount && x.CreateTime >= DateTime.Now.AddDays(-1) && x.ExcuteTime <= DateTime.Now);
            return GetList(filter, limit: limit);
        }

        /// <summary>
        /// 新增任务
        /// </summary>
        /// <param name="entity"></param>
        public void Add(BrokerageShareUnFreezeTask entity)
        {
            Insert(entity);
        }


        /// <summary>
        /// 任务执行结束
        /// </summary>
        /// <param name="id"></param>
        /// <param name="response"></param>
        /// <param name="isSuccess"></param>
        public void Finish(string id, string response, bool isSuccess,int excuteCount=1)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.ExcuteCount, excuteCount).Set(x => x.IsSuccess, isSuccess)
                .Set(x => x.Response, response).Set(x => x.UpdateTime, DateTime.Now);
            //如果任务失败，则下次需要延时执行
            if (!isSuccess)
            {
                update = update.Set(x => x.ExcuteTime, DateTime.Now.AddMinutes(30));
            }

            UpdateOne(filter, update);
        }
    }
}
