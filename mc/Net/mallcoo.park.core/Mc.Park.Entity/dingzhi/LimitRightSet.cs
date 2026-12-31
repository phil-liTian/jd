using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{

    /// <summary>
    ///  车辆使用次数：选择单车每日是否限制使用权益次数，如果限制可配置使用几次
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class LimitRightSet : IAutoIncr<string>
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
        ///  车辆限制配置
        /// </summary>
        public List<LimitRightSetPlateNo> PlateNoLimit { get; set; }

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
        public LimitRightSet()
        {
            CreateTime = DateTime.Now;
        }
    }

    public class LimitRightSetPlateNo 
    {
        /// <summary>
        /// 是否限制车牌次数
        /// </summary>
        public bool IsLimitPlate { get; set; }

        /// <summary>
        /// 车牌限制次数
        /// </summary>
        public int LimitPlateCount { get; set; }

        /// <summary>
        /// 车牌限制类型 1：停车券；2：积分；3：积分pro；4：停车优惠pro；
        /// </summary>
        public int LimitType { get; set; }
    }

}
