using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{

    /// <summary>
    /// 会员权益定制 
    ///  a.会员使用次数：选择是否限制会员权益使用次数，如限制可配置每日使用几次
    ///  b.车辆使用次数：选择单车每日是否限制使用权益次数，如果限制可配置使用几次
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomizedMemberRightSet : IAutoIncr<string>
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
        /// 会员权益
        /// </summary>
        public List<MemberRight> MemberRights { get; set; }

        /// <summary>
        /// 智选控制
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 是否限制会员次数
        /// </summary>
        public bool IsLimitMember { get; set; }

        /// <summary>
        /// 会员限制次数
        /// </summary>
        public long LimitMemberCount { get; set; }

        /// <summary>
        /// 是否限制车牌次数
        /// </summary>
        public bool IsLimitPlate { get; set; }

        /// <summary>
        /// 车牌限制次数
        /// </summary>
        public long LimitPlateCount { get; set; }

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
        /// 
        /// </summary>
        public CustomizedMemberRightSet()
        {
            MemberRights = new List<MemberRight>();
            CreateTime = DateTime.Now;
        }
    }
}
