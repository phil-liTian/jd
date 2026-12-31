using System;

namespace Mc.Settlement.ONS.Model
{
    /// <summary>
    ///资金占用事物队列
    /// </summary>
    public class Occupy_ONSModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
        /// Mallcoo业务资金占用关联ID【商场资金池ID+资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 消息状态1：半消息，2：commit，3：rollback
        /// </summary>
        public int MsgStatus { get; set; }
    }
}
