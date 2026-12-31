using Mc.Mall.Entity;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class WeixinMiniController : BaseController
    {
        #region 初始化

        #endregion


        [CheckPermission(PermissionList.WeixinMiniAuth)]
        public async Task<ActionResult> WeixinMiniList(long mallID)
        {
            string auth_code = Request.Query["auth_code"];
            if (!string.IsNullOrEmpty(auth_code))
            {
                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;
                var msg = await Authorize(mallID, auth_code, userID, userName);
                ViewBag.success = msg;
            }
            return View();
        }

        [CheckPermission(PermissionList.WeixinMiniAuth)]
        public async Task<ActionResult> ListView(long mallID)
        {
            var res = await Mc.OPService.Client.APIClient.GetInstance.GetMiniAppAuthListAsync(new OPService.ContractModel.RequestModel()
            {
                MallID = mallID
            });
            if (res.Code == OPService.Code.CodeEnum.Success)
            {
                ViewBag.List = res.Data;
            }
            return View();
        }

        private async Task<string> Authorize(long mallID, string auth_code, long userID, string userName)
        {
            var msg = "";

            var wxRes = await Mc.OPService.Client.APIClient.GetInstance.MiniAppAuthorizeAsync(new OPService.ContractModel.GetAuthRequest()
            {
                MallID = mallID,
                authorization_code = auth_code,
                userID = userID,
                userName = userName
            });

            if (wxRes.Code != OPService.Code.CodeEnum.Success)
            {
                msg = wxRes.Message;
            }
            else
            {
                Response.Redirect("~/WeixinMini/WeixinMiniList/?mallID=" + mallID.ToString() + "&groupID=8");
                return null;
            }
            return msg;
        }


        [CheckPermission(PermissionList.WeixinMiniAuth)]
        public JsonResult GetPreauthUrl(long mallID)
        {
            var referer = new Uri(Request.Headers.Referer.ToString());
            var redirect_uri = HttpUtility.UrlEncode($"{Request.Scheme}://{Request.Host}/WeixinMini/WeixinMiniList/?mallID={mallID}&groupID=4");
            string urlFormat = "https://mp.weixin.qq.com/cgi-bin/componentloginpage?component_appid={0}&pre_auth_code={1}&auth_type=2&redirect_uri=" + redirect_uri;
            string url = string.Empty;
            try
            {
                #region 获取预授权码pre_auth_code及第三方平台appid
                var res = Mc.OPService.Client.APIClient.GetInstance.GetPreAuthcode(new OPService.ContractModel.GetPreAuthcodeRequest() {
                    MallID = mallID
                });
                if (res.Code ==  OPService.Code.CodeEnum.Success)
                {
                    url = string.Format(urlFormat, res.Data.OpenAppID, res.Data.pre_auth_code, WebConfig.SiteDomain_Current, mallID);
                }
                else
                {
                    return Json(new { success = false, err = res.Message });
                }
                #endregion
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true, url = url });
        }


        [CheckPermission(PermissionList.WeixinMiniAuth)]
        public async Task<JsonResult> doAddServerDomain(long mallID, string appID, string requestDomain, string wsrequestDomain, string uploadDomain, string downloadDomain)
        {
            var flag = false;
            var err = "";
            try
            {
                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;

                var res = await Mc.OPService.Client.APIClient.GetInstance.SetMiniServerDomainsAsync(new Mc.OPService.ContractModel.WxMini.SetServerDomainsRequest()
                {
                    MallID = mallID,
                    Action = Mc.OPService.Enum.WxminiDomainAction.Add,
                    RequestDomain = requestDomain,
                    WsrequestDomain = wsrequestDomain,
                    UploadDomain = uploadDomain,
                    DownloadDomain = downloadDomain,
                    AppID = appID,
                    UserID = userID,
                    UserName = userName
                });
                if (res.Code == OPService.Code.CodeEnum.Success)
                {
                    flag = true;
                }
                else
                {
                    err = res.Message;
                }
                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        [CheckPermission(PermissionList.WeixinMiniAuth)]
        public async Task<JsonResult> doAddWebviewDomain(long mallID, string appID, string domain)
        {
            var flag = false;
            var err = "";
            try
            {
                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;

                var res = await Mc.OPService.Client.APIClient.GetInstance.SetMiniWebviewDomainAsync(new Mc.OPService.ContractModel.WxMini.SetWebviewDomainRequest()
                {
                    MallID = mallID,
                    Action = Mc.OPService.Enum.WxminiDomainAction.Add,
                    Domain = domain,
                    AppID = appID,
                    UserID = userID,
                    UserName = userName
                });
                if (res.Code == OPService.Code.CodeEnum.Success)
                {
                    flag = true;
                }
                else
                {
                    err = res.Message;
                }
                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }
    }
}