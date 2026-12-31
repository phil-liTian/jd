using Mc.CouponCenter.Enum;
using Mc.Custom.Enum.Coupon;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    /// <summary>
    /// 兴业太古汇 券与海鼎礼品关联
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XYTGHGiftCouponRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }

        /// <summary>
        /// 对应的券关联关系ID
        /// </summary>
        [SubDisplayName("券关联ID", 1)]
        public long XYTGHGiftCouponSettingID { get; set; }

        #region 用户信息
        [SubDisplayName("用户ID", 4)]
        public long UID { get; set; }
        [SubDisplayName("手机号", 5)]
        public string Mobile { get; set; }
        public string CardNo { get; set; }
        #endregion

        #region 猫酷券信息

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }
        /// <summary>
        /// 卡券规则编号
        /// </summary>
        [SubDisplayName("券规则编号", 2)]
        public string CardVoucherRuleNo { get; set; }
        /// <summary>
        /// 卡券名称
        /// </summary>
        [SubDisplayName("券名称", 3)]
        public string CouponName { get; set; }
        /// <summary>
        /// 卡券类型
        /// </summary>
        [SubDisplayName("券类型", 6)]
        public CardVoucherType CouponType { get; set; }
        [SubDisplayName("券使用状态", 13)]
        public Mc.CouponCenter.Enum.UseCouponState UseCouponStatus { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }
        [SubDisplayName("领取时间", 11)]
        public DateTime SendTime { get; set; }
        [SubDisplayName("核销时间", 12)]
        public DateTime? UseTime { get; set; }
        /// <summary>
        ///  Mc.CardVoucher.Enum.CouponChangeChannelV2
        /// </summary>
        public CouponChangeChannelV2 UseSource { get; set; }
        public VerificationType UseFrom { get; set; }
        public string UseShop { get; set; }
        public long UseShopID { get; set; }
        /// <summary>
        /// 猫酷券成本
        /// </summary>
        public double Cost { get; set; }

        #endregion


        #region 海鼎
        [SubDisplayName("礼品ID", 8)]
        public string GiftID { get; set; }
        [SubDisplayName("礼品名称", 8.1)]
        public string GiftName { get; set; }
        [SubDisplayName("海鼎活动ID", 7)]
        public string ActivityID { get; set; }
        [SubDisplayName("海鼎活动名称", 7.1)]
        public string ActivityName { get; set; }
        [SubDisplayName("海鼎兑换ID", 9)]
        public string HDExchangeId { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityStartTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityEndTime { get; set; }
        /// <summary>
        /// 海鼎礼品状态
        /// </summary>
        [SubDisplayName("海鼎礼品状态", 10)]
        public XYTGHGiftCouponHDExchangeStatus HDStatus { get; set; }
        #endregion

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }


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
    }
}
