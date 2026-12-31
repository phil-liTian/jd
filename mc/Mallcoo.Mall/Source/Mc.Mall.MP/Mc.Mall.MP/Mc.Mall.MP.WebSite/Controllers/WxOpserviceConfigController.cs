using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class WxOpserviceConfigController : BaseController
    {
        // GET: WxOpserviceConfig
        public ActionResult ConfigList()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetConfig()
        {
            var res = await Mc.OPService.Client.APIClient.GetInstance.GetAppSettingsAsync(new Raven.Rpc.IContractModel.RequestModel());

            return Json(res,JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public async Task<JsonResult> SetCofig(Mc.OPService.ContractModel.AppSettingsModel request)
        {
            var res = await Mc.OPService.Client.APIClient.GetInstance.SetAppSettingsAsync(new Mc.OPService.ContractModel.SetAppSettingsRequest
            {
                Data = new Mc.OPService.ContractModel.AppSettingsModel
                {
                    EnvType =Convert.ToInt32(WebConfig.EnvironmentType),
                    KeyValues = request.KeyValues
                }
            });
            return Json(res);
        }
    }
}