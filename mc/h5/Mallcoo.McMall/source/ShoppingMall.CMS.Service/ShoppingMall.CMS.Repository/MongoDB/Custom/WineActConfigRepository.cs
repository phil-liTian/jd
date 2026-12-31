using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 酒局活动配置仓储
    /// </summary>
    public class WineActConfigRepository : ShoppingMallCustomBaseRep_Mongo<WineActConfig, string>
    {
        /// <summary>
        /// 获取指定商场的配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public WineActConfig GetByMall(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var projection = Projection.Include(x => x.MallID).Include(x => x.StoreCount).Include(x => x.StoreOverCount)
                .Include(x => x.RoundNo).Include(x => x.UserLimitCount).Include(x => x.ActStartTime).Include(x => x.ActEndTime);

            return Get(filter, projection);
        }

        /// <summary>
        /// 新增一条配置数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(WineActConfig entity)
        {
            Insert(entity);
        }

        /// <summary>
        /// 变更指定配置信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storeCount"></param>
        /// <param name="deductStore"></param>
        /// <param name="roundNo"></param>
        /// <param name="userLimitCount"></param>
        /// <param name="actStartTime"></param>
        /// <param name="actEndTime"></param>
        /// <param name="updateId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public WineActConfig UpdateConfig(string id, int storeCount, int deductStore, string roundNo, int userLimitCount, DateTime actStartTime, DateTime actEndTime, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.ID == id);
            if (deductStore < 0)
            {
                filter &= Filter.Where(x => x.StoreOverCount >= Math.Abs(deductStore));
            }
            var update = Update.Inc(x => x.StoreOverCount, deductStore).Set(x => x.StoreCount, storeCount)
                .Set(x => x.RoundNo, roundNo).Set(x => x.UserLimitCount, userLimitCount).Set(x => x.ActStartTime, actStartTime).Set(x => x.ActEndTime, actEndTime)
                .Set(x => x.UpdatorID, updateId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }


        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public WineActConfig ResetStore(string id, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.StoreCount, 0).Set(x => x.StoreOverCount, 0)
                .Set(x => x.UpdatorID, updateId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }
    }
}
