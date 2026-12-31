using System.Text;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.WebSite.Core;

namespace Mc.CardVoucher.MP.WebSite
{
    public class SiteUtils
    {
        /// <summary>
        /// 格式化后台展示的券码（券明细列表）
        /// </summary>
        /// <param name="vcode"></param>
        /// <param name="useState"></param>
        /// <param name="vcodeShow"></param>
        /// <returns></returns>
        public static string FormatMPVCode(string vcode, UseCouponState useState, bool vcodeShow)
        {
            return CouponBusiness.FormatMPVCode(vcode, useState, vcodeShow);
        }

        #region 获取券明细列表中的跳转券模板url
        /// <summary>
        /// 获取券明细列表中的跳转券模板url
        /// </summary>
        /// <param name="coupon">券明细实体</param>
        /// <returns></returns>
        public static string GetCouponDetailListToRuleUrl(CardVoucherInfo coupon)
        {
            string toRuleUrl = string.Empty;
            switch (coupon.PlatformType)
            {
                case 1: //猫酷券
                    if (coupon.LevelType == LevelType.Mall)
                    {
                        toRuleUrl = string.Format("/CardVoucher/CardVoucherEdit?cvrid={0}&mallID={1}&cvTypeID={2}&groupID=1", coupon.CardVoucherRuleID, coupon.MallID, (int)coupon.Type);
                    }
                    else
                    {
                        toRuleUrl = string.Format("/GroupRule/CardVoucherView?cvrid={0}&mgroupID={1}&cvTypeID={2}", coupon.CardVoucherRuleID, coupon.GroupID, (int)coupon.Type);
                    }
                    break;
                case 3: //微信券
                    toRuleUrl = string.Format("{0}CardVoucherRule/List?&mallID={1}", WebConfig.Site_MP_WXCoupon, coupon.MallID);
                    break;
                case 5: //武商券
                    toRuleUrl = string.Format("{0}rule?mallID={1}", WebConfig.Site_MP_CouponWuShang, coupon.MallID);
                    break;
                case 6: //云闪付券
                    toRuleUrl = string.Format("{0}CardVoucher/CardVoucherList?mallID={1}&groupID=1", WebConfig.Site_MP_CouponYunShanFu, coupon.MallID);
                    break;
                case 7: //昂捷券
                    toRuleUrl = string.Format("{0}rule?mallID={1}", WebConfig.Site_MP_CouponEnjoyit, coupon.MallID);
                    break;
                case 8: //科传券
                    toRuleUrl = string.Format("{0}rule?mallID={1}", WebConfig.Site_MP_CouponKeChuan, coupon.MallID);
                    break;
            }

            return toRuleUrl;
        }
        #endregion
    }
}