using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository
{
    /// <summary>
    /// 抖音小程序配置
    /// </summary>
    public class TiktokAppletConfigRepository : ShoppingMallBaseRepository_Mongo<TiktokAppletConfig, long>
    {
        /// <summary>
        /// 任务获取数据，刷新token
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<TiktokAppletConfig> GetList(int limit)
        {
            var filter = Filter.Where(x => x.ExpiresTime < DateTime.Now && x.Status==Mc.Mall.Enum.Status.Normal);
            var sort = Sort.Ascending(x => x.ExpiresTime);
            var project = Projection.Include(x => x.AppID).Include(x => x.MallID).Include(x => x.ID).Include(x => x.AppSecret);
            return GetList(filter: filter, sort: sort, projection: project, limit: limit);
        }

        /// <summary>
        /// 更新token
        /// </summary>
        /// <param name="id"></param>
        /// <param name="accessToken"></param>
        /// <param name="expiresTime"></param>
        public void UpdateClientToken(long id, string accessToken, DateTime expiresTime)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.ClientToken, accessToken).Set(x => x.ExpiresTime, expiresTime)
                .Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "任务更新token");
            this.UpdateOne(filter, update);
        }

        /// <summary>
        /// 根据商场Id获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public TiktokAppletConfig GetByMallID(long mallId) {
            return this.Get(x => x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal);
        }
    }
}
