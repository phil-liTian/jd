using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.Orders
{
    /// <summary>
    /// 抖店订单信息Model
    /// </summary>
    public class DouDianOrderInfoModel
    {
        /// <summary>
        /// 订单总金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 总优惠金额
        /// </summary>
        public decimal TotalPromotionPrice { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 订单过期时间（分钟）
        /// </summary>
        public int PayExpireMintues { get; set; }

        /// <summary>
        /// 订单商品信息集合
        /// </summary>
        public List<OrderProductModel> OrderProductModelList { get; set; }

        /// <summary>
        /// 订单收货人及地址相关信息
        /// </summary>
        public OrderAddressModel AddressModel { get; set; }
    }
}
