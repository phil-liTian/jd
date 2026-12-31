using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Coupon
{
    /// <summary>
    /// 卡券列表响应
    /// </summary>
    public class CouponListResponse:ResponseModel<List<OrderItemCoupon>>
    {
    }
    /// <summary>
    /// 订单项卡券信息
    /// </summary>
    public class OrderItemCoupon
    {
        /// <summary>
        /// 订单项ID
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// 卡券列表
        /// </summary>
        public List<CouponDetail> List { get; set; } 
    }
    /// <summary>
    /// 卡券信息
    /// </summary>
    public class CouponDetail
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string CardVcode { get; set; }
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 卡券状态
        /// </summary>
        public string CouponStatus { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string ImgUrl { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }
    }
}
