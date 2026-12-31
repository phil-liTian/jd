using MongoDB.Driver;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 订单开票明细
    /// </summary>
    public class OrderInvoiceDetailBusiness
    {
        #region GetInstance
        private static Lazy<OrderInvoiceDetailBusiness> _instance = new Lazy<OrderInvoiceDetailBusiness>(() => new OrderInvoiceDetailBusiness());

        public static OrderInvoiceDetailBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private OrderInvoiceDetailRepository orderInvoiceDetailRep => RepositoryContainer.Resolve<OrderInvoiceDetailRepository>();

        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        public ShopBaseConfigRepository shopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigRepository>();
        public ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        #endregion

        /// <summary>
        /// 保存订单开票信息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderExpand"></param>
        /// <param name="mallconfig"></param>
        /// <param name="productExpands"></param>
        /// <param name="shopBaseConfigs"></param>
        /// <param name="orderDetailList"></param>
        public void SaveOrderInvoice(Order order, OrderExpand orderExpand, MallConfig mallconfig, List<ProductExpand> productExpands, ShopBaseConfig shopBaseConfig, List<OrderDetail> orderDetailList)
        {
            var orderInvoiceDetailList = orderInvoiceDetailRep.GetList(x => x.OrderID == order.ID);
            if (orderInvoiceDetailList.Count > 0)
            {
                foreach (var orderDetail in orderDetailList)
                {
                    var productExpand = productExpands.FirstOrDefault(x => x.ProductId == orderDetail.ProductID) ?? new ProductExpand();

                    OrderInvoiceDetail orderInvoiceDetail = orderInvoiceDetailList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID) ?? new OrderInvoiceDetail();
                    if (orderInvoiceDetail.ID == 0)
                    {
                        orderInvoiceDetail.Creator = order.Updator;
                        orderInvoiceDetail.CreatorID = order.UpdatorID;
                    }
                    orderInvoiceDetail.Updator = order.Updator;
                    orderInvoiceDetail.UpdatorID = order.UpdatorID;
                    orderInvoiceDetail.OrderID = orderDetail.OrderID;
                    orderInvoiceDetail.MallID = orderDetail.MallID;
                    orderInvoiceDetail.OrderDetailID = orderDetail.ID;
                    orderInvoiceDetail.VATTax = productExpand.VATTax;
                    orderInvoiceDetail.Tax = productExpand.Tax;
                    orderInvoiceDetail.TaxCategoryCode = productExpand.TaxCategoryCode;
                    orderInvoiceDetail.BanTax = productExpand.BanTax;
                    orderInvoiceDetail.TaxProductCode = productExpand.TaxProductCode;
                    if (orderInvoiceDetail.ID == 0)
                    {
                        orderInvoiceDetailRep.Insert(orderInvoiceDetail);
                    }
                    else
                    {
                        orderInvoiceDetailRep.UpdateOne(x => x.ID == orderInvoiceDetail.ID, orderInvoiceDetail);
                    }
                }
                return;
            }
            if (productExpands.Count == 0)
            {
                var productIds = orderDetailList.Select(x => x.ProductID).ToList();
                productExpands = productExpandRep.GetList(x => productIds.Contains(x.ProductId));
            }
            orderExpand.IsSupportInvoice = mallconfig?.IsSupportInvoice ?? false;
            orderExpand.IsSupportVAT = mallconfig?.IsSupportVAT ?? false;
            orderExpand.ShopSupportCouponInvoice = shopBaseConfig?.SupportCouponInvoice ?? false;
            orderExpand.ShopSupportInvoice = shopBaseConfig?.SupportInvoice ?? false;
            orderExpand.ShopSupportVATInvoice = shopBaseConfig?.SupportVATInvoice ?? false;
            orderExpand.ShopInvoiceAfterOrder = shopBaseConfig?.InvoiceAfterOrder ?? false;
            if (order.ShopID == RepositoryConfig.VirtulShopID)
            {
                var _shopBaseConfig = shopBaseConfigRep.Get(x => x.ShopID == RepositoryConfig.VirtulShopID && x.MallID == 0);
                orderExpand.IsSupportInvoice = _shopBaseConfig?.SupportInvoice ?? false;
                orderExpand.IsSupportVAT = _shopBaseConfig?.SupportVATInvoice ?? false;
                orderExpand.ShopSupportInvoice = _shopBaseConfig?.SupportInvoice ?? false;
                orderExpand.ShopSupportVATInvoice = _shopBaseConfig?.SupportVATInvoice ?? false;
                orderExpand.ShopInvoiceAfterOrder = _shopBaseConfig?.InvoiceAfterOrder ?? false;
                orderExpand.ShopSupportCouponInvoice = false;
            }
            orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID, orderExpand);
            foreach (var orderDetail in orderDetailList)
            {
                var productExpand = productExpands.FirstOrDefault(x => x.ProductId == orderDetail.ProductID) ?? new ProductExpand();
                OrderInvoiceDetail orderInvoiceDetail = new OrderInvoiceDetail();
                orderInvoiceDetail.Creator = orderInvoiceDetail.Updator = order.Updator;
                orderInvoiceDetail.CreatorID = orderInvoiceDetail.UpdatorID = order.UpdatorID;
                orderInvoiceDetail.OrderID = orderDetail.OrderID;
                orderInvoiceDetail.MallID = orderDetail.MallID;
                orderInvoiceDetail.OrderDetailID = orderDetail.ID;
                orderInvoiceDetail.VATTax = productExpand.VATTax;
                orderInvoiceDetail.Tax = productExpand.Tax;
                orderInvoiceDetail.TaxCategoryCode = productExpand.TaxCategoryCode;
                orderInvoiceDetail.BanTax = productExpand.BanTax;
                orderInvoiceDetail.TaxProductCode = productExpand.TaxProductCode;
                orderInvoiceDetailList.Add(orderInvoiceDetail);
            }
            orderInvoiceDetailRep.InsertBatch(orderInvoiceDetailList);
            return;
        }

        /// <summary>
        /// 判断是否可开票商品
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public bool OrderHadInvoiceProduct(long orderID)
        {
            return orderInvoiceDetailRep.Exists(x => x.OrderID == orderID && !x.BanTax && x.Tax > 0 && !string.IsNullOrEmpty(x.TaxCategoryCode));
        }
    }
}
