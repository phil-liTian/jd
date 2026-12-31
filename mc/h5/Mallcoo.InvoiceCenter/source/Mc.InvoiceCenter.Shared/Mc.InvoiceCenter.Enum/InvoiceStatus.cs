using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 开票状态
    /// </summary>
    public enum InvoiceStatus
    {
        /// <summary>
        /// 预下单成功
        /// </summary>
        [Description("预下单成功")]
        PreOrderSuccess = 1,

        /// <summary>
        /// 预下单超时
        /// </summary>
        [Description("预下单已超时")]
        PreOrderTimeout = -1,

        /// <summary>
        /// 申请失败
        /// </summary>
        [Description("申请失败")]
        InvoiceApplyFail = -4,

        /// <summary>
        /// 开票中
        /// </summary>
        [Description("开票中")]
        InvoiceOpening = 2,

        /// <summary>
        /// 开票超时
        /// </summary>
        [Description("开票超时")]
        InvoiceTimeout = -2,

        /// <summary>
        /// 开票成功
        /// </summary>
        [Description("开票成功")]
        InvoiceSuccess = 3,

        /// <summary>
        /// 开票失败
        /// </summary>
        [Description("开票失败")]
        InvoiceFail = -3,
    }


    /// <summary>
    /// 微信插卡状态
    /// </summary>
    public enum WeChatCardStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        UnKnow = -1,

        /// <summary>
        /// 未授权
        /// </summary>
        [Description("未授权")]
        UnAuth = 0,
        /// <summary>
        /// 待插卡
        /// </summary>
        [Description("待插票")]
        InsertingCard = 1,
        /// <summary>
        /// 已插卡
        /// </summary>
        [Description("已插票")]
        InsertedCard = 2,

        /// <summary>
        /// 插卡失败
        /// </summary>
        [Description("插票失败")]
        InsertFail = -2
    }

    /// <summary>
    /// 邮件发送状态
    /// </summary>
    public enum EmailStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        UnKnow = -1,

        /// <summary>
        /// 未填写
        /// </summary>
        [Description("未填写")]
        NotInput = 0,

        /// <summary>
        /// 待发送
        /// </summary>
        [Description("待发送")]
        ToBeSent = 1,
        /// <summary>
        /// 已发送
        /// </summary>
        [Description("已发送")]
        BeenSent = 2,
        /// <summary>
        /// 发送失败
        /// </summary>
        [Description("发送失败")]
        SendFail = -2
    }

    /// <summary>
    /// 支付宝插卡状态
    /// </summary>
    public enum AliCardStatus
    {
        /// <summary>
        /// 无意义 预下单使用
        /// </summary>
        [Description("无意义")]
        UnKnow = -1,
        /// <summary>
        /// 未授权
        /// </summary>
        [Description("未授权")]
        UnAuth = 0,
        /// <summary>
        /// 待插卡
        /// </summary>
        [Description("待插票")]
        InsertingCard = 1,
        /// <summary>
        /// 已插卡
        /// </summary>
        [Description("已插票")]
        InsertedCard = 2,
        /// <summary>
        /// 插卡失败
        /// </summary>
        [Description("插卡失败")]
        InsertFail = -2
    }

    /// <summary>
    /// 短信发送状态
    /// </summary>
    public enum SMSStatus
    {
        /// <summary>
        /// 无意义 预下单使用
        /// </summary>
        [Description("无意义")]
        UnKnow = -3,
        /// <summary>
        /// 发送失败
        /// </summary>
        [Description("发送失败")]
        SendFail = -2,
        /// <summary>
        /// 未填写
        /// </summary>
        [Description("未填写")]
        NotInput = -1,
        /// <summary>
        /// 未授权
        /// </summary>
        [Description("未授权")]
        UnAuth = 0,
        /// <summary>
        /// 待发送
        /// </summary>
        [Description("待发送")]
        ToBeSent = 1,
        /// <summary>
        /// 已发送
        /// </summary>
        [Description("已发送")]
        BeenSent = 2
    }
}
