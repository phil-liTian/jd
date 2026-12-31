using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 意见反馈快捷回复
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallQAFastReply : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 回复名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 回复内容
        /// </summary>
        public string Content { get; set; }
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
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
        #endregion

        public MallQAFastReply()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = 1;
        }
    }
}
