using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 用户评价表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserEvaluate : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 点赞来源类型（商家，商品...）
        /// </summary>
        public EvaluateSourceType SourceType { get; set; }

        /// <summary>
        /// 评价类型（赞or踩）
        /// </summary>
        public EvaluateType Type { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserEvaluate()
        {
            SourceType = EvaluateSourceType.ItemPraise;
            Type = EvaluateType.Praise;
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
