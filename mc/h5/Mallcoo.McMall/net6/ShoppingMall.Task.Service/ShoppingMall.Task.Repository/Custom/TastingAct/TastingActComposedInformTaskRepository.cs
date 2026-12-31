using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 酒局活动合成后消息通知任务表 仓储
    /// </summary>
    public class TastingActComposedInformTaskRepository : ShoppingMallCustomBaseRep_Mongo<TastingActComposedInformTask, string>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">获取数量</param>
        /// <param name="maxCount">最大执行次数</param>
        /// <returns></returns>
        public List<TastingActComposedInformTask> GetBatchWait(int limit, int maxCount)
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
    }
}
