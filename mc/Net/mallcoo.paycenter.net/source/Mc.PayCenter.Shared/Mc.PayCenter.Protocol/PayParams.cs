using System;
using System.Runtime.Serialization;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付参数响应
    /// </summary>
    public class PayParams
    {
        /// <summary>
        /// 支付宝响应参数
        /// </summary>
        public AliParams AliParams { get; set; }
        /// <summary>
        /// 微信支付参数
        /// </summary>
        public WxParams WxParams { get; set; }
        /// <summary>
        /// 银联支付参数
        /// </summary>
        public UnionParams UnionParams { get; set; }
        /// <summary>
        /// 平安付支付参数
        /// </summary>
        public PaParams PaPayParams { get; set; }
        /// <summary>
        /// 支付宝免密支付结果
        /// </summary>
        public AliNoSecResult AliNoSec { get; set; }
        /// <summary>
        /// 微信免密支付结果
        /// </summary>
        public WxNoSecResult WxNoSec { get; set; }

        /// <summary>
        /// 招商一网通支付参数
        /// </summary>
        public CmbParams CmbParams { get; set; }

        /// <summary>
        /// 京东支付参数
        /// </summary>
        public JdParams JdParams { get; set; }

        /// <summary>
        /// 招商免密支付结果
        /// </summary>
        public CmbNoSecResult CmbNoSec { get; set; }

        /// <summary>
        /// 电商付费通支付相关参数
        /// </summary>
        public WxParamsNew WxParamsNew { get; set; }

        /// <summary>
        /// 京东免密支付结果
        /// </summary>
        public JdNoSecResult JdNoSec { get; set; }

        /// <summary>
        /// 支付完成跳转链接
        /// </summary>
        public string OrderResultUrl { get; set; }

        /// <summary>
        /// 白条下单的参数
        /// </summary>
        public JdaWhiteBillResult JdaWhiteBillResult { get; set; }

        /// <summary>
        /// 京东聚合微信支付要素
        /// </summary>
        public JdaWxPayResult JdaWxPayResultResult { get; set; }

        /// <summary>
        /// 京东聚合支付宝支付要素
        /// </summary>
        public JdaAliPayResult JdaAliPayResult { get; set; }
        /// <summary>
        /// 江苏银行支付参数
        /// </summary>
        public JsbPayParams JsbPayParams { get; set; }

        /// <summary>
        /// 微信支付分免密支付结果
        /// </summary>
        public WxPointNoSecResult WxPointNoSec { get; set; }

        /// <summary>
        /// 云闪付响应参数
        /// </summary>
        public YunShanFuParams YunShanFuParams { get; set; }

        /// <summary>
        /// 通用支付参数
        /// </summary>
        public CommonPayParams CommonPayParams { get; set; }

        /// <summary>
        /// 支付单流水号
        /// </summary>
        public string PayOrderFlowId { get; set; }

    }

    /// <summary>
    /// C端使用的请求参数
    /// </summary>
    public class CommonPayParams
    {
        /// <summary>
        /// 渠道Id
        /// </summary>
        public int ChannelId { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public int ExecuteType { get; set; }
        /// <summary>
        /// 跳转路径
        /// </summary>
        public string RedirectUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SubmitHtml { get; set; }

        /// <summary>
        /// 支付宝Sdk支付参数
        /// </summary>
        public AliParams AliSdkParams { get; set; }
        /// <summary>
        /// 微信Sdk支付参数
        /// </summary>
        public WxParamsNew WxSdkParams { get; set; }
    }

    /// <summary>
    /// 招行一网通支付参数
    /// </summary>
    public class CmbParams
    {
        /// <summary>
        /// 自动提交的表单
        /// </summary>
        public string SubmitHtml { get; set; }
    }

    /// <summary>
    /// 微信免密支付结果
    /// </summary>
    public class WxNoSecResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrorCode { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrorDesc { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
    }

    /// <summary>
    /// 支付宝免密支付结果
    /// </summary>
    public class AliNoSecResult
    {
        /// <summary>
        /// 是否支付成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 第三方交易流水号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 错误码
        /// </summary>
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误原因
        /// </summary>
        public string Msg { get; set; }
        /// <summary>
        /// 查询状态码
        /// </summary>
        public string QueryCode { get; set; }
        /// <summary>
        /// 查询原因
        /// </summary>
        public string QueryMsg { get; set; }
        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string AliUserId { get; set; }
        /// <summary>
        /// 是否需要查询
        /// </summary>
        public bool NeedQuery { get; set; }
    }

    /// <summary>
    /// 支付宝支付参数
    /// </summary>
    public class AliParams
    {
        /// <summary>
        /// app用签名请求字符串，手机网站支付时为html
        /// </summary>
        public string Sn { get; set; }
    }
    /// <summary>
    /// 银联支付参数
    /// </summary>
    public class UnionParams
    {
        /// <summary>
        /// 自动提交的表单
        /// </summary>
        public string SubmitHtml { get; set; }
    }
    /// <summary>
    /// 平安付支付参数
    /// </summary>
    public class PaParams
    {
        /// <summary>
        /// 自动提交的表单
        /// </summary>
        public string SubmitHtml { get; set; }
    }

    /// <summary>
    /// 京东支付参数
    /// </summary>
    public class JdParams
    {
        /// <summary>
        /// 自动提交的表单
        /// </summary>
        public string SubmitHtml { get; set; }
    }

    /// <summary>
    /// 微信支付参数
    /// </summary>
    [DataContract]
    public class WxParams
    {
        /// <summary>
        /// appid
        /// </summary>
        [DataMember(Name = "appId")]
        public string AppId { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [DataMember(Name = "mchid")]
        public string MchId { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        [DataMember(Name = "timeStamp")]
        public string TimeStamp { get; set; }
        /// <summary>
        /// 随机字符串
        /// </summary>
        [DataMember(Name = "nonceStr")]
        public string NoceStr { get; set; }
        /// <summary>
        /// 签名类型
        /// </summary>
        [DataMember(Name = "signType")]
        public string SignType { get; set; }

        /// <summary>
        /// 统一下单接口返回的预支付Id
        /// </summary>
        [DataMember(Name = "prepay_id")]
        public string PrepayId { get; set; }
        /// <summary>
        /// 扩展字段，如果是公众号支付值为：prepay_id={PrepayId},App支付则固定为 Sign=WXPay
        /// </summary>
        [DataMember(Name = "package")]
        public string Package { get; set; }

        /// <summary>
        /// 支付签名
        /// </summary>
        [DataMember(Name = "paySign")]
        public string PaySign { get; set; }
    }
    /// <summary>
    /// 招行免密支付结果
    /// </summary>
    public class CmbNoSecResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 免密提交是否成功
        /// </summary>
        public bool NoSecAccept { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrorCode { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrorDesc { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 第三方交易流水号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 查询状态码
        /// </summary>
        public string QueryCode { get; set; }
        /// <summary>
        /// 查询结果描述
        /// </summary>
        public string QueryDesc { get; set; }
        /// <summary>
        /// 是否需要查询
        /// </summary>
        public bool NeedQuery { get; set; }
    }

    /// <summary>
    /// 电商付费通相关支付参数
    /// </summary>
    public class WxParamsNew
    {
        /// <summary>
        /// 
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string timeStamp { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string nonceStr { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string package { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string signType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string paySign { get; set; }

    }

    /// <summary>
    /// 京东免密支付结果
    /// </summary>

    public class JdNoSecResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 免密提交是否成功
        /// </summary>
        public bool NoSecAccept { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrorCode { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrorDesc { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 第三方交易流水号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 查询状态码
        /// </summary>
        public string QueryCode { get; set; }
        /// <summary>
        /// 查询结果描述
        /// </summary>
        public string QueryDesc { get; set; }
        /// <summary>
        /// 是否需要查询
        /// </summary>
        public bool NeedQuery { get; set; }
    }

    /// <summary>
    /// 白条聚合支付相关参数
    /// </summary>
    public class JdaWhiteBillResult
    {
        /// <summary>
        ///  聚合白条支付跳转收银台页面的地址
        /// </summary>
        public string ReturnUrl { get; set; }
    }

    /// <summary>
    /// 京东聚合微信支付
    /// </summary>
    public class JdaWxPayResult
    {
        /// <summary>
        /// 
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string timeStamp { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string nonceStr { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string package { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string signType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string paySign { get; set; }
    }

    /// <summary>
    /// 京东聚合支付宝支付
    /// </summary>
    public class JdaAliPayResult
    {
        /// <summary>
        /// app用签名请求字符串，用于唤起支付宝支付
        /// </summary>
        public string Sn { get; set; }
    }

    /// <summary>
    /// 江苏银行支付参数
    /// </summary>
    public class JsbPayParams
    {
        /// <summary>
        /// 自动提交的表单
        /// </summary>
        public string SubmitHtml { get; set; }
    }

    /// <summary>
    /// 微信支付分免密支付结果
    /// </summary>
    public class WxPointNoSecResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrorCode { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrorDesc { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
    }
    /// <summary>
    /// 云闪付参数
    /// </summary>
    public class YunShanFuParams
    {
        /// <summary>
        /// 银联受理订单号
        /// </summary>
        public string Tn { get; set; }
    }
}
