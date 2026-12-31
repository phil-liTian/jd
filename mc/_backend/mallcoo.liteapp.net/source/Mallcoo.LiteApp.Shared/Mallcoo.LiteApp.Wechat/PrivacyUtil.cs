using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity.Privacy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Wechat
{
    public class PrivacyUtil
    {
        private ILitelog log;
        public PrivacyUtil(ILitelog liteLog)
        {
            log = liteLog;
        }

        /// <summary>
        /// 获取接口列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetPrivacyInterfaceResponse> GetPrivacyInterface(GetPrivacyInterfaceRequest request)
        {
            string url = string.Format(WechatLiteUrl.GETPRIVACYINTERFACE, request.access_token);
            var result = await NetUtil.NetGetRequest<GetPrivacyInterfaceResponse>(url, log);
            return result;
        }

        /// <summary>
        /// 获取接口列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ApplyPrivacyInterfaceResponse> ApplyPrivacyInterface(ApplyPrivacyInterfaceRequest request)
        {
            string url = string.Format(WechatLiteUrl.APPLYPRIVACY_INTERFACE, request.access_token);
            var result = await NetUtil.NetPostRequest<ApplyPrivacyInterfaceResponse>(url, request, log);
            return result;
        }

    }
}
