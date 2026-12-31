using MongoDB.Driver;
using MongoDB.Repository;
using Raven.Rpc.HttpProtocol;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.General.Respository;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Request;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Response;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Service;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.RMIS;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 错误数据 自动退款处理（支付回调接口出错导致，订单被自动取消）
    /// </summary>
    public class OrderAutoReturnBusiness
    {
        #region GetInstance
        private static Lazy<OrderAutoReturnBusiness> _lazy = new Lazy<OrderAutoReturnBusiness>(() => { return new OrderAutoReturnBusiness(); });
        public static OrderAutoReturnBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private OrderAutoReturnBusiness() { }
        #endregion 

        public static readonly string ShoppingServiceUrl = ConfigurationManager.AppSettings[nameof(ShoppingServiceUrl)];

        private static ImportDeliveryTaskRepository ImportDeliveryTaskRep => RepositoryContainer.Resolve<ImportDeliveryTaskRepository>();

        private static ExpressCompanyRepository expressCompanyRep => RepositoryContainer.Resolve<ExpressCompanyRepository>();

        private static CouponAutoRefundTaskRepository couponAutoRefundTaskRep => RepositoryContainer.Resolve<CouponAutoRefundTaskRepository>();


        private static JDHKCreateDeliveryTaskRepository jDHKCreateDeliveryTaskRep => RepositoryContainer.Resolve<JDHKCreateDeliveryTaskRepository>();

        /// <summary>
        /// 海库清关任务表 仓储
        /// </summary>
        private JDHKCustomDeclareTaskRepository jdhkCustomDeclareTaskRep => RepositoryContainer.Resolve<JDHKCustomDeclareTaskRepository>();


        /// <summary>
        /// 交易分账表 仓储
        /// </summary>
        private TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();


        private JDHKFundOverseaTaskRepository jDHKFundOverseaTaskRep => RepositoryContainer.Resolve<JDHKFundOverseaTaskRepository>();

        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        private ConsumeTaskRepository consumeTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ConsumeTaskRepository>();

        ShopShowConfigRepository shopShowConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShopShowConfigRepository>();

        public void Flush(long mallId, long shopId, long uid, long orderId, long orderDetailId)
        {

            //Order entity = null;
            //using (UnitOfWork work=new UnitOfWork())
            //{
            //    entity = work.OrderRep.Get(x=>x.ID==orderId);
            //    if (entity == null) return;
            //    entity.OrderStatus = Enum.OrderStatus.Payed;
            //    entity.OrderPayStatus = Enum.OrderPayStatus.Payed;
            //    entity.PayTime = Convert.ToDateTime("2021-06-02 10:00:53");
            //    entity.PayType = Mallcoo.Lib.Enum.PayType.Cash;
            //    entity.UpdateTime = DateTime.Now;
            //    entity.Updator = "系统";
            //    entity.UpdatorID = 0;
            //    entity= work.OrderRep.Update(entity);
            //    work.Save();
            //}

            ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(ShoppingServiceUrl));
            var request = new AutoRefundRequest()
            {
                Timestamp = DateTime.UtcNow.ToString(),
                MallID = mallId,
                OrderID = orderId,
                OrderDetailID = orderDetailId,
                ShopID = shopId,
                UID = uid,
                UName = "开普勒下单失败,系统自动退款",
                ReturnReason = "开普勒下单失败,系统自动退款",
                ReturnNote = "",
                BackQuantity = 1,
                IsForce = true
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
            var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
            if (result.Code != 1)
            {
                Console.WriteLine($"执行错误OrderID：{orderId},error:{result.Message}");
            }
        }


        public void FlushOrderStatus(List<long> orderIds, OrderStatus orderStatus)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateOrderStatus(orderIds, orderStatus);
            }
        }

        public void OrderSendBatch(int count)
        {
            ImportDeliveryTaskRep.UpdateMany(x => x.Creator == "mc_nxd610344" && x.DeliveryStatus == DeliveryStatus.Fail && x.Message == "发货成功", x => x.Set(t => t.DeliveryStatus, DeliveryStatus.Success));
            var tasks = ImportDeliveryTaskRep.GetList(x => x.DeliveryStatus == DeliveryStatus.InProgress, sortExp: x => x.CreateTime, sortType: SortType.Ascending, limit: count);
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    var order = work.OrderRep.Get(x => x.OrderNo == task.OrderNo);
                    var expressCompany = expressCompanyRep.Get(x => x.CompanyName == task.ExpressCompany);
                    if (expressCompany == null)
                    {
                        ImportDeliveryTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.DeliveryStatus, DeliveryStatus.Fail)
                    .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Message, "快递公司有有误"));
                    }
                    var resut = OrderBusiness.GetInstance.Send(new BusinessModel.OrderUpdate
                    {
                        OrderID = order.ID,
                        OrderSend = new List<BusinessModel.OrderSend> {
                        new BusinessModel.OrderSend{
                        ExpressCompanyID=expressCompany.ID,
                        ExpressNo=task.ExpressNum
                        }
                        }
                    }, new Mc.MPUserIdentity.ContractModel.CMSUserSModel { Name = "批量发货" });

                    if (resut.Code != BusinessModel.CodeEnum.Success)
                    {
                        ImportDeliveryTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.DeliveryStatus, DeliveryStatus.Fail)
                        .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Message, resut.Message));
                    }
                    else
                    {
                        ImportDeliveryTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.DeliveryStatus, DeliveryStatus.Success)
                          .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Message, "发货成功"));
                    }
                }
            }

        }

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="id"></param>
        public void UpdCouponAutoRefundTask(long id)
        {
            couponAutoRefundTaskRep.UpdateOne(x => x.ID == id && !x.IsSuccess && x.ExcuteCount == 2, x => x.Set(t => t.ExcuteCount, 0));
        }

        /// <summary>
        /// 批量更新任务
        /// </summary>
        /// <param name="page"></param>
        /// <param name="size"></param>
        public void UpdCouponAutoRefundTasks(int page, int size)
        {
            var list = couponAutoRefundTaskRep.GetList(x => !x.IsSuccess && x.ExcuteCount == 2 && x.FailMessage == "无全部过期的可退数据"
            , sortExp: x => x.ID, sortType: SortType.Descending, skip: (page - 1) * size, limit: size);
            if (list.Count == 0) { return; }
            var ids = list.Select(x => x.ID).ToList();
            couponAutoRefundTaskRep.UpdateMany(x => ids.Contains(x.ID) && !x.IsSuccess && x.ExcuteCount == 2, x => x.Set(t => t.ExcuteCount, 0));
        }

        /// <summary>
        /// 取消海库订单
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<Result> CancelHKOrder(string orderNo)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.OrderNo == orderNo);
                var orderDeatil = work.OrderDetailRep.Get(x => x.OrderID == order.ID);
                var product = work.ProductRep.Get(x => x.ID == orderDeatil.ProductID);

                return await ReturnOrderBusiness.GetInstance.CancelHKOrder(order, product, "信息错误");
            }
        }

        /// <summary>
        /// 更新海库下单任务
        /// </summary>
        /// <param name="orderId"></param>
        public void UpdateTask(long orderId)
        {
            jDHKCreateDeliveryTaskRep.UpdateOne(x => x.OrderID == orderId, x => x.Set(t => t.HandlingStatus, 1)
            .Set(t => t.ExecuteTime, DateTime.Now.AddSeconds(30)).Set(t => t.CreateTime, DateTime.Now));
        }

        /// <summary>
        /// 创建发货单任务
        /// </summary>
        /// <returns></returns>
        public async Task<string> CreateDeliveryOrder(long orderId)
        {
            #region 获取待处理任务
            JDHKCreateDeliveryTask task = jDHKCreateDeliveryTaskRep.Get(x => x.OrderID == orderId);
            if (task == null)
            {
                return "未获取到待处理任务";
            }
            #endregion

            #region 获取对应订单及商品相关数据
            OrderTrade orderTrade = null;
            Order order = null;
            OrderDetail orderDetail = null;
            TradeRebate tradeRebate = null;
            Product product = null;
            ProductChannel channel = null;
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == task.OrderID);
                if (order != null)
                {
                    orderTrade = work.orderTradeRep.Get(x => x.ID == order.OrderTradeID);
                }
                orderDetailList = work.OrderDetailRep.GetList(x => x.OrderID == task.OrderID).ToList();
                orderDetailList = orderDetailList.Where(x => x.Quantity - x.BackQuantity > 0).ToList();
                if (orderDetailList != null && orderDetailList.Count > 0)
                {
                    orderDetail = orderDetailList.First();
                }

                if (orderDetail != null)
                {
                    product = work.ProductRep.Get(x => x.ID == orderDetail.ProductID);
                }

                if (product != null)
                {
                    channel = work.ProductChannelRep.Get(x => x.ID == product.ChannelID);
                }
            }
            tradeRebate = tradeRebateRep.Get(x => x.OrderTradeID == order.OrderTradeID);
            #endregion

            //调用海库创建发货单接口
            return await CallHKCreate(task, tradeRebate, orderTrade, order, orderDetailList, product, channel);
        }

        /// 调用海库创建发货单能力
        /// </summary>
        /// <param name="task"></param>
        /// <param name="orderTrade"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="product"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private async Task<string> CallHKCreate(JDHKCreateDeliveryTask task, TradeRebate tradeRebate, OrderTrade orderTrade, Order order, List<OrderDetail> orderDetailList
            , Product product, ProductChannel channel)
        {

            //获取接口请求入参
            HKECMOrderCreateRequest request = GetRequest(tradeRebate, orderTrade, order, orderDetailList, product, channel);
            HKECMOrderCreateResponse response = await HKECMOrderCreateService.GetInstance.Execute(request, order.MallID, order.ID + "");
            //成功
            if (response.IsSuccess)
            {
                return "成功";
            }

            return $"失败：【{response.ErrorCode}】{response.ErrorMsg}";
        }

        /// <summary>
        /// 海库时间格式
        /// </summary>
        private const string ORDER_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// 海库出货单类型
        /// </summary>
        private const string ORDER_TYPE = "JYCK";
        private const string HK_ShopNick = "80";
        /// <summary>
        /// 海库证件类型
        /// </summary>
        private const int ORDER_BUYER_ID_TYPE = 1;

        /// <summary>
        /// 获取接口请求入参
        /// </summary>
        /// <param name="tradeRebate"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="product"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private HKECMOrderCreateRequest GetRequest(TradeRebate tradeRebate, OrderTrade orderTrade, Order order, List<OrderDetail> orderDetailList, Product product, ProductChannel channel)
        {
            HKECMOrderCreateRequest request = new HKECMOrderCreateRequest()
            {
                OrderLines = new List<ThirdParty.Service.Impl.HKECM.Request.OrderLine>()
            };

            decimal discountAmount = 0;
            decimal productAmount = 0;
            int index = 1;
            foreach (var orderDetail in orderDetailList)
            {
                if (orderDetail.Quantity - orderDetail.BackQuantity <= 0) { continue; }
                decimal unitPrice = Math.Ceiling(Convert.ToDecimal(orderDetail.SubTotalPrice2) * 100 / (orderDetail.Quantity - orderDetail.BackQuantity)) / 100;
                var _productAmount = (unitPrice * (orderDetail.Quantity - orderDetail.BackQuantity));
                productAmount += _productAmount;
                discountAmount += (_productAmount - Convert.ToDecimal(orderDetail.SubTotalPrice2));
                #region 添加订单信息
                request.OrderLines.Add(new ThirdParty.Service.Impl.HKECM.Request.OrderLine()
                {
                    OrderLineNo = index.ToString(),
                    //SourceOrderCode  这个节点你都不要传吧，如果你传了就会被当成是申报单号处理  
                    //SourceOrderCode = tradeRebate.PayOrderId,
                    ItemCode = orderDetail.ProductCode,
                    PlanQty = (orderDetail.Quantity - orderDetail.BackQuantity),
                    ActualPrice = (double)unitPrice
                });
                index++;
            }

            #endregion

            #region 添加物流信息
            request.DeliveryOrder = new ThirdParty.Service.Impl.HKECM.Request.DeliveryOrder()
            {
                ShopNick = HK_ShopNick, //融创，在海库中固定配置值
                DeliveryOrderCode = order.OrderNo,
                PreDeliveryOrderCode = tradeRebate.PayOrderId,
                OrderType = ORDER_TYPE,
                WarehouseCode = product.WarehouseCode,
                SourcePlatformCode = channel.PlatformCustomsRecordNo,
                SourcePlatformName = channel.PlatformCustomsRecordName,
                CreateTime = DateTime.Now.ToString(ORDER_TIME_FORMAT),
                PayTime = order.PayTime.Value.ToString(ORDER_TIME_FORMAT),
                PayNo = tradeRebate.TransactionId,
                TotalAmount = (double)productAmount,
                ItemAmount = (double)productAmount,
                DiscountAmount = (double)discountAmount,
                Freight = 0,
                BuyerName = order.IdentityName,
                BuyerIdNumber = order.IdentityNo,
                BuyerIdType = ORDER_BUYER_ID_TYPE + "",
                BuyerTel = "",
                OrderTaxAmount = 0,
                PayCompanyCode = "ZF14120401"
            };
            //收货人
            request.DeliveryOrder.ReceiverInfo = new ReceiverInfo()
            {
                Name = order.Receiver,
                Mobile = order.Mobile.Trim(' '),
                Province = order.Province,
                City = order.City,
                Area = order.District,
                Town = order.Town,
                DetailAddress = order.ReceiveAddress
            };
            #endregion

            return request;
        }

        public void UpdateShareTask(long mallId, long orderId, string shareAccount)
        {

            var task = generalBrokerageShareTaskRep.Get(x => x.MallID == mallId && x.OrderID == orderId && !x.IsSuccess);
            foreach (var item in task.ShareTeamList)
            {
                if (item.ShareType != 2) { continue; }
                item.ShareAccount = shareAccount;
            }
            generalBrokerageShareTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ShareTeamList, task.ShareTeamList).Set(t => t.ExcuteCount, 0).Set(t => t.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 海库资金出境任务更新
        /// </summary>
        public void UpdateHKFundOverseaTask()
        {
            jDHKFundOverseaTaskRep.UpdateMany(x => x.MallID > 0, x => x.Set(t => t.Count, 0).Set(t => t.CreateTime, DateTime.Now).Set(t => t.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        CouponOrderDetailRepository cODetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();


        /// <summary>
        /// 订单券作废
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public string CancelCoupon(long mallId, long orderId)
        {
            cODetailRep.UpdateMany(x => x.OrderID == orderId, x => x.Set(t => t.CODetailStatus, CODetailStatus.Freezed));
            var couponOrderDetails = cODetailRep.GetList(x => x.OrderID == orderId);
            var toCancelBusIds = couponOrderDetails.Select(x => x.BusinessID).Distinct().ToList();
            var str = "";
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.MallID == mallId && x.ID == orderId);
                foreach (var busId in toCancelBusIds)
                {
                    var request = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
                    {
                        IsAllSuccess = false,//一定不能要求全部成功,能作废多少算多少的原则
                        MallID = order.MallID,
                        UID = order.UID,
                        BussinessID = busId,
                        ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                        ChangePeopleID = order.UID,
                        ChangePeople = string.IsNullOrEmpty(order.UserName) ? "电商作废" : order.UserName,
                        ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform((int)order.DataSource)
                    };

                    var cancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessIDSync(request);
                    str += $"{cancelRes.Code}--{cancelRes.Message}";
                }
            }
            return str;

        }


        /// <summary>
        /// 更新订单明细的 商场抽佣比例
        /// </summary>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public string UpdateOrderDetailExpand(int page, int size)
        {

            var taskList = generalBrokerageShareTaskRep.GetList(x => x.MallID != 10000, sortExp: x => x.CreateTime, sortType: SortType.Ascending, skip: (page - 1) * size, limit: size);
            string s = $"第{page}页，共需要执行{taskList.Count}条任务;";
            var orderIds = taskList.Select(x => x.OrderID).ToList();
            var orderDetailExpands = orderDetailExpandRep.GetList(x => orderIds.Contains(x.OrderID));
            int count = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                var orders = work.OrderRep.GetList(x => orderIds.Contains(x.ID)).ToList();
                var orderTradeIds = orders.Select(x => x.OrderTradeID).Distinct().ToList();
                var orderList = work.OrderRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID)).ToList();
                var orderDetails = work.OrderDetailRep.GetList(x => orderIds.Contains(x.OrderID)).ToList();
                foreach (var item in taskList)
                {
                    var shareTeam = item.ShareTeamList.FirstOrDefault(x => x.ShareType == 2);
                    if (shareTeam == null)
                    {
                        continue;
                    }
                    var order = orders.FirstOrDefault(x => x.ID == item.OrderID);
                    if (orderList.Count(x => x.OrderTradeID == order.OrderTradeID) < 2)
                    {
                        continue;
                    }
                    var _orderDetailExpands = orderDetailExpands.Where(x => x.OrderID == item.OrderID).ToList();
                    foreach (var orderDetailExpand in _orderDetailExpands)
                    {
                        orderDetailExpandRep.UpdateOne(x => x.ID == orderDetailExpand.ID, x => x.Set(t => t.MBScale, shareTeam.ShareRate));
                        if (item.ShareStatus == 3 || orderDetailExpand.MBAmount > 0)
                        {
                            var orderDetail = orderDetails.FirstOrDefault(x => x.ID == orderDetailExpand.OrderDetailID);
                            var shareAmount = OrderCalculateHelper.GetShareAmount(orderDetail.SubTotalPrice2, shareTeam.ShareRate);
                            orderDetailExpandRep.UpdateOne(x => x.ID == orderDetailExpand.ID, x => x.Set(t => t.MBAmount, (double)shareAmount));
                        }
                        ++count;
                    }
                }
            }
            s += $"总更新{count}条;";
            return s;
        }

        public string RepairOrderConsume(long mallId, string payOrderID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var orderTrade = work.orderTradeRep.Get(x => x.MallID == mallId && x.PayOrderID == payOrderID);
                if (orderTrade == null)
                {
                    return $"未查询到交易单信息:{payOrderID}";
                }
                var orders = work.OrderRep.GetList(x => x.OrderTradeID == orderTrade.ID).ToList();
                //if (orders.Count > 1)
                //{
                //    return $"该笔交易单有多个订单:{payOrderID}";
                //}

                foreach (var order in orders)
                {
                    if (order.IsAllRefund || order.IsRefunding || order.IsRefund)
                    {
                        return $"该笔交易单存在退单:{payOrderID}";
                    }
                    var shopConfig = shopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                    if (shopConfig == null || !shopConfig.IsConsume)
                    {
                        return $"该商户未开启消费积分:{payOrderID}";
                    }
                    //更新订单消费积分状态
                    work.OrderRep.UpdateOrderIsConsumed(order.ID, false);

                    //创建一条消费积分任务
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = order.ID
                    };
                    consumeTaskRep.Insert(consumeTask);
                }

            }

            return "ok";
        }
    }

}
