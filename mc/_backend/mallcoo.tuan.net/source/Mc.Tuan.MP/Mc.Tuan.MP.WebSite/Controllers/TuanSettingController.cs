using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    public class TuanSettingController : BaseController
    {
        [HttpGet]
        [CheckPermission(TuanPermissionList.tuanSetting)]
        public ActionResult Index()
        {
            return View(TuanSettingBusiness.Get());
        }

        [HttpPost]
        [CheckPermission(TuanPermissionList.tuanSetting)]
        public ActionResult Index(TuanSetting tuanSetting)
        {
            try
            {
                TuanSettingBusiness.Update(tuanSetting);
                return Json(new { Success = true });
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.ToString() });
            }
        }
    }
}