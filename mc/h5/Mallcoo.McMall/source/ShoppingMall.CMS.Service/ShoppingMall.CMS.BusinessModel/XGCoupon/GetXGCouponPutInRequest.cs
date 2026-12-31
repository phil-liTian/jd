using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.XGCoupon
{
    /// <summary>
    /// 获取投放列表
    /// </summary>
    public class GetXGCouponPutInRequest : PageBase
    {
        /// <summary>
        /// 券模板名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 投放批次号
        /// </summary>
        public string PutInCode { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public string Brand { get; set; }
    }
}
