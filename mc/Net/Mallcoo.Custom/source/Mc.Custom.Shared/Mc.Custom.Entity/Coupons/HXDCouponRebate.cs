using Mc.Custom.Enum.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    /// <summary>
    /// 三亚国旅消费返券活动后台配置
    /// </summary>
    public class HXDCouponRebate: LBaseMPEntity
    {

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 背景图
        /// </summary>
        public string BGImage { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string PhotoImage { get; set; }

        /// <summary>
        /// 输入框背景色
        /// </summary>
        public string InputColor { get; set; }

        /// <summary>
        /// 按钮颜色
        /// </summary>
        public string ButtonColor { get; set; }

        /// <summary>
        /// 活动
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 配置状态
        /// </summary>
        public HXDCouponRebateStatus Status { get; set; } = HXDCouponRebateStatus.offLine;

    }
}
