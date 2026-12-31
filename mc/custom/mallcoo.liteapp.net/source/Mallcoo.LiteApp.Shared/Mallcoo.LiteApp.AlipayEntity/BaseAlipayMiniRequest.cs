using Mallcoo.LiteApp.Business;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity
{
    /// <summary>
    /// 支付宝请求基类
    /// </summary>
    public class BaseAlipayMiniRequest
    {
        /// <summary>
        /// 服务商应用的appid
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        public string appId { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public string authToken { get; set; }

        public BaseAlipayMiniRequest()
        {
            appId = GlobalConfigContainerUtil.Instance().AliISVMiniAppId;
        }

    }
}
