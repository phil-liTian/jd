using Mall.Entity;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderDomain
    {
        public List<OrderRoot> OrderRoots { get; set; }

        public List<ShopInfoModel> Shops { get; set; }

        public Dictionary<long, string> OrderDetailChannel { get; set; }

        public Dictionary<long, DateTime> OrderPickUpTimes { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public List<Photo> PhotoUrls { get; set; }

        /// <summary>
        /// 商场基础配置
        /// </summary>
        public List<MallConfig> MallConfigs { get; set; }

        /// <summary>
        /// 发票相关信息
        /// </summary>
        public List<OrderInvoiceDomain> Invoices { get; set; }
        public int OrderCount { get; set; }

        /// <summary>
        /// 导出专享
        /// </summary>
        public List<ProductExpand> ProductExpands { get; set; }

        public OrderDomain()
        {
            this.OrderRoots = new List<OrderRoot>();
            this.Shops = new List<ShopInfoModel>();
            this.OrderDetailChannel = new Dictionary<long, string>();
            this.OrderPickUpTimes = new Dictionary<long, DateTime>();
            this.ProductExpands = new List<ProductExpand>();
        }
    }

    /// <summary>
    /// 单个订单明细
    /// </summary>
    public class OrderRoot
    {
        public Order Order { get; set; }

        public OrderTrade OrderTrade { get; set; }

        /// <summary>
        /// 拼团订单
        /// </summary>
        public GroupOrder GroupOrder { get; set; }

        public TradeRebate TradeRebate { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }

        public List<OrderPromotionDetail> OrderPromotionDetails { get; set; }
        /// <summary>
        /// 订单优惠明细整合，便于第三方使用，暂时只有猫管家
        /// </summary>
        public List<PromotionItemModel> PromotionItems { get; set; }
        /// <summary>
        /// 退单优惠明细整合，便于第三方使用，暂时只有猫管家
        /// </summary>
        public List<PromotionItemModel> ReturnPromotionItems { get; set; }
        public MallCard MallCard { get; set; }

        public Shop ShopCard { get; set; }

        public List<ReturnOrder> ReturnOrders { get; set; }

        public DeliveryCoupon DeliveryCoupon { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public List<Photo> PhotoUrls { get; set; }
        /// <summary>
        /// 订单自提明细
        /// </summary>
        public List<OrderDetailPickUp> orderDetailPickUps { get; set; }


        /// <summary>
        /// 订单自提明细点信息
        /// </summary>
        public Dictionary<long, string> orderPickUpDict { get; set; }

        /// <summary>
        /// 发券任务
        /// </summary>
        public SendCouponTask SendCouponTask { get; set; }

        /// <summary>
        /// 猫管家是否显示备货按钮
        /// </summary>
        public bool IsShowStockup { get; set; }

        /// <summary>
        /// 是否为电子券订单
        /// </summary>
        public bool IsCouponOrder { get; set; }

        /// <summary>
        /// 自提订单最后核销时间
        /// </summary>
        public string LastPickUpTime { get; set; }

        /// <summary>
        /// 订单电子券明细
        /// </summary>
        public List<CouponOrderDetailModel> CouponOrderDetails { get; set; }

        public List<OrderDetailExpand> OrderDetailExpands { get; set; }

        /// <summary>
        /// 是否展示预约自提按钮
        /// </summary>
        public bool ShowPrePickUpBtn { get; set; }

        /// <summary>
        /// 第三方订单编号
        /// </summary>
        public string ThirdPartyOrderNo { get; set; }

        /// <summary>
        /// 导出专用
        /// </summary>
        public List<OrderSkuMapping> OrderSkuMappings { get; set; }

        /// <summary>
        /// 物流方式 0 默认  1线上发货-微信物流助手
        /// </summary>
        public DeliveryMethodEnum DeliveryMethod { get; set; }


        /// <summary>
        /// 物流线上发货信息
        /// </summary>
        public OrderOnlineDeliveryInfo OrderOnlineDelivery { get; set; }



        /// <summary>
        /// 订单重置受理
        /// </summary>
        public bool CanOrderAcceptReset { get; set; }


        /// <summary>
        /// 是否是商场自营
        /// </summary>
        public bool IsMallShop { get; set; }

        public OrderRoot()
        {
            this.OrderDetails = new List<OrderDetail>();
            this.ReturnOrders = new List<ReturnOrder>();
            this.OrderDetailExpands = new List<OrderDetailExpand>();
            this.CouponOrderDetails = new List<CouponOrderDetailModel>();
            this.OrderOnlineDelivery = new OrderOnlineDeliveryInfo();
        }
    }

    /// <summary>
    /// 线上物流状态
    /// </summary>
    public class OrderOnlineDeliveryInfo
    {
        /// <summary>
        /// 运单ID，下单成功时返回
        /// </summary>
        public string WaybillID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 发货公司
        /// </summary>
        public string DeliveryCompany { get; set; }

        /// <summary>
        /// 发货快递公司ID
        /// </summary>
        public string DeliveryID { get; set; }

        /// <summary>
        /// 客户编码
        /// </summary>
        public string BizID { get; set; }

        /// <summary>
        /// 物流状态 
        /// </summary>
        public OnlineDeliveryStatus DeliveryStatus { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string DeliveryStatusDesc
        {
            get
            {
                return DeliveryStatus.GetDescription();
            }
        }

        /// <summary>
        /// 是否可以发货（拣货失败或者取消了）
        /// </summary>
        public bool CanDelivery { get; set; }

        /// <summary>
        /// 待揽件时 可以取消
        /// </summary>

        public bool CanCancel
        {
            get
            {
                return DeliveryStatus == OnlineDeliveryStatus.Pending;
            }
        }

        /// <summary>
        /// 账号类型
        /// </summary>
        public int AccountType { get; set; }

    }

    public class PromotionItemModel
    {
        public long OrderId { get; set; }

        public long ReturnOrderId { get; set; }
        public long OrderDetailId { get; set; }
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionCatetory PromotionType { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }

        /// <summary>
        /// 优惠的积分
        /// </summary>
        public decimal PromotionPoints { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string PromotionName { get; set; }
    }
}
