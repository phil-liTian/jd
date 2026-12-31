using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.McNotify
{
    public class SharingResult
    {
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string out_order_no { get; set; }

        /// <summary>
        /// 支付渠道分账订单号
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 分帐方商户号
        /// </summary>
        public string FinancedMchNo { get; set; }
        /// <summary>
        /// 结果状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 是否需要重试
        /// </summary>
        public bool IsNeedRetryShare { get; set; }
        /// <summary>
        /// 重试类型
        /// </summary>
        public RetryShareType RetryType { get; set; }
        /// <summary>
        /// 分账失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
