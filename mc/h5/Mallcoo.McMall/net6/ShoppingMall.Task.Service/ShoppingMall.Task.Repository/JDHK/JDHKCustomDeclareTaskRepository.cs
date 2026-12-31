using ShoppingMall.Entity.JDHK;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum;

namespace ShoppingMall.Task.Repository.JDHK
{
    /// <summary>
    /// 支付单清关任务表 仓储
    /// </summary>
    public class JDHKCustomDeclareTaskRepository : ShoppingMallBaseRepository_Mongo<JDHKCustomDeclareTask, string>
    {
        /// <summary>
        /// 新增一条指定订单的任务数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="productSource3TP"></param>
        public void Add(long mallID, long orderID, ProductSource3TP productSource3TP)
        {
            JDHKCustomDeclareTask entity = new JDHKCustomDeclareTask()
            {
                MallID = mallID,
                OrderID = orderID,
                ProductSource3TP = productSource3TP,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            Insert(entity);
        }


        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public List<JDHKCustomDeclareTask> GetBatchWait(int limit, int maxCount)
        {
            //获取最近一天，可执行的一批任务
            var filter = Filter.Where(x => x.Count < maxCount && !x.IsSuccess && x.CreateTime >= DateTime.Now.AddDays(-1) && x.UpdateTime <= DateTime.Now.AddMinutes(1));
            return GetList(filter, limit: limit);
        }

        /// <summary>
        /// 任务执行结束
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isSuccess"></param>
        /// <param name="desc"></param>
        public void Finish(string id, bool isSuccess, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.Count, 1).Set(x => x.IsSuccess, isSuccess).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
