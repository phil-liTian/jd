using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{

    /// <summary>
    ///  荟聚 会员权益（基于原先标准的老的版本的）与积分pro
    ///  
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class HJLimitRightSet : IAutoIncr<string>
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
        /// 是否限制单车牌【会员权益】
        /// </summary>
        public bool IsLimitMemberRight { get; set; }

        /// <summary>
        /// 限制单车牌【会员权益】次数
        /// </summary>
        public int LimitMemberRightCount { get; set; }

        /// <summary>
        /// 是否限制单车牌【积分Pro】
        /// </summary>
        public bool IsLimitBonus { get; set; }

        /// <summary>
        /// 限制单车牌【会员权益】次数
        /// </summary>
        public int LimitBonusCount { get; set; }

        /// <summary>
        /// 是否限制单车牌X天内使用的会员数
        /// </summary>
        public bool IsLimitMemberCount { get; set; }

        /// <summary>
        /// 天数
        /// </summary>
        public int DayLimitCount { get; set; }

        /// <summary>
        /// 会员数
        /// </summary>
        public int MemberLimitCount { get; set; }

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
        public HJLimitRightSet()
        {
            CreateTime = DateTime.Now;
        }
    }

}
