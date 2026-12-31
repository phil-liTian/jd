using Mc.ClientUser.WebAPP.Filters;
using Mc.ClientUser.WebAPP.Lib;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    /// <summary>
    /// 阿里
    /// </summary>
    //[GetMPOpenID(false)]
    [GetALiUserID(false)]
    public class ALiController : BaseController
    {
        private readonly Business business;
        public string errorUrl = BasicWebConfig.SiteDomain_Home + string.Format("error.html?msg=" + System.Web.HttpUtility.UrlEncode("请检查参数是否正确"));
        private readonly CommonBusiness commonBus;

        public ALiController(Business business, CommonBusiness commonBus)
        {
            this.business = business;
            this.commonBus = commonBus;
        }

        public ActionResult ISVAuthPage()
        {
            //var appid = Request["app_id"];
            //var appAuthCode = Request["app_auth_code"];
            //var res = commonBus.AliAuthAppToISV(MallID, appid, appAuthCode);
            ////var res = Mc.OPService.Client.APIClient.GetInstance.AuthAppToISV(req);

            return View();
        }
    }
}