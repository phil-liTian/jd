using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 通联支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AllInPayAccount: BasePayAccount
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string CusId { get; set; }

        /// <summary>
        /// 微信公众号appid
        /// </summary>
        public string WxAppId { get; set; }

        /// <summary>
        /// 微信公众号AppSecret
        /// </summary>
        public string WxAppSecret { get; set; }

        /// <summary>
        /// 平台分配的APPID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 密钥
        /// </summary>
        public string PayKey { get; set; }


        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(WxAppId);

        public override string GetMchId()
        {
            return CusId;
        }
        public override string GetAppId()
        {
            return WxAppId;
        }

        public override string GetAppSecret()
        {
            return WxAppSecret;
        }

    }
}
