using Mallcoo.AspNetCore.MP;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Mc.MPUserIdentity.AuthService.Client;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 直播间管理
    /// </summary>
    public class LiveRoomController : BaseController
    {
        /// <summary>
        /// 直播间列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiveRoomList)]
        public ActionResult List()
        {
            ViewBag.LiveRoomManage = AuthAPIClient.GetInstance.HavePermission(LiteAppPermissionList.LiveRoomManage.ToString(), siteID: WebConfig.CurrentSiteID);
            return View();
        }

        /// <summary>
        /// 直播间增加
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiveRoomManage)]
        public ActionResult Add()
        {
            ViewBag.appId = Request.TryGetValue("appId");
            return View();
        }
    }
}