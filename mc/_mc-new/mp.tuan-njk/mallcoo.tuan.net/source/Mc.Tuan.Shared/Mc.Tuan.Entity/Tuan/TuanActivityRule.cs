using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 营销活动规则
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanActivityRule:IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 营销活动ID
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 活动分类
        /// </summary>
        public TuanActivityType ActivityType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 状态1正常，-1删除
        /// </summary>
        public TuanActivityRuleStatus Status { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreateUserID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///删除时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DeleteTime { get; set; }

        /// <summary>
        ///删除人ID
        /// </summary>
        public long DeleteUserID { get; set; }

        /// <summary>
        ///删除人
        /// </summary>
        public string Deleter { get; set; }

    }
}
