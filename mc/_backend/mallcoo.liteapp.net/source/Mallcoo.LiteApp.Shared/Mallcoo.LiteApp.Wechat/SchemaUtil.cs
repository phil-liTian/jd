using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity;

namespace Mallcoo.LiteApp.Wechat
{
    /// <summary>
    /// 对应到微信UrlSchema功能
    /// </summary>
    public class SchemaUtil
    {
        private ILitelog log;
        public SchemaUtil(ILitelog liteLog)
        {
            log = liteLog;
        }

        /// <summary>
        /// 获取小程序scheme码
        /// </summary>
        /// <returns></returns>
        public async Task<WxGenerateSchemeResponse> UrlschemeGenerate(WxGenerateSchemeRequest request)
        {
            string url = string.Format(WechatLiteUrl.URLSCHEME_GENERATE, request.access_token);
            WxGenerateSchemeResponse result = await NetUtil.NetPostRequest<WxGenerateSchemeResponse>(url, request, log);
            return result;
        }
    }
}
