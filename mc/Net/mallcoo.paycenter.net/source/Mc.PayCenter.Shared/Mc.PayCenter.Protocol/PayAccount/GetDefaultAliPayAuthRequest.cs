using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询基础账户信息
    /// </summary>
    public class GetDefaultAliPayAuthRequest : RequestModel
    {
        /// <summary>
        /// 回调地址，地址跳转的时候回默认跟上参数auth_code，请捕捉这个参数，注意请不要encode
        /// .net项目使用方法可以你用：Request.GetAbsoluteUri()
        /// </summary>
        public string RedirectUrl { get; set; }
    }
}
