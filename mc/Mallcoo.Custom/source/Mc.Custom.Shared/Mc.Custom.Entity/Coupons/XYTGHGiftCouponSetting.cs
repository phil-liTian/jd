using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Custom.Entity.Coupons
{
    /// <summary>
    /// 兴业太古汇 券与海鼎礼品关联
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XYTGHGiftCouponSetting : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }
        /// <summary>
        /// 券模板编码
        /// </summary>
        public string CardVoucherRuleNo { get; set; }
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string CouponName { get; set; }

        #region 海鼎
        public string GiftID { get; set; }
        public string GiftName { get; set; }
        public string ActivityID { get; set; }
        public string ActivityName { get; set; }
        #endregion

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        ///创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public bool IsDel { get; set; }
    }
}
