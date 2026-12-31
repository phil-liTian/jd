using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 银联商务支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QmfWxPayAccount: QmfPayAccount
    {

        /// <summary>
        /// 微信密钥，用于获取Accesstoken
        /// </summary>
        public string WxAppSecret { get; set; }
        /// <summary>
        /// 获取AppSecret
        /// </summary>
        /// <returns></returns>
        public override string GetAppSecret()
        {
            return WxAppSecret ?? "";
        }
    }
}
