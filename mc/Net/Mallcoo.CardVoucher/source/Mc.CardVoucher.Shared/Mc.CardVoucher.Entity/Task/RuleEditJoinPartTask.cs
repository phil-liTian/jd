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
    /// 券模板变更适用商场任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RuleEditJoinPartTask : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 集团ID【集团券有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 当前券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 要修改的券模板ID集合
        /// </summary>
        public List<long> UpdateCVRIDList { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
