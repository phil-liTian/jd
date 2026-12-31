using ShoppingMall.Entity.JDHK;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.JDHK
{
    /// <summary>
    /// 京东国际资金出境任务表 仓储
    /// </summary>
    public class JDHKFundOverseaTaskRepository : ShoppingMallBaseRepository_Mongo<JDHKFundOverseaTask, string>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public List<JDHKFundOverseaTask> GetBatchWait(int limit, int maxCount)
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
        public void Finish(string id, string fundOverseaOrderId, bool isSuccess, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.Count, 1).Set(x => x.IsSuccess, isSuccess).Set(x => x.Desc, desc)
                .Set(t=>t.FundOverseaOrderId, fundOverseaOrderId)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
