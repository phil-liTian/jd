using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Enum.QualificationDiscount
{
    /// <summary>
    /// 场景ID
    /// </summary>
    public enum SceneType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NULL = 0,

        #region 1-50

        /// <summary>
        /// 团购购买资格
        /// </summary>
        [Description("团购购买资格")]
        TuanBuyScene = 1,

        #endregion

        #region 51-100

        /// <summary>
        /// 礼品兑换
        /// </summary>
        [Description("礼品兑换")]
        PointExchange = 51,

        #endregion

        #region 101-150

        /// <summary>
        /// 优惠
        /// </summary>
        [Description("优惠")]
        Preferential = 101,

        /// <summary>
        /// 活动
        /// </summary>
        [Description("活动")]
        Activity = 102,

        #endregion

        #region 151 - 200

        /// <summary>
        /// 遮罩广告
        /// </summary>
        [Description("遮罩广告")]
        MaskAD = 151,

        /// <summary>
        /// 浮动广告
        /// </summary>
        [Description("浮动广告")]
        FloatAD = 152,

        #endregion

        #region 201 - 250

        /// <summary>
        /// 领券中心
        /// </summary>
        [Description("领券中心")]
        CouponCollectionCenter = 201,

        #endregion

    }
}
