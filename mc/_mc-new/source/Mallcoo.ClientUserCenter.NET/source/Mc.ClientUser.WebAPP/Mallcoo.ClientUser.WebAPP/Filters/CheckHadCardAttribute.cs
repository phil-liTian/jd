using System.Web;
using Mc.ClientUser.Auth.CacheClient;
using Mc.ClientUser.WebAPP.Controllers;
using Mc.Mall.Code;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using UserServiceModel = Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.WebAPP.Filters
{
    /// <summary>
    /// 验证用户是否是会员
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckHadCardAttribute : ActionFilterAttribute
    {
        private static char[] split = new[] { ',' };

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        private string BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        private string BusinessSourceData { get; set; }

        /// <summary>
        /// 验证用户是否是会员（手机认证状态查询），已验证走正常流程，未验证走注册流程
        /// </summary>
        public CheckHadCardAttribute(string businessSourceID = null, string businessSourceData = null)
        {
            Order = 50;
            this.BusinessSourceID = businessSourceID;
            this.BusinessSourceData = businessSourceData;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //var request = filterContext.HttpContext.Request;
            //if (request.IsFromAli())//如果是阿里，不走此filter
            //{
            //    return;
            //}
            long mallID = HttpContextData.MallID;
            var request = filterContext.HttpContext.Request;
            var skipLogin = request.GetValue("__sl");

            var controller = filterContext.Controller as BaseController;
            var token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            long? projectType = null;
            if (!string.IsNullOrEmpty(token))
            {
                token = HttpUtility.UrlDecode(token);
                var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);
                token = _temp[0];
                //HttpContextData.SetUserToken(actionContext.Request, _temp[0]);
                if (_temp.Length > 1)
                {
                    projectType = Convert.ToInt64(_temp[1]);
                }
            }

            var userAuthClient = filterContext.HttpContext.RequestServices.GetRequiredService<UserAuthClient>();
            var res = userAuthClient.GetUIDByToken(token, projectType);
            //var res = ClientUser.Auth.Client.AuthAPIClient.GetInstance.GetUID(new Service.ContractModel.Areas.UserAuth.UserAuthRequest()
            //{
            //    Header = new Raven.Rpc.IContractModel.Header()
            //    {
            //        Token = SiteCommon.GetToken()
            //    }
            //});

            long UID = res.Data;
            if (UID > 0)
            {
                UserServiceModel.GetMallCardStatusRequest req = new Mc.ClientUser.Service.ContractModel.GetMallCardStatusRequest()
                {
                    MallID = mallID,
                    OauthID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID),
                    UserID = UID
                };

                UserServiceModel.GetMallCardStatusResponse authRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardStatus(req);

                if (authRes.Code == CodeEnum.Success.GetValue())
                {
                    if (authRes.Data)
                    {
                        
                    }
                    else// if (authRes.Data == Mc.ClientUser.Enum.AuthStatus.UnAuthenticate)
                    {
                        filterContext.Result = controller.RedirectRegister(businessSourceID:this.BusinessSourceID,businessSourceData:this.BusinessSourceData);
                    }
                }
                else
                {
                    filterContext.Result = controller.RedirectRegister(businessSourceID: this.BusinessSourceID, businessSourceData: this.BusinessSourceData);
                }
            }
            else
            {
                SiteCommon.ClearCookieAll();
                filterContext.Result = controller.RedirectLogin(skipLogin: skipLogin, businessSourceID: this.BusinessSourceID, businessSourceData: this.BusinessSourceData);
            }

            base.OnActionExecuting(filterContext);
        }


    }
}