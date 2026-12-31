using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 提供给车场使用微信服务商支付的相关账号信息
    /// </summary>
    public class PayAccountWxMpResponse
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 服务商号appid
        /// </summary>
        public string ParentAppId { get; set; }

        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string ParentMchId { get; set; }

        /// <summary>
        /// 是否子账号
        /// </summary>
        public bool IsSubAccount { get; set; }


    }
}
