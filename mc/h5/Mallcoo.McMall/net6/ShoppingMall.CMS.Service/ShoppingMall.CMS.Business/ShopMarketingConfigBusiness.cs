using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商户配置 业务逻辑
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
        /// 商户营销配置信息 仓储
        /// </summary>
        private ShopMarketingConfigRepository ShopMarketingConfigRep => RepositoryContainer.Resolve<ShopMarketingConfigRepository>();
        #endregion

        #region 获取指定商户对应的商户配置信息
        /// <summary>
        /// 获取指定商户对应的商户配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Result<ShopMarketingConfig> GetByShopID(long mallID, long shopID)
        {
            Result<ShopMarketingConfig> result = new Result<ShopMarketingConfig>();

            #region 基础参数校验
            if (mallID <= 0 || shopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            result.Data = ShopMarketingConfigRep.GetByShopID(mallID, shopID);

            return result;
        }
        #endregion

        #region 编辑指定商户对应的配置信息
        /// <summary>
        /// 编辑指定商户对应的配置信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public Result AddOrUpdate(ShopConfigUpdateModel request, CMSUserSModel currentUser)
        {
            Result result = new Result();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ShopID <= 0
                || request.MallCardLevelList == null || request.MallCardLevelList.Count == 0
                || request.MallCardLevelDescList == null
                || request.MallCardLevelList.Count != request.MallCardLevelDescList.Count)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 拼接配置实体
            ShopMarketingConfig smcEntity = new ShopMarketingConfig()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                IsOpenCLDiscount = request.IsOpenCLDiscount,
                CardLevelDRConfigList = new List<CardLevelDRConfig>(),
                Creator = currentUser.Name,
                CreatorID = currentUser.ID,
                CreatorTime = DateTime.Now,
                Updater = currentUser.Name,
                UpdaterID = currentUser.ID,
                UpdaterTime = DateTime.Now
            };

            #region 商场基础会员卡级
            for (int i = 0; i < request.MallCardLevelList.Count; i++)
            {
                CardLevelDRConfig clConfig = new CardLevelDRConfig()
                {
                    MembershipType = MembershipType.MallCard,
                    CardLevelID = request.MallCardLevelList[i],
                    CardLevelDesc = request.MallCardLevelDescList[i],
                    DiscountRate = Convert.ToDouble(request.MallCardLevelRateList[i] / 10)
                };
                //0 表示不打折
                if (clConfig.DiscountRate == 0) { clConfig.DiscountRate = 1; }
                smcEntity.CardLevelDRConfigList.Add(clConfig);
            }
            #endregion

            #region 付费会员卡级
            if (request.VipCardLevelList != null)
            {
                for (int i = 0; i < request.VipCardLevelList.Count; i++)
                {
                    CardLevelDRConfig clConfig = new CardLevelDRConfig()
                    {
                        MembershipType = MembershipType.VipCard,
                        CardLevelID = request.VipCardLevelList[i],
                        CardLevelDesc = request.VipCardLevelDescList[i],
                        DiscountRate = Convert.ToDouble(request.VipCardLevelRateList[i] / 10)
                    };
                    //0 表示不打折
                    if (clConfig.DiscountRate == 0) { clConfig.DiscountRate = 1; }
                    smcEntity.CardLevelDRConfigList.Add(clConfig);
                }
            }
            #endregion

            #endregion

            //保存配置信息
            ShopMarketingConfigRep.AddOrUpdate(smcEntity);

            return result;
        }
        #endregion
    }
}
