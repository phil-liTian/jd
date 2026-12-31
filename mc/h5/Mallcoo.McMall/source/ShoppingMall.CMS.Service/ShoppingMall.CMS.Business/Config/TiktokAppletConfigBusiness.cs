using Com.Ctrip.Framework.Apollo;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using System;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 抖音小程序配置
    /// </summary>
    public class TiktokAppletConfigBusiness
    {
        #region GetInstance

        private static Lazy<TiktokAppletConfigBusiness> _instance = new Lazy<TiktokAppletConfigBusiness>(() => new TiktokAppletConfigBusiness());
        public static TiktokAppletConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();
        #endregion

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(TiktokAppletConfig config, CMSUserSModel user)
        {
            if (config.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (string.IsNullOrWhiteSpace(config.AppID))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入小程序AppID");
            }
            if (string.IsNullOrWhiteSpace(config.AppSecret))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入小程序AppSecret");
            }
            if (string.IsNullOrWhiteSpace(config.AccountID))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入抖音来客账户ID");
            }
            if (string.IsNullOrWhiteSpace(config.ThirdShopID))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入商场收款门店ID");
            }
            var entity = tiktokAppletConfigRep.Get(x => x.MallID == config.MallID);
            if (entity == null)
            {
                config.Creator = user.Name;
                config.CreatorID = user.ID;
                config.Updator = user.Name;
                config.UpdatorID = user.ID;
                tiktokAppletConfigRep.Insert(config);
                return Result.Success();
            }
            tiktokAppletConfigRep.UpdateOne(x => x.MallID == config.MallID, x => x.Set(t => t.AppID, config.AppID)
            .Set(t => t.UpdatorID, user.ID)
            .Set(t => t.Updator, user.Name)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.AppID, config.AppID)
            .Set(t => t.AppSecret, config.AppSecret)
            .Set(t => t.OpenSubAccount, config.OpenSubAccount)
            .Set(t => t.ThirdShopID, config.ThirdShopID)
            .Set(t => t.AccountID, config.AccountID));
            return Result.Success();
        }

        /// <summary>
        /// 获取抖音配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<TiktokAppletConfig> GetOne(long mallId)
        {
            var config = tiktokAppletConfigRep.Get(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal) ?? new TiktokAppletConfig();
            config.MallID = mallId;
            return Result<TiktokAppletConfig>.Success(config);
        }
    }
}
