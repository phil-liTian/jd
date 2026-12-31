using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 订单日志事件
    /// </summary>
    public enum OrderLogEvent
    {

        /// <summary>
        /// 服务异常
        /// </summary>
        [Description("服务异常")]
        Exception = -1,
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 订单创建
        /// </summary>
        [Description("订单创建")]
        Create = 1,
        /// <summary>
        /// 开票中
        /// </summary>
        [Description("开票中")]
        Opening = 2,
        /// <summary>
        /// 开票成功
        /// </summary>
        [Description("开票成功")]
        OpenSuccess = 3,
        /// <summary>
        /// 重复开票
        /// </summary>
        [Description("重复开票")]
        RepeatOpen = 4,
        /// <summary>
        /// 预开票订单超时
        /// </summary>
        [Description("预开票订单超时")]
        OrderTimeout = 5,
        /// <summary>
        /// 开票失败
        /// </summary>
        [Description("开票失败")]
        OpenFail = 6,
        // <summary>
        /// 出票成功
        /// </summary>
        [Description("出票成功")]
        InvoiceSuccess = 7,

        // <summary>
        /// 出票失败
        /// </summary>
        [Description("出票失败")]
        InvoiceFail = 8,

        /// <summary>
        /// 开票超时
        /// </summary>
        [Description("开票超时")]
        OpenTimeout = 9,

        /// <summary>
        /// 发票配置无效
        /// </summary>
        [Description("发票配置无效")]
        InvalidInvoiceConfig = 10,

        /// <summary>
        /// 获取发票电子文件失败
        /// </summary>
        [Description("获取发票电子文件失败")]
        QueryPDFFail = 11,

        /// <summary>
        /// 邮件发送成功
        /// </summary>
        [Description("邮件发送成功")]
        SendEmailSuccess = 12,

        /// <summary>
        /// 邮件发送失败
        /// </summary>
        [Description("邮件发送失败")]
        SendEmailFail = 13,

        /// <summary>
        /// 邮件发送失败-无有效邮箱
        /// </summary>
        [Description("邮件发送失败-无有效邮箱")]
        SendEmailFail_NotEmail = 14,

        /// <summary>
        /// 上传发票PDF文件成功
        /// </summary>
        [Description("上传发票PDF文件成功")]
        UploadInvoicPDFToWxSuccess = 15,

        /// <summary>
        /// 上传发票PDF文件失败
        /// </summary>
        [Description("上传发票PDF文件失败")]
        UploadInvoicPDFToWxFail = 16,

        /// <summary>
        /// 获取微信开票平台标识失败
        /// </summary>
        [Description("获取微信开票平台标识失败")]
        GetWxInvoiceS_PappidFail = 17,

        /// <summary>
        /// 设置商户联系方式失败
        /// </summary>
        [Description("设置商户联系方式失败")]
        SetWxContractFail = 18,

        /// <summary>
        /// 上传商家Logo失败
        /// </summary>
        [Description("上传商家Logo失败")]
        UploadLogoFail = 19,

        /// <summary>
        /// 创建商户发票模板失败
        /// </summary>
        [Description("创建商户发票模板失败")]
        CreateInvoiceTemplateFail = 20,

        /// <summary>
        /// 微信插卡成功
        /// </summary>
        [Description("微信插卡成功")]
        InsertInvoiceToWxSuccess = 21,

        /// <summary>
        /// 微信插卡失败
        /// </summary>
        [Description("微信插卡失败")]
        InsertInvoiceToWxFail = 22,

        /// <summary>
        /// 微信插卡授权失败
        /// </summary>
        [Description("微信插卡授权失败")]
        WxAuthFail = 23,

        /// <summary>
        /// 微信插卡授权成功
        /// </summary>
        [Description("微信插卡授权成功")]
        WxAuthSuccess = 24,
        /// <summary>
        /// 上传发票PDF文件至猫酷OSS服务器
        /// </summary>
        [Description("上传发票至文件服务器成功")]
        UploadInvoicPDFToMcSuccess = 25,
        /// <summary>
        /// 上传发票PDF文件至猫酷OSS服务器
        /// </summary>
        [Description("上传发票至文件服务器失败")]
        UploadInvoicPDFToMcFail = 26,
        /// <summary>
        /// 支付宝插卡成功
        /// </summary>
        [Description("支付宝插卡成功")]
        InsertInvoiceToAliPaySuccess = 27,

        /// <summary>
        /// 支付宝插卡失败
        /// </summary>
        [Description("支付宝插卡失败")]
        InsertInvoiceToAliPayFail = 28,
    }
}
