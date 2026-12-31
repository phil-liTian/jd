using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Request
{
    /// <summary>
    /// 业务资金锁定操作 接口入参
    /// </summary>
    public class MallSettlementPreRequest : BaseSettlementRequest
    {
        /// <summary>
        /// 金额(单位分)/点数
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public int CashPlatformID { get; set; }

        /// <summary>
        /// 服务商账号
        /// </summary>
        public string Ispno { get; set; }

        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public int CashBusinessID { get; set; }

        /// <summary>
        /// Mallcoo业务资金占用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 业务一级单号
        /// </summary>
        public string OneBusRefNO { get; set; }

        /// <summary>
        /// 业务二级单号
        /// </summary>
        public string TwoBusRefNO { get; set; }

        /// <summary>
        /// 业务一级ID
        /// </summary>
        public string OneBusRefID { get; set; }

        /// <summary>
        /// 业务二级ID
        /// </summary>
        public string TwoBusRefID { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OptionTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 锁定枚举
        /// </summary>
        public PreType PreType { get; set; }
    }
}
