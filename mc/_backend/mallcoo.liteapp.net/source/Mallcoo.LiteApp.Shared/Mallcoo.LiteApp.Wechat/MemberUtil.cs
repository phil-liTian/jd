using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Wechat
{
    public class MemberUtil
    {
        private ILitelog log;
        public MemberUtil(ILitelog liteLog)
        {
            log = liteLog;
        }

        /// <summary>
        /// 绑定微信用户为小程序体验者
        /// </summary>
        /// <returns></returns>
        public async Task<BindTesterResponse> BindTester(BindTesterRequest request)
        {
            string url = string.Format(WechatLiteUrl.BINDTESTER, request.access_token);
            BindTesterResponse result = await NetUtil.NetPostRequest<BindTesterResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 解除绑定小程序的体验者
        /// </summary>
        /// <returns></returns>
        public async Task<UnBindTesterResponse> UnBindTester(UnBindTesterRequest request)
        {
            string url = string.Format(WechatLiteUrl.UNBINDTESTER, request.access_token);
            UnBindTesterResponse result = await NetUtil.NetPostRequest<UnBindTesterResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取体验者列表
        /// </summary>
        /// <returns></returns>
        public async Task<MemberAuthResponse> MemberAuth(MemberAuthRequest request)
        {
            string url = string.Format(WechatLiteUrl.MEMBERAUTH, request.access_token);
            MemberAuthResponse result = await NetUtil.NetPostRequest<MemberAuthResponse>(url, request, log);
            return result;
        }

    }
}
