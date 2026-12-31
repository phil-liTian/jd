using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Invoice
{
    public class InvoiceService
    {
        #region GetInstance

        private static Lazy<InvoiceService> _instance = new Lazy<InvoiceService>(() => new InvoiceService());
        public static InvoiceService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceCommonRepository invoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();

        /// <summary>
        /// 开票任务
        /// </summary>
        InvoiceTaskCommonRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskCommonRepository>();

        /// <summary>
        /// 商户基本配置
        /// </summary>
        ShopShowConfigCommonRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigCommonRepository>();

        /// <summary>
        /// 商户配置
        /// </summary>
        ShopBaseConfigGeneralRepository shopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigGeneralRepository>();


        /// <summary>
        /// 添加开票任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="executeTime"></param>
        /// <param name="invoice"></param>
        public void AddInvoiceTask(Order order, DateTime? executeTime = null, OrderTradeInvoice invoice = null)
        {
            long mallId = order.MallID;
            long shopId = order.ShopID;
            if (order.SourceMallID > 0)
            {
                mallId = order.SourceMallID;
                shopId = order.SourceShopID;
            }
            AddInvoiceTask(mallId, shopId, order.ID, order.OrderTradeID, executeTime, invoice);
        }

        /// <summary>
        /// 添加开票任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="orderId"></param>
        /// <param name="orderTradeID"></param>
        private void AddInvoiceTask(long mallId, long shopId, long orderId, long orderTradeID, DateTime? executeTime = null, OrderTradeInvoice invoice = null)
        {
            DateTime _executeTime = DateTime.Now.AddDays(15);

            var invoiceAfterOrder = shopBaseConfigRep.GetOne(mallId, shopId)?.InvoiceAfterOrder ?? false;

            if (executeTime.HasValue) { _executeTime = executeTime.Value; }
            ///如不是虚拟商户 暂不支持开票
            if (shopId != 7777777L && !shopShowConfigRep.IsMallShop(mallId, shopId)) { return; }
            //订单交易成功后，立即开票
            if (invoiceAfterOrder && shopId != 7777777L)
            {
                _executeTime = DateTime.Now;
            }
            if (invoice == null)
            {
                invoice = invoiceRep.Get(x => x.OrderID == orderId || (orderTradeID == x.OrderTradeID && x.OrderID == 0));
            }

            //TitleType==0 表示老板本 不开票
            if (invoice != null && invoice.TitleType != 0)
            {
                invoiceTaskRep.Insert(new InvoiceTask()
                {
                    ExecuteTime = _executeTime,//15天后再开票
                    MallID = mallId,
                    OrderID = orderId,
                    ShopID = shopId,
                });
            }
        }


        /// <summary>
        /// 添加开票任务 立即开票
        /// </summary>
        /// <param name="order"></param>
        /// <param name="executeTime"></param>
        /// <param name="invoice"></param>
        public void AddInvoiceTaskRightNow(Order order, DateTime executeTime, OrderTradeInvoice invoice = null)
        {
            long mallId = order.MallID;
            long shopId = order.ShopID;
            if (order.SourceMallID > 0)
            {
                mallId = order.SourceMallID;
                shopId = order.SourceShopID;
            }
            AddInvoiceTaskRightNow(mallId, shopId, order.ID, order.OrderTradeID, executeTime, invoice);
        }

        /// <summary>
        /// 添加开票任务 立即开票
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="orderId"></param>
        /// <param name="orderTradeID"></param>
        private void AddInvoiceTaskRightNow(long mallId, long shopId, long orderId, long orderTradeID, DateTime executeTime, OrderTradeInvoice invoice = null)
        {

            ///如不是虚拟商户 暂不支持开票
            if (shopId != 7777777L && !shopShowConfigRep.IsMallShop(mallId, shopId)) { return; }
            if (invoice == null)
            {
                invoice = invoiceRep.Get(x => x.OrderID == orderId || (orderTradeID == x.OrderTradeID && x.OrderID == 0));
            }
            DateTime _executeTime = executeTime;
            var invoiceAfterOrder = shopBaseConfigRep.GetOne(mallId, shopId)?.InvoiceAfterOrder ?? false;
            //订单交易成功后，立即开票
            if (invoiceAfterOrder)
            {
                _executeTime = DateTime.Now;
            }
            //TitleType==0 表示老板本 不开票
            if (invoice != null && invoice.TitleType != 0)
            {
                invoiceTaskRep.Insert(new InvoiceTask()
                {
                    ExecuteTime = _executeTime,
                    MallID = mallId,
                    OrderID = orderId,
                    ShopID = shopId,
                });
            }
        }
    }
}
