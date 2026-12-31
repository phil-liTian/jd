using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
namespace Mc.Mall.Enum

{
    /// <summary>
    /// 商户类型
    /// </summary>
    public enum ShopType
    {
        /// <summary>
        ///普通商户，非餐饮影院ktv
        /// </summary>
        [Description("普通")]
        Noraml = 1,

        /// <summary>
        ///餐饮
        /// </summary>
        [Description("餐饮")]
        Restaurant = 2,

        /// <summary>
        ///影院
        /// </summary>
        [Description("影院")]
        Cinema = 3,

        /// <summary>
        ///KTV
        /// </summary>
        [Description("KTV")]
        KTV = 4,

        /// <summary>
        ///冰场
        /// </summary>
        [Description("冰场")]
        SkatingRink = 5,

        /// <summary>
        ///公共设施
        /// </summary>
        [Description("公共设施")]
        PublicFacilities = 6
    }
}
