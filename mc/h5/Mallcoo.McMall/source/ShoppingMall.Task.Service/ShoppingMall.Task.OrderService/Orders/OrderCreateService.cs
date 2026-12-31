using Mallcoo.Lib.Enum;
using Mc.HF.ContractModels;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Model.Orders;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Orders
{
    /// <summary>
    /// 订单创建Service
    /// </summary>
    public class OrderCreateService
    {
        #region GetInstance
        private static Lazy<OrderCreateService> lazy = new Lazy<OrderCreateService>(() => { return new OrderCreateService(); });
        public static OrderCreateService GetInstance => lazy.Value;
        private OrderCreateService() { }
        #endregion

        #region Init

        private _AutoIncrementedRepository autoIncrementedRep => RepositoryContainer.Resolve<_AutoIncrementedRepository>();

        /// <summary>
        /// 用户购买过的商品数量记录仓储
        /// </summary>
        private UserGetProductRecordRepository ugprRep => RepositoryContainer.Resolve<UserGetProductRecordRepository>();

        /// <summary>
        /// 周期性限制
        /// </summary>
        private UserGetProductRecordForPeriodRepository ugprRfpRep => RepositoryContainer.Resolve<UserGetProductRecordForPeriodRepository>();

        /// <summary>
        /// 订单商品快照
        /// </summary>
        OrderProductSnapshootRepository snapshootRep => RepositoryContainer.Resolve<OrderProductSnapshootRepository>();


        /// <summary>
        /// 订单历史
        /// </summary>
        OrderHistoryRepository OrderHistoryRep
        {
            get { return RepositoryContainer.Resolve<OrderHistoryRepository>(); }
        }


        /// <summary>
        /// 订单交易扩展表仓储
        /// </summary>
        private OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        /// <summary>
        /// 订单扩展表仓储
        /// </summary>
        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 订单明细扩展表仓储
        /// </summary>
        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();


        /// <summary>
        /// 订单未支付15分钟 超时自动取消任务
        /// </summary>
        UnPayOrderCancelTaskRepository unPayOrderCancelTaskRep => RepositoryContainer.Resolve<UnPayOrderCancelTaskRepository>();


        /// <summary>
        /// 订单生成事件
        /// </summary>
        private OrderCreateEventTaskRepository orderCreateEventTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderCreateEventTaskRepository>();

        /// <summary>
        /// 订单优惠明细 仓储
        /// </summary>
        private OrderPromotionDetailRepository orderPromotionDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 商场配置仓储
        /// </summary>
        private MallConfigRepository mallConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepository>();
        #endregion




        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderInfoModel"></param>
        public JobResponse<Tuple<OrderTrade, Order, List<OrderDetail>>> CreateOrder(long mallID, DouDianOrderInfoModel orderInfoModel)
        {
            MallConfig mallConfig = mallConfigRep.GetByMallID(mallID);

            #region 扣除库存
            List<Tuple<int, ProductSpec>> specToUpdateQuaList = new List<Tuple<int, ProductSpec>>();
            foreach (var productModel in orderInfoModel.OrderProductModelList)
            {
                specToUpdateQuaList.Add(new Tuple<int, ProductSpec>(productModel.Quantity, productModel.ProductSpec));
            }
            List<long> specIDList;
            using (UnitOfWork work = new UnitOfWork())
            {
                specIDList = work.ProductSpec.FindAndModifyForSubtractStoreCount(specToUpdateQuaList);
            }
            //扣除库存失败
            if (specIDList != null && specIDList.Count > 0)
            {
                return JobResponse<Tuple<OrderTrade, Order, List<OrderDetail>>>.Bad(null, "扣除库存失败");
            }
            #endregion

            OrderTrade orderTrade = null;
            Order order = null;
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            using (EFContext context = new EFContext())
            {
                //保存订单交易表数据
                orderTrade = GetOrderTrade(context, mallID, orderInfoModel);

                //保存订单数据
                order = GetOrder(context, orderTrade, orderInfoModel);

                //保存订单历史记录
                AddOneOrderHistory(order.ID, order.UID, order.UserName, "创建猫酷订单", OrderOperateType.Order_Create);

                foreach (OrderProductModel odModel in orderInfoModel.OrderProductModelList)
                {
                    //保存订单明细数据
                    OrderDetail orderDetail = GetOrderDetail(context, order, odModel, orderInfoModel.AddressModel);
                    orderDetailList.Add(orderDetail);

                    //保存订单优惠数据（有优惠才保存）
                    OrderPromotionDetail promotionDetail = GetPromotions(orderDetail, odModel.PromotionPrice);
                    if (promotionDetail != null)
                    {
                        orderPromotionDetailRep.Add(promotionDetail);
                    }
                }
            }

            //新增几个扩展表信息：OrderTradeExpand、OrderExpand、OrderDetailExpand
            AddExpand(mallConfig, orderTrade, order, orderDetailList);

            #region 保存购买数量（用于限购记录）
            List<QtyLimitBModel> qtyModelList = new List<QtyLimitBModel>(orderInfoModel.OrderProductModelList.Count);
            foreach (OrderProductModel odModel in orderInfoModel.OrderProductModelList)
            {
                qtyModelList.Add(new QtyLimitBModel()
                {
                    ProductID = odModel.Product.ID,
                    Quantity = odModel.Quantity,
                    HasQtyLimit = false
                });
            }
            QtyLimitUpdateCount(mallID, orderInfoModel.AddressModel.UID, qtyModelList);
            #endregion

            #region 保存订单商品快照
            List<Product> productList = orderInfoModel.OrderProductModelList.Select(x => x.Product).ToList();
            SaveOrderSnpshoot(orderTrade.OrderTradeNo, productList);
            #endregion

            //添加订单未支付 自动取消任务
            AddUnPayOrderCancelTask(order, orderInfoModel.PayExpireMintues);

            //订单生成任务，保存订单优惠类型
            SaveOrderCreateTask(mallID, orderTrade.ID);

            return JobResponse<Tuple<OrderTrade, Order, List<OrderDetail>>>.Ok(new Tuple<OrderTrade, Order, List<OrderDetail>>(orderTrade, order, orderDetailList));
        }





        /// <summary>
        /// 交易单保存
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mallID"></param>
        /// <param name="orderInfoModel"></param>
        /// <returns></returns>
        private OrderTrade GetOrderTrade(EFContext context, long mallID, DouDianOrderInfoModel orderInfoModel)
        {
            decimal sumPrice = orderInfoModel.OrderProductModelList.Sum(x => x.ProductSpecExpenses.SumPrice);

            OrderTrade orderTrade = new OrderTrade();
            orderTrade.CreateTime = DateTime.Now;
            orderTrade.SumPrice = sumPrice;
            orderTrade.TotalAmount = orderInfoModel.TotalAmount;
            orderTrade.TotalPoints = 0;
            orderTrade.MallID = mallID;
            orderTrade.OrderPayStatus = OrderPayStatus.Unpay;
            orderTrade.UID = orderInfoModel.AddressModel.UID;
            //TODO 抖店支付
            orderTrade.PayType = Mallcoo.Lib.Enum.PayType.WeixinPay;
            //orderTradeModel.PayDateTime = orderTrade.PayDateTime;
            //orderTradeModel.PaymentTradeNo = orderTrade.PaymentTradeNo;
            //orderTradeModel.PayOrderID = orderTrade.PayOrderID;
            orderTrade.OrderMode = OrderMode.Order;
            orderTrade.OrderTradeNo = autoIncrementedRep.GetOrderTradeNo(mallID);//编号需要先生成
            //orderTradeModel.IsCombinePay = true;
            context.OrderTrades.Add(orderTrade);
            context.SaveChanges();

            return orderTrade;
        }


        /// <summary>
        /// 生成订单信息
        /// </summary>
        /// <param name="context"></param>
        /// <param name="orderTrade"></param>
        /// <param name="orderInfoModel"></param>
        /// <returns></returns>
        private Order GetOrder(EFContext context, OrderTrade orderTrade, DouDianOrderInfoModel orderInfoModel)
        {
            Product product = orderInfoModel.OrderProductModelList.First().Product;

            var order = new Order();
            order.CreateTime = DateTime.Now;
            order.Mobile = orderInfoModel.AddressModel.Mobile;
            order.CardNo = orderInfoModel.AddressModel.CardNo;
            order.OrderType = OrderType.Common;
            order.OrderTradeID = orderTrade.ID;
            order.OrderTradeNo = orderTrade.OrderTradeNo;
            order.PayType = orderTrade.PayType;
            #region 收货地址

            order.Province = orderInfoModel.AddressModel.Province;
            order.ProvinceID = orderInfoModel.AddressModel.ProvinceID;
            order.City = orderInfoModel.AddressModel.City;
            order.CityID = orderInfoModel.AddressModel.CityID;
            order.District = orderInfoModel.AddressModel.District;
            order.DistrictID = orderInfoModel.AddressModel.DistrictID;
            order.Town = orderInfoModel.AddressModel.Town;
            order.TownID = orderInfoModel.AddressModel.TownID;
            order.ReceiveAddress = orderInfoModel.AddressModel.ReceiveAddress;
            order.Receiver = orderInfoModel.AddressModel.Receiver;
            order.ReceiverPhone = orderInfoModel.AddressModel.ReceiverPhone;

            #endregion

            order.OrderStatus = OrderStatus.Unpay;
            order.PayTime = DateTime.Now;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;//第三方订单状态
            order.OrderPayStatus = OrderPayStatus.Unpay;
            order.LogisticsStatus = LogisticsStatus.UnSend;
            order.ProductSource3TP = ProductSource3TP.JDCPT;//订单的商品来源(订单已经按商品渠道拆分过，所以同一个订单下的商品来源应该是一致的)
            order.IsComment = false;
            order.IsConsumed = true;
            order.UID = orderInfoModel.AddressModel.UID;
            order.UserName = orderInfoModel.AddressModel.UserName;
            order.MallID = orderTrade.MallID;
            order.ShopID = product.ShopID;
            order.ShopCode = "";
            order.ChannelID = product.ChannelID;
            order.TransportFormType = TransportFormType.Express;

            order.DeliverType = DeliverType.Logistics;

            order.OrderPoints = 0;
            order.OrderPointsDeductionPrice = 0;
            order.TotalPrice = orderInfoModel.TotalAmount - orderInfoModel.PostFee;
            order.TotalPrice2 = order.TotalPrice;
            order.TotalPrice3 = order.TotalPrice2 + orderInfoModel.PostFee;
            order.TotalPoints = 0;
            order.TotalPoints2 = 0;
            order.TotalPoints3 = 0;
            order.PostFee = orderInfoModel.PostFee;
            order.BackTotalPrice = 0;
            order.InvoiceIssuedType = InvoiceIssuedType.None;
            order.Status = Status.Normal;
            order.DataSource = DataSource.DouDian;


            //订单
            order.OrderProcessState = (OrderProcessState.Processed | OrderProcessState.Succes);
            //在此时还没有调用第三方接口
            order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;

            order.OrderNo = autoIncrementedRep.GetOrderNo(orderTrade.MallID);
            context.Orders.Add(order);
            context.SaveChanges();

            return order;
        }


        /// <summary>
        /// 获取订单详情实体
        /// </summary>
        /// <param name="context"></param>
        /// <param name="order"></param>
        /// <param name="odModel"></param>
        /// <param name="addressModel"></param>
        /// <returns></returns>
        private OrderDetail GetOrderDetail(EFContext context, Order order, OrderProductModel odModel, OrderAddressModel addressModel)
        {
            OrderDetail orderDetail = new OrderDetail();

            decimal orlSalePrice = 0;
            decimal orlSalePoint = 0;

            //订单详情
            orderDetail.CreateTime = DateTime.Now;
            orderDetail.PropertyIds = odModel.ProductSpec.PropertyIds;
            orderDetail.PropertyNames = odModel.ProductSpec.PropertyNames;
            orderDetail.PropertyValueIds = odModel.ProductSpec.PropertyValueIds;
            orderDetail.PropertyValueNames = odModel.ProductSpec.PropertyValueNames;
            orderDetail.UID = addressModel.UID;
            orderDetail.UserName = addressModel.UserName;
            orderDetail.ProductID = odModel.Product.ID;
            orderDetail.ProductName = odModel.Product.Name;
            orderDetail.ProductSpecCode = odModel.ProductSpec.Code;
            orderDetail.OrlSalePrice = orlSalePrice;
            orderDetail.OrlSalePoint = orlSalePoint;
            //商品备用字段
            orderDetail.ProductRemark1 = odModel.Product.Remark1;
            orderDetail.ProductRemark2 = odModel.Product.Remark2;

            orderDetail.OrderTradeID = order.OrderTradeID;
            orderDetail.OrderTradeNo = order.OrderTradeNo;
            orderDetail.OrderID = order.ID;
            orderDetail.OrderNo = order.OrderNo;
            //orderDetail.VipCode = cardNo;
            orderDetail.MallID = order.MallID;
            orderDetail.ShopID = odModel.Product.ShopID;
            //orderDetail.ShopCode = shopCode;

            //商品编码
            orderDetail.ProductCode = odModel.Product.Code;


            orderDetail.MarketPrice = odModel.ProductSpecExpenses.MarketPrice;
            orderDetail.Price = odModel.ProductSpecExpenses.SumPrice;

            orderDetail.Quantity = odModel.Quantity;
            orderDetail.BackQuantity = 0;

            orderDetail.ExpensesType = odModel.Product.ExpensesType.Value;

            //积分 或 积分+现金 支付
            if (orderDetail.ExpensesType == ExpensesType.Points || orderDetail.ExpensesType == ExpensesType.CashAndPoints)
            {
                orderDetail.Points = odModel.ProductSpecExpenses.Points;
                orderDetail.SubTotalPoints = orderDetail.Points * odModel.Quantity;
                orderDetail.BackPoints = 0;
                orderDetail.SubTotalPoints2 = (double)orderDetail.SubTotalPoints - orderDetail.BackPoints;
            }
            //现金 或 积分+现金 支付
            if (orderDetail.ExpensesType == ExpensesType.Cash || orderDetail.ExpensesType == ExpensesType.CashAndPoints)
            {
                orderDetail.SalePrice = odModel.ProductSpecExpenses.Price;
                orderDetail.SubTotalPrice = orderDetail.SalePrice * orderDetail.Quantity - odModel.PromotionPrice;
                orderDetail.BackPrice = 0;
                orderDetail.SubTotalPrice2 = (double)orderDetail.SubTotalPrice - orderDetail.BackPrice;
            }

            //订单详情保存成本价
            orderDetail.CostPrice = odModel.ProductSpecExpenses.CostPrice;


            orderDetail.Status = Status.Normal;
            orderDetail.OrderDetailStatus = OrderDetailStatus.Normal;
            orderDetail.OrderMode = OrderMode.Order;
            //商品类别
            orderDetail.ProductPrepaidType = odModel.Product.ProductPrepaidType;
            orderDetail.OrderProcessState = (OrderProcessState)(OrderProcessState.Processing | OrderProcessState.UnSucces);


            orderDetail.ProductPlatform = odModel.Product.ProductPlatform;

            context.OrderDetails.Add(orderDetail);
            context.SaveChanges();

            return orderDetail;
        }


        /// <summary>
        /// 保存优惠详情
        /// </summary>
        /// <param name="promotion"></param>
        /// <param name="orderDetail"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        private OrderPromotionDetail GetPromotions(OrderDetail orderDetail, decimal promotionPrice)
        {
            if (promotionPrice <= 0)
            {
                return null;
            }

            var info = new OrderPromotionDetail();
            info.CreateTime = DateTime.Now;
            info.UpdateTime = DateTime.Now;
            info.Updator = "task任务";
            info.UpdatorID = 0;
            info.OrderID = orderDetail.OrderID;
            info.OrderDetailId = orderDetail.ID;
            info.MallID = orderDetail.MallID;
            info.ShopID = orderDetail.ShopID;
            info.PropertyValueIds = orderDetail.PropertyValueIds;
            info.OrderNo = orderDetail.OrderNo;
            info.OrderDetailNbr = orderDetail.OrderDetailNbr;
            info.Type = OrderPromotionDetailType.Order;
            info.OrderTime = DateTime.Now;

            info.PromotionItems = new List<PromotionItem>();
            PromotionItem item = new PromotionItem()
            {
                Type = PromotionType.FullMoney,
                PromotionPrice = promotionPrice,
                SubPromotionPrice = promotionPrice
            };
            info.PromotionItems.Add(item);
            return info;
        }



        #region 更新用户购买商品数量限购操作(+count操作)

        /// <summary>
        /// 更新用户领取数量(+1操作)
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="qtyLimitBModelList">购买的商品信息集合</param>
        /// <returns></returns>
        private void QtyLimitUpdateCount(long mallID, long userID, List<QtyLimitBModel> qtyLimitBModelList)
        {
            foreach (var qtcLimit in qtyLimitBModelList)
            {
                if (!qtcLimit.HasQtyLimit)
                {
                    continue;
                }
                if (qtcLimit.QtyLimitType == QtyLimitTypeEnum.TotalLimit)
                {

                    ugprRep.QtyLimitUpdateCount(mallID, userID, qtcLimit.ProductID, qtcLimit.Quantity);
                }
                else
                {
                    ugprRfpRep.QtyLimitUpdateCount(new Entity.Record.UserGetProductRecordForPeriod
                    {
                        Count = qtcLimit.Quantity,
                        MallID = mallID,
                        PeriodType = qtcLimit.PeriodLimitType,
                        ProductID = qtcLimit.ProductID,
                        PurchaseTime = ProductCommonBusiness.GetInstance.GetPeriodLimitTime(DateTime.Now, qtcLimit.PeriodLimitType),
                        UserID = userID
                    });
                }
            }
        }
        #endregion


        /// <summary>
        /// 保存订单商品快照
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="products"></param>
        private void SaveOrderSnpshoot(string orderTradeNo, List<Product> products)
        {
            string jsonStr = JsonConvert.SerializeObject(products);
            snapshootRep.Insert(new OrderProductSnapshoot
            {
                OrderTradeNo = orderTradeNo,
                ProductJsonStr = jsonStr
            });
        }


        /// <summary>
        /// 添加订单未支付 自动取消任务 - 单订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="pay_ExpireMintues"></param>
        private void AddUnPayOrderCancelTask(Order order, int pay_ExpireMintues = 15)
        {
            List<Order> orderList = new List<Order>() { order };
            AddUnPayOrderCancelTask(orderList, pay_ExpireMintues);
        }

        /// <summary>
        /// 添加订单未支付 自动取消任务 - 多订单
        /// </summary>
        /// <param name="order"></param>
        private void AddUnPayOrderCancelTask(List<Order> orders, int pay_ExpireMintues = 15)
        {
            var tasks = new List<UnPayOrderCancelTask>();
            foreach (var order in orders)
            {
                tasks.Add(new UnPayOrderCancelTask
                {
                    MallID = order.MallID,
                    OrderId = order.ID,
                    OrderTime = order.CreateTime,
                    ShopID = order.ShopID,
                    CancelTime = order.CreateTime.AddMinutes(pay_ExpireMintues)
                });
            }
            if (tasks.Count > 0) unPayOrderCancelTaskRep.InsertBatch(tasks);
        }

        /// <summary>
        /// 订单生成任务
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void SaveOrderCreateTask(long mallId, long orderTradeId)
        {
            orderCreateEventTaskRep.Insert(new OrderCreateEventTask(mallId, orderTradeId));
        }


        /// <summary>
        /// 新增一条订单历史，不包含oldOrder,newOlder信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="logContent"></param>
        /// <param name="orderOperateType"></param>
        private void AddOneOrderHistory(long orderID, long uid, string uName, string logContent, OrderOperateType orderOperateType)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.Creator = uName;
            orderHistory.CreatorID = uid;
            orderHistory.OrderID = orderID;
            orderHistory.OrderLogContent = logContent;
            orderHistory.OrderOperateType = orderOperateType;

            OrderHistoryRep.Insert(orderHistory);
        }


        #region 新增几个扩展表信息：OrderTradeExpand、OrderExpand、OrderDetailExpand
        /// <summary>
        /// 新增几个扩展表信息：OrderTradeExpand、OrderExpand、OrderDetailExpand
        /// </summary>
        /// <param name="mallConfig"></param>
        /// <param name="orderTrade"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        private void AddExpand(MallConfig mallConfig, OrderTrade orderTrade, Order order, List<OrderDetail> orderDetailList)
        {
            #region 订单交易扩展信息
            OrderTradeExpand orderTradeExpand = new OrderTradeExpand()
            {
                MallID = orderTrade.MallID,
                OrderTradeID = orderTrade.ID,
                ProductMoney = mallConfig.ProductMoney,
                ProductBonus = mallConfig.ProductBonus
            };
            orderTradeExpandRep.Insert(orderTradeExpand);
            #endregion

            #region 订单扩展表
            OrderExpand orderExpand = new OrderExpand()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderID = order.ID,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            orderExpandRep.Insert(orderExpand);
            #endregion

            #region 订单明细扩展表
            List<OrderDetailExpand> orderDetailExpandList = new List<OrderDetailExpand>(orderDetailList.Count);
            foreach (var orderDetail in orderDetailList)
            {
                OrderDetailExpand orderDetailExpand = new OrderDetailExpand()
                {
                    MallID = orderDetail.MallID,
                    OrderDetailID = orderDetail.ID,
                    OrderID = orderDetail.OrderID,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                orderDetailExpandList.Add(orderDetailExpand);
            }
            orderDetailExpandRep.InsertBatch(orderDetailExpandList);
            #endregion
        }
        #endregion
    }
}
