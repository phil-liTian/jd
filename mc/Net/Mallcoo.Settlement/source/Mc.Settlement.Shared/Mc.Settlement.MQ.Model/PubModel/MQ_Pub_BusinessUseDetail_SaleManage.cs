using Mc.Settlement.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.MQ.Model
{
    /// <summary>
    /// 业务资金使用明细发布（销控订阅）
    /// </summary>
    public class MQ_Pub_BusinessUseDetail_SaleManage
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 账号(计费中心生成)
        /// </summary>
        public string MallCashNo { get; set; }
        /// <summary>
        /// 销控产品ID
        /// </summary>
        public string ProdID { get; set; }
        /// <summary>
        /// 销控产品Code（对应服务商帐号MchNo）
        /// </summary>
        public string ProdCode { get; set; }
        /// <summary>
        /// 销控产品子项ID
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        /// 金额(点数)
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 流水单号(计费中心生成)
        /// </summary>
        public string No { get; set; }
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
        /// 业务资金操作类型
        /// </summary>
        public UseType UseType { get; set; }
        /// <summary>
        /// Mallcoo业务资金使用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 业务一级ID(业务传入，对应业务单号)
        /// </summary>
        public string OneBusRefID { get; set; }
        /// <summary>
        /// 业务二级ID(业务传入，对应业务单号)
        /// </summary>
        public string TwoBusRefID { get; set; }
        /// <summary>
        /// 业务一级单号(业务传入，对应业务单号)
        /// </summary>
        public string OneBusRefNO { get; set; }
        /// <summary>
        /// 业务二级单号(业务传入，对应业务单号)
        /// </summary>
        public string TwoBusRefNO { get; set; }
        /// <summary>
        ///操作时间
        /// </summary>
        public string OptionTime { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 单价/单位
        /// </summary>
        public double Unit { get; set; }
    }
}
