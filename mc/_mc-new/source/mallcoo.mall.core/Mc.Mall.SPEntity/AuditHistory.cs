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
    /// 商场申请审核记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuditHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场申请ID
        /// </summary>
        public long MallApplyID { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        public ApplyState ApplyState { get; set; }
        /// <summary>
        /// 审核意见
        /// </summary>
        public string AuditAdvice { get; set; }
        /// <summary>
        /// 审核人
        /// </summary>
        public string Auditer { get; set; }
        /// <summary>
        /// 审核人ID
        /// </summary>
        public long AuditerID { get; set; }
        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AuditTime { get; set; }

    }
}
