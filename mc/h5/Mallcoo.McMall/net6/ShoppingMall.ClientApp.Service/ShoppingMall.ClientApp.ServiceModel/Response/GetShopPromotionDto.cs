using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取商户优惠信息
    /// </summary>
    public class GetShopPromotionDto
    {
        /// <summary>
        /// 无参构造
        /// </summary>
        public GetShopPromotionDto()
        {
            this.CouponList = new List<CouponModel>();
        }

        /// <summary>
        /// 券信息
        /// </summary>
        public List<CouponModel> CouponList { get; set; }
    }

    /// <summary>
    /// 优惠券信息
    /// </summary>
    public class CouponModel
    {
        /// <summary>
        /// 优惠券模板ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }


        /// <summary>
        /// 券类型 1 代金券 2 折扣券
        /// </summary>
        public int CouponType { get; set; }
    }
}
