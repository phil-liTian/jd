using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 车牌、用户限制配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PlateNoAndUserLimitRight : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 车牌限制配置
        /// </summary>
        public List<PlateNoLimitSettingConfig> PlateNoLimitSettingConfigs { get; set; }

        /// <summary>
        /// 会员限制配置
        /// </summary>
        public List<UserLimitSettingConfig> UserLimitSettingConfigs { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }

    public class UserLimitSettingConfig
    {
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string MemberLevel { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 会员卡编号
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 是否限制
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// 限制次数
        /// </summary>
        public int LimitValue { get; set; }

    }

    public class PlateNoLimitSettingConfig
    {

        /// <summary>
        /// 限制类型  0 ：指定时间  1：工作日  2：节假日
        /// </summary>
        public int LimitSort{ get; set; }

        /// <summary>
        /// 是否限制
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 限制次数
        /// </summary>
        public int LimitValue { get; set; }

    }

}
