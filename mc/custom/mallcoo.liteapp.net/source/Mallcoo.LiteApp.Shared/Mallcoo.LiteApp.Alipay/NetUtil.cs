using Aop.Api;
using Aop.Api.Request;
using Aop.Api.Response;
using Mallcoo.LiteApp.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Alipay
{
    public class NetUtil
    {
        /// <summary>
        /// 获取AliOpenClient
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public static IAopClient GetAliOpenClient(string appId) 
        {
            return new DefaultAopClient(AliMiniUrl.OpenApiUrl, appId, GlobalConfigContainerUtil.Instance().merchantPrivateKey, "json", "1.0", "RSA2", GlobalConfigContainerUtil.Instance().alipayPublicKey, "GBK", false); 
        }
    }
}
