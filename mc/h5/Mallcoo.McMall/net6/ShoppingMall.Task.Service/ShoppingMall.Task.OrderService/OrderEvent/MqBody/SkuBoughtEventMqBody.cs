using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderEvent.MqBody
{
    public class SkuBoughtEventMqBody
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付时间 
        /// </summary>
        public DateTime PaidTime { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品分类集合
        /// </summary>
        public List<string> Categories { get; set; }

        /// <summary>
        /// 规格ID （SKU）
        /// </summary>
        public string ProductPropertyId { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string ProductPropertyNames { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 实付金额
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 实付积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 优惠积分
        /// </summary>
        public decimal DiscountPoints { get; set; }

        /// <summary>
        /// 商铺id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 唯一标识 OrderNo+ProductId+ProductPropertyId
        /// </summary>
        public string UniqueID { get; set; }
    }
}
