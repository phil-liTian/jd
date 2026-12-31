using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付基础请求参数
    /// </summary>
    public class YunShanFuBaseData
    {
        /// <summary>
        /// 版本号
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string version { get; set; }

        /// <summary>
        /// 编码方式,默认取值：UTF-8
        /// </summary>
        [HttpParam("encoding")]
        [JsonProperty("encoding")]
        public string encoding { get; set; }

        /// <summary>
        /// 订单发送时间，YYYYMMDDhhmmss
        /// </summary>
        [HttpParam("txnTime")]
        [JsonProperty("txnTime")]
        public string txnTime { get; set; }
        /// <summary>
        /// 接入类型
        /// </summary>
        [HttpParam("accessType")]
        [JsonProperty("accessType")]
        public string accessType { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("signature")]
        [JsonProperty("signature")]
        public string signature { get; set; }
        /// <summary>
        /// 签名方法
        /// </summary>
        [HttpParam("signMethod")]
        [JsonProperty("signMethod")]
        public string signMethod { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        [HttpParam("merId")]
        [JsonProperty("merId")]
        public string merId { get; set; }
        [BsonIgnore]
        public YunShanFuCert Cert { get; set; }

        public YunShanFuBaseData(YunShanFuPayAccount account)
        {
            version = "5.1.0";
            encoding="UTF-8";//编码方式
            accessType = "0";
            signMethod = "01";
            merId = account.MerId;


            Cert = YunShanFuDataBuilder.InitCert(account.PrivateCert, account.CertPwd);

        }

    }
}
