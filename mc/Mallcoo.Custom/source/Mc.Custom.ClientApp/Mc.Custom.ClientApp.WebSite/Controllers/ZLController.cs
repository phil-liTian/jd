using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class ZLController : BaseController
    {
        // GET: WS 武商积点
        [HttpGet]
        public async Task<ActionResult> TransitionPage()
        {
            #region 根据Type获取url
            var url = "";
            var type = Request.QueryString["type"];
            if (type == null || type.Equals("gzk"))
            {
                var urlconfig = await Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = MallID, ConfigKey = "ZL_GZK_Url" });
                if (urlconfig != null && urlconfig.Data != null)
                {
                    url = urlconfig.Data.ConfigValue;
                }
            }
            else if (type.Equals("mzh"))
            {
                var configStr = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = MallID, ConfigKey = "ZL_MZH_Url" });
                if (configStr != null && configStr.Data != null)
                {
                    url = configStr.Data.ConfigValue;
                }
            }
            #endregion
            #region 判断是否登录
            var uid = await GetUID();
            if (uid == 0)
            {
                if (!string.IsNullOrEmpty(url))
                {
                    return Redirect(url);
                }
            }
            #endregion
            var mallCardReq = new MallCardGetRequest() { MallID = MallID, UserID = uid };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                var tel = mallCardRes.Data.Mobile;
                if (type == null || type.Equals("gzk"))
                {
                    if (!string.IsNullOrEmpty(url))
                    {
                        var glkurl = url + "?mobile=" + tel;
                        return Redirect(glkurl);
                    }

                }
                else if (type.Equals("mzh"))
                {
                    var keyconfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = MallID, ConfigKey = "ZL_MZH_Key" });
                    if (!string.IsNullOrEmpty(url) && keyconfig != null && keyconfig.Data != null)
                    {
                        var sin = DesUtil.MD5EncryptTo32(tel + "|" + keyconfig.Data.ConfigValue).ToLower();
                        var mzyurl = url + "?phone_number=" + tel + "&sign=" + sin;
                        return Redirect(mzyurl);
                    }
                }
            }
            return RedirectLogin();
        }

    }
}