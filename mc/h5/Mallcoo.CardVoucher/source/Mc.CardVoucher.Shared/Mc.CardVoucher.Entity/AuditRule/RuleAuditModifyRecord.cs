using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 券模板审核更正记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RuleAuditModifyRecord : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 审核记录ID【AuditRuleRecord.ID】
        /// </summary>
        public string AuditRecordID { get; set; }

        /// <summary>
        /// 券模板ID【CardVoucherRule.ID】
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券模板信息
        /// </summary>
        public CardVoucherRule RuleInfo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
