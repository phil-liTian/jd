using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    public class SubsidyCreatModel
    {
        /// <summary>
        /// 是否处理成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 是否需要重试
        /// </summary>
        public bool IsNeedRetryShare { get; set; }

        /// <summary>
        /// 补差Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 补差Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 补差结果
        /// </summary>
        public string Result { get; set; }

        /// <summary>
        /// 微信补差订单号
        /// </summary>
        public string SubsidyNo { get; set; }

        /// <summary>
        /// 补差完成时间
        /// </summary>
        public DateTime SuccessTime { get; set; }

        /// <summary>
        /// 分账方商户号
        /// </summary>
        public string FinancedMchNo { get; set; }
    }
}
