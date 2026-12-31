using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{

    /// <summary>
    /// 邀请好友分享配置
    /// </summary>
    public class ShareConfigController : BaseApiController
    {

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.InviteRecord)]
        public Result Save(ShareConfig config) {
            return ShareConfigBusiness.GetInstance.Save(config,CurrentCMSUser);
        }

        /// <summary>
        /// 获取邀请好友配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.InviteRecord)]
        [CheckUltraVires]
        public Result<ShareConfig> Get(long mallId) {
            return ShareConfigBusiness.GetInstance.GetInfo(mallId);
        }
    }
}
