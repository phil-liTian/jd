using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Helper;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    public class WidgetController : BaseController
    {
        SPMallBiz spMallBiz = new SPMallBiz();

        // GET: Widget
        public ActionResult MallSelecter(long groupId)
        {
            ViewBag.GroupId = groupId;
            return View();
        }

        /// <summary>
        /// 通过集团ID查询商场数据
        /// </summary>
        /// <param name="groupId">集团ID</param>
        /// <returns></returns>
        public JsonResult GetMallItem(string groupId)
        {
            var _groupId = Convert.ToInt64(groupId);
            var mallList = spMallBiz.GetMallItem(_groupId, currentUser.MallIDList);
            var subGroupList = mallList.Select(x => new { ID = x.SubGroupID, Name = x.SubGroupName }).Distinct(x => x.ID).ToList();
            return Json(new { mallList, subGroupList });
        }
    }
}