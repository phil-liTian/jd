using System.ComponentModel;

namespace Mc.InvoiceCenter.Code
{
    public enum InvoiceCenterCode
    {
        /// <summary>
        /// 无有效的开票项目
        /// </summary>
        [Description("无有效的开票项目")]
        NotInvoiceProject = 1000,

        /// <summary>
        /// 无有效的订单
        /// </summary>
        [Description("无有效的订单")]
        NotOrder = 1001,

        /// <summary>
        /// 存在已开票或开票中的订单
        /// </summary>
        [Description("存在已下单、已开票或开票中的订单")]
        ExistDealOrder = 1002,

        /// <summary>
        /// 业务单号已存在
        /// </summary>
        [Description("业务单号已存在")]
        ExistBusinessOrderNo = 1003,

        /// <summary>
        /// 无效的预开票订单
        /// </summary>
        [Description("无效的预开票订单")]
        InvalidInviceOrder = 1004,

        /// <summary>
        /// 无效的开票配置
        /// </summary>
        [Description("无效的开票配置")]
        InvalidInviceConfig = 1005,

        /// <summary>
        /// 发票抬头名称不能为空
        /// </summary>
        [Description("发票抬头名称不能为空")]
        InvalidInviceTitle = 1006,

        /// <summary>
        /// 开票订单无效
        /// </summary>
        [Description("开票订单无效")]
        InvalidOpeningOrder = 1007,

        /// <summary>
        /// 开票异常
        /// </summary>
        [Description("开票异常")]
        ExceptionOpeningOrder = 1008,

        /// <summary>
        /// 开票失败
        /// </summary>
        [Description("开票失败")]
        OpeningOrderFail = 1009,

        /// <summary>
        /// 开票超时
        /// </summary>
        [Description("开票超时")]
        OpeningOrderTimeout = 1010,

        /// <summary>
        /// 超过开票限额
        /// </summary>
        [Description("超过开票限额")]
        OutOfMaxInvoiceAmount = 1011,
        /// <summary>
        /// 超过开票限制时间
        /// </summary>
        [Description("超过开票限制时间")]
        OutOfInvoiceTimeLimited = 1012,
        /// <summary>
        /// 该车场订单暂不支持开票
        /// </summary>
        [Description("该车场订单暂不支持开票")]
        BillingNotSupported = 1013,

        /// <summary>
        /// 手机号不能为空
        /// </summary>
        [Description("手机号不能为空")]
        InvalidMobile = 1014,
        /// <summary>
        /// 订单过期时间必须大于当前时间
        /// </summary>
        [Description("订单过期时间必须大于当前时间")]
        ExpireTime = 1015,
    }
}
