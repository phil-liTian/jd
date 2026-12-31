using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    /// <summary>
    /// 获取提货订单
    /// </summary>
    public class GetPickUpOrderInfoRequest : BaseRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 提货码
        /// </summary>
        public string PickUpCode { get; set; }

    }

    /// <summary>
    /// 自提核销查询
    /// </summary>
    public class VerifyQueryModel
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单实际支付总金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 订单实际支付总积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 用户会员号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 订单商品信息
        /// </summary>
        public List<OrderProductModel> ProductList { get; set; }
    }

    /// <summary>
    /// 订单商品信息
    /// </summary>
    public class OrderProductModel
    {
    
        /// <summary>
        /// 订单商品ID
        /// </summary>
        public long Id { get; set; }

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
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品实际支付总金额
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// 商品实际支付总积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 实际购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 自提地点
        /// </summary>
        public string PickUpAddress { get; set; }

        /// <summary>
        /// 自提过期时间
        /// </summary>
        public string PickUpExpireDate { get; set; }

        /// <summary>
        /// 已提货数量
        /// </summary>
        public int PickUpQuantity { get; set; }

        /// <summary>
        /// 未提货数量
        /// </summary>
        public int UnPickUpQuantity { get; set; }

        /// <summary>
        /// 提货开始时间
        /// </summary>
        public string PickUpStartDate { get; set; }

    }
}
