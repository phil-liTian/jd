using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 建行微信支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CCBWxPayAccount: BasePayAccount
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 账号密钥
        /// </summary>
        public string AppSecret { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        public string MerChantId { get; set; }

        /// <summary>
        /// 商户柜台代码
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 分行代码
        /// </summary>
        public string BankChId { get; set; }
        /// <summary>
        /// 公钥
        /// </summary>
        public string PubKey { get; set; }

        /// <summary>
        /// 操作员号
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 操作员交易密码
        /// </summary>
        public string PayPwd { get; set; }
        /// <summary>
        /// 操作员登录密码
        /// </summary>
        public string QUPwd { get; set; }

        /// <summary>
        /// 证书文件
        /// </summary>
        public byte[] Certificate { get; set; }
        /// <summary>
        /// 证书文件的string
        /// </summary>
        public string CertificateString { get; set; }
        /// <summary>
        ///证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }
        /// <summary>
        /// 建行外联平台地址，建行外联平台IP地址和端口号，服务器和外联平台在一起则是http://127.0.0.1:20001
        /// </summary>
        public string LocalPlatformUrl { get; set; }


        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MerChantId);


        public override string GetMchId()
        {
            return MerChantId;
        }

        public override string GetAppId()
        {
            return AppId;
        }
    }
}
