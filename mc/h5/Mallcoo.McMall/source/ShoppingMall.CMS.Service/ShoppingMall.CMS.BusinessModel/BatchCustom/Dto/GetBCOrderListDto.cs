using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Dto
{
    /// <summary>
    /// 获取批量定制单列表
    /// </summary>
    public class GetBCOrderListDto
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public BCReturnStatus OrderReturnStatus { get; set; }


        private string _OrderReturnStatusDesc;

        /// <summary>
        /// 订单状态描述
        /// </summary>
        public string OrderReturnStatusDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_OrderReturnStatusDesc)) {
                    return _OrderReturnStatusDesc;
                }
                if (this.OrderReturnStatus == 0) { return ""; }
                return this.OrderReturnStatus.GetDescription();
            }
            set
            {
                _OrderReturnStatusDesc = value;
            }
        }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        private string _PayTypeDesc;

        /// <summary>
        /// 支付方式描述
        /// </summary>
        public string PayTypeDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_PayTypeDesc))
                {
                    return _PayTypeDesc;
                }
                return this.PayType.GetDescription();
            }
            set
            {
                _PayTypeDesc = value;
            }
        }

        /// <summary>
        /// 线下支付状态
        /// </summary>
        public RemitStatusEnum RemitStatus { get; set; }

        private string _RemitStatusDesc;
        /// <summary>
        /// 线下打开状态
        /// </summary>
        public string RemitStatusDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_RemitStatusDesc))
                {
                    return _RemitStatusDesc;
                }
                return this.RemitStatus.GetDescription();
            }
            set
            {
                _RemitStatusDesc = value;
            }
        }

        /// <summary>
        /// 订单状态
        /// </summary>
        public BCOrderStatus OrderStatus { get; set; }

       

        private string _OrderStatusDesc;

        /// <summary>
        /// 订单状态描述
        /// </summary>
        public string OrderStatusDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_OrderStatusDesc))
                {
                    return _OrderStatusDesc;
                }
                return this.OrderStatus.GetDescription();
            }
            set
            {
                _OrderStatusDesc = value;
            }
        }

       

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
        public List<BCOrderProductDto> ProductList { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 是否开发票
        /// </summary>
        public bool HaveInvoice { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public InvoiceIssuedType? InvoiceType { get; set; }

        private string _InvoiceTypeDesc;

        /// <summary>
        /// 发票类型描述
        /// </summary>
        public string InvoiceTypeDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_InvoiceTypeDesc))
                {
                    return _InvoiceTypeDesc;
                }
                return this.InvoiceType!=null? this.InvoiceType.GetDescription():"";
            }
            set
            {
                _InvoiceTypeDesc = value;
            }
        }
    }


    public class BCOrderProductDto
    {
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
        /// 酒币抵扣数，比如429
        /// </summary>
        public decimal Points { get; set; }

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
