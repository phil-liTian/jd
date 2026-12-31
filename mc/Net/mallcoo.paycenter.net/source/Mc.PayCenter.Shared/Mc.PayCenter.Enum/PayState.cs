using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 支付状态
    /// </summary>
    public enum PayState : int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 待支付（支付单生成）
        /// </summary>
        [Description("待支付")]
        Watting = 1,
        /// <summary>
        /// 支付中（已请求过支付参数）
        /// </summary>
        [Description("支付中")]
        Paying =2,
        /// <summary>
        /// 支付成功
        /// </summary>
        [Description("支付完成")]
        Success = 3,
        /// <summary>
        /// 交易关闭
        /// </summary>
        [Description("交易关闭")]
        Closed = 4,
        /// <summary>
        /// 免密提交成功
        /// </summary>
        [Description("免密提交成功")]
        NoSecAccept =5,
        /// <summary>
        /// 免密扣款失败
        /// </summary>
        [Description("免密扣款失败")]
        NoSecFail =6,
    }
}
