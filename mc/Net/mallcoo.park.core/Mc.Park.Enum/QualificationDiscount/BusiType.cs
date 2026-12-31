using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Enum.QualificationDiscount
{
    /// <summary>
    /// 类型
    /// </summary>
    public enum BusiType
    {
        /// <summary>
        /// 停车场
        /// </summary>
        [Description("停车场")]
        Park = 0,

        /// <summary>
        /// 电商
        /// </summary>
        [Description("电商")]
        Shopping = 1,

        /// <summary>
        /// 买单
        /// </summary>
        [Description("买单")]
        MallcooPay = 2,

        /// <summary>
        /// 团购
        /// </summary>
        [Description("团购")]
        Tuan = 3,

        /// <summary>
        /// 活动优惠
        /// </summary>
        [Description("活动优惠")]
        Discount = 4,

        /// <summary>
        /// 活动
        /// </summary>
        [Description("活动")]
        Activity = 5,

        /// <summary>
        /// 积分换礼
        /// </summary>
        [Description("积分换礼")]
        ExchangeGift = 6,

        /// <summary>
        /// 页面管理
        /// </summary>
        [Description("页面管理")]
        PageManage = 7,

        /// <summary>
        /// 领券中心
        /// </summary>
        [Description("领券中心")]
        CouponCollectionCenter = 8,
    }
}
