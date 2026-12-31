using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// PayAccountCommonResponse
    /// </summary>
    public class PayAccountCommonResponse
    {
        /// <summary>
        /// 微信公众账号
        /// </summary>
        public PayAccountWxResponse WxPayAccount { get; set; }
        /// <summary>
        /// 支付宝响应参数
        /// </summary>
        public PayAccountAliResponse AliPayAccount { get; set; }
        /// <summary>
        /// 威富通微信支付账号
        /// </summary>
        public PayAccountWftWxResponse WftWxPayAccount { get; set; }
        /// <summary>
        /// 银联微信支付账号
        /// </summary>
        public PayAccountUmsWxResponse  UmsWxPayAccount { get; set; }
        /// <summary>
        /// 平安付支付账号
        /// </summary>
        public PayAccountPafResponse PafPayAccount { get; set; }
        /// <summary>
        /// 银联账号
        /// </summary>
        public PayAccountUnionResponse UnionPayAccount { get; set; }
        /// <summary>
        /// 招商一网通支付账号
        /// </summary>
        public PayAccountCmbResponse CmbPayAccount { get; set; }
        /// <summary>
        /// 京东支付账号
        /// </summary>
        public PayAccountJdResponse JdPayAccount { get; set; }
        /// <summary>
        /// 京东免密支付账号
        /// </summary>
        public PayAccountJdNoSecResponse JdNoSecPayAccount { get; set; }
        /// <summary>
        /// 微信支付分免密支付账号
        /// </summary>
        public PayAccountWxResponse WxPointNoSecPayAccount { get; set; }

        /// <summary>
        /// 支付宝小程序支付账号
        /// </summary>
        public PayAccountAliMinResponse AliMinPayAccount { get; set; }

    }
    /// <summary>
    /// 获取支付中心微信账号
    /// </summary>
    public class PayAccountWxResponse
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 服务商号appid
        /// </summary>
        public string ParentAppId { get; set; }

        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string ParentMchId { get; set; }

        /// <summary>
        /// 是否子账号
        /// </summary>
        public bool IsSubAccount { get; set; }

        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }

        /// <summary>
        /// 服务商号支付秘钥
        /// </summary>
        public string ParentPayKey { get; set; }

        /// <summary>
        /// 是否第三方授权
        /// </summary>
        public bool Authed { get; set; }
        /// <summary>
        /// 子账号公众号APPID，用于公众号第三方授权
        /// </summary>
        public string SubMpAppId { get; set; }
        /// <summary>
        /// 密钥，用于获取Accesstoken
        /// </summary>
        public string AppSecret { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 证书文件（服务商模式下显示，其余为空）,需做Base64转换
        /// </summary>
        public string CertificateString { get; set; }
        /// <summary>
        /// 证书密钥，（服务商模式下显示，其余为空）
        /// </summary>
        public string CertificatePwd { get; set; }

        /// <summary>
        /// 服务商支付平台证书,（服务商模式下显示，其余为空）,需做Base64转换
        /// </summary>
        public string PlatformCertString { get; set; }
        /// <summary>
        /// 服务商支付平台证书序列号，（服务商模式下显示，其余为空）
        /// </summary>
        public string PlatformCertSerialNo { get; set; }

        /// <summary>
        /// 是否使用支付公钥
        /// </summary>
        public bool IsUsePayPub { get; set; }

        /// <summary>
        /// 微信支付公钥
        /// </summary>
        public string PlatformPayPublicKey { get; set; }

        /// <summary>
        /// 微信支付公钥Id
        /// </summary>
        public string PlatformPayPubKeyId { get; set; }
    }

    /// <summary>
    /// 获取支付中心支付宝账号
    /// </summary>
    public class PayAccountAliResponse
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 卖家账号
        /// </summary>
        public string SellerId { get; set; }
        /// <summary>
        /// 支付公钥
        /// </summary>
        public string PublicKey { get; set; }
        /// <summary>
        /// 支付私钥
        /// </summary>
        public string PrivateKey { get; set; }
        /// <summary>
        /// 是否使用RSA2签名
        /// </summary>
        public bool IsRsa2 { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }

    /// <summary>
    /// 获取支付中心银联账号
    /// </summary>
    public class PayAccountUnionResponse
    {
        /// <summary>
        /// 
        /// </summary>
        public string MerId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PublicKey { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
   /// <summary>
   /// 获取支付中心招商一网通账号
   /// </summary>
    public class PayAccountCmbResponse
    {
        /// <summary>
        /// 分行号
        /// </summary>
        public string BranchNo { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// 支付私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 支付公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 商户结账系统的操作员号
        /// </summary>
        public string OperatorNo { get; set; }

        /// <summary>
        /// 操作员登录密码
        /// </summary>
        public string Pwd { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
    /// <summary>
    /// 获取支付中心威富通微信账号
    /// </summary>
    public class PayAccountWftWxResponse
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 密钥，用于获取Accesstoken
        /// </summary>
        public string AppSecret { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class PayAccountUmsWxResponse
    {
        /// <summary>
        /// 
        /// </summary>
        public string MerId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Tid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MsgSrc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string InstMid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MsgSrcId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
    /// <summary>
    /// 平安付支付账号
    /// </summary>
    public class PayAccountPafResponse
    {
        /// <summary>
        /// 
        /// </summary>
        public string MerId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }

    /// <summary>
    /// 获取支付中心京东账号
    /// </summary>
    public class PayAccountJdResponse
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 支付加密密钥
        /// </summary>
        public string DesPayKey { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }

    /// <summary>
    /// 获取支付中心京东免密账号
    /// </summary>
    public class PayAccountJdNoSecResponse
    {
        /// <summary>
        /// 商户会员号
        /// </summary>
        public string MerId { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// Api证书文件的string
        /// </summary>
        public string CertificateString { get; set; }
        /// <summary>
        /// Api证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }
        /// <summary>
        /// 代付证书文件的string，即京东证书
        /// </summary>
        public string AgreementCertString { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 业务模板号，用于代扣签约
        /// </summary>
        public string TemplateNo { get; set; }
    }

    /// <summary>
    /// 获取支付中心支付宝账号
    /// </summary>
    public class PayAccountAliMinResponse
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 卖家账号
        /// </summary>
        public string SellerId { get; set; }
        /// <summary>
        /// 收款商户号appId
        /// </summary>
        public string MchAppId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
}
