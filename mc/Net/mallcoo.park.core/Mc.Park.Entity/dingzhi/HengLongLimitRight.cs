using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 带限制条件的恒隆集团配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class HengLongLimitRight : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 是否限制
        /// </summary>
        public int UserLimitType { get; set; }

        /// <summary>
        /// 限制会员次数
        /// </summary>
        public int UserLimitValue { get; set; }

        /// <summary>
        /// 会员等级配置
        /// </summary>
        public List<CardLimitSettingConfig> CardLimitSettingConfigs { get; set; }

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

    public class CardLimitSettingConfig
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
}
