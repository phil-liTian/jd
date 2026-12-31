using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 带限制条件的定制积分
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BonusLimitSetting : IEntity<string>
    {
        /// <summary>
        /// 
        /// </summary>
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
        /// 是否积分限制
        /// </summary>
        public bool IsLimit { get; set; }

        /// <summary>
        /// 限制类型： 1（每日）、2（每周）、3（每月）
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// 限制次数
        /// </summary>
        public int LimitValue { get; set; }

        /// <summary>
        /// 配置目录
        /// </summary>
        public List<BonusLimitSettingConfig> BonusLimitSettingConfigs { get; set; }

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

    public class BonusLimitSettingConfig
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
        /// 序号
        /// </summary>
        public int indexValue { get; set; }
        /// <summary>
        /// 积分数 或 金额（分）
        /// </summary>
        public double socre { get; set; }
        /// <summary>
        /// 抵扣金额（分）
        /// </summary>
        public double price { get; set; }

    }
}
