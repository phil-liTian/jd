using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// 分账结果查询返回结果
    /// </summary>
    public class SharingQueryResult
    {

        /// <summary>
        /// 分账状态
        /// </summary>
        public string ShareState { get; set; }

        /// <summary>
        /// 分账结果
        /// </summary>
        public string ShareResult { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 分账完成时间
        /// </summary>
        public DateTime FinishTime { get; set; }
        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 渠道分账单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }
        /// <summary>
        /// 分账接收方商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 分账出资商户号
        /// </summary>
        public string FinancedMchNo { get; set; }

        /// <summary>
        /// 商户分账单号
        /// </summary>
        public string OutOrderNo { get; set; }

        /// <summary>
        ///分账失败原因
        /// </summary>
        public string FailReason { get; set; }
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
        /// 分账明细单号
        /// </summary>
        public string DetailId { get; set; }
        /// <summary>
        /// 是否需要重试
        /// </summary>
        public bool IsNeedRetryShare { get; set; }
        /// <summary>
        /// 重试类型
        /// </summary>
        public RetryShareType RetryType { get; set; }
    }
}
