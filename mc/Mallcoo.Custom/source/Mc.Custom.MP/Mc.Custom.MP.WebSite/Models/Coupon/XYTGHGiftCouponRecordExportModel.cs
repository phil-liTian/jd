using Mc.CouponCenter.Enum;
using Mc.Custom.Entity;
using Mc.Custom.Enum.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Coupon
{
    public class XYTGHGiftCouponRecordExportModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        [SubDisplayName("数量", 14)]
        public long Count { get; set; }

        /// <summary>
        /// 对应的券关联关系ID
        /// </summary>
        [SubDisplayName("券关联ID", 1)]
        public long XYTGHGiftCouponSettingID { get; set; }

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
        [SubDisplayName("券类型", 4)]
        public CardVoucherType CouponType { get; set; }
        [SubDisplayName("券使用状态", 13)]
        public Mc.CouponCenter.Enum.UseCouponState UseCouponStatus { get; set; }

        #endregion


        #region 海鼎
        [SubDisplayName("礼品ID", 7)]
        public string GiftID { get; set; }
        [SubDisplayName("礼品名称", 8)]
        public string GiftName { get; set; }
        [SubDisplayName("海鼎活动ID", 5)]
        public string ActivityID { get; set; }
        [SubDisplayName("海鼎活动名称", 6)]
        public string ActivityName { get; set; }
        #endregion

    }
}