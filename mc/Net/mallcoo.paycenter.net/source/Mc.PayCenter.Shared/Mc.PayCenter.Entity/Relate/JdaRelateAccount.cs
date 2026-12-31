using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 聚合关联商户账号
    /// </summary>
    public class JdaRelateAccount: BaseRelateAccount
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
