using MongoDB.Driver;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商户自提时间配置
    /// </summary>
    public class ShopPickUpTimeConfigRepository : ShoppingMallBaseRepository_Mongo<ShopPickUpTimeConfig, long>
    {
        /// <summary>
        /// 获取商户自提时间配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public ShopPickUpTimeConfig GetOne(long groupID, long mallID, long shopID)
        {
            if (groupID > 0)
            {
                return this.Get(x => x.GroupID == groupID && x.Status == Mc.Mall.Enum.Status.Normal);
            }
            return this.Get(x => x.MallID == mallID && x.ShopID == shopID && x.Status == Mc.Mall.Enum.Status.Normal);
        }

        /// <summary>
        /// 保存商户自提时间配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public void SaveConfig(ShopPickUpTimeConfig config, long userId, string userName)
        {
            var entity = this.Get(x => x.MallID == config.MallID && x.ShopID == config.ShopID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                config.CreateTime = DateTime.Now;
                config.UpdateTime = DateTime.Now;
                config.Creator = userName;
                config.CreatorID = userId;
                config.Updator = userName;
                config.UpdatorID = userId;
                config.Status = Mc.Mall.Enum.Status.Normal;
                this.Insert(config);
                return;
            }
            this.UpdateOne(x => x.MallID == config.MallID && x.ShopID == config.ShopID, x => x
            .Set(t => t.ShortestInterval, config.ShortestInterval)
            .Set(t => t.LongestPeriod, config.LongestPeriod)
            .Set(t => t.EarliestTime, config.EarliestTime)
            .Set(t => t.LatestTime, config.LatestTime)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, userId)
            );
        }
    }
}
