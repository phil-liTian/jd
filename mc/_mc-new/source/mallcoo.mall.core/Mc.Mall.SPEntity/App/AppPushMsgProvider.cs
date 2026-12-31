using Repository.IEntity;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// Umeng 推送消息供应商信息
    /// </summary>
    public class UmengPushMsgProvider
    {
        /// <summary>
        /// App信息主键（用于保存推送证书相关信息）
        /// </summary>
        public long AppInfoId { get; set; }
        /// <summary>
        ///Android App秘钥
        /// </summary>
        public string AndroidAppKey { get; set; }

        /// <summary>
        /// Android 消息加密秘钥
        /// </summary>
        public string AndroidMessageSecret { get; set; }

        /// <summary>
        /// Android 消息服务秘钥
        /// </summary>

        public string AndroidAppMasterSecret { get; set; }
        /// <summary>
        /// 是否是测试证书
        /// 暂时用不上的字段
        /// </summary>
        public string IsSanBox { get; set; }


    }

    /// <summary>
    /// IOS APNS 推送消息供应商信息
    /// </summary>
    public class ApnsPushMsgProvider
    {
        /// <summary>
        /// App信息主键（用于保存推送证书相关信息）
        /// </summary>
        public long AppInfoId { get; set; }

        /// <summary>
        /// 测试环境证书文件名
        /// </summary>
        public string SandboxCertFileName { get; set; }

        /// <summary>
        /// 测试环境证书秘钥
        /// </summary>
        public string SandboxCertPwd { get; set; }


        /// <summary>
        /// 生产环境证书文件名
        /// </summary>
        public string ProductionCertFileName { get; set; }

        /// <summary>
        /// 生产环境证书秘钥
        /// </summary>
        public string ProductionCertPwd { get; set; }
        /// <summary>
        /// 推送证书的文件字节流
        /// </summary>
        public byte[] CertFileBytes { get; set; }
        /// <summary>
        /// 是否是测试证书
        /// </summary>
        public bool IsSanBox { get; set; }

    }

    

    /// <summary>
    /// APP 消息推送供应商信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppPushMsgProvider : IEntity<string>
    {
        private string _id;

        [BsonId]
        public string ID
        {
            get
            {
                if (string.IsNullOrEmpty(_id))
                    _id = string.Format("{0}-{1}", AppId, MallId);
                return _id;
            }
            set { _id = value; }
        }

        public int AppId { get; set; }

        public int MallId { get; set; }

        public ApnsPushMsgProvider ApnsProvider { get; set; }

        public UmengPushMsgProvider UmengProvider { get; set; }

    }
}
