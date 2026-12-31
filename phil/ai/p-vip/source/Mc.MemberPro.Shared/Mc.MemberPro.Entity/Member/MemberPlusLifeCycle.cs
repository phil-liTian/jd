using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员生命周期表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPlusLifeCycle : IEntity<string>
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
        /// 付费会员ID（MemberPlus.ID）
        /// </summary>
        public long MemberPlusID { get; set; }

        /// <summary>
        /// 操作类别
        /// </summary>
        public MemberPlusOperateType MemberPlusOperateType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperateName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }
    }
}
