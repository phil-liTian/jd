using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.Config;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.XGCoupon;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Fulu;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 第三方接口秘钥
    /// </summary>
    public class ThirdSecretKeyController : BaseApiController
    {

        /// <summary>
        /// 获取秘钥
        /// </summary>
        /// <param name="apiType"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public Result<ThirdSecretKey> Get(ThirdApiType apiType)
        {
            return ThirdSecretKeyBusiness.GetInstance.Get(apiType);
        }

        /// <summary>
        /// 保存秘钥
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public Result Save(ThirdSecretKey m)
        {
            return ThirdSecretKeyBusiness.GetInstance.Save(m);
        }


        /// <summary>
        /// 保存通联储值卡配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public Result SaveAllinPayConfig(AllinPayConfig config)
        {
            return AllinPayConfigBusiness.GetInstance.SaveConfig(config, CurrentCMSUser);
        }


        /// <summary>
        /// 保存西瓜配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public Result SaveXiGuaConfig(XiGuaCouponConfig config)
        {
            return XGCouponConfigBusiness.GetInstance.SaveConfig(config, CurrentCMSUser);
        }

        /// <summary>
        /// 保存西瓜配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public Result<List<GetXiGuaCouponConfigDto>> GetXiGuaConfigList()
        {
            return XGCouponConfigBusiness.GetInstance.GetList();
        }

        /// <summary>
        /// 保存福禄配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public Result SaveFuluConfig(FuluAccountConfig config)
        {
            return FuluAccountConfigBusiness.GetInstance.SaveConfig(config, CurrentCMSUser);
        }
    }
}
