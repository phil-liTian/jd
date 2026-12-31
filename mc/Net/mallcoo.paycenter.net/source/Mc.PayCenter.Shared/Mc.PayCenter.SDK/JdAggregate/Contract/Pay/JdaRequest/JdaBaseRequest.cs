using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaRequest
{
    /// <summary>
    /// 京东聚合支付参数父类
    /// </summary>
    public abstract class JdaBaseRequest
    {
        /// <summary>
        /// 代理商编号
        /// </summary>
        public string agentNum { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string customerNum { get; set; }
    }
}
