using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.Protocol.Sharing.result
{
    /// <summary>
    /// 解冻结果
    /// </summary>
    public class UnfreezeSharingOrderResult
    {
        /// <summary>
        /// 完结分账单号，业务完结分账单号
        /// </summary>
        public string OrderId { get; set; }
    }
}
