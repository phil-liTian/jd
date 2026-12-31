using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaRequest
{
    /// <summary>
    /// 分期试算接口
    /// </summary>
    public class JdaPayCreditFqQueryRequest
    {
        /// <summary>
        /// 商户号，白条分配
        /// </summary>
        public string merchantCode { get; set; }

        /// <summary>
        /// 二级商户号（具体商家）
        /// </summary>
        public string subMerchantCode { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public string sourceType { get; set; }

        /// <summary>
        /// 业务码
        /// </summary>
        public string appCode { get; set; }

        /// <summary>
        /// version 3.0
        /// </summary>
        public string payAmount { get; set; }

        /// <summary>
        /// 3.0
        /// </summary>
        public string version { get; set; }


        /// <summary>
        /// 白条分配
        /// </summary>
        public string appId { get; set; }

        public string IsMarketing { get; set; }

    }
}
