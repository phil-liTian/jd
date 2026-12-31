using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 自动生成兑换码任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RedeemCodeGenerateTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 兑换码ID（RedeemCode.ID）
        /// </summary>
        public long RedeemCodeID { get; set; }
        
        /// <summary>
        /// 生成状态
        /// </summary>
        public GenerateStatus GenerateStatus { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public RedeemCodeGenerateTask()
        {
            CreateTime = DateTime.Now;
            GenerateStatus = GenerateStatus.NotActive;
        }
    }
}
