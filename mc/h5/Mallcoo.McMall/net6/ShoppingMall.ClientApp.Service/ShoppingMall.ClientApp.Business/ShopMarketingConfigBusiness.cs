using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 商户营销信息配置 业务逻辑
    /// </summary>
    public class ShopMarketingConfigBusiness
    {
        #region GetInstance
        private static Lazy<ShopMarketingConfigBusiness> _lazy = new Lazy<ShopMarketingConfigBusiness>(() => { return new ShopMarketingConfigBusiness(); });
        public static ShopMarketingConfigBusiness GetInstance => _lazy.Value;
        private ShopMarketingConfigBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 商户营销配置信息 仓储实例
        /// </summary>
        private ShopMarketingConfigRepository ShopMarketingConfigRep => RepositoryContainer.Resolve<ShopMarketingConfigRepository>();
        #endregion

        #region 获取指定商户对应得营销配置信息
        /// <summary>
        /// 获取指定商户对应得营销配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public ShopMarketingConfig GetByShopID(long mallID, long shopID)
        {
            ShopMarketingConfig smConfig = ShopMarketingConfigRep.GetByShopID(mallID, shopID);
            if (smConfig == null)
            {
                smConfig = new ShopMarketingConfig()
                {
                    MallID = mallID,
                    ShopID = shopID,
                    IsOpenCLDiscount = false,
                };
            }

            return smConfig;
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
            return ShopMarketingConfigRep.GetListByShopIDs(mallID, shopIDs);
        }
        #endregion
    }
}
