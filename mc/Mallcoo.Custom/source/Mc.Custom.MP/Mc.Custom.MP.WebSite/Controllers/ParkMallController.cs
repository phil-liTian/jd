using Mc.Custom.Entity.ParkMall;
using Mc.Custom.MP.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ParkMallController :   BaseController<ParkMallBusiness>
    {
        // GET: Park1903
        public ActionResult Index()
        {
            return View();
        }
        public async Task<ActionResult> ShareItConfig(long mallid)
        {
            ViewBag.ShareItConfig = await baseBusiness.GetShareItConfig(mallid);
            return View();
        }
        public async Task<JsonResult> SaveShareItConfig(ShareItConfig shareItConfig)
        {
            var result = await baseBusiness.SaveShareItConfig(shareItConfig);
            if (result.Item1)
            {
                return Json(new { Success = true });
            }
            else
            {
                return Json(new { Success = false, Message = result.Item2 });
            }
        }
    }
}