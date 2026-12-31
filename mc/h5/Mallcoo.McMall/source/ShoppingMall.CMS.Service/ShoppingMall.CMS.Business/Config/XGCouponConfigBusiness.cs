using Com.Ctrip.Framework.Apollo;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Config;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Config
{
    /// <summary>
    /// 西瓜券配置
    /// </summary>
    public class XGCouponConfigBusiness
    {
        #region GetInstance

        private static Lazy<XGCouponConfigBusiness> _instance = new Lazy<XGCouponConfigBusiness>(() => new XGCouponConfigBusiness());
        public static XGCouponConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        private XGCouponConfigRepository xGCouponConfigRep => RepositoryContainer.Resolve<XGCouponConfigRepository>();

        #endregion

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(XiGuaCouponConfig config, CMSUserSModel user)
        {
            if (config.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            var entity = xGCouponConfigRep.Get(x => x.MallID == config.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                config.Creator = user.Name;
                config.CreatorID = user.ID;
                config.Updator = user.Name;
                config.UpdatorID = user.ID;
                xGCouponConfigRep.Insert(config);
                return Result.Success();
            }
            xGCouponConfigRep.UpdateOne(x => x.MallID == config.MallID, x => x
            .Set(t => t.AppID, config.AppID)
            .Set(t => t.AppSecret, config.AppSecret)
            .Set(t => t.Url, config.Url)
            .Set(t => t.OrganizationRefId, config.OrganizationRefId)
            .Set(t => t.UpdatorID, user.ID)
            .Set(t => t.Updator, user.Name)
            .Set(t => t.UpdateTime, DateTime.Now));
            return Result.Success();
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public XiGuaCouponConfig Get(long mallID)
        {
            return xGCouponConfigRep.Get(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
