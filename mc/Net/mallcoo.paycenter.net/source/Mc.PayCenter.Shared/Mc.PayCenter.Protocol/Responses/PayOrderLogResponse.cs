using System;
using System.Collections.Generic;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 支付单日志
    /// </summary>
    public class PayOrderLogResponse
    {
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState State { get; set; }
        /// <summary>
        /// 订单类型
        /// </summary>
        public string OrderType { get; set; }
        /// <summary>
        /// 订单标题
        /// </summary>
        public string OrderTitle { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public string PayChannel { get; set; }
        /// <summary>
        /// 退款单号列表
        /// </summary>
        public List<string> RefundList { get; set; }
        /// <summary>
        /// 过期时间秒数
        /// </summary>
        public int ExpireSeconds { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 订单的信息，比如数量、单价等
        /// </summary>
        public Dictionary<string, string> OrderInfo { get; set; }
        /// <summary>
        /// 可用的支付渠道列表
        /// </summary>
        public List<ChannelInfo> PayChannels { get; set; }

        /// <summary>
        /// 当前商场支持的支付渠道
        /// </summary>
        public List<SupportPayChannel> SupportPayChannels { get; set; }

        /// <summary>
        /// 支付成功后跳转的页面
        /// </summary>
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 订单所属用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 系统时间
        /// </summary>
        public DateTime ServiceTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }
    }
    /// <summary>
    /// 支付渠道信息
    /// </summary>
    public class ChannelInfo
    {
        /// <summary>
        /// 显示的支付渠道名称
        /// </summary>
        public string ChannelName { get; set; }
        /// <summary>
        /// 支付渠道图标地址
        /// </summary>
        public string IconUrl { get; set; }
        /// <summary>
        /// 支付渠道描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 是否显示描述
        /// </summary>
        public bool ShowDescription { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 是否使用新的拉起方式
        /// </summary>
        public bool UseNewExecute { get; set; }

        /// <summary>
        /// 拉起方式类型
        /// </summary>
        public int ExecuteType { get; set; }
    }

    /// <summary>
    /// 支持支付渠道原因
    /// </summary>
    public class SupportPayChannel
    {
        /// <summary>
        /// 显示的支付渠道名称
        /// </summary>
        public string ChannelName { get; set; }
        /// <summary>
        /// 支付渠道图标地址
        /// </summary>
        public string IconUrl { get; set; }
        /// <summary>
        /// 支付渠道描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 是否显示描述
        /// </summary>
        public bool ShowDescription { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 是否支持这个渠道
        /// </summary>
        public bool IsSupport { get; set; }

        /// <summary>
        /// 不支持支付渠道名称
        /// </summary>
        public string NotSupportReason { get; set; }

        /// <summary>
        /// 是否使用新的拉起方式
        /// </summary>
        public bool UseNewExecute { get; set; }

        /// <summary>
        /// 拉起方式类型
        /// </summary>
        public int ExcuteType { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }
    }
}
