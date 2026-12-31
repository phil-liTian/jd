using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PlatformAccount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PlatformAccountConfig
{
    /// <summary>
    /// 电商平台账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PlatformAccount : IAutoIncr<long>
    {
        /// <summary>
        ///平台账号ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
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


        /// <summary>
        /// 服务的商场
        /// </summary>
        public List<long> MallIdList { get; set; }


        public string AppId { get; set; }

        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// 证书文件 
        /// </summary>
        public byte[] Certificate { get; set; }
        /// <summary>
        /// 证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public AccountState Status { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建者姓名
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建者ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 支付平台证书文件 
        /// </summary>
        public byte[] PayPlatformCertificate { get; set; }
        /// <summary>
        /// apiv3密钥
        /// </summary>
        public string ApiV3PayKey { get; set; }
        /// <summary>
        /// 支付平台证书序列号
        /// </summary>
        public string PayPlatformCertSerialNo { get; set; }
        /// <summary>
        /// 证书更改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CertUpdateTime { get; set; }

        /// <summary>
        /// 聚合支付AccessKey
        /// </summary>
        [BsonIgnore]
        public string AccessKey { get { return ""; } }
        /// <summary>
        /// 账号所属业务类型
        /// </summary>
        public ApplyCategories? BusinessType { get; set; }

        /// <summary>
        ///账号扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument AccountExtend { get; set; }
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
    /// 微信商圈收付通平台扩展详情
    /// </summary>
    public class WxCirclePlatformExtend 
    {
        /// <summary>
        ///电商平台承担手续费
        /// </summary>
        public bool PlatformBearFee { get; set; }
    }
}
