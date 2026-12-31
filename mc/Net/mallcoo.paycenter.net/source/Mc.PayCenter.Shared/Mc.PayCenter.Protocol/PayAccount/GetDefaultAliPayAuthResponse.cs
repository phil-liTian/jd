using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询通用支付宝账号的请求连接
    /// </summary>
    public class GetDefaultAliPayAuthResponse
    {
        /// <summary>
        /// 支付宝的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 此Url表示用来直接跳转
        /// </summary>
        public string AuthUrl { get; set; }
    }
}
