using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;

namespace ShoppingMall.CMS.Business
{

    /// <summary>
    /// 通联储值卡配置
    /// </summary>
    public class AllinPayConfigBusiness
    {
        #region GetInstance

        private static Lazy<AllinPayConfigBusiness> _instance = new Lazy<AllinPayConfigBusiness>(() => new AllinPayConfigBusiness());
        public static AllinPayConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        private AllinPayConfigRepository allinPayConfigRep => RepositoryContainer.Resolve<AllinPayConfigRepository>();

        #endregion

        /// <summary>
        /// 获取通联储值卡配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public AllinPayConfig GetConfig(long mallId)
        {
            return allinPayConfigRep.Get(x => x.MallID == mallId && x.Status == Status.Normal);
        }

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(AllinPayConfig config, CMSUserSModel user)
        {
            if (config.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            var entity = allinPayConfigRep.Get(x => x.MallID == config.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                config.Creator = user.Name;
                config.CreatorID = user.ID;
                config.Updator = user.Name;
                config.UpdatorID = user.ID;
                allinPayConfigRep.Insert(config);
                return Result.Success();
            }
            allinPayConfigRep.UpdateOne(x => x.MallID == config.MallID, x => x.Set(t => t.AppID, config.AppID)
            .Set(t => t.UpdatorID, user.ID)
            .Set(t => t.Updator, user.Name)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.PrivateKey, config.PrivateKey)
            .Set(t => t.PublicKey, config.PublicKey)
            .Set(t => t.ShopID, config.ShopID)
            .Set(t => t.CashierID, config.CashierID)
            .Set(t => t.CouponID, config.CouponID)
            .Set(t => t.Url, config.Url)
            .Set(t => t.AesKey, config.AesKey));
            return Result.Success();
        }
    }
}
