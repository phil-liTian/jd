using System;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay
{
    /// <summary>
    /// 支付宝请求公共参数
    /// </summary>
    /// <typeparam name="T">各请求实体内容</typeparam>
    public class AliPayData<T>:AliData
    {
        /// <summary>
        /// 支付宝分配给开发者的应用ID
        /// </summary>
        [HttpParam("app_id")]
        [JsonProperty("app_id")]
        public string AppId { get; set; }
        /// <summary>
        /// 接口名称
        /// </summary>
        [HttpParam("method")]
        [JsonProperty("method")]
        public string Method { get; set; }
        /// <summary>
        /// 仅支持JSON
        /// </summary>
        [HttpParam("format")]
        [JsonProperty("format")]
        public string Format { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign", false)]
        [JsonProperty("sign")]
        public string Sign { get; set; }
        /// <summary>
        /// 字符集
        /// </summary>
        [HttpParam("charset")]
        [JsonProperty("charset")]
        public string CharSet { get; set; }
        /// <summary>
        /// 签名类型RSA
        /// </summary>
        [HttpParam("sign_type")]
        [JsonProperty("sign_type")]
        public string SignType { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        [HttpParam("timestamp")]
        [JsonProperty("timestamp")]
        public string TimeStamp { get; set; }
        /// <summary>
        /// 版本号 固定为1.0
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string Version { get; set; }

        /// <summary>
        /// 请求参数主体
        /// </summary>
        [HttpParam("biz_content")]
        [JsonProperty("biz_content")]
        public T BizContent { get; set; }

        /// <summary>
        /// 初始化请求数据
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            AppId = account.AppId;
            Format = "json";
            CharSet = "utf-8";
            SignType = "RSA";
            TimeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Version = "1.0";
            PrivateKey = account.PrivateKey;
            PublicKey = account.PublicKey;
        }
        /// <summary>
        /// 设置签名
        /// </summary>
        /// <param name="sign"></param>
        public override void SetSign(string sign)
        {
            Sign = sign;
        }
    }
    /// <summary>
    /// 支付宝支付接口请求及响应数据基类
    /// </summary>
    public abstract class AliData
    {
        /// <summary>
        /// 私钥，用于生成请求签名
        /// </summary>
        [JsonIgnore]
        public string PrivateKey { get; set; }
        /// <summary>
        /// 公钥（支付宝的公钥）用于支付回调中验证签名
        /// </summary>
        [JsonIgnore]
        public string PublicKey { get; set; }
        /// <summary>
        /// 初始化请求参数
        /// </summary>
        /// <typeparam name="TOrder">订单或退款单类型</typeparam>
        /// <param name="order">订单或退款单数据</param>
        /// <param name="account">支付账号</param>
        public abstract void Init<TOrder>(TOrder order,AliPayAccount account);
        /// <summary>
        /// 设置签名
        /// </summary>
        /// <param name="sign"></param>
        public abstract void SetSign(string sign);
    }

    public class AliNoSecPayData<T> : AliPayData<T>
    {
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            base.Init(order, account);
            AppId = AliPayConfig.ServiceAppId;
            PrivateKey = AliPayConfig.ServicePrivateKey;
            PublicKey = AliPayConfig.ServicePublicKey;
        }
    }

    /// <summary>
    /// 支付宝无感停车V2
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class AliNoSecV2PayData<T> : AliPayData<T>
    {
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            base.Init(order, account);
            AppId = AliPayConfig.ServiceAppIdV2;
            PrivateKey = AliPayConfig.ServicePrivateKeyV2;
            PublicKey = AliPayConfig.ServicePublicKeyV2;
        }
    }
}
