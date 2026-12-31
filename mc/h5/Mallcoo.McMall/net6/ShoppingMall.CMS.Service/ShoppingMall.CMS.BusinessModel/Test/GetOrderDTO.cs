using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Test
{
    /// <summary>
    /// 自动话运维测试调用接口  获取订单明细
    /// </summary>
    public class GetOrderDTO
    {
        /// <summary>
        /// 订单Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总金额 不包含运费
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分 不包含运费
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        public List<OrderDetailDTO> OrderDetails { get; set; }

        public GetOrderDTO() {
            OrderDetails = new List<OrderDetailDTO>();
        }
    }

    public class OrderDetailDTO {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku编码
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        ///// <summary>
        ///// 卖家折扣金额(在买家未支付前由卖家修改订单价格时产生)
        ///// </summary>
        //public decimal SellerDiscountPrice { get; set; }

        /// <summary>
        /// 小计1；SalePrice(销售价) x Quantity(购买数量)
        /// </summary>
        public decimal SubTotalPrice { get; set; }

        /// <summary>
        /// 小计总抵扣积分；Points(抵扣积分) x Quantity(购买数量)
        /// </summary>
        public decimal SubTotalPoints { get; set; }

        /// <summary>
        /// 优惠券优惠金额
        /// </summary>
        public decimal CouponDiscount { get; set; }

        /// <summary>
        /// 优惠券补差
        /// </summary>
        public decimal CouponSC { get; set; }

        /// <summary>
        /// 满减优惠金额
        /// </summary>
        public decimal MoneyOffDiscount { get; set; }

        /// <summary>
        /// 满减补差
        /// </summary>
        public decimal MoneyOffSC { get; set; }

        /// <summary>
        /// 秒杀优惠金额
        /// </summary>
        public decimal SeckillDiscount { get; set; }

        // <summary>
        /// 秒杀补差
        /// </summary>
        public decimal SeckillSC { get; set; }

        /// <summary>
        /// 拼团优惠金额
        /// </summary>
        public decimal GroupDiscount { get; set; }

        // <summary>
        /// 拼团补差
        /// </summary>
        public decimal GroupSC { get; set; }


    }
}
