using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{

    /// <summary>
    /// 新鸿基  会员权益设置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XHJMemberRightSet : IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 智选控制
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 会员权益
        /// </summary>
        public List<MemberRight> MemberRights { get; set; }

        /// <summary>
        /// 使用次数限制, 0：不限制；1：每日最多使用
        /// </summary>
        public int LimitMemberType { get; set; }

        /// <summary>
        /// 限制使用次数
        /// </summary>
        public long LimitMemberCount { get; set; }

        /// <summary>
        /// 绑定频次 0：每日；1：每周；2：每月
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public XHJMemberRightSet()
        {
            MemberRights = new List<MemberRight>();
            CreateTime = DateTime.Now;
        }
    }
}
