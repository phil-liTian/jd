using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 渠道方的分账单号
    /// </summary>
    public class FinishSharingResult
    {
        /// <summary>
        /// 是否需要重试
        /// </summary>
        public bool NeedRetry { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 失败code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 渠道的分账单号
        /// </summary>
        public string SharingOrderNo { get; set; }

        /// <summary>
        /// 是否已经100%分账成功
        /// </summary>
        public bool IsAllShared { get; set; }
    }
}
