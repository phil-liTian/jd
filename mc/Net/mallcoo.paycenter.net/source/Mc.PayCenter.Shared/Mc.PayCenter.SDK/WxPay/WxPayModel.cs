using System;
using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay
{
    /// <summary>
    /// 微信请求数据基类
    /// </summary>

    [BsonIgnoreExtraElements]
    public  class WxPayModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 公众号appid
        /// </summary>
        [HttpParam("appid")]
        public string AppId { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("mch_id")]
        public string MchId { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign",false)]
        public string Sign { get; set; }
        /// <summary>
        /// 支付密钥
        /// </summary>
        [BsonIgnore]
        public string PayKey { get; set; }
        [HttpParam("sub_appid")]
        public string SubAppId { get; set; }
        [HttpParam("sub_mch_id")]
        public string SubMchId { get; set; }

        /// <summary>
        /// 随机字符串
        /// </summary>
        [HttpParam("nonce_str")]
        public string NonceStr { get; set; }
        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("sign_type")]
        public string SignType { get; set; }

        /// <summary>
        /// 请求链接
        /// </summary>
        [BsonIgnore]
        public  string Url { get;  set; }
        /// <summary>
        /// 证书
        /// </summary>
        [BsonIgnore]
        public byte[] CertBytes { get; set; }
        /// <summary>
        /// 证书密码
        /// </summary>
        [BsonIgnore]
        public string CertPwd { get; set; }

        /// <summary>
        /// 通过微信账户信息生成请求数据
        /// </summary>
        /// <param name="account"></param>
        private  void FromAccount(WxPayAccount account)
        {
            if (!account.IsSubAccount)
            {
                AppId = account.AppId;
                MchId = account.MchId;
                PayKey = account.PayKey;
            }
            else
            {
                AppId = account.ParentAppId;
                MchId = account.ParentMchId;
                PayKey = account.ParentPayKey;
                SubAppId = account.AppId;
                SubMchId = account.MchId;
            }
            NonceStr = Guid.NewGuid().ToString("n");
            SignType = "MD5";
            CertBytes = account.Certificate;
            CertPwd = account.CertificatePwd;
        }

        public  void FromOrder<T>(T order, WxPayAccount account)
        {
            FromAccount(account);
            SetOrderData(order);
        }

        protected virtual void SetOrderData<T>(T order)
        {
        }
    }
}