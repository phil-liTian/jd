using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Custom.Entity.ITC
{
    /// <summary>
    /// 邀请记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ItcMallCardInfo : IAutoIncr<long>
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
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 清零日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ClearTime { get; set; }

        /// <summary>
        /// 实际清零日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RealClearTime { get; set; }

        /// <summary>
        /// 本年度是否清零
        /// </summary>
        public bool IsClear { get; set; } = false;

        /// <summary>
        ///  清零积分数
        /// </summary>
        public double ClearBonus { get; set; }
        /// <summary>
        /// 是否发送微信消息
        /// </summary>
        public bool IsSendWeChatMsg { get; set; } = false;
        /// <summary>
        /// 发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SendTime { get; set; }
    }
}
