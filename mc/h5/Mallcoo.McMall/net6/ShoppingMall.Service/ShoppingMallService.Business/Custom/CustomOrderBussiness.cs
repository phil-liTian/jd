using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Code;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.ERP;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom
{
    /// <summary>
    /// 定制单相关
    /// </summary>
    public class CustomOrderBussiness
    {
        #region GetInstance
        private static Lazy<CustomOrderBussiness> _instance = new Lazy<CustomOrderBussiness>(() => new CustomOrderBussiness());

        public static CustomOrderBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 定制活动数据添加任务
        /// </summary>
        CustomStatisticsTaskRepository customStatisticsTaskRep => RepositoryContainer.Resolve<CustomStatisticsTaskRepository>();

        /// <summary>
        /// 订单寄存信息
        /// </summary>
        OrderDepositRepository orderDepositRep => RepositoryContainer.Resolve<OrderDepositRepository>();

        /// <summary>
        /// 酒窖
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();


        /// <summary>
        /// 续费订单
        /// </summary>
        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();
        
        /// <summary>
        /// 打印小票任务
        /// </summary>
        PrintTicketTaskRepository printTicketTaskRep => RepositoryContainer.Resolve<PrintTicketTaskRepository>();




        /// <summary>
        /// 定制单明细 仓储实例
        /// </summary>
        private OrderCustomizeDetailRepository OrderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();
      
        /// <summary>
        /// 分销钱包生成任务
        /// </summary>
        private DrpVaultCreateTaskRepository drpVaultCreateTaskRep => RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();
        
        /// <summary>
        /// 分账支付
        /// </summary>
        private DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        /// <summary>
        /// 解冻任务
        /// </summary>
        DrpSubAmountTaskRepository drpSubAmountTaskRep => RepositoryContainer.Resolve<DrpSubAmountTaskRepository>();

        /// <summary>
        /// 状态变更任务
        /// </summary>
        DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();
        DrpAgentOrderTaskRepository drpAgentOrderTaskRep=> RepositoryContainer.Resolve<DrpAgentOrderTaskRepository>();

        CustomTitleUsedStatsTaskRepository titleUsedStatsTaskRep=> RepositoryContainer.Resolve<CustomTitleUsedStatsTaskRepository>();

        #endregion

        /// <summary>
        /// 更新定制单状态
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="payType"></param>
        /// <param name="payTime"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        public void UpdateOrderPayStatus(Order order, PayType payType, DateTime payTime, List<string> transactionIds, long updatorID, string updator)
        {

            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID);
            customOrderRep.UpdateOne(x => x.OrderID == order.ID, x => x.Set(t => t.PayType, payType).Set(t => t.COrderStatus, COrderStatus.UnCustom)
            .Set(t=>t.TransactionIds, transactionIds).Set(t => t.PayTime, payTime)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, updator).Set(t => t.UpdatorID, updatorID));

            SaveSustomStatisticsTask(order, customOrder);
            
            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.OrderID, COrderStatus.UnCustom));
            SaveWineCellar(customOrder);
        }

        private void SaveSustomStatisticsTask(Order order, CustomOrder customOrder)
        {
            var cOrderDetails = customOrderDetailRep.GetList(x => x.OrderID == order.ID,readPreference: ReadPreference.PrimaryPreferred);
            var cOrderDetailGp = cOrderDetails.GroupBy(x => x.ActID).ToList();
            foreach (var item in cOrderDetailGp)
            {
                //添加活动数据任务
                customStatisticsTaskRep.Insert(new CustomStatisticsTask(order.UID, order.UserName)
                {
                    ActID = item.Key,
                    MallID = customOrder.MallID,
                    ShopID = customOrder.ShopID,
                    COrderID = customOrder.ID,
                    TotalPrice = (double)item.Sum(x => Convert.ToDecimal(x.TotalPrice)),
                    TotalPoints = (double)item.Sum(x => Convert.ToDecimal(x.TotalPoints)),
                });
            }
            
        }

        /// <summary>
        /// 生成酒窖单
        /// </summary>
        /// <param name="customOrder"></param>
        private void SaveWineCellar(CustomOrder customOrder)
        {
            if (customOrder.DeliverType != CDeliverTypeEnum.Deposit) { return; }
            var cOrderDetails = customOrderDetailRep.GetList(x => x.COrderID == customOrder.ID && x.Status == Status.Normal);
            var orderDeposits = orderDepositRep.GetList(x => x.COrderID == customOrder.ID);
            var nowTime = DateTime.Now;
            //var user= UserBusiness.GetInstance.GetByUID(customOrder.UID, customOrder.MallID);
            foreach (var item in cOrderDetails)
            {
                var orderDeposit = orderDeposits.FirstOrDefault(x => x.COrderDetailID == item.ID);
                var wineCellar = new WineCellar(item.CreatorID, item.Creator);
                wineCellar.COrderID = item.COrderID;
                wineCellar.CellarNo = AutoIncrementedBusiness.GetInstance.GetCellarNo(wineCellar.MallID);
                wineCellar.COrderDetailID = item.ID;
                wineCellar.MallID = item.MallID;
                wineCellar.Quantity = item.Quantity - item.BackQuantity;
                wineCellar.ShopID = item.ShopID;
                wineCellar.UID = customOrder.UID;
                wineCellar.UserName = customOrder.UserName;
                wineCellar.Mobile = customOrder.Mobile;
                wineCellar.DepositID = orderDeposit.DepositID;
                wineCellar.DUniqueID = orderDeposit.DUniqueID;
                wineCellar.FreeDuration = orderDeposit.FreeDuration;
                //wineCellar.StartTime = nowTime;
                //wineCellar.ExpireTime = nowTime.AddDays(365);
                //wineCellar.LastPayTime = GetTime(wineCellar.ExpireTime.Value, -orderDeposit.RenewTime, orderDeposit.RenewType);
                //wineCellar.RecycleTime = GetTime(wineCellar.ExpireTime.Value, orderDeposit.RecycleTime, orderDeposit.RecycleType);
                //wineCellar.StartChargeTime = GetTime(wineCellar.ExpireTime.Value, orderDeposit.BillTime, orderDeposit.BillType);
                wineCellar.CellarStatus = CellarStatus.UnCustom;
                wineCellar.DepositFee = orderDeposit.DepositFee;
                wineCellar.DepositName = orderDeposit.Name;
                wineCellar.ActType = customOrder.ActType;
                wineCellarRep.Insert(wineCellar);
                SetRenewOrder(wineCellar, orderDeposit, item.ServiceFee);
            }
        }

        /// <summary>
        /// 酒窖续费记录
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="orderDeposit"></param>
        /// <param name="serviceFee"></param>
        private void SetRenewOrder(WineCellar wineCellar, OrderDeposit orderDeposit, double serviceFee)
        {
            var entity = new RenewOrder(wineCellar.CreatorID, wineCellar.Creator);
            entity.MallID = wineCellar.MallID;
            entity.Quantity = wineCellar.Quantity;
            entity.OrderType = RenewOrderType.Order;
            entity.ReOrderNo = AutoIncrementedBusiness.GetInstance.GetCellarNo(wineCellar.MallID);
            entity.ReOrderStatus = ReOrderStatus.Paid;
            entity.ShopID = wineCellar.ShopID;
            entity.UID = wineCellar.UID;
            entity.COrderID = wineCellar.COrderID;
            entity.COrderDetailID = wineCellar.COrderDetailID;
            entity.CellarID = wineCellar.ID;
            entity.Days = 12;
            entity.DepositID = orderDeposit.DepositID;
            entity.OverDays = 0;
            entity.RecycleDate =null;
            entity.ExpireTime = wineCellar.ExpireTime;
            entity.Amount = Convert.ToDecimal(serviceFee);
            entity.StartTime = DateTime.Now;
            entity.PayOrderNo = "";
            entity.DepositName = orderDeposit.Name;
            entity.DUniqueID = orderDeposit.DUniqueID;
            entity.FreeDuration = orderDeposit.FreeDuration;
            entity.Photo = orderDeposit.Photo;
            entity.Desc = orderDeposit.Desc;
            entity.ReOrderDeposit.RecycleTime = orderDeposit.RecycleTime;
            entity.ReOrderDeposit.RecycleType = orderDeposit.RecycleType;
            entity.ReOrderDeposit.RenewTime = orderDeposit.RenewTime;
            entity.ReOrderDeposit.RenewType = orderDeposit.RenewType;
            entity.ReOrderDeposit.DepositFee = orderDeposit.DepositFee;
            entity.ReOrderDeposit.EffectTime = orderDeposit.EffectTime;
            entity.ReOrderDeposit.BillTime = orderDeposit.BillTime;
            entity.ReOrderDeposit.BillType = orderDeposit.BillType;
            renewOrderRep.Insert(entity);
        }


        /// <summary>
        /// 添加打印任务
        /// </summary>
        /// <param name="orders"></param>
        public void SavePrintTicketTask(List<Order> orders) {
            return;
            //var order = orders.FirstOrDefault();
            //if (order.OrderType != OrderType.Custom) { return; }
            //List<PrintTicketTask> tasks = new List<PrintTicketTask>();
            //var  customOrders= customOrderRep.GetList(x => x.OrderTradeID == order.OrderTradeID);
            //int type = customOrders.FirstOrDefault().DeliverType == CDeliverTypeEnum.Deposit ? 2 : 1;
            //foreach (var item in customOrders)
            //{
            //    tasks.Add(new PrintTicketTask(item.MallID,item.ShopID, type, item.ID,item.UID));
            //}
            //if (tasks.Count > 0) {
            //    printTicketTaskRep.InsertBatch(tasks);
            //}
        }
        /// <summary>
        /// 根据订单id集合获取订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<CustomOrderListVO> GetListByOrderIds(long mallID, List<long> orderIds)
        {
            //获取Order集合
            List<CustomOrder> orderList = customOrderRep.GetList(x => x.MallID == mallID && orderIds.Contains(x.OrderID) && x.Status == Status.Normal);
            if (orderList.Count == 0)
            {
                return new List<CustomOrderListVO>();
            }
            List<long> cOrderIds = orderList.Select(x => x.ID).ToList();
            List<CustomOrderDetail> orderDetailList = customOrderDetailRep.GetListByOrderIds(cOrderIds);

            //获取对应定制单明细集合
            List<OrderCustomizeDetail> customizeDetailList = OrderCustomizeDetailRep.GetListByOrderIds(cOrderIds);

            //获取订单对应商品默认图片
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetailList.Select(x => x.ProductID), ShoppingMall.Enum.PhotoType.ProductPhoto);

            Dictionary<string, string> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mallID, customizeDetailList);
            //结果集拼接

            return HandleGetListData(orderList, orderDetailList, customizeDetailList, photoList, prePhotos);

        }

        private List<CustomOrderListVO> HandleGetListData(List<CustomOrder> orderList, List<CustomOrderDetail> orderDetailList, List<OrderCustomizeDetail> customizeDetailList, List<Photo> photoList, Dictionary<string, string> prePhotos)
        {
            List<CustomOrderListVO> modelList = new List<CustomOrderListVO>(orderList.Count);
            var orderTradeIds = orderList.Select(x => x.OrderTradeID).Distinct().ToList();
            var orderIdList = orderList.Select(x => x.OrderID).ToList();
            var invoices = OrderBusiness.GetInstance.GetInvoices(orderTradeIds, orderIdList);
            foreach (CustomOrder order in orderList)
            {
                CustomOrderListVO model = ModelConverter.ConvertObject<CustomOrder, CustomOrderListVO>(order);
                model.ID = order.OrderID;
                model.OrderStatusName = model.COrderStatus.GetDesc();

                model.OrderTime = order.CreateTime;
                //订单对应的所有定制单
                List<OrderCustomizeDetail> customizeOrderListForOrder = customizeDetailList.Where(x => x.COrderID == order.ID).ToList();

                //订单明细拼接
                List<CustomOrderDetail> orderDetailListForOrder = orderDetailList.Where(x => x.COrderID == order.ID).ToList();
                GetOrderDetailModelList(model, orderDetailListForOrder, customizeOrderListForOrder, photoList, prePhotos, invoices);
                GetInvoice(model, order, invoices);
                modelList.Add(model);
            }
            return modelList;
        }

        /// <summary>
        /// 获取订单发票信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="order"></param>
        /// <param name="invoices"></param>
        private void GetInvoice(CustomOrderListVO model, CustomOrder order, List<OrderTradeInvoice> invoices)
        {
            model.Invoice = new InvoiceDto();
            var invoice = invoices.FirstOrDefault(x => (x.OrderTradeID == order.OrderTradeID && x.OrderID == 0) || x.OrderID == order.OrderID);
            if (invoice == null)
            {
                model.Invoice.HaveInvoice = false;
            }
            else
            {
                model.Invoice.HaveInvoice = true;
                model.Invoice.InvoiceContent = invoice.InvoiceContent.ToString();
                model.Invoice.TaxNO = invoice.TaxNO;
                model.Invoice.TitleType = invoice.TitleType;
                model.Invoice.InvoiceType = invoice.InvoiceType;
                model.Invoice.Title = invoice.Title;
                model.Invoice.Email = invoice.Email;
                model.Invoice.UserName = invoice.Receiver;
                model.Invoice.Mobile = invoice.ReceiverTel;
                model.Invoice.Address = invoice.Province + invoice.City + invoice.District + invoice.Town + invoice.Address;
                model.Invoice.BackAccount = invoice.BackAccount;
                model.Invoice.CompanyAddress = invoice.CompanyAddress;
                model.Invoice.CompanyBank = invoice.CompanyBank;
                model.Invoice.CompanyMobile = invoice.CompanyMobile;
            }
        }

        private void GetOrderDetailModelList(CustomOrderListVO model, List<CustomOrderDetail> orderDetailList
            , List<OrderCustomizeDetail> customizeDetailList, List<Photo> photoList, Dictionary<string, string> prePhotos, List<OrderTradeInvoice> invoices)
        {
            if (orderDetailList.Count == 0) { return; }

            model.OrderDetailList = new List<CustomOrderDetailListVO>();
          
      
           
            foreach (var item in orderDetailList)
            {
                CustomOrderDetailListVO orderDetailModel = ModelConverter.ConvertObject<CustomOrderDetail, CustomOrderDetailListVO>(item);
                //商品默认图片
                orderDetailModel.ID = item.OrderDetailID;
                orderDetailModel.PreProductID = item.ID;
                orderDetailModel.Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url;
                orderDetailModel.Property1ValueName = orderDetailModel.PropertyValueNames.Split(',')[0];
                orderDetailModel.Property2ValueName = orderDetailModel.PropertyValueNames.Split(',')[1];
                orderDetailModel.Quantity = item.Quantity;
                //定制单明细
                List<OrderCustomizeDetail> customizeOrderListForOrderDetail = customizeDetailList.Where(x => x.COrderDetailID == item.ID).ToList();
                orderDetailModel.WinesLabelName = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
                var key = $"{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    orderDetailModel.Photo = prePhotos[key];
                }
                model.OrderDetailList.Add(orderDetailModel);
            }


        }

        /// <summary>
        /// 保存经销商订单通知任务
        /// </summary>
        /// <param name="order"></param>
        public void SaveDrpAgentOrderTask(Order order)
        {
            drpAgentOrderTaskRep.Insert(new DrpAgentOrderTask(order.MallID,order.ID,order.UID));
        }


        /// <summary>
        /// 生成分销钱包生成记录
        /// </summary>
        /// <param name="orderTrade"></param>
        public void CreateDrpVaultCreateTask(OrderTrade orderTrade, Order order) {
            if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation) {
                return;
            }
            var info = drpVaultCreateTaskRep.Get(x => x.TargetID == orderTrade.ID && x.Type == 1);
            if (info != null) { return; }
            DrpVaultCreateTask task = new DrpVaultCreateTask(orderTrade.MallID,orderTrade.ID,1);
            drpVaultCreateTaskRep.Insert(task);
        }

        /// <summary>
        /// 更新分账交易记录
        /// </summary>
        /// <param name="orderTrade"></param>
        public void UpdateDrpSubAccount(OrderTrade orderTrade) {
            drpSubAccountRep.UpdateMany(x => x.OrderTradeID == orderTrade.ID, x => x.Set(t => t.TransactionId, orderTrade.PaymentTradeNo));
        }

        public CustomOrder GetByOrderId(long mallID, long orderId)
        {
            return customOrderRep.Get(x => x.MallID == mallID && x.ID== orderId && x.Status == Status.Normal);
        }

        public long GetCount(long mallId, long orderTardeId,long orderId) {
            return customOrderRep.Count(x => x.MallID == mallId&&x.OrderTradeID==orderTardeId 
            && x.ID != orderId && x.Status == Status.Normal
            && x.COrderStatus!=COrderStatus.UnPay && x.COrderStatus!=COrderStatus.UnCustom 
            &&x.COrderStatus!=COrderStatus.SystemClose && x.COrderStatus!=COrderStatus.UserClose);
        }

        /// <summary>
        /// 解冻任务
        /// </summary>
        /// <param name="customOrder"></param>
        public void SaveSubAccountTask(CustomOrder customOrder)
        {
            var drpSubAccoumt = drpSubAccountRep.Get(x => x.OrderTradeID == customOrder.OrderTradeID);
            using (UnitOfWork work = new UnitOfWork())
            {
                var orderItemIds = work.DrpOrderItemRep.GetList(x => x.RefOrderID == customOrder.OrderID).Select(x => x.ID).ToList();
                var drpCharges = work.DrpChargeRep.GetList(x => orderItemIds.Contains(x.OrderItemID) && x.Side == DrpFinanceType.Income).ToList();
                foreach (var item in drpCharges)
                {
                    var entity = new DrpSubAccountTask(customOrder.MallID, customOrder.OrderTradeID, drpSubAccoumt.TradeRebateNo, item.OrderID, item.OrderItemID, item.ShopID, customOrder.OrderType == CustomOrderType.SelfBuy);
                    //若是存储单 则立即解冻
                    if (customOrder.DeliverType == CDeliverTypeEnum.Deposit) {
                        entity.ExecuteTime = DateTime.Now;
                    }
                    drpSubAmountTaskRep.Insert(entity);
                }
            }
        }


        /// <summary>
        ///根据原订单id集合获取定制单明细
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetOrderDetails(List<long> orderIds) {
            return customOrderDetailRep.GetList(x => orderIds.Contains(x.OrderID));
        }


        /// <summary>
        /// 添加主题、模板使用次数统计任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderId"></param>
        public void SaveTitleStatsTask(long mallID, long orderId)
        {
            titleUsedStatsTaskRep.Insert(new CustomTitleUsedStatsTask(mallID, orderId));
        }
    }
}
