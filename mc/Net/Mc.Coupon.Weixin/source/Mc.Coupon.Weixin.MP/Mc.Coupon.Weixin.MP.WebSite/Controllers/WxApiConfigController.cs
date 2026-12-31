using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.MP.Service;
using Mc.Coupon.Weixin.MP.WebSite.Filters;
using Mc.Coupon.Weixin.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Coupon.Weixin.MP.WebSite.Controllers
{
    public class WxApiConfigController : BaseController
    {
        WxApiConfigService _service = new WxApiConfigService();


        [CheckPermission(PermissionList.EditWxConfig)]
        public async Task<ActionResult> Edit(long? mallId)
        {
            if (mallId.HasValue)
            {
                var config = await _service.GetByMallId(mallId.Value);
                ViewBag.mallId = mallId.Value;
                ViewBag.config = config;
                ViewBag.ID = config.ID;
            }
            return View();
        }

        [CheckPermission(PermissionList.EditWxConfig)]
        public async Task<JsonResult> PostEditAsync(WxApiConfig entity)
        {
            entity.UpdateTime = DateTime.Now;
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdatorID = Identity.CMSUser.ID;
            if (entity.IsChildMch)
            {
                long defaultMallId = -10000;
                long.TryParse(WebConfig.DefaultMallID, out defaultMallId);
                await _service.SaveAsync(defaultMallId, entity);
            }
            else
            {
                await _service.SaveAsync(entity);
            }

            return Json(new { Code = 1, Message = "" });
        }
    }
}