using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// NoSecPayRspResultType    免密提交失败，免密提交成功，免密支付异常，订单超时支付,支付成功
    /// </summary>
    public enum NoSecPayRspResultType
    {
        /// <summary>
        /// 免密提交成功
        /// </summary>
        [Description("免密提交成功")]
        NoSecAccept = 1,
        /// <summary>
        /// 免密提交失败
        /// </summary>
        [Description("免密提交失败")]
        NoSecAcceptFail = 2,
        /// <summary>
        /// 免密扣款失败
        /// </summary>
        [Description("免密扣款失败")]
        NoSecFail = 3,
        /// <summary>
        /// 订单关闭
        /// </summary>
        [Description("订单关闭")]
        Closed = 4,
        /// <summary>
        /// 支付成功
        /// </summary>
        [Description("支付成功")]
        Success = 5,

        // <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")]
        Processing = 6,
    }
    /// <summary>
    /// 免密提交，支付状态查询，支付回调
    /// </summary>
    public enum NoSecPayRequestType
    {
        /// <summary>
        /// 免密提交
        /// </summary>
        [Description("免密提交")]
        NoSecAccept = 1,
        /// <summary>
        /// 订单状态查询
        /// </summary>
        [Description("订单状态查询")]
        OrderStateQuery = 2,
        /// <summary>
        /// 支付回调
        /// </summary>
        [Description("支付回调")]
        PayCallBack = 3,
    }

}
