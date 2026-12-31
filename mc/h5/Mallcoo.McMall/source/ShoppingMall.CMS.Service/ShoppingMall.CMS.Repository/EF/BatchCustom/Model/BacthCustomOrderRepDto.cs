using Mallcoo.Lib.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF.BatchCustom.Model
{
    /// <summary>
    /// 获取订单列表Dto
    /// </summary>
    public class BacthCustomOrderRepDto
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }


        /// <summary>
        /// 订单状态
        /// </summary>
        public BCOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// 999|线下打款
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 线下汇款状态
        /// </summary>
        public RemitStatusEnum RemitStatus { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 订单明细信息
        /// </summary>
        public List<BCOrderProductRepDto> ProductList { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    public class BCOrderProductRepDto {

        /// <summary>
        /// 明细ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 剩余数量
        /// </summary>
        public int RemainQuantity { get; set; }

        /// <summary>
        /// 订单总计；SalePrice(销售价) x Quantity(购买数量) ,比如399 * 3 =1197
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 优惠券优惠金额， 比如299.99 + 299.99=599.98
        /// </summary>
        public decimal CouponPromotion { get; set; }

        /// <summary>
        /// 酒币优惠价值，比如429
        /// </summary>
        public decimal PointPromotion { get; set; }

        /// <summary>
        /// 实付金额，取BatchCustomOrderDetail的SubTotalPrice2，如168.02
        /// 实付金额 =  订单总计 -  优惠券优惠金额 -  酒币优惠价值
        /// </summary>
        public decimal SubTotalPrice2 { get; set; }
    }
}
