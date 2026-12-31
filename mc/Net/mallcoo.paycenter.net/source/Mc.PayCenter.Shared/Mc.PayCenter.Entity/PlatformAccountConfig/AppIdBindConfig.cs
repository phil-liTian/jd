using Mc.PayCenter.Enum.PlatformAccount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    [BsonIgnoreExtraElements]
    public class AppIdBindConfig :IAutoIncr<long>
    {

        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 电商平台账号
        /// </summary>
        public long AccountId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<AppIdConfigInfo>  BindAppIdConfigList { get; set; }
        ///// <summary>
        ///// 状态
        ///// </summary>
        //public AppIdConfigStatus Status { get; set; }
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

    }

    /// <summary>
    /// 
    /// </summary>
    public class AppIdConfigInfo
    {
        ///// <summary>
        ///// 所属商场ID
        ///// </summary>
        //public long MallId { get; set; }

        /// <summary>
        /// 商场列表
        /// </summary>
        public List<long> MallIdList { get; set; }

        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public AppIdPlatformType PlatformType { get; set; }
        /// <summary>
        /// 密钥，用于获取Accesstoken
        /// </summary>
        public string AppSecret { get; set; }
    }
}
