using Mc.Settlement.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.MQ.Model
{
    /// <summary>
    /// 业务资金使用明细订阅
    /// </summary>
    public class MQ_Sub_BusinessUseDetail
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        public string MallCashNo { get; set; }
        /// <summary>
        /// 服务商账号
        /// </summary>
        public string ISPNO { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 流水单号
        /// </summary>
        //public string No { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 商场资金池ID
        /// </summary>
        public long CashPoolingID { get; set; }
        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public long CashBusinessID { get; set; }
        /// <summary>
        /// 业务资金池占用明细ID
        /// </summary>
        //public long BusinessCashDetailID { get; set; }
        /// <summary>
        /// 业务资金操作类型
        /// </summary>
        public UseType UseType { get; set; }
        /// <summary>
        /// Mallcoo业务资金使用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 业务一级ID
        /// </summary>
        public string OneBusRefID { get; set; }
        /// <summary>
        /// 业务二级ID
        /// </summary>
        public string TwoBusRefID { get; set; }
        /// <summary>
        /// 业务一级单号
        /// </summary>
        public string OneBusRefNO { get; set; }
        /// <summary>
        /// 业务二级单号
        /// </summary>
        public string TwoBusRefNO { get; set; }
        /// <summary>
        ///操作时间
        /// </summary>
        public DateTime OptionTime { get; set; }
    }
}
