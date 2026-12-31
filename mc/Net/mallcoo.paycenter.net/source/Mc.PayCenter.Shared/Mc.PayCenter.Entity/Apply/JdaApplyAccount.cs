using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Apply
{
    /// <summary>
    /// 京东聚合支付所使用的进件账号
    /// </summary>
    public class JdaApplyAccount:BaseApplyAccount
    {
        /// <summary>
        /// 代理商编号
        /// </summary>
        public string AgentNum { get; set; }

        /// <summary>
        /// 私钥，参与签名
        /// </summary>
        public string SecretKey { get; set; }

        /// <summary>
        /// 公钥，放置在请求头
        /// </summary>
        public string Accesskey { get; set; }
    }
}
