using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.Entity.UnionPay;
using Mc.Custom.MP.Business;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 银联
    /// </summary>
    public class UnionPayController : BaseController
    {
        // GET: UnionPay
        public async Task<ActionResult> PayMemberConfig(long mallid)
        {
            var model = await UnionPayBusiness.GetPayMemberConfig(mallid);
            return View(model ?? new UnionPayPayMemberConfig());
        }
        [HttpPost]
        public async Task<ActionResult> PayMemberConfig(UnionPayPayMemberConfig config)
        {
            await UnionPayBusiness.SavePayMemberConfig(config);
            return Json(new { success = true });
        }
    }
}