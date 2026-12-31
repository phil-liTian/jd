using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class XMJZFreezeMembersController : BaseController<XMJZBusiness>
    {
        // GET: XMJZFreezeMembers
        public ActionResult Index()
        {
            return View();
        }

        [CheckPermission(PermissionList.XMJZFreezeMembersList)]
        public async Task<ActionResult> ListView(long? mallId, DateTime? begin, DateTime? end, string UserName, string mobile, string CardNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            var data = await baseBusiness.GetPageList(mallId.Value, begin, end, UserName, mobile, CardNo, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }
    }
}