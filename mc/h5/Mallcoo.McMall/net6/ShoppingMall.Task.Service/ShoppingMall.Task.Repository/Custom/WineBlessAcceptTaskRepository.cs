using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    public class WineBlessAcceptTaskRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessAcceptTask, string>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">获取数量</param>
        /// <param name="maxCount">最大执行次数</param>
        /// <returns></returns>
        public List<WineBlessAcceptTask> GetBatchWait(int limit, int maxCount)
        {
            //获取最近12个小时内、未执行成功、未达到最大执行次数的任务
            var filter = Filter.Where(x => !x.IsSuccess && x.Count < maxCount && x.CreateTime >= DateTime.Now.AddHours(-12));

            return GetList(filter, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 结束任务执行
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="isSuccess">是否成功（true：成功，false：失败）</param>
        /// <param name="desc">描述</param>
        public void Finish(string id, bool isSuccess, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.Count, 1).Set(x => x.IsSuccess, isSuccess).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
        /// <summary>
        /// 失败更新任务执行
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="isSuccess">是否成功（true：成功，false：失败）</param>
        /// <param name="desc">描述</param>
        public void FailueUpdate(string id, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.Count, 1).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
