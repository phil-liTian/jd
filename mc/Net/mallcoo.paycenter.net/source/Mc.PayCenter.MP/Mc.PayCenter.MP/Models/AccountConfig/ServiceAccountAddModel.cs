using System;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class ServiceAccountAddModel
    {
        public long Id { get; set; }
        /// <summary>
        /// 服务商号appid
        /// </summary>
        public string ParentAppId { get; set; }
        /// <summary>
        /// 服务商号支付秘钥
        /// </summary>
        public string ParentPayKey { get; set; }
        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string ParentMchId { get; set; }
        /// <summary>
        /// 证书文件字符串
        /// </summary>
        public string CertificateStr { get; set; }
        /// <summary>
        /// 证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }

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

        /// <summary>
        /// 创建者用户ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        public ServiceAccount ToAccount()
        {
            byte[] cert = null;
            if (!string.IsNullOrEmpty(CertificateStr))
                cert = Convert.FromBase64String(CertificateStr);
            return new ServiceAccount
            {
                ID = Id,
                Certificate = cert,
                CertificatePwd = CertificatePwd,
                CreateTime = CreateTime,
                CreateUserId = CreateUserId,
                Creator = Creator,
                ParentPayKey = ParentPayKey,
                ParentMchId = ParentMchId,
                ParentAppId = ParentAppId,
                IsUsePayPub = IsUsePayPub,
                PlatformPayPublicKey = PlatformPayPublicKey,
                PlatformPayPubKeyId = PlatformPayPubKeyId
            };
        }
    }
}