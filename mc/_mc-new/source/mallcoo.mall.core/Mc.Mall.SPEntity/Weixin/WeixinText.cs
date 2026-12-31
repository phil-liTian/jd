using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 微信文本
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinText : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID{ get; set; }
        /// <summary>
        /// 转发内容
        /// </summary>
        public string Content{ get; set; }

        #region Mallcoo保留字段
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime{ get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID{ get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator{ get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime{ get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID{ get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator{ get; set; }

        /// <summary>
        /// 状态
        /// </summary>		
        public Status Status{ get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public WeixinText()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
