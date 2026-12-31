using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 评论统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CommentStatics : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 评论类型
        /// </summary>
        public CommitType Type { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 平均分
        /// </summary>
        public double AVGScore { get; set; }

        /// <summary>
        /// 好评率(百分制)
        /// </summary>
        public decimal FavorRate { get; set; }

        /// <summary>
        /// 评价总数
        /// </summary>
        public int CommentSum { get; set; }

        /// <summary>
        /// 统计项
        /// </summary>
        public List<CommentStaticsValue> CommentStaticsList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CommentStatics()
        {
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CommentStaticsList = new List<CommentStaticsValue>();
        }
    }
    /// <summary>
    /// 统计项
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CommentStaticsValue
    {
        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int CommentSum { get; set; }
    }
}
