using Mc.ClientUser.Auth.CacheClient;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Web;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    [CheckLogin]
    public class ValidateMobileController:BaseController
    {
        private static char[] split = new[] { ',' };

        private readonly UserAuthClient userAuthClient;
        public ValidateMobileController(Mc.ClientUser.Auth.CacheClient.UserAuthClient _userAuthClient)
        {
            this.userAuthClient = _userAuthClient;
        }

        /// <summary>
        /// 只允许已经绑定过手机号的用户正常跳转，登录-->绑定手机号
        /// </summary>
        /// <param name="filterContext"></param>
        public override  void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var uid =  GetUid();
            if (IsLogin())
            {
                var request = new UserGetRequest { UID = uid, MallID = MallID };
                var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(request);
                if (string.IsNullOrEmpty(response?.Data?.Mobile))
                {
                    var url = HttpUtility.UrlEncode(Request.GetAbsoluteUri());
                    filterContext.HttpContext.Response.Redirect($"{BasicWebConfig.SiteDomain_UserCenter}{MallID}/bindmobile?redirectUrl={url}");
                    return;
                }
            }
            base.OnActionExecuting(filterContext);
        }
        /// <summary> 
        /// 获取uid
        /// </summary>
        /// <returns></returns>
        public long GetUid()
        {
            var token = Request.Query?[SiteCommon.Cookie_TokenName].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(token))
            {
                token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            }
            if (!string.IsNullOrWhiteSpace(token))
            {
                token = HttpUtility.UrlDecode(token);
                var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);

                var res =  userAuthClient.GetUIDByToken(_temp[0]);
                if (res.Data > 0)
                {
                    return res.Data;
                }
            }
            return 0;
        }
    }
}