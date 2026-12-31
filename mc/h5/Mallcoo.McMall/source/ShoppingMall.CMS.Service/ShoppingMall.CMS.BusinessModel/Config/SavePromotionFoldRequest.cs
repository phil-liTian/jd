using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 保存商场优惠叠加配置
    /// </summary>
    public class SavePromotionFoldRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 优惠券与满减叠加
        /// </summary>
        public bool CouponAndMoneyOff { get; set; }
    }
}
