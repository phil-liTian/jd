using Mc.Custom.Enum.DataSync;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YXCMEGA
{
    /// <summary>
    /// 南翔印象城等级变更同步记录
    /// </summary>
    public class GradeChangeDataSync : GIDEntity
    {
        /// <summary>
        /// 会员ID
        /// </summary>
        public string MemberId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 原始等级ID
        /// </summary>
        public string BeforeGradeID { get; set; }
        /// <summary>
        /// 原始等级名称
        /// </summary>
        public string BeforeGradeName { get; set; }
        /// <summary>
        /// 目标等级ID
        /// </summary>
        public string AfterGradeID { get; set; }
        /// <summary>
        /// 目标等级名称
        /// </summary>
        public string AfterGradeName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 等级变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ChangeDatetime { get; set; }
        /// <summary>
        /// 同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncDatetime { get; set; }
        /// <summary>
        /// 同步结果
        /// </summary>
        public DataSyncStatus SyncStatus { get; set; }
        /// <summary>
        /// 异常
        /// </summary>
        public string SyncException { get; set; }
    }
}
