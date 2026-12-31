using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 导出任务类型
    /// </summary>
    [Description("导出任务类型")]
    public enum ExportTaskType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 支付单导出
        /// </summary>
        [Description("支付单列表")]
        PaymentOrdersList =1,

        /// <summary>
        /// 支付成功的交易流水
        /// </summary>
        [Description("支付成功流水列表")]
        TradeFlowList =2,

        /// <summary>
        /// 退款单列表
        /// </summary>
        [Description("退款单列表")]
        RefundOrderList =3,

        /// <summary>
        /// 退款交易流水
        /// </summary>
        [Description("退款流水列表")]
        RefundFlowList =4,

        /// <summary>
        /// 手动退款交易流水列表
        /// </summary>
        [Description("手动退款单流水列表")]
        ManualRefundFlowList =5,

        /// <summary>
        /// 手动退款交易流水列表
        /// </summary>
        [Description("交易流水列表")]
        TransactionFlowList = 6,
        /// <summary>
        /// 线下订单
        /// </summary>
        [Description("线下订单")]
        OfflineOrder =7,
        /// <summary>
        /// 线下退单
        /// </summary>
        [Description("线下退单")]
        OfflineRefund =8,
        /// <summary>
        /// 手动退款单列表
        /// </summary>
        [Description("手动退款单列表")]
        ManualRefundOrderList = 9,

        /// <summary>
        /// 支付合单导出
        /// </summary>
        [Description("支付合单列表")]
        CombinePaymentOrderList = 10,

        /// <summary>
        /// 补差订单列表
        /// </summary>
        [Description("补差订单列表")]
        SubsidyOrderList = 11,
        /// <summary>
        /// 分账订单列表
        /// </summary>
        [Description("分账订单列表")]
        SharingOrderList = 12,
        /// <summary>
        /// 分账回退订单列表
        /// </summary>
        [Description("分账回退订单列表")]
        SharingReturnOrderList = 13,
        /// <summary>
        /// 进件工单列表
        /// </summary>
        [Description("进件工单列表")]
        ApplyMentOrderList = 14,
        /// <summary>
        /// 资金出境单列表
        /// </summary>
        [Description("资金出境单列表")]
        FundOverseaOrderList = 15,
        /// <summary>
        /// 消费积分列表
        /// </summary>
        [Description("消费积分列表")]
        OfflineConsumeList = 16,
    }
}
