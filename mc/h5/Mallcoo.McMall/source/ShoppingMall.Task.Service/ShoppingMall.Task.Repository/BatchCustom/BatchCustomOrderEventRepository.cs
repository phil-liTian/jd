using MongoDB.Driver;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.BatchCustom
{
    /// <summary>
    /// 团单事件任务
    /// </summary>
    public class BatchCustomOrderEventRepository : ShoppingMallCustomBaseRep_Mongo<BatchCustomOrderEvent, long>
    {

        /// <summary>
        /// 获取待执行
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxExecute"></param>
        /// <returns></returns>
        public List<BatchCustomOrderEvent> GetList(int limit, int maxExecute)
        {
            var startTime = DateTime.Now.AddDays(-10);
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ExecuteCount < maxExecute && x.ExecuteTime >= startTime && x.ExecuteTime < DateTime.Now);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return this.GetList(filter: filter, sort: sort,limit:limit);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long id, Mallcoo.Lib.Enum.Status status, string msg) {
            this.UpdateOne(x => x.ID == id, x => x.Set(t => t.Status, status).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, 1).Set(t => t.ExecuteTime, DateTime.Now));
        }
    }
}
