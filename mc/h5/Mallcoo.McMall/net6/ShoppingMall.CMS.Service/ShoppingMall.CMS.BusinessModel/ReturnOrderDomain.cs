using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ReturnOrderDomain
    {
        public List<ReturnOrderRoot> ReturnOrderRoot { get; set; }

        public Dictionary<long, string> OrderDetailChannel { get; set; }

        public List<ReturnShopModel> Shops { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public List<Photo> PhotoUrls { get; set; }

        public int ReturnOrderCount { get; set; }

        public ReturnOrderDomain()
        {
            this.ReturnOrderRoot = new List<ReturnOrderRoot>();
            this.OrderDetailChannel = new Dictionary<long, string>();
            this.Shops = new List<ReturnShopModel>();
        }
    }

    /// <summary>
    /// 单个退单明细
    /// </summary>
    public class ReturnOrderRoot
    {
        public ReturnOrder ReturnOrder { get; set; }

        public Order Order { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }

        public List<PromotionItemModel> PromotionItems { get; set; }

        public OrderDetailPickUp OrderDetailPickUp { get; set; }

        public List<DeliveryLog> DeliveryLogs { get; set; }

        /// <summary>
        /// 订单明细
        /// </summary>
        public OrderDetail OrderDetailInfo { get; set; }

        /// <summary>
        /// 是否支持自动退款
        /// </summary>
        public bool AutoRefund { get; set; }

        /// <summary>
        /// 商家货物回寄地址
        /// </summary>
        public string ReturnAddressDetail { get; set; }

        public ReturnOrderRoot()
        {
            this.OrderDetails = new List<OrderDetail>();
            this.OrderDetailPickUp = new OrderDetailPickUp();
            this.DeliveryLogs = new List<DeliveryLog>();
            this.OrderDetailInfo = new OrderDetail();
        }
    }

    /// <summary>
    /// 商户信息
    /// </summary>
    public class ReturnShopModel
    {
        public long MallID { get; set; }

        public string MallName { get; set; }

        public long ShopID { get; set; }

        public string ShopName { get; set; }

        public bool CanApproveReturn { get; set; }

        /// <summary>
        /// 是否为商场自营商户，只有开启了商场自营商户，才能售卖猫酷券等虚拟商品
        /// </summary>
        public bool IsMallShop { get; set; }


    }
}
