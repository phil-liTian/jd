using System.ComponentModel;

namespace Mc.Mall.Enum.Wechat
{
    public enum ChannelType
    {
        /// <summary>
        /// 直接关注公众号
        /// </summary>
        [Description("直接关注公众号")]
        FocusPublicAccount = 0,

        /// <summary>
        /// 海报二维码
        /// </summary>
        [Description("固定带参二维码")]
        AbroadPQRCode = 1,

        /// <summary>
        /// 扫码积分
        /// </summary>
        [Description("扫码积分")]
        ScanPQRCode = 2,

        /// <summary>
        /// 一键上网
        /// </summary>
        [Description("一键上网")]
        WifiOnceClick = 3,

        /// <summary>
        /// 分享关注
        /// </summary>
        [Description("分享关注")]
        ShareFollows = 4,

        /// <summary>
        /// 周边摇一摇
        /// </summary>
        [Description("周边摇一摇")]
        CircumShake = 5,

        /// <summary>
        /// 现金红包
        /// </summary>
        [Description("现金红包")]
        CashRedPacket = 6
    }
}
