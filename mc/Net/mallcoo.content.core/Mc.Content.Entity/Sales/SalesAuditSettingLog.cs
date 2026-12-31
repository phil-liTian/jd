using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.Entity.Sales
{
    /// <summary>
    /// 审核配置-日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SalesAuditSettingLog : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 审核分组配置ID
        /// </summary>
        public long AuditGroupID { get; set; }
        /// <summary>
        /// 修改前的配置数据
        /// </summary>
        public string SettingJson { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public SalesAuditSettingLog() { }

        public SalesAuditSettingLog(long mallID,long auditGroupID,string settingJson,long userID,string userName)
        {
            MallID = mallID;
            AuditGroupID = auditGroupID;
            SettingJson = settingJson;
            CreatorID = userID;
            Creator = userName;
            CreateTime = DateTime.Now;
        }
    }
}
