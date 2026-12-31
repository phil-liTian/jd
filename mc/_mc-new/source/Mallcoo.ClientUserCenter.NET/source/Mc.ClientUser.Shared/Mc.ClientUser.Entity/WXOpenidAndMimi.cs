using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 微信openid与小程序openid关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WXOpenidAndMimi : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 微信openid
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 小程序openid
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 商场MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectConfigID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        //public long UserID { get; set; }
        /// <summary>
        /// 状态 
        /// </summary>
        public Status Status { get; set; }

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
        /// LogicID
        /// </summary>
        public long? LogicID { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }

        public WXOpenidAndMimi()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

    }
}
