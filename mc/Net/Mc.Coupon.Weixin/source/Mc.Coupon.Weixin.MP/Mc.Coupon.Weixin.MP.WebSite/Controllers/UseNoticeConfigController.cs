using Mc.Coupon.Weixin.MP.ContractModel;
using Mc.Coupon.Weixin.MP.ContractModel.Config;
using Mc.Coupon.Weixin.MP.Service;
using Mc.Coupon.Weixin.MP.WebSite.Filters;
using Mc.Coupon.Weixin.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Coupon.Weixin.MP.WebSite.Controllers
{
    /// <summary>
    /// 核销通知配置
    /// </summary>
    public class UseNoticeConfigController : BaseController
    {
        /// <summary>
        /// 核销结果通知第三方配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.UseNoticeConfig)]
        public ActionResult Config()
        {
            return View();
        }

        /// <summary>
        /// 获取平安接口调用配置信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.UseNoticeConfig)]
        public async Task<JsonResult> GetWxcloundx()
        {
            MPResponse<UseNoticeConfigModel> response = await UseNoticeConfigService.GetInstance.GetWecloudxInfo();

            return Json(response);
        }


        /// <summary>
        /// 保存通知配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.UseNoticeConfig)]
        public async Task<JsonResult> SaveWxcloundx(UseNoticeConfigSaveRequest request)
        {
            MPResponse response = await UseNoticeConfigService.GetInstance.SaveConfig(request, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return Json(response);
        }
    }
}