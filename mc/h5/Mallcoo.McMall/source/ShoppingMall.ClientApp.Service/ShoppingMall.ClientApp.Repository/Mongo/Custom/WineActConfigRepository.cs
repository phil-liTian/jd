using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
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

            return Get(filter, GetBasicProjection());
        }

        /// <summary>
        /// 扣减可用库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public WineActConfig DeductStore(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.StoreOverCount > 0);
            var update = Update.Inc(x => x.StoreOverCount, -1).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 还原库存
        /// </summary>
        /// <param name="id"></param>
        public void RestoreStore(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.StoreOverCount, 1).Set(x => x.UpdateTime, DateTime.Now);
            UpdateOne(filter, update);
        }

        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<WineActConfig> GetBasicProjection()
        {
            return Projection.Include(x => x.MallID).Include(x => x.StoreCount).Include(x => x.StoreOverCount)
                .Include(x => x.RoundNo).Include(x => x.UserLimitCount).Include(x => x.ActStartTime).Include(x => x.ActEndTime);
        }
    }
}
