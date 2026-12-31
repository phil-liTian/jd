using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class YJHJController : BaseController
    {
        // GET: YJHJ
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Index()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult InvoiceList()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Park()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> OrderList()
        {
            ViewBag.Mobile = "";
            var uid = await GetUID();
            if (uid > 0)
            {
                //获取用户信息
                var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = MallID,
                    UID = uid
                });
                if(userInfo.Code == 1)
                {
                    ViewBag.Mobile = userInfo.Data.Mobile;
                }
            }
            return View();
        }
    }
}