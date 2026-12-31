using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom.TastingAct
{
    /// <summary>
    /// 品鉴会活动配置仓储
    /// </summary>
    public class TastingActConfigRepository : ShoppingMallCustomBaseRep_Mongo<TastingActConfig, string>
    {
        /// <summary>
        /// 获取指定商场下指定活动的配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public TastingActConfig GetByID(long mallID, string id)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);

            return Get(filter, GetBasicProjection());
        }

        /// <summary>
        /// 扣减可用库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public TastingActConfig DeductStore(long mallID, string id)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && x.StoreOverCount > 0);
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
        private ProjectionDefinition<TastingActConfig> GetBasicProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
