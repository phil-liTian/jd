using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// App 信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppInfo : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 操作系统类型
        /// </summary>
        public MobileOSType OSType { get; set; }

        /// <summary>
        /// ProjectApp（项目APP信息配置）ID
        /// </summary>
        public long ProjectAppID { get; set; }
        
        /// <summary>
        /// 推送Key
        /// </summary>
        public string PushKey { get; set; }

        /// <summary>
        /// 推送Secret
        /// </summary>
        public string PushSecret { get; set;}

        /// <summary>
        /// App文件最终下载地址
        /// </summary>
        public string AppUrl { get; set; }

        /// <summary>
        /// update站点下载地址
        /// </summary>
        public string UpdateDownloadUrl { get; set; }

        /// <summary>
        /// IOS证书
        /// </summary>
        public byte[] Certificate { get; set; }

        public List<ApnsProviderConfig> ApnsCerts { get; set; }

        /// <summary>
        /// 是否开发者证书
        /// </summary>
        public bool IsDeveloper { get; set; }

        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        
        /// <summary>
        /// 构造
        /// </summary>
        public AppInfo()
        {
            IsDeveloper = true;
            OSType = MobileOSType.Android;
            //CreateTime = UpdateTime = DateTime.Now;
            Status = Status.Normal;
            ApnsCerts=new List<ApnsProviderConfig>();
        }
    }
    /// <summary>
    /// IOS证书配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ApnsProviderConfig
    {
        /// <summary>
        /// 证书ID= certType
        /// 1个人版，开发环境
        /// 2个人版，发布环境
        /// 3企业版，开发环境
        /// 4企业版，发布环境
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 证书字节流
        /// </summary>
        public byte[] CertBytes { get; set; }
        /// <summary>
        /// 是否开发者证书
        /// </summary>
        public bool IsSanBox { get; set; }
        /// <summary>
        /// 证书密码
        /// </summary>
        public string CertPwd { get; set; }
        /// <summary>
        /// 最后修改时间，如果和缓存不一致，则需更新
        /// </summary>
        public long UpdateTime { get; set; }
    }
}
