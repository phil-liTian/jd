using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 用户券同步记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserCouponSyncLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 后台配置分组ID
        /// </summary>
        public string GroupID { get; set; }

        /// <summary>
        /// 后台配置营销活动关联券模板-ID
        /// </summary>
        public long RCID { get; set; }

        /// <summary>
        /// 同步状态
        /// </summary>
        public SyncState State { get; set; }

        /// <summary>
        /// 实际操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public virtual long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public virtual string Creator { get; set; }

        /// <summary>
        /// 同步类型 0：后台 1:服务自动同步
        /// </summary>
        public int SyncType { get; set; } = 0;
    }
}
