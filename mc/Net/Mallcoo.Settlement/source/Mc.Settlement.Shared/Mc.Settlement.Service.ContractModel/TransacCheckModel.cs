using Mc.Settlement.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Service.ContractModel
{
    
    /// <summary>
    ///在资金占用事物队列
    /// </summary>
    public class CheckTransactionStatusRequest:RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// Mallcoo业务资金占用关联ID【商场资金池ID+资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 资金操作类型
        /// </summary>
        public PreType PreType { get; set; }
    }

    public class CheckTransactionStatusResponse : ResponseModel<TransactionStatus>
    {
    }
}
