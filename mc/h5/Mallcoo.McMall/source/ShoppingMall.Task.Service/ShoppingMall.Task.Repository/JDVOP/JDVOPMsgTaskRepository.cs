using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.JDVOP
{
    /// <summary>
    /// VOP消息实体仓储
    /// </summary>
    public class JDVOPMsgTaskRepository : ShoppingMallBaseRepository_Mongo<JDVOPMsgTask, string>
    {
        /// <summary>
        /// 批量新增任务
        /// </summary>
        /// <param name="entityList"></param>
        public void AddBatch(List<JDVOPMsgTask> entityList)
        {
            InsertBatch(entityList);
        }

        /// <summary>
        /// 批量回滚
        /// </summary>
        /// <param name="entityList"></param>
        public void RollBackBatch(List<JDVOPMsgTask> entityList)
        {
            if (entityList.Count == 0)
            {
                return;
            }
            IEnumerable<string> ids = entityList.Select(m => m.ID);
            var filter = Filter.Where(x => ids.Contains(x.ID));

            DeleteMany(filter);
        }


        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="typeList"></param>
        /// <param name="maxCount"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<JDVOPMsgTask> GetWaitList(List<JDVOPMsgType> typeList, int maxCount, int limit)
        {
            //指定类别下、最近创建、未成功、未达到最大执行次数、未被锁定或锁定超时的任务
            var filter = Filter.Where(x => typeList.Contains(x.Type) && x.CreateTime >= DateTime.Now.AddMonths(-3) && !x.IsSuccess && x.Count < maxCount
            && (!x.IsLock || (x.IsLock && x.LockTime <= DateTime.Now.AddMinutes(-2))));

            return GetList(filter, limit: limit);
        }

        /// <summary>
        /// 任务处理中
        /// </summary>
        /// <param name="id"></param>
        public void Process(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.Count, 1).Set(x => x.IsLock, true).Set(x => x.LockTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isSuccess"></param>
        /// <param name="desc"></param>
        public void Finish(string id, bool isSuccess, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.IsSuccess, isSuccess).Set(x => x.Desc, desc).Set(x => x.IsLock, false).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
