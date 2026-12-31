using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;
using System.Web;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppCodeService
    {

        private WxMiniAppRepository _apprepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private SourceCodeUtil _sourceUtil = new SourceCodeUtil(new LiteLogService());

        public async Task<string> GetPathWxaCode(string appId, string miniAppMainPath, string indexPath)
        {
            var miniToken = await TokenUtils.GetMiniToken(appId);
            var miniApp = await _apprepo.GetWxMiniApp(appId);
            var path = CreatePath(miniApp, miniAppMainPath, indexPath);
            var imageBytes = await GetWxaCode(miniToken, path);
            return Convert.ToBase64String(imageBytes);
        }


        private string CreatePath(WxMiniApp miniApp, string miniAppMainPath, string indexPath = "", long mallId = 0)
        {
            if (string.IsNullOrEmpty(indexPath) && mallId == 0)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "参数错误!");
            }
            if (string.IsNullOrEmpty(miniAppMainPath))
            {
                miniAppMainPath = "pages/index/index";
            }
            var qParam = "";
            if (!string.IsNullOrEmpty(indexPath))//有传进indexPath，就用传进来的
            {
                qParam = indexPath;
            }
            else if (miniApp != null && miniApp.ConfigParams != null && miniApp.ConfigParams.ContainsKey("homePageUrl") && !string.IsNullOrEmpty(miniApp.ConfigParams["homePageUrl"]))
            {//否则就从小程序配置里获取
                qParam = miniApp.ConfigParams["homePageUrl"];
                Regex reg = new Regex("\\d{5}");
                qParam = reg.Replace(qParam, mallId.ToString());
            }
            var path = miniAppMainPath;
            if (!string.IsNullOrEmpty(qParam))
            {
                path = path + "?q=" + HttpUtility.UrlEncode(qParam);
            }
            return path;
        }


        private async Task<byte[]> GetWxaCode(string miniToken, string path)
        {
            WxMiniAppGetWxaCodeRequest request = new WxMiniAppGetWxaCodeRequest()
            {
                access_token = miniToken,
                path = path,
                width = 0,
                auto_color = false,
                is_hyaline = false
            };
            var result = await _sourceUtil.WxMiniAppGetWxaCode(request);
            return result;
        }

    }
}
