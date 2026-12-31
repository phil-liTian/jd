using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商户营销配置信息 仓储
    /// </summary>
    public class ShopMarketingConfigRepository : ShoppingMallBaseRepository_Mongo<ShopMarketingConfig, long>
    {
        #region 获取指定商户对应的商户配置信息
        /// <summary>
        /// 获取指定商户对应的商户配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public ShopMarketingConfig GetByShopID(long mallID, long shopID)
        {
            return Get(x => x.MallID == mallID && x.ShopID == shopID);
        }
        #endregion

        #region 修改指定商户对应的商户配置信息（有则修改，没有则新增）
        /// <summary>
        /// 修改指定商户对应的商户配置信息（有则修改，没有则新增），TODO：未控制并发
        /// </summary>
        /// <param name="entity">配置实体</param>
        /// <returns></returns>
        public void AddOrUpdate(ShopMarketingConfig entity)
        {
            var filter = Filter.Where(x => x.MallID == entity.MallID && x.ShopID == entity.ShopID);
            var data = Get(filter: filter);
            //没有则新增
            if (data == null)
            {
                Insert(entity);
                return;
            }
            //有则修改
            var update = Update.Set(x => x.IsOpenCLDiscount, entity.IsOpenCLDiscount)
                .Set(x => x.CardLevelDRConfigList, entity.CardLevelDRConfigList)
                .Set(x => x.Updater, entity.Updater)
                .Set(x => x.UpdaterID, entity.UpdaterID)
                .Set(x => x.UpdaterTime, entity.UpdaterTime);
            UpdateOne(filter: filter, update: update);
        }
        #endregion
    }
}
