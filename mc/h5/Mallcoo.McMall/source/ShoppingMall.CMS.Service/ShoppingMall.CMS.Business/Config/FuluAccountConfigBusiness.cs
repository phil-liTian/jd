using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Fulu;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 福禄配置
    /// </summary>
    public class FuluAccountConfigBusiness
    {
        #region GetInstance

        private static Lazy<FuluAccountConfigBusiness> _instance = new Lazy<FuluAccountConfigBusiness>(() => new FuluAccountConfigBusiness());
        public static FuluAccountConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        FuluAccountConfigRepository fuLuAccountConfigRepo => RepositoryContainer.Resolve<FuluAccountConfigRepository>();

        #endregion

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(FuluAccountConfig config, CMSUserSModel user)
        {
            if (config.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            var entity = fuLuAccountConfigRepo.Get(x => x.MallID == config.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                config.Creator = user.Name;
                config.CreatorID = user.ID;
                config.Updator = user.Name;
                config.UpdatorID = user.ID;
                fuLuAccountConfigRepo.Insert(config);
                return Result.Success();
            }
            fuLuAccountConfigRepo.UpdateOne(x => x.MallID == config.MallID, x => x.Set(t => t.AppID, config.AppID)
            .Set(t => t.UpdatorID, user.ID)
            .Set(t => t.Updator, user.Name)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.AppID, config.AppID)
            .Set(t => t.AppSecret, config.AppSecret)
            .Set(t => t.Url, config.Url)
            .Set(t => t.ShopSecret, config.ShopSecret));
            return Result.Success();
        }

        /// <summary>
        /// 获取商场配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public FuluAccountConfig GetByMallId(long mallId)
        {
            return fuLuAccountConfigRepo.GetByMallId(mallId);
        }
    }
}
