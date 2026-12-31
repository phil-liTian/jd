using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.OpenAPI;
using Mc.Custom.Entity.MallcooOpenPlatform.ContractModel;
using Mc.Custom.Entity.MallcooOpenPlatform.User;
using Mc.Custom.WeiXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 开放平台接口
    /// </summary>
    public class OpenAPIController : BaseApiController
    {
        /// <summary>
        /// 根据手机号码开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OpenAPIOpenCardResponse> OpenCard(OpenAPIOpenCardRequest request)
        {
            var appid = "";
            var publicKey = "";
            var privateKey = "";
            #region 开放平台授权参数
            var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = "MiniProgram_OpenAPI_OAuth"
            });
            if (oauthConfig.Code == 0)
            {
                return new OpenAPIOpenCardResponse
                {
                    Code = 0,
                    Message = "开放平台未授权"
                };
            }
            var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
            if (oauthConfigs.Length == 3)
            {
                appid = oauthConfigs[0];
                publicKey = oauthConfigs[1];
                privateKey = oauthConfigs[2];
            } 
            #endregion
            var res = await McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeIDV2<OpenAPIOpenCardResponse>(request.Mobile, null, appid, publicKey, privateKey);
            if(res.Code == 1|| res.Code == 307)
            {
                var openUrl = $"https://m-t.mallcoo.cn/a/custom/{request.MallID}/jadyc/main?from=open_m";
                res.Data.CallbackUrl = string.Format("https://m-t.mallcoo.cn/a/open/user/v2/oauth/AutoLogin?AppID={0}&PublicKey={1}&CallbackUrl={2}&TraceID={3}&Ticket={4}",
                appid, publicKey, HttpUtility.UrlEncode(openUrl), Guid.NewGuid(), res.Data.Ticket);
            }
            
            return res;
        }
    }
}
