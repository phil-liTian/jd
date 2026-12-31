using Mc.CouponCenter.Enum;
using Mc.Mall.Enum;
// ReSharper disable once RedundantUsingDirective

namespace Mc.Tuan.AllClientService
{
    public static class TypeConvert
    {
        /// <summary>
        /// 数据来源转为卡券平台枚举
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static CouponChangePlatformV2 ToChangePlatformV2(this DataSource source)
        {
            CouponChangePlatformV2 type = CouponChangePlatformV2.Other;
            switch (source)
            {
                case DataSource.AliPay:
                case DataSource.Web:
                    type = CouponChangePlatformV2.Web;
                    break;
                case DataSource.Android:
                    type = CouponChangePlatformV2.Android;
                    break;
                case DataSource.IOS:
                    type = CouponChangePlatformV2.IOS;
                    break;
                case DataSource.Weixin:
                    type = CouponChangePlatformV2.WiXin;
                    break;
                case DataSource.Portal:
                case DataSource.ShopDevice:
                    break;
            }
            return type;
        }
    }
}
