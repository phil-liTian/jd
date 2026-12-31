using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Request
{
    /// <summary>
    /// 业务资金确认操作 接口入参
    /// </summary>
    public class MallSettlementEnsureRequest : BaseSettlementRequest
    {
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public int CashPlatformID { get; set; }

        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public int CashBusinessID { get; set; }

        /// <summary>
        /// Mallcoo业务资金占用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public TransactionStatus TransactionStatus { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PreType PreType { get; set; }
    }
}
