using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Client
{
    /// <summary>
    /// 卡券 帮助类
    /// </summary>
    public class CouponUtil
    {
        #region 获取券类型简称
        /// <summary>
        /// 根据券类型，获取其对应的类型简称
        /// </summary>
        /// <param name="couponType">Mc.CardVoucher.Enum.CardVoucherType</param>
        /// <returns></returns>
        public static string GetCouponTypeShort(CardVoucherType couponType)
        {
            string shortName = string.Empty;
            switch (couponType)
            {
                case CardVoucherType.Vouchers:
                    shortName = "代";
                    break;
                case CardVoucherType.DiscountCoupon:
                    shortName = "折";
                    break;
                case CardVoucherType.ExchangeVoucher:
                    shortName = "兑";
                    break;
                case CardVoucherType.Coupon:
                    shortName = "惠";
                    break;
                case CardVoucherType.ParkingTicket:
                    shortName = "停";
                    break;
                case CardVoucherType.BuyCoupons:
                    shortName = "团";
                    break;
                case CardVoucherType.EntranceVoucher:
                    shortName = "入";
                    break;
            }

            return shortName;
        }
        #endregion

        #region 将 Mc.Mall.Enum.DataSource 转换成 卡券需要的领取平台枚举
        /// <summary>
        /// 将 Mc.Mall.Enum.DataSource 转换成 卡券需要的领取平台枚举
        /// </summary>
        /// <param name="dataSource">当前领券页面运行平台</param>
        /// <returns>券领取平台</returns>
        public static CouponChangePlatformV2 DataSource2CouponPlatform(int dataSource)
        {
            CouponChangePlatformV2 couponPlatform = CouponChangePlatformV2.None;

            if (dataSource <= 0) { return couponPlatform; }

            switch (dataSource)
            {
                case 1:
                    couponPlatform = CouponChangePlatformV2.Android;
                    break;
                case 2:
                    couponPlatform = CouponChangePlatformV2.IOS;
                    break;
                case 3:
                    couponPlatform = CouponChangePlatformV2.Web;
                    break;
                case 5:
                case 12:
                    couponPlatform = CouponChangePlatformV2.WiXin;
                    break;
                case 7:
                    couponPlatform = CouponChangePlatformV2.AliPay;
                    break;
                case 11:
                    couponPlatform = CouponChangePlatformV2.MiniWeixin;
                    break;
                case 4:
                case 6:
                case 9:
                case 10:
                case 13:
                    couponPlatform = CouponChangePlatformV2.Other;
                    break;
                default:
                    couponPlatform = CouponChangePlatformV2.Web;
                    break;
            }

            return couponPlatform;
        }
        #endregion
    }
}
