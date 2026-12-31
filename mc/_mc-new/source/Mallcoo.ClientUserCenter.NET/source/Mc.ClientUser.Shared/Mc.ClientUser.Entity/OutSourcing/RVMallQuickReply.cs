using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OutSourcing
{
    /// <summary>
    /// 小票审核平台-商场快捷回复
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RVMallQuickReply : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否基础标准回复
        /// </summary>
        public bool IsBase { get; set; }
        /// <summary>
        /// 回复名称(原因)老版本直接命名为ReplyType现不改动字段名称
        /// </summary>
        public string ReplyType { get; set; }
        /// <summary>
        /// 回复类型(ReplyType被名称字段占用故取名ReplyMaxType)
        /// </summary>
        public Enum.RVReplyMaxType ReplyMaxType { get; set; }
        /// <summary>
        /// 回复内容
        /// </summary>
        public string ReplyContent { get; set; }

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
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public RVMallQuickReply()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
