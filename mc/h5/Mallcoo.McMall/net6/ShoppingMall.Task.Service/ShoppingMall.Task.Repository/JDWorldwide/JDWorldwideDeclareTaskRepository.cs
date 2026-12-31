using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.JDWorldwide
{
    /// <summary>
    /// 将猫酷清关信息推送至JD任务 仓储
    /// </summary>
    public class JDWorldwideDeclareTaskRepository : ShoppingMallBaseRepository_Mongo<JDWorldwideDeclareTask, string>
    {
        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void Add(long mallID, long orderID)
        {
            JDWorldwideDeclareTask entity = new JDWorldwideDeclareTask()
            {
                MallID = mallID,
                OrderID = orderID
            };
            entity.CreateTime = entity.UpdateTime = DateTime.Now;
        }


        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">批次数量</param>
        /// <param name="maxCount">最大执行次数</param>
        /// <returns></returns>
        public List<JDWorldwideDeclareTask> GetWaitList(int limit, int maxCount)
        {
            //获取最近两天内的待处理或处理失败的任务
            var filter = Filter.Where(x => !x.IsSuccess && x.Count < maxCount && x.LastExecTime <= DateTime.Now.AddMinutes(-2) && x.CreateTime >= DateTime.Now.AddDays(-2));

            return GetList(filter, limit: limit);
        }


        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isSuccess"></param>
        /// <param name="desc"></param>
        public void Finish(string id, bool? isSuccess, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Desc, desc).Inc(x => x.Count, 1).Set(x => x.LastExecTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);
            if (isSuccess.HasValue)
            {
                update = update.Set(x => x.IsSuccess, isSuccess.Value);
            }

            UpdateOne(filter, update);
        }
    }
}
