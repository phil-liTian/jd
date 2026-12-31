using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class RefundInfoModel
    {
        /// <summary>
        /// 是否支持退款审核
        /// </summary>
        public bool IsRefundAudit { get; set; } = true;
        /// <summary>
        /// 整单退
        /// </summary>
        public bool IsWholeRefund { get; set; } = true;
        /// <summary>
        /// 随时退
        /// </summary>
        public bool IsAnyTimeRefund { get; set; } = true;
        /// <summary>
        /// 过期自动退
        /// </summary>
        public bool IsExpireAutoRefund { get; set; } = true;
    }
}
