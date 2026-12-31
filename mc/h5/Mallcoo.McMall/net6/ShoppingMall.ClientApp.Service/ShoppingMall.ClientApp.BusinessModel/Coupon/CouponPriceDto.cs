using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Coupon
{
    public class CouponPriceDto
    {
        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券金额
        /// </summary>
        public decimal Price { get; set; }

        public CouponVerificationType VerificationType { get; set; }
    }
}
