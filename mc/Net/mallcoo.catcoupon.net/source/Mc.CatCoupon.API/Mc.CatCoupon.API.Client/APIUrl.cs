using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 猫管家发券
        /// </summary>
        internal const string CatManager_GetCouponRuleList = "CatCoupon/GetCouponRuleList";

        /// <summary>
        /// 猫管家发券-生成发券二维码
        /// </summary>
        internal const string CatManager_GenerateCouponQR = "CatCoupon/GenerateCouponQR";

        /// <summary>
        /// 猫管家发券-显示发券二维码中券的详情
        /// </summary>
        internal const string CatManager_GetQRCouponList = "CatCoupon/GetQRCouponList";

        /// <summary>
        /// 猫管家发券-查询用户信息
        /// </summary>
        internal const string CatManager_QueryUserInfo = "CatCoupon/QueryUserInfo";

        /// <summary>
        /// 猫管家发券-发券
        /// </summary>
        internal const string CatManager_SendCatCoupon = "CatCoupon/SendCatCoupon";

        /// <summary>
        /// 提供给微信的回调接口
        /// </summary>
        internal const string CatManager_WXCallbackToCatManager = "CatCoupon/WXCallbackToCatManagerInner";

        /// <summary>
        /// 猫管家发券-释放冻结
        /// </summary>
        internal const string CatManager_ReleaseCouponQR = "CatCoupon/ReleaseCouponQR";

        /// <summary>
        /// 轻应用端的用户领取的券列表
        /// </summary>
        internal const string CatManager_GetRecieveCatCouponList = "CatCoupon/GetRecieveList";

        /// <summary>
        /// 轻应用端的领取全部券
        /// </summary>
        internal const string CatManager_RecieveALLCatCoupon = "CatCoupon/RecieveALLCatCoupon";

        /// <summary>
        /// 轻应用端的领取全部券前检查
        /// </summary>
        internal const string CatManager_CheckRecieveALLCatCoupon = "CatCoupon/CheckRecieveALLCatCoupon";

        internal const string PutInCoupon = "CatCoupon/PutInCoupon";

        internal const string GetMenuList = "CatCoupon/GetMenuList";

        /// <summary>
        /// 获取banner的配置
        /// </summary>
        internal const string GetBannerConfig = "PageConfig/GetBannerConfig";
    }
}
