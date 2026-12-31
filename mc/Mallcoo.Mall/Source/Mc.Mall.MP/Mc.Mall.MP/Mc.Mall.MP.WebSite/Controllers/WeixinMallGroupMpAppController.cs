using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using System;
using System.Web.Mvc;
using OPCodeEnum = Mc.OPService.Code.CodeEnum;
using OPContractModel = Mc.OPService.ContractModel;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 集团商场微信公众号
    /// </summary>
    public class WeixinMallGroupMpAppController : BaseController
    {
        private const string WEIXIN_MP_AUTHORIZE_PAGE_URL = "https://mp.weixin.qq.com/cgi-bin/componentloginpage?component_appid={0}&pre_auth_code={1}&auth_type=1&redirect_uri={2}";

        /// <summary>
        /// 微信后台授权页面url
        /// </summary>
        [CheckPermission(PermissionList.MallGroupAuthorize)]
        public JsonResult GetWeixinMpAuthorizePageUrl(string redirectUrl)
        {
            try
            {
                // 获取预授权码
                var opResult = Mc.OPService.Client.APIClient.GetInstance.GetPreAuthcode(new OPContractModel.GetPreAuthcodeRequest());
                if (opResult.Code == OPCodeEnum.Success)
                {
                    var url = BuildWeixinMpAuthorizePageUrl(opResult.Data.OpenAppID, opResult.Data.pre_auth_code, redirectUrl);
                    return Json(new { success = true, d = url });
                }
                else
                {
                    return Json(new { success = false, err = opResult.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 组装微信后台授权页面url
        /// </summary>
        private string BuildWeixinMpAuthorizePageUrl(string isvAppId, string preAuthCode, string redirectUrl)
        {
            return string.Format(WEIXIN_MP_AUTHORIZE_PAGE_URL, isvAppId, preAuthCode, redirectUrl);
        }

        /// <summary>
        /// 获取公众号列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallGroupAuthorize)]
        public JsonResult GetList(long mgroupID)
        {
            try
            {
                var opResult = Mc.OPService.Client.APIClient.GetInstance.GetMallGroupApps(new OPContractModel.MallGroupAppListRequest
                {
                    MallGroupId = mgroupID
                });
                var success = (opResult.Code == OPCodeEnum.Success);
                return Json(new { success, err = opResult.Message, d = opResult.Data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 授权（获取授权token及绑定公众号到集团商场）
        /// </summary>
        [CheckPermission(PermissionList.MallGroupAuthorize)]
        public JsonResult Authorize(long mgroupID, string authorization_code)
        {
            try
            {
                var opResult = Mc.OPService.Client.APIClient.GetInstance.AuthorizeAndBindMallGroup(new OPContractModel.MallGroupAuthorizeRequest
                {
                    MallGroupId = mgroupID,
                    authorization_code = authorization_code,
                    UserId = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name

                });
                var success = (opResult.Code == OPCodeEnum.Success);
                return Json(new { success, err = opResult.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 取消授权（取消绑定公众号到集团商场）
        /// </summary>
        [CheckPermission(PermissionList.MallGroupAuthorize)]
        public JsonResult UnBind(long mgroupID, string appId)
        {
            try
            {
                var opResult = Mc.OPService.Client.APIClient.GetInstance.UnBindMallGroup(new OPContractModel.MallGroupUnBindRequest
                {
                    MallGroupId = mgroupID,
                    AppId = appId,
                    UserId = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name
                });
                var success = (opResult.Code == OPCodeEnum.Success);
                return Json(new { success, err = opResult.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 设置公众号自定义名称
        /// </summary>
        [CheckPermission(PermissionList.MallGroupAuthorize)]
        public JsonResult SetCustomName(long mgroupID, string appId, string customName)
        {
            try
            {
                var opResult = Mc.OPService.Client.APIClient.GetInstance.SetMallGroupAppCustomName(new OPContractModel.MallGroupAppSetCustomNameRequest
                {
                    MallGroupId = mgroupID,
                    AppId = appId,
                    CustomName = customName,
                    UserId = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name
                });
                var success = (opResult.Code == OPCodeEnum.Success);
                return Json(new { success, err = opResult.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
    }
}