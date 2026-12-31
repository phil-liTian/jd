using Mc.Incentive.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Relation
{
    /// <summary>
    /// 消费单是否可参与满赠对应关系
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsumeRelation : IAutoIncr<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 消费单ID（保存猫酷数据库后生成的ID）
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 是否已参与过满赠
        /// 若已参与过满赠，则不能再参与线上满赠
        /// </summary>
        public bool IsJoin { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 是否逻辑删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 构造函数赋初始值
        /// </summary>
        public ConsumeRelation()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            IsJoin = true;
            Status = 1;
            IsDel = false;
        }
    }
}
