using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PlatformAccount;
using MongoDB.Bson;

namespace Mc.PayCenter.MP.Models.PlatformAccountConfig
{
    public class PlatformAccountAddModel
    {
        public long Id { get; set; }
        /// <summary>
        /// 电商平台账号
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// 电商平台账号名称
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// 电商平台主体
        /// </summary>
        public PlatformSubjectType PlatformSubject { get; set; }

        public string AppId { get; set; }

        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// 证书文件 
        /// </summary>
        public string Certificate { get; set; }
        /// <summary>
        /// 证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public AccountState Status { get; set; }

        /// <summary>
        /// apiv3密钥
        /// </summary>
        public string ApiV3PayKey { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public ApplyCategories BusinessType { get; set; }

        /// <summary>
        /// 电商平台承担手续费
        /// </summary>
        public bool PlatformBearFee { get; set; }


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

        public PlatformAccount ToConfig()
        {
            var config = new PlatformAccount
            {
                ID = Id,
                Account = Account,
                AccountName = AccountName,
                AppId = AppId,
                CertificatePwd = CertificatePwd,
                PayKey = PayKey,
                PlatformSubject = PlatformSubject,
                Version = 0,
                Status = Status,
                ApiV3PayKey = ApiV3PayKey,
                BusinessType = BusinessType,
                IsUsePayPub = IsUsePayPub,
                PlatformPayPublicKey = PlatformPayPublicKey,
                PlatformPayPubKeyId = PlatformPayPubKeyId
            };
            if (BusinessType == ApplyCategories.WxBusinessCircle)
            {
                WxCirclePlatformExtend platformExtend = new WxCirclePlatformExtend();
                platformExtend.PlatformBearFee = PlatformBearFee;

                config.AccountExtend = platformExtend.ToBsonDocument();
            }
            return config;
        }
    }
}