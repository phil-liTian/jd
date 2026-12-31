using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 商户营销配置信息 - 仓储
    /// </summary>
    public class ShopMarketingConfigRepository : ShoppingMallBaseRepository_Mongo<ShopMarketingConfig, long>
    {
        #region 获取指定商户对应得营销配置信息
        /// <summary>
        /// 获取指定商户对应得营销配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public ShopMarketingConfig GetByShopID(long mallID, long shopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID);
            var projection = Projection.Include(x => x.MallID)
                .Include(x => x.ShopID)
                .Include(x => x.IsOpenCLDiscount)
                .Include(x => x.CardLevelDRConfigList);

            return Get(filter: filter, projection: projection);
        }
        #endregion

        #region 批量获取多商户对应的营销配置信息
        /// <summary>
        /// 批量获取多商户对应的营销配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIDs">商户ID集合</param>
        /// <returns></returns>
        public List<ShopMarketingConfig> GetListByShopIDs(long mallID, IEnumerable<long> shopIDs)
        {
            var filter = Filter.Where(x => x.MallID == mallID && shopIDs.Contains(x.ShopID));
            var projection = Projection.Include(x => x.MallID)
                .Include(x => x.ShopID)
                .Include(x => x.IsOpenCLDiscount)
                .Include(x => x.CardLevelDRConfigList);

            return GetList(filter: filter, projection: projection);
        }
        #endregion
    }
}
