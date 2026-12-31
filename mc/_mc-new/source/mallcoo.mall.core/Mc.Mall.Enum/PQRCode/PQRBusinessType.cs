using System.ComponentModel;


namespace Mc.Mall.Enum
{
    /// <summary>
    /// 带参二维码业务类型
    /// </summary>
    public enum PQRBusinessType
    {
        /// <summary>
        /// 停车场
        /// </summary>
        [Description("停车场")]
        Park = 1,

        /// <summary>
        /// 场内WiFi
        /// </summary>
        [Description("场内WiFi")]
        Wifi = 2,

        /// <summary>
        /// 场内海报
        /// </summary>
        [Description("场内海报")]
        Poster = 3,

        /// <summary>
        ///商户店铺
        /// </summary>
        [Description("商户店铺")]
        Shop = 4,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 5,

        /// <summary>
        /// 地推人员
        /// </summary>
        [Description("地推人员")]
        GroundStaff = 6
    }
}
