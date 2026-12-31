using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Coupon
{
    public  class CouponTemplateBModel
    {

        /// <summary>
        /// 核销商户
        /// </summary>
        public List<long> ShopIds { get; set; }

        /// <summary>
        /// 抵扣条件 目前只有代金券有，折扣券没有门槛
        /// </summary>
        public string DeductibleDesc { get; set; }

        public CouponType couponType { get; set; }

        /// <summary>
        /// 券模板Id
        /// </summary>
        public long CouponId { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public List<long> ProductIds { get; set; }

    }
}
