using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 支付支付参数
    /// </summary>
    public class AliPayParams
    {
        /// <summary>
        /// Key
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 收款AppId
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 接口方法
        /// </summary>
        public string Method { get; set; }
        /// <summary>
        /// 格式 JSON
        /// </summary>
        public string Format { get; set; }
        /// <summary>
        /// 支付完成跳转地址
        /// </summary>
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 字符集 utf-8
        /// </summary>
        public string Charset { get; set; }
        /// <summary>
        /// 签名类型 RSA
        /// </summary>
        public string SignType { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        public string Sign { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimeStamp { get; set; }
        /// <summary>
        /// 接口版本 1.0
        /// </summary>
        public string Version { get; set; }
        /// <summary>
        /// 异步通知地址
        /// </summary>
        public string NotifyUrl { get; set; }
        /// <summary>
        /// 业务请求参数
        /// </summary>
        public BizContent BizContent { get; set; }
    }
    /// <summary>
    /// 支付宝支付参数主体
    /// </summary>
    public class BizContent
    {
        public string Body { get; set; }
        public string Subject { get; set; }
        public string OutTradeNo { get; set; }
        public string TimeoutExpress { get; set; }
        public decimal TotalAmount { get; set; }
        public string SellerId { get; set; }
        public string AuthToken { get; set; }
        public string ProductCode { get; set; }
    }
}
