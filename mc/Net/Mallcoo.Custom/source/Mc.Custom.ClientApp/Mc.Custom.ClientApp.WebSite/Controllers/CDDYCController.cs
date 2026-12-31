using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class CDDYCController : BaseController
    {
        // GET: CDDYC
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QRCode()
        {
            var configStr = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = MallID, ConfigKey = "DYC_JFDQH_TS" });
            if (configStr != null && configStr.Data != null)
            {
                ViewData["tsmeg"] = configStr.Data.ConfigValue;
            }
            return View();
        }
    }
}