using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DiscountCouponSearch
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 是否叠加
        /// </summary>
        public bool IsFold { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public CouponType? CouponType { get; set; }
        /// <summary>
        /// 券状态
        /// </summary>
        public DiscountCouponStatus? CouponStatus { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }


    }
}
