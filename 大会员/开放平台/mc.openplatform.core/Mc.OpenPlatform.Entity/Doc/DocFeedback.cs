using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity.Doc
{
    /// <summary>
    /// 文档平台意见反馈表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DocFeedback : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 提交用户ID（未登录为0）
        /// </summary>
        public long DocUserID { get; set; }

        /// <summary>
        /// 提交用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 问题类型 1:接口调用 2:认证问题 3:文档错误 4:功能建议 5:其他
        /// </summary>
        public int Category { get; set; }

        /// <summary>
        /// 反馈标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 反馈内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 联系方式（可选）
        /// </summary>
        public string Contact { get; set; }

        /// <summary>
        /// 提交时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public DocFeedback()
        {
            CreateTime = DateTime.Now;
        }
    }
}