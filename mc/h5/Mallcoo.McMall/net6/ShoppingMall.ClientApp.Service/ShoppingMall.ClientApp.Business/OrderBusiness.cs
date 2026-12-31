using Mall.Entity;
using Mc.Mall.Enum;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.Open.Repository;
using ShoppingMall.OpenEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

using MongoRepository = ShoppingMall.Open.Repository.Mongo;
using Mc.UniqueCode.Client;
using System.Text.RegularExpressions;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.General;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.ThirdParty.Service.Impl.TXGIS;
using ShoppingMall.ThirdParty.Service.Model.JD.JDSendCheck;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Entity.Task;
using Mc.Park.DiscountService;
using Newtonsoft.Json;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using ShoppingMall.Enum.SCActivity;
using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.ClientApp.Repository.Mongo.Task;
using Mc.CouponCenter.Enum;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System.Configuration;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Service;
using ShoppingMall.General.Invoice;
using ShoppingMall.General.Respository;
using ShoppingMall.ClientApp.Repository.DTO;
using ShoppingMall.Entity.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO;
using ShoppingMall.Entity.Distribution;
using ShoppingMall.ClientApp.Repository.Mongo.BatchCustom;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.ClientApp.Business.BatchCustom;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.Web.Util.Custom;
using System.Security.Cryptography;
using ShoppingMall.Entity.Store;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Service;
using MongoDB.Driver.Builders;
using ShoppingMall.ClientApp.BusinessModel.Tiktok;
using System.Net;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using Mc.MemberPro.ContractModel.ClientApp.Order;
using Mc.PayCenter.Protocol.Std;
using TransactionOptions = System.Transactions.TransactionOptions;
using MallCoo.Framework.MongoDB;
using System.Data.Entity;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.Business.ProductPromotion;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Repository.Mongo.PointsCash;
using MongoDB.Driver.Linq;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Microsoft.Extensions.Caching.Memory;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;
using Org.BouncyCastle.Tls.Crypto;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using ShoppingMall.ContractModel.Product;
using ShoppingMall.ClientApp.Repository.Mongo.MemberPromotion;
using ShoppingMall.Entity.MemberPromotion;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 订单业务逻辑
    /// </summary>
    public class OrderBusiness
    {
        #region GetInstance

        private static Lazy<OrderBusiness> _instance = new Lazy<OrderBusiness>(() => new OrderBusiness());
        public static OrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private OrderBusiness()
        { }

        private static Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new MemoryCache(new MemoryCacheOptions()));

        #region Repository

        /// <summary>
        /// 订单历史
        /// </summary>
        OrderHistoryRepository OrderHistoryRep
        {
            get { return RepositoryContainer.Resolve<OrderHistoryRepository>(); }
        }

        /// <summary>
        /// 购物车
        /// </summary>
        ShoppingCartRepository ShoppingCartRep
        {
            get { return RepositoryContainer.Resolve<ShoppingCartRepository>(); }
        }

        /// <summary>
        /// 订单交易记录[MongoDB]
        /// </summary>
        OrderRecordedRepository OrderRecordedRep
        {
            get { return RepositoryContainer.Resolve<OrderRecordedRepository>(); }
        }

        /// <summary>
        /// 提货券
        /// </summary>
        DeliveryCouponRepository DeliveryCouponRep
        {
            get { return RepositoryContainer.Resolve<DeliveryCouponRepository>(); }
        }

        /// <summary>
        /// 提货券
        /// </summary>
        static DeliveryCouponRepository DeliveryCouponRepAcknowledged = new DeliveryCouponRepository(MongoDB.Driver.WriteConcern.Acknowledged);

        /// <summary>
        /// 用户收货地址
        /// </summary>
        UserAddressRepository UserAddressRep
        {
            get { return RepositoryContainer.Resolve<UserAddressRepository>(); }
        }

        /// <summary>
        /// 商品第三方接口配置信息
        /// </summary>
        DeductInventoryConfigRepository DeductInventoryConfigRep
        {
            get { return RepositoryContainer.Resolve<DeductInventoryConfigRepository>(); }
        }

        /// <summary>
        /// 重复提交跟踪表
        /// </summary>
        MongoRepository.AutoIncrementedRepository AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<MongoRepository.AutoIncrementedRepository>(); }
        }
        /// <summary>
        /// 订单推入MQ，用于营销
        /// </summary>
        PostSaleToMQTaskRepository PostSaleToMQTaskRep
        {
            get { return RepositoryContainer.Resolve<PostSaleToMQTaskRepository>(); }
        }
        /// <summary>
        /// 商场配置信息
        /// </summary>
        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        /// <summary>
        /// 订单操作日志记录
        /// </summary>
        OrderLogRepository OrderLogRep
        {
            get { return RepositoryContainer.Resolve<OrderLogRepository>(); }
        }

        /// <summary>
        /// 订单库存归还任务（积分商城）
        /// </summary>
        InventoryReturnNewRepository InventoryReturnNewRep
        {
            get { return RepositoryContainer.Resolve<InventoryReturnNewRepository>(); }
        }

        /// <summary>
        /// 订单销售单上传表
        /// </summary>
        PostSalesTaskRepository PostSalesTaskRep
        {
            get { return RepositoryContainer.Resolve<PostSalesTaskRepository>(); }
        }

        /// <summary>
        /// 自动退还积分任务表
        /// </summary>
        BonusReturnTaskRepository BonusReturnTaskRep
        {
            get { return RepositoryContainer.Resolve<BonusReturnTaskRepository>(); }
        }

        /// <summary>
        /// 清关信息
        /// </summary>
        CustomClearanceInfoRepository CustomClearanceInfoRep
        {
            get { return RepositoryContainer.Resolve<CustomClearanceInfoRepository>(); }
        }

        /// <summary>
        /// 京东速配配置信息
        /// </summary>
        JDSendConfigRepository JDSendConfigRep
        {
            get { return RepositoryContainer.Resolve<JDSendConfigRepository>(); }
        }
        /// <summary>
        /// 订单支付完成 发送短信 任务
        /// </summary>
        ShopMessageSendTaskRepository ShopMessageSendTaskRep
        {
            get { return RepositoryContainer.Resolve<ShopMessageSendTaskRepository>(); }
        }

        /// <summary>
        /// redis 仓储
        /// </summary>
        OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();
        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        Repository.Mongo.ShopShowConfigRepository ShopShowConfigRep
        {
            get { return RepositoryContainer.Resolve<Repository.Mongo.ShopShowConfigRepository>(); }
        }

        /// <summary>
        /// 消费积分任务表
        /// </summary>
        ConsumeTaskRepository ConsumeTaskRep
        {
            get { return RepositoryContainer.Resolve<ConsumeTaskRepository>(); }
        }

        /// <summary>
        /// 分账比例配置表
        /// </summary>
        RebateConfigRepository RebateConfigRep
        {
            get { return RepositoryContainer.Resolve<RebateConfigRepository>(); }
        }

        /// <summary>
        /// 交易分账表
        /// </summary>
        TradeRebateRepository TradeRebateRep
        {
            get { return RepositoryContainer.Resolve<TradeRebateRepository>(); }
        }

        /// <summary>
        /// 交易分账明细表
        /// </summary>
        OrderDetailRebateRepository OrderDetailRebateRep
        {
            get { return RepositoryContainer.Resolve<OrderDetailRebateRepository>(); }
        }


        /// <summary>
        /// 用户购买过的商品数量记录仓储
        /// </summary>
        private UserGetProductRecordRepository ugprRep => RepositoryContainer.Resolve<UserGetProductRecordRepository>();

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 优惠规则表
        /// </summary>
        DiscountCouponRepository discountCouponRep => RepositoryContainer.Resolve<DiscountCouponRepository>();

        /// <summary>
        /// 优惠券回滚任务表
        /// </summary>
        CouponRollbackTaskRepository couponRollbackTaskRep => RepositoryContainer.Resolve<CouponRollbackTaskRepository>();


        /// <summary>
        /// 订单商品快照
        /// </summary>
        OrderProductSnapshootRepository snapshootRep => RepositoryContainer.Resolve<OrderProductSnapshootRepository>();

        UserGetProductRecordForPeriodRepository userGetPfpRep => RepositoryContainer.Resolve<UserGetProductRecordForPeriodRepository>();
        /// <summary>
        /// 补差活动仓储
        /// </summary>
        SCActivityRepository scActivityRep => RepositoryContainer.Resolve<SCActivityRepository>();
        GroupJoinRepository gJoinRepo => RepositoryContainer.Resolve<GroupJoinRepository>();

        /// <summary>
        /// 订单自提明细
        /// </summary>
        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        /// <summary>
        /// 商户基础配置
        /// </summary>
        ShopBaseConfigRepository shopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigRepository>();

        /// <summary>
        /// 分销数据创建任务 仓储
        /// </summary>
        DistributionCreateTaskRepository disCreateTaskRepo => RepositoryContainer.Resolve<DistributionCreateTaskRepository>();

        /// <summary>
        /// 订单发券任务
        /// </summary>
        SendCouponTaskRepository sendCouponTaskRepo => RepositoryContainer.Resolve<SendCouponTaskRepository>();

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceRepository invoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceRepository>();

        /// <summary>
        /// 订单相关事件任务
        /// </summary>
        OrderEventTaskRepository orderEventTaskRep => RepositoryContainer.Resolve<OrderEventTaskRepository>();

        /// <summary>
        /// 用户发票信息
        /// </summary>
        UserInvoiceRepository userInvoiceRep
        {
            get { return RepositoryContainer.Resolve<UserInvoiceRepository>(); }
        }
        /// <summary>
        /// 订单未支付15分钟 超时自动取消任务
        /// </summary>
        UnPayOrderCancelTaskRepository unPayOrderCancelTaskRep => RepositoryContainer.Resolve<UnPayOrderCancelTaskRepository>();

        /// <summary>
        /// 订单详情拓展表
        /// </summary>
        OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        MsgAuthApplyRecordRepository msgAuthApplyRecordRep => RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        OrderSkuMappingRepository orderSkuMappingRep => RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        ProductExpandRepository expandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();
        InvoiceTaskRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskRepository>();

        /// <summary>
        /// 定制订单仓储
        /// </summary>
        private CustomOrderRepository CustomOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();

        private static DrpReturnStockTaskRepository drpReturnStockTaskRep => RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();


        /// <summary>
        /// 状态变更任务
        /// </summary>
        DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();
        private WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();

        /// <summary>
        /// 京东海库创建发货单任务表 仓储
        /// </summary>
        private JDHKCreateDeliveryTaskRepository jdhkCreateDeliveryTaskRep => RepositoryContainer.Resolve<JDHKCreateDeliveryTaskRepository>();
        /// <summary>
        /// 分销客户表仓储
        /// </summary>
        private DistributionCustomerRepository distributionCustomerRep => RepositoryContainer.Resolve<DistributionCustomerRepository>();

        /// <summary>
        /// 分销员表仓储
        /// </summary>
        private DistributerRepository distributerRep => RepositoryContainer.Resolve<DistributerRepository>();


        private static OrderTradeInvoiceCommonRepository orderTradeInvoiceCommonRep => RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();

        BCOrderInvoiceTaskRepository bCOrderInvoiceTaskRep => RepositoryContainer.Resolve<BCOrderInvoiceTaskRepository>();

        /// <summary>
        /// 平台佣金配置表 仓储
        /// </summary>
        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        /// <summary>
        /// 交易单拓展表 仓储
        /// </summary>
        private OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        /// <summary>
        /// 订单用户选择 预约相关数据记录
        /// </summary>
        private OrderPrePickUpRecordRepository orderPrePickUpRecordRep => RepositoryContainer.Resolve<OrderPrePickUpRecordRepository>();


        /// <summary>
        /// 订单生成事件
        /// </summary>
        private OrderCreateEventTaskRepository orderCreateEventTaskRep => RepositoryContainer.Resolve<OrderCreateEventTaskRepository>();

        /// <summary>
        /// 满减活动
        /// </summary>
        private MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        /// <summary>
        /// 满减预算
        /// </summary>
        private MoneyOffBudgetRepository moneyOffBudgetRep => RepositoryContainer.Resolve<MoneyOffBudgetRepository>();

        /// <summary>
        /// 满减预算扣减记录
        /// </summary>
        private MoneyOffBudgetRecordRepository moneyOffBudgetRecordRep => RepositoryContainer.Resolve<MoneyOffBudgetRecordRepository>();

        /// <summary>
        /// 满减预算退还任务
        /// </summary>
        private MoneyOffBudgetReturnTaskRepository moneyOffBudgetReturnRep => RepositoryContainer.Resolve<MoneyOffBudgetReturnTaskRepository>();


        private JDPOPHKImportRecordRepository jDPOPHKImportRecordRep => RepositoryContainer.Resolve<JDPOPHKImportRecordRepository>();

        private ShoppingMall.General.GeneralRepository.FuluAccountConfigRepository fuluAccountConfigRep => RepositoryContainer.Resolve<ShoppingMall.General.GeneralRepository.FuluAccountConfigRepository>();

        private PointsCashBudgetReturnTaskRepository pointsCashBudgetReturnTaskRep => RepositoryContainer.Resolve<PointsCashBudgetReturnTaskRepository>();


        private ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        private MemberBudgetReturnTaskRepository memberBudgetReturnTaskRep => RepositoryContainer.Resolve<MemberBudgetReturnTaskRepository>();
        #endregion

        #region 订单 Order
        #region 订单列表 GetList
        /// <summary>
        /// 订单列表（订单列表页面专用查询）
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="orderType">查询状态：(0:全部，1：待付款，2：待发货，3：待收货，4：已收货, 5：待评价，6：退款，7：已完成)</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<Order> GetList(long uid, long mid, int orderType, int pi = 0, int ps = 10, DeliveryChannelType platform = 0)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                IQueryable<Order> orderList = null;
                //生成成功的订单
                OrderProcessState orderProcessState = OrderProcessState.Processed | OrderProcessState.Succes;

                //退款申请中或退款成功的订单
                var returnOrders = work.ReturnOrderRep.GetList(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && (x.ReturnOrderStatus != ReturnOrderStatus.Reject && x.ReturnOrderStatus != ReturnOrderStatus.Canceled && x.ReturnOrderStatus != ReturnOrderStatus.ReturnFail), readPreference: EntityFramework.Repository.ReadPreference.Secondary);

                List<long> orderIDs = returnOrders.Select(x => x.OrderID).Distinct().ToList();

                switch (orderType)
                {
                    case 1://待付款（未支付）
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && x.OrderStatus == OrderStatus.Unpay, pi, ps);
                        break;
                    case 2://待发货（已支付或已受理）且配送方式为物流
                        //!x.IsRefunding：false（不显示退款中的订单）
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && ((x.OrderStatus == OrderStatus.Payed || x.OrderStatus == OrderStatus.Accepted) && x.DeliverType == DeliverType.Logistics) && !x.IsRefunding, pi, ps);
                        break;
                    case 3://待收货
                        //!x.IsRefunding：false（不显示退款中的订单）
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && (x.OrderStatus == OrderStatus.Send || ((x.OrderStatus == OrderStatus.Payed || x.OrderStatus == OrderStatus.Accepted) && x.DeliverType == DeliverType.StorePickup)) && !x.IsRefunding, pi, ps);
                        break;
                    case 4://已收货
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && x.OrderStatus == OrderStatus.Accomplished && !x.IsAllRefund, pi, ps);
                        break;
                    case 5://待评价 
                        //且不能是正在进行退款申请和退款成功的订单
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && x.OrderStatus == OrderStatus.Accomplished && !x.IsComment && !x.IsRefunding && !x.IsAllRefund, pi, ps);
                        break;
                    case 6://退款
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && ((x.OrderStatus == OrderStatus.Accomplished || x.OrderStatus == OrderStatus.Payed) && orderIDs.Contains(x.ID)), pi, ps);
                        break;
                    case 7://已完成
                        //交易成功和交易关闭的订单（不包括退款中和退款成功的订单）
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && (x.OrderStatus == OrderStatus.Accomplished || x.OrderStatus == OrderStatus.AuditClose || x.OrderStatus == OrderStatus.SystemClose)
                            && !orderIDs.Contains(x.ID), pi, ps);
                        break;
                    case 0://全部
                    default://全部
                        orderList = work.OrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState, pi, ps);
                        break;
                }
                if (platform == DeliveryChannelType.TiktokApplet)
                {
                    orderList = orderList.Where(x => x.DataSource == DataSource.TiktokApplet);
                }
                else
                {
                    orderList = orderList.Where(x => x.DataSource != DataSource.TiktokApplet);
                }
                return orderList.ToList();
            }
        }

        /// <summary>
        /// 获取对应的未支付的订单及其对应信息（订单交易表、订单表、订单详细表）
        /// </summary>
        /// <param name="orderTradeIds"></param>
        /// <returns></returns>
        public OrderJoinBModel GetListByUnpay(IEnumerable<long> orderTradeIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                OrderJoinBModel orderBModel = new OrderJoinBModel();
                orderBModel.OrderTradeList = new List<OrderTrade>();
                orderBModel.OrderList = new List<Order>();
                orderBModel.OrderDetailList = new List<OrderDetail>();
                if (orderTradeIds != null && orderTradeIds.Count() > 0)
                {
                    //订单交易表集合
                    var orderTradeList = work.OrderTradeRep.GetList(x => orderTradeIds.Contains(x.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary);
                    //订单表集合
                    var orderList = work.OrderRep.GetList(x => x.Status == Status.Normal && orderTradeIds.Contains(x.OrderTradeID), readPreference: EntityFramework.Repository.ReadPreference.Secondary);
                    //订单详细表集合
                    var orderDetailList = work.OrderDetailRep.GetList(x => x.Status == Status.Normal && orderTradeIds.Contains(x.OrderTradeID), readPreference: EntityFramework.Repository.ReadPreference.Secondary);
                    var query = from a in orderTradeList
                                join b in orderList
                                on a.ID equals b.OrderTradeID
                                join c in orderDetailList
                                on b.ID equals c.OrderID
                                select new
                                {
                                    OrderTrade = a,
                                    Order = b,
                                    OrderDetail = c
                                };
                    var queryList = query.ToList();
                    foreach (var item in queryList)
                    {
                        //防止重复

                        if (orderBModel.OrderTradeList.Where(x => x.ID == item.OrderTrade.ID).FirstOrDefault() == null)
                        {
                            orderBModel.OrderTradeList.Add(item.OrderTrade);
                        }
                        if (orderBModel.OrderList.Where(x => x.ID == item.Order.ID).FirstOrDefault() == null)
                        {
                            orderBModel.OrderList.Add(item.Order);
                        }
                        orderBModel.OrderDetailList.Add(item.OrderDetail);
                    }
                }
                return orderBModel;
            }
        }

        #endregion

        #region 根据orderid获取订单
        /// <summary>
        /// 根据orderid获取订单
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<Order> GetListByOrderId(long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetList(x => x.ID == orderId).ToList();
            }
        }
        #endregion

        #region 根据交易订单ID（tradeId）获取订单详情
        /// <summary>
        /// 根据交易订单ID（tradeId）获取订单详情
        /// </summary>
        /// <param name="tradeId"></param>
        /// <returns></returns>
        public Order GetByTradeId(long tradeId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.Get(x => x.OrderTradeID == tradeId);
            }
        }
        #endregion

        #region 订单(order)详情
        /// <summary>
        /// 订单(order)详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Order Get(long id)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.Get(id);
            }
        }

        #endregion
        #endregion

        #region 订单详情 OrderDetail
        #region 根据订单交易Id集合获取对应的订单详细集合
        /// <summary>
        /// 根据订单交易Id集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderTradeIds"></param>
        /// <returns></returns>
        public List<OrderDetail> GetListOrderDetailByOrderTradeIds(IEnumerable<long> orderTradeIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetListOrderDetailByOrderTradeIds(orderTradeIds).ToList();
            }
        }
        #endregion

        #region 根据订单ID获取该订单下的订单详情
        /// <summary>
        /// 根据订单ID获取该订单下的订单详情列表
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public List<OrderDetail> GetDetailList(long oid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetList(oid).ToList();
            }
        }
        #endregion

        #region 获取订单明细

        public OrderDetail GetDetailByID(long orderDetailId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.Get(orderDetailId);
            }
        }
        #endregion

        #region 订单详细
        public List<OrderDetail> GetDetailListByOrderId(long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetList(x => x.OrderID == orderId && x.OrderMode == OrderMode.Order).ToList();
            }
        }

        /// <summary>
        /// 根据Ids集合获取对应的订单详细实体集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<OrderDetail> GetListByIds(IList<long> ids)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetListByIds(ids).ToList();
            }
        }

        /// <summary>
        /// 根据主订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds">主订单id集合</param>
        /// <returns></returns>
        public List<OrderDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetListByOrderIds(orderIds).ToList();
            }
        }

        /// <summary>
        /// 根据主退款订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<OrderDetail> GetListByReturnOrderIds(IEnumerable<long> returnOrderDetailIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetListByRetrunOrderIds(returnOrderDetailIds).ToList();
            }
        }
        #endregion
        #endregion

        #region 订单交易
        #region 订单交易列表
        /// <summary>
        /// 订单交易列表
        /// </summary>
        /// <param name="tid"></param>
        /// <returns></returns>
        public List<OrderTrade> GetTradeList(long tid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                List<OrderTrade> list = work.OrderTradeRep.GetList(tid).ToList();

                return list;
            }
        }
        #endregion

        #region 订单交易详情
        public OrderTrade GetOrderTradeDetail(long id)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderTradeRep.Get(x => x.ID == id && x.Status == Status.Normal);
                //var query = from a in work.context.Orders
                //            join b in work.context.OrderTrades
                //            on a.OrderTradeID equals b.ID
                //            where b.ID == id
                //            select new OrderTradeBModel
                //            {
                //                UID = b.UID,
                //                OrderTradeNo=b.OrderTradeNo,
                //                PayPrice = b.PayPrice,
                //                CreateTime = b.CreateTime,
                //                PayType = b.PayType,
                //                OrderPayStatus = b.OrderPayStatus
                //            };

                //return query.First();

            }
        }

        public OrderTrade GetOrderTradeByOrderTradeNo(string orderTradeNo)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderTradeRep.Get(x => x.OrderTradeNo == orderTradeNo);
            }
        }


        /// 根据交易单no获取对应订单
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <returns></returns>
        public List<Order> GetOrdersByOrderTradeNo(string orderTradeNo)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetList(x => x.OrderTradeNo == orderTradeNo).ToList();
            }
        }

        #endregion

        #region 修改订单交易支付类型
        public int UpdateTradePayType(long id, PayType payType)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                int query = work.OrderTradeRep.UpdatePayType(id, payType);
                return query;
            }
        }
        #endregion

        #region 订单支付

        /// <summary>
        /// 积分支付完成
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="payPoint"></param>
        /// <param name="payStatus"></param>
        /// <param name="payDateTime"></param>
        /// <returns></returns>
        public int MemberPayOrderTrade(long mallID, long orderTradeID, string orderTradeNo, decimal payPoint, OrderPayStatus payStatus, DateTime payDateTime)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                int query = work.OrderTradeRep.MemberPayOrderTrade(orderTradeNo, payStatus, payDateTime);
                #region 将支付成功的交易流水保存下来
                //if (query == 1 && payStatus == OrderPayStatus.Payed)
                //积分支付不要判断支付状态，能进来肯定是支付成功的
                if (query == 1)
                {
                    OrderTradeDetail tradeDetail = new OrderTradeDetail()
                    {
                        MallID = mallID,
                        PayType = PayType.NoSelect,
                        MemberPay = true,
                        TradePipelineType = TradePipelineType.Pay,
                        OrderTradeID = orderTradeID,
                        OrderTradeNo = orderTradeNo,
                        UpdateTime = payDateTime,
                        TotalPoints = payPoint
                    };
                    work.OrderTradeDetailRep.Add(tradeDetail);
                }
                #endregion

                work.Save();

                return query;
            }
        }
        #endregion

        #region 根据订单交易ids获取订单交易集合
        /// <summary>
        /// 根据订单交易ids获取订单交易集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<OrderTrade> GetListOrderTradeByIds(IEnumerable<long> ids)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderTradeRep.GetListOrderTradeByIds(ids).ToList();
            }
        }
        #endregion
        #endregion

        #region 订单确认及提交
        #region 订单确认
        /// <summary>
        /// 订单确认
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="shoppingCartIdsStr"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <param name="addrId"></param>
        /// <param name="backupfield1">备用字段1</param>
        /// <returns></returns>
        /// <returns></returns>
        public Result<List<OrderConfirmProductBModel>, UserAddress, Dictionary<string, List<OrderConfirmDeliverBModel>>, OrderConfirmJudgeBModel, OrderConfirmTaxInfoBModel> GetProduceListForOrderConfirm(
            long uid, long mid, string shoppingCartIdsStr, long? productId, string propertyValueIds, int? quantity, long? addrId = null, string backupfield1 = null, string backupfield2 = null
            , string distributerNo = null, long daid = 0)
        {
            var result = new Result<List<OrderConfirmProductBModel>, UserAddress, Dictionary<string, List<OrderConfirmDeliverBModel>>, OrderConfirmJudgeBModel, OrderConfirmTaxInfoBModel>();
            List<OrderConfirmProductBModel> productList = null;
            SortedDictionary<string, ChooseItemBModel> itemModelSortDict;

            #region 订单信息来源，1：购物车过来，2：商品详情页过来
            int source = 2; //商品详情页过来
            //购物车过来
            if (!string.IsNullOrWhiteSpace(shoppingCartIdsStr))
            {
                source = 1;
            }
            #endregion

            #region 验证订单确认来源（商品详情、购物车）及相关数据处理
            var busResult = OrderBusiness.GetInstance.GetProductWithSpec(mid, uid, shoppingCartIdsStr, productId, propertyValueIds, quantity, backupfield1, backupfield2, source, distributerNo, daid);
            if (busResult.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = busResult.Message;
                return result;
            }

            itemModelSortDict = busResult.Data;
            if (itemModelSortDict.Count == 0)
            {
                result.Code = CodeEnum.ItemNotExist;
                result.Message = "所选购商品不存在";
                return result;
            }
            #endregion
            //验证起售限制与商品限购
            List<QtyLimitBModel> qtyLimitList = new List<QtyLimitBModel>();
            foreach (var chooseProduct in itemModelSortDict.Values)
            {
                qtyLimitList.Add(new QtyLimitBModel() { ProductID = chooseProduct.ProductID, Quantity = chooseProduct.BuyQuantity });
            }

            Result checkResult = CheckLimit(mid, uid, itemModelSortDict.Select(x => new Tuple<long, int>(x.Value.ProductID, x.Value.BuyQuantity)).ToList(), qtyLimitList);
            if (checkResult.Code != CodeEnum.Success)
            {
                result.Code = checkResult.Code;
                result.Message = checkResult.Message;
                return result;
            }

            List<long> productIDs = itemModelSortDict.Select(x => x.Value.ProductID).ToList();

            List<string> propertyValueIdss = itemModelSortDict.Select(x => x.Value.PropertyValueIds).ToList();

            #region 商品项目（在此处没有管商品运费）
            productList = ProductBusiness.GetInstance.GetListByProductIDs(mid, productIDs, propertyValueIdss);
            if (productList == null)
            {
                result.Code = CodeEnum.ItemNotExist;
                result.Message = "商品已经删除或下架,获取商品信息失败";
                return result;
            }
            #endregion


            //校验店铺是否打烊
            Result checkShopClose = CheckShopClose(mid, productList.Select(x => x.Product.ShopID).ToList());
            if (checkShopClose.Code != CodeEnum.Success)
            {
                result.Code = checkShopClose.Code;
                result.Message = checkShopClose.Message;
                return result;
            }
            var otherMallProducts = productList.Where(x => x.Product.MallID > 0 && x.Product.MallID != mid).ToList();
            if (otherMallProducts.Count > 0)
            {
                checkShopClose = CheckShopClose(otherMallProducts.Select(x => x.Product.MallID).ToList(), otherMallProducts.Select(x => x.Product.ShopID).ToList());
                if (checkShopClose.Code != CodeEnum.Success)
                {
                    result.Code = checkShopClose.Code;
                    result.Message = checkShopClose.Message;
                    return result;
                }
            }

            //走购物车需验证，跨境商品不能与其他商品合并支付
            if (productList.Count > 0)
            {
                var products = productList.Select(x => x.Product).ToList();
                Result res = CheckCrossBorderProduct(productList.Select(x => x.Product).ToList());
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
                if (products.Exists(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut) && products.Exists(x => x.ProductPrepaidType != ProductPrepaidType.TakeOut))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "餐饮商品不能与其他商品同时下单";
                    return result;
                }
                if (productList.Exists(x => x.Product.ProductSource3TP == ProductSource3TP.ChengQuan) && products.Exists(x => x.ProductSource3TP != ProductSource3TP.ChengQuan))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "充值商品不能与其他商品同时下单";
                    return result;
                }
            }

            #region 判断商品所在的商户是否被禁用
            //获取禁用商户列表
            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopId(mid, productList.Select(x => x.Product.ShopID).ToList());
            if (bannedShopIds.Count > 0)
            {
                result.Code = CodeEnum.ItemNotExist;
                result.Message = "商品已经删除或下架,获取商品信息失败";
                return result;
            }
            #endregion


            #region 是否所有商品都只支持基本判断（比如：所有商品只支持自提、有商品需要填写清关信息）
            //Ture:所有商品只支持自提
            bool isAllJustStorePickup = true;
            //是否需要填写清关信息
            bool hasCustomClear = false;
            foreach (var p in productList)
            {
                if (p.Product == null)
                {
                    result.Code = CodeEnum.ItemNotExist;
                    result.Message = "您选择的商品中有还未上架或已下架的商品，请确认后重试";
                    return result;
                }
                //是否所有商品都只支持自提
                if ((p.Product.DeliverType & DeliverType.Logistics) == DeliverType.Logistics)
                {
                    isAllJustStorePickup = false;
                }
                //是否需要填写清关信息
                if (p.Product.HasCustomClear)
                {
                    hasCustomClear = true;
                }
            }
            #endregion

            //勋章专享验证
            Result CheckMedalResult = CheckProductMedal(mid, uid, productList.Select(x => x.Product.ShopID).ToList(), propertyValueIdss);
            if (CheckMedalResult.Code != CodeEnum.Success)
            {
                result.Code = CheckMedalResult.Code;
                result.Message = CheckMedalResult.Message;
                return result;
            }

            //获取默认的用户收货地址
            result.Data2 = GetUserAddressByDefault(isAllJustStorePickup, addrId, uid);

            //商品规格
            var specList = ProductBusiness.GetInstance.GetListByPropertyValueIds(propertyValueIdss, productIDs);
            var specDict = specList.ToDictionary(x => string.Format("{0}_{1}", x.ProductID, x.PropertyValueIds));

            List<long> productSpecIDs = specList.Select(x => x.ID).ToList();
            var specExpensesListOnPcl = ProductBusiness.GetInstance.GetListWhenPCL(productSpecIDs);

            #region 京东江湖商品的库存校验

            if (specList.Any(x => x.ProductSource3TP == ProductSource3TP.JD))
            {
                var jdSpecs = specList.Where(x => x.ProductSource3TP == ProductSource3TP.JD).ToList();

                List<JDProductCheckBModel> jdProductCheckList = ModelConverter.ConvertObject<List<ProductSpec>, List<JDProductCheckBModel>>(jdSpecs);

                foreach (var spec in jdProductCheckList)
                {
                    var itemModelSort = itemModelSortDict.FirstOrDefault(x => x.Value.PropertyValueIds == spec.PropertyValueIds).Value;
                    spec.Quantity = itemModelSort.BuyQuantity;
                }

                var checkJDStockRes = JDProductSpecCheck(jdProductCheckList, result.Data2);

                if (checkJDStockRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDStockRes.Code;
                    result.Message = checkJDStockRes.Message;
                    return result;
                }
            }

            #endregion

            #region 京东开普勒/京东全球购 商品的库存校验

            if (specList.Any(x => x.ProductSource3TP == ProductSource3TP.JDCPT || x.ProductSource3TP == ProductSource3TP.JDWorldwide))
            {
                var jdCPTSpecs = specList.Where(x => x.ProductSource3TP == ProductSource3TP.JDCPT || x.ProductSource3TP == ProductSource3TP.JDWorldwide).ToList();
                ProductSource3TP source3TP = jdCPTSpecs.FirstOrDefault().ProductSource3TP;

                List<JDProductCheckBModel> jdProductCheckList = ModelConverter.ConvertObject<List<ProductSpec>, List<JDProductCheckBModel>>(jdCPTSpecs);

                foreach (var spec in jdProductCheckList)
                {
                    var itemModelSort = itemModelSortDict.FirstOrDefault(x => x.Value.PropertyValueIds == spec.PropertyValueIds).Value;
                    spec.Quantity = itemModelSort.BuyQuantity;
                }

                //校验商品上下架
                Result checkJDCPTSaleRes = JDCPTProductSaleStatus(jdProductCheckList, mid, source3TP);
                if (checkJDCPTSaleRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDCPTSaleRes.Code;
                    result.Message = checkJDCPTSaleRes.Message;
                    return result;
                }

                var checkJDStockRes = JDCPTProductSpecCheck(jdProductCheckList, result.Data2, mid, source3TP);

                if (checkJDStockRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDStockRes.Code;
                    result.Message = checkJDStockRes.Message;
                    return result;
                }
            }

            #endregion

            #region 京东VOP商品的库存校验

            if (specList.Any(x => x.ProductSource3TP == ProductSource3TP.JDVOP))
            {
                var jdVopSpecs = specList.Where(x => x.ProductSource3TP == ProductSource3TP.JDVOP).ToList();

                List<JDProductCheckBModel> jdProductCheckList = ModelConverter.ConvertObject<List<ProductSpec>, List<JDProductCheckBModel>>(jdVopSpecs);

                foreach (var spec in jdProductCheckList)
                {
                    var itemModelSort = itemModelSortDict.FirstOrDefault(x => x.Value.PropertyValueIds == spec.PropertyValueIds).Value;
                    spec.Quantity = itemModelSort.BuyQuantity;
                }

                //校验商品可采、库存
                Result checkJDVOPSaleRes = JDVOPProductSaleStatus(jdProductCheckList, result.Data2);
                if (checkJDVOPSaleRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDVOPSaleRes.Code;
                    result.Message = checkJDVOPSaleRes.Message;
                    return result;
                }
            }

            #endregion

            //校验海库京东POP 商品库存
            Result checkJDPOPStockRes = JDPOPStockCheck(specList, itemModelSortDict.Select(x => x.Value).ToList(), result.Data2, mid);
            if (checkJDPOPStockRes.Code != CodeEnum.Success)
            {
                result.Code = checkJDPOPStockRes.Code;
                result.Message = checkJDPOPStockRes.Message;
                return result;
            }

            //校验福禄商品
            Result checkFuluStockRes = FuluStockCheck(specList, itemModelSortDict.Select(x => x.Value).ToList(), mid, productList);
            if (checkFuluStockRes.Code != CodeEnum.Success)
            {
                result.Code = checkFuluStockRes.Code;
                result.Message = checkFuluStockRes.Message;
                return result;
            }

            #region 享库存商品 上下架 校验 此处不能做校验 享库存接口性能问题
            //享库存商品库存校验 享库存不能走购物车 需要实时获取库存信息
            //if (quantity.HasValue)
            //{
            //    var xkcunRes = CheckXCUN(mid, productList.FirstOrDefault().Product.Code, specList.FirstOrDefault().PropertyValueIds, quantity.Value);
            //    if (xkcunRes.Code != CodeEnum.Success)
            //    {
            //        result.Code = xkcunRes.Code;
            //        result.Message = xkcunRes.Message;
            //        return result;
            //    }
            //}
            #endregion

            result.Data = productList;


            //获取对应物流信息
            var deliverResult = GetDeliverForConfirm(mid, result.Data2, specExpensesListOnPcl, itemModelSortDict, productList);
            if (deliverResult.Code != CodeEnum.Success)
            {
                result.Code = deliverResult.Code;
                result.Message = deliverResult.Message;
                return result;
            }
            result.Data3 = deliverResult.Data;
            //计算物流价格（放到OrderService中最后去计算，因为可能会有秒杀之类的特殊优惠）
            //var CalculateFreightRes = DeliverTemplateBusiness.GetInstance.CalculateFreight(deliverResult.Data, result.Data2);
            //result.Data3 = CalculateFreightRes.Data;

            OrderConfirmJudgeBModel judgeBModel = new OrderConfirmJudgeBModel()
            {
                isAllStorePickup = deliverResult.Data2,
                isOneExistsLogistics = deliverResult.Data3,
                HasCustomClear = hasCustomClear,
                ServerCurrentTime = DateTime.Now
            };

            #region 获取用户当前的可用积分
            try
            {
                judgeBModel.UserBonus = MemberBusiness.GetInstance.GetUserBonus_Real(uid, mid);
            }
            catch (Exception) { }
            #endregion
            result.Data4 = judgeBModel;

            #region 获取税费
            var getTaxInfoResult = GetJDWorldwideTaxInfo(mid, productList, result.Data2);
            if (getTaxInfoResult.Code != CodeEnum.Success)
            {
                result.Code = getTaxInfoResult.Code;
                result.Message = getTaxInfoResult.Message;
                return result;
            }
            result.Data5 = getTaxInfoResult.Data;
            #endregion

            return result;
        }

        /// <summary>
        /// 福禄商品校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="chooseItemBModels"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        private Result FuluStockCheck(List<ProductSpec> specList, List<ChooseItemBModel> chooseItemBModels, long mid, List<OrderConfirmProductBModel> productList)
        {
            var result = new Result();
            if (specList.All(x => x.ProductSource3TP != ProductSource3TP.Fulu))
            {
                return result;
            }
            if (specList.Count > 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前商品不可以购物车下单";
                return result;
            }
            var config = fuluAccountConfigRep.GetByMallId(mid);
            long.TryParse(specList.FirstOrDefault().Code, out long productId);
            long buyNum = chooseItemBModels.FirstOrDefault().BuyQuantity;
            if (buyNum <= 0) { buyNum = 1; }
            var res = Task.Run(async () =>
            {
                return await FuluProductStokeCheckService.GetInstance.Execute(new FuluProductStokeCheckRequest
                {
                    productId = productId,
                    buyNum = buyNum
                }, config, mid, productId.ToString());
            }).Result;

            if (!res.IsSuccess())
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取库存接口失败";
                return result;
            }
            if (res.data.stockStatus != "充足")
            {
                result.Code = CodeEnum.Error;
                result.Message = "库存不足";
                return result;
            }
            //var expand = expandRep.Get(x => x.ProductId == productList.FirstOrDefault().Product.ID) ?? new ProductExpand();
            //var tempRes = Task.Run(async () =>
            //{
            //    return await FuluProductTemplateService.GetInstance.Execute(new FuluProductTemplateRequest
            //    {
            //        templateId = expand.ThirdProductTemplateID
            //    }, config, mid, productId.ToString());
            //}).Result;
            //if (!tempRes.IsSuccess())
            //{
            //    result.Code = CodeEnum.Error;
            //    result.Message = "获取商品模板失败";
            //    return result;
            //}
            return result;
        }


        /// <summary>
        /// 获取确认订单页对应的物流信息
        /// </summary>
        /// <param name="address"></param>
        /// <param name="specExpensesListOnPcl"></param>
        /// <param name="itemModelSortDict"></param>
        /// <param name="productList"></param>
        /// <returns>item1：物流信息字段，item2：是否全部支持自提，item3：至少有一个商品支持物流（false：所有商品都不支持物流）</returns>
        public Result<Dictionary<string, List<OrderConfirmDeliverBModel>>, bool, bool> GetDeliverForConfirm(long mallId, UserAddress address, List<ProductSpecExpenses> specExpensesListOnPcl
            , SortedDictionary<string, ChooseItemBModel> itemModelSortDict, List<OrderConfirmProductBModel> productList)
        {
            if (productList.Exists(x => x.Product.ProductPrepaidType == ProductPrepaidType.TakeOut))
            {
                return RepastOrderDelivery(productList, itemModelSortDict);
            }
            Result<Dictionary<string, List<OrderConfirmDeliverBModel>>, bool, bool> result = new Result<Dictionary<string, List<OrderConfirmDeliverBModel>>, bool, bool>();

            #region 获取物流信息
            var deliverTemplateIDs = productList.Where(x => x.Product.ProductSource3TP != ProductSource3TP.ChengQuan && x.Product.ProductSource3TP != ProductSource3TP.JDJingXuan).Select(x => x.Product.DeliverTemplateID).ToArray();
            List<DeliverTemplateBModel> deliverModelList = null;
            int provinceID = 0;
            int cityID = 0;
            int districtID = 0;
            if (address != null)
            {
                provinceID = address.ProvinceID;
                cityID = address.CityID;
                districtID = address.DistrictID;
            }
            var freightResult = DeliverTemplateBusiness.GetInstance.GetDeliverTemplateForCityID(deliverTemplateIDs, provinceID, cityID, districtID);
            if (freightResult.Code == CodeEnum.Success)
            {
                deliverModelList = freightResult.Data;
            }
            #endregion


            //物流费用计算聚合（按照商品聚合）（key：商品ID，value：商品对应物流实体）
            //Dictionary<long, List<OrderConfirmDeliverBModel>> deliverTypeDict = new Dictionary<long, List<OrderConfirmDeliverBModel>>();
            /*
             * 物流费用计算聚合
             * 因为同一个商户下，不同商品在配置了同一个运费模板时，需要聚合在一起计算运费
             * 所以此处 聚合规格调整为：按照 商户加运费模板加运输方式 进行聚合
             * key：shopID_deliverTemplateID_DeliverType
             * 更新：因为引入JD等第三方商品后，需要按渠道来拆单，所以变更key
             * key:shopID_ChannelID_deliverTemplateID_DeliverType
             * value：运费实体集合
             */
            string deliverTypeDictKeyFormat = "{0}_{1}_{2}_{3}";
            Dictionary<string, List<OrderConfirmDeliverBModel>> deliverTypeDict = new Dictionary<string, List<OrderConfirmDeliverBModel>>();
            //可能有相同商品但是不同规格的情况（此处改商品Id加规格值为Dictionary的主键）（防止多个无规格商品进入会出错）
            //var itemDict = productList.ToDictionary(x => x.Product.ID);
            var itemDict = productList.ToDictionary(x => x.Product.ID + "_" + x.ProductSpec.Item1.PropertyValueIds);
            bool isAllStorePickup = true;   //是否全部支持自提
            bool isOneExistsLogistics = false;//至少有一个商品支持物流（false：所有商品都不支持物流）
            MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByCache(mallId);
            long groupVirtualShopId = 0;
            if (mallConfig.IsUseGroup)
            {
                groupVirtualShopId = ShopBaseConfigBusiness.GetInstance.GetByGroupID(mallConfig.GroupID)?.ShopID ?? 0;
            }
            foreach (var itemModel in itemModelSortDict)
            {
                OrderConfirmProductBModel productModel = itemDict.GetValue(itemModel.Value.ProductID + "_" + itemModel.Value.PropertyValueIds);
                var specExpensesOnPcl = specExpensesListOnPcl.FirstOrDefault(x => x.ProductSpecID == productModel.ProductSpec.Item1.ID);

                #region 购买数量
                int produceQuantity = itemModel.Value.BuyQuantity;
                if (produceQuantity <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("{0}选购数量不能为0", productModel.Product.Name);
                    return result;
                }
                #endregion

                #region 运费按照key规则聚合聚合
                List<OrderConfirmDeliverBModel> orderConfirmDeliverModelList;
                string deliverTypeDictKey = string.Format(deliverTypeDictKeyFormat, productModel.Product.ShopID, productModel.Product.ChannelID, productModel.Product.DeliverTemplateID, (int)productModel.Product.DeliverType);
                if (!deliverTypeDict.ContainsKey(deliverTypeDictKey))
                {
                    orderConfirmDeliverModelList = new List<OrderConfirmDeliverBModel>();
                    deliverTypeDict[deliverTypeDictKey] = orderConfirmDeliverModelList;
                }
                else
                {
                    orderConfirmDeliverModelList = deliverTypeDict[deliverTypeDictKey];
                }
                #endregion

                #region 物流和自提的支持情况获取
                //支持物流
                bool isLogistics = (int)((int)(productModel.Product.DeliverType) & (int)DeliverType.Logistics) == (int)DeliverType.Logistics;
                if (isLogistics)
                {
                    isOneExistsLogistics = true;
                }

                //支持自提 或者支持电子券
                bool isStorePickup = (int)((int)(productModel.Product.DeliverType) & (int)DeliverType.StorePickup) == (int)DeliverType.StorePickup;
                bool isCoupon = (int)((int)(productModel.Product.DeliverType) & (int)DeliverType.Coupon) == (int)DeliverType.Coupon;
                bool isVirtual = productModel.Product.DeliverType == DeliverType.Virtual;
                long shopId = productModel.Product.MallID != mallId && productModel.Product.GroupID > 0 ? groupVirtualShopId : productModel.Product.ShopID;

                if (isStorePickup || isCoupon || isVirtual)
                {
                    if (isVirtual)
                    {
                        var ocdisVirtual = orderConfirmDeliverModelList.FirstOrDefault(x => x.DeliverType == DeliverType.Virtual);
                        if (ocdisVirtual == null)
                        {
                            ocdisVirtual = new OrderConfirmDeliverBModel()
                            {
                                MallID = mallId,
                                ShopID = shopId,
                                ChannelID = productModel.Product.ChannelID,
                                ProductIDList = new HashSet<long>() { productModel.Product.ID },
                                Amount = 0,
                                DeliverType = DeliverType.Virtual,
                                TransportForm = 0,
                            };
                            orderConfirmDeliverModelList.Add(ocdisVirtual);
                        }
                        ocdisVirtual.ProductIDList.Add(productModel.Product.ID);
                    }
                    else if (isStorePickup)
                    {
                        #region 如果此商品只支持自提，则不会有运费模板，所以在此处单独处理配送方式

                        var ocdStorePickup = orderConfirmDeliverModelList.FirstOrDefault(x => x.DeliverType == DeliverType.StorePickup);
                        if (ocdStorePickup == null)
                        {
                            ocdStorePickup = new OrderConfirmDeliverBModel()
                            {
                                MallID = mallId,
                                ShopID = shopId,
                                ChannelID = productModel.Product.ChannelID,
                                ProductIDList = new HashSet<long>() { productModel.Product.ID },
                                Amount = 0,
                                DeliverType = DeliverType.StorePickup,
                                PrePickUp = productModel.PrePickUp,
                                PickUpList = productModel.PickUpList
                            };
                            orderConfirmDeliverModelList.Add(ocdStorePickup);
                        }
                        ocdStorePickup.ProductIDList.Add(productModel.Product.ID);

                        #endregion
                    }
                    else if (isCoupon)
                    {
                        #region 如果此商品只支持自提，则不会有运费模板，所以在此处单独处理配送方式

                        var ocdisCoupon = orderConfirmDeliverModelList.FirstOrDefault(x => x.DeliverType == DeliverType.Coupon);
                        if (ocdisCoupon == null)
                        {
                            ocdisCoupon = new OrderConfirmDeliverBModel()
                            {
                                MallID = mallId,
                                ShopID = shopId,
                                ChannelID = productModel.Product.ChannelID,
                                ProductIDList = new HashSet<long>() { productModel.Product.ID },
                                Amount = 0,
                                DeliverType = DeliverType.Coupon,
                                TransportForm = TransportFormType.Coupon,
                            };
                            orderConfirmDeliverModelList.Add(ocdisCoupon);
                        }
                        ocdisCoupon.ProductIDList.Add(productModel.Product.ID);

                        #endregion
                    }
                }
                else
                {
                    isAllStorePickup = false;
                }

                #endregion

                #region 商品运费聚合
                //该商品支持物流，则一定会有对应的运费模板（前提是用户已经选择了收货地址）
                if (deliverModelList != null)
                {
                    var deliverModel = deliverModelList?.FirstOrDefault(x => x.DeliverTemplate.ID == productModel.Product.DeliverTemplateID && productModel.Product.DeliverType != DeliverType.StorePickup);
                    //没有找到该商品配置的运费模板且支持物流才 return
                    if (deliverModel == null)
                    {
                        if (isLogistics)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = string.Format("{0}缺少运费模板配置", productModel.Product.Name);
                            return result;
                        }
                    }
                    else
                    {
                        #region 商品物流信息聚合
                        foreach (var templateModel in deliverModel.DeliverTemplateDetailBModelList)
                        {
                            //运费金额情况
                            OrderConfirmDeliverBModel deliverBModel = orderConfirmDeliverModelList.FirstOrDefault(x => x.TransportForm == templateModel.DeliverTemplateDetail.TransportFormType);
                            if (deliverBModel == null)
                            {
                                deliverBModel = new OrderConfirmDeliverBModel();
                                orderConfirmDeliverModelList.Add(deliverBModel);
                            }
                            deliverBModel.DeliverType = productModel.Product.DeliverType;
                            deliverBModel.MallID = mallId;
                            deliverBModel.ShopID = shopId;
                            deliverBModel.ChannelID = productModel.Product.ChannelID;
                            deliverBModel.ShoulderFreightType = templateModel.ShoulderFreightType;
                            if (deliverModel.DeliverTemplate != null)
                            {
                                deliverBModel.SatisfyPinkageType = deliverModel.DeliverTemplate.SatisfyPinkageType;
                            }
                            deliverBModel.TransportForm = templateModel.DeliverTemplateDetail.TransportFormType;
                            deliverBModel.DeliverTemplateDetail = templateModel.DeliverTemplateDetail;
                            deliverBModel.Quantity += produceQuantity;
                            deliverBModel.SourceType = productModel.Product.ProductSource3TP;
                            //sku总价求和
                            deliverBModel.SumSkuMarketPrice += productModel.ProductSpec.Item2.SumPrice * produceQuantity;
                            //保存所拥有的商品的ID
                            if (deliverBModel.ProductIDList == null)
                            {
                                deliverBModel.ProductIDList = new HashSet<long>();
                            }
                            deliverBModel.ProductIDList.Add(productModel.Product.ID);

                            #region  保存所有用的JDSkus

                            if (deliverBModel.JDSkus == null)
                            {
                                deliverBModel.JDSkus = new Dictionary<long, List<Tuple<string, int, decimal?>>>();
                            }
                            if ((productModel.ProductSpec.Item1.ProductSource3TP == ProductSource3TP.JD || productModel.ProductSpec.Item1.ProductSource3TP ==
                                ProductSource3TP.JDCPT || productModel.ProductSpec.Item1.ProductSource3TP == ProductSource3TP.JDWorldwide) && productModel.ProductSpec.Item1.SkuGroupCode > 0)
                            {
                                var jdspec = productModel.ProductSpec.Item1;
                                var jdspecExp = productModel.ProductSpec.Item2;//开普勒商品需要成本价用于计算运费
                                decimal? costPrice = specExpensesOnPcl == null ? jdspecExp.CostPrice : specExpensesOnPcl.CostPrice;
                                if (deliverBModel.JDSkus.ContainsKey(jdspec.SkuGroupCode))
                                {
                                    deliverBModel.JDSkus[jdspec.SkuGroupCode].Add(new Tuple<string, int, decimal?>(jdspec.Code, itemModel.Value.BuyQuantity, costPrice) { });
                                }
                                else
                                {
                                    deliverBModel.JDSkus.Add(jdspec.SkuGroupCode, new List<Tuple<string, int, decimal?>>() { new Tuple<string, int, decimal?>(jdspec.Code, itemModel.Value.BuyQuantity, costPrice) });
                                }
                            }
                            if (productModel.ProductSpec.Item1.ProductSource3TP == ProductSource3TP.JDVOP)
                            {
                                var jdspec = productModel.ProductSpec.Item1;
                                if (deliverBModel.JDSkus.ContainsKey(-99))
                                {
                                    deliverBModel.JDSkus[-99].Add(new Tuple<string, int, decimal?>(jdspec.Code, itemModel.Value.BuyQuantity, 0) { });
                                }
                                else
                                {
                                    deliverBModel.JDSkus.Add(-99, new List<Tuple<string, int, decimal?>>() { new Tuple<string, int, decimal?>(jdspec.Code, itemModel.Value.BuyQuantity, 0) });
                                }
                            }

                            #endregion

                            #region 京东速配检查，运力以及公里数校验

                            if (deliverBModel.TransportForm == TransportFormType.JDSend)
                            {
                                var checkJDSendResult = CheckJDSend(productModel.Product.Name, productModel.Product.MallID, productModel.Product.ShopID, address);
                                if (checkJDSendResult.Code != CodeEnum.Success)
                                {
                                    deliverBModel.JDSendCheckCode = (int)checkJDSendResult.Code;
                                    deliverBModel.JDSendCheckMessage = checkJDSendResult.Message;
                                }
                            }

                            #endregion

                        }
                        #endregion
                    }
                }
                #endregion

                productModel.Quantity = produceQuantity;
                productModel.BackupField1 = itemModel.Value.BackupField1;
                productModel.BackupField2 = itemModel.Value.BackupField2;
                productModel.DistributerNo = itemModel.Value.DistributerNo;
                productModel.DAID = itemModel.Value.DAID;
                productModel.ChannelCode = itemModel.Value.ChannelCode;
            }

            result.Data = deliverTypeDict;
            result.Data2 = isAllStorePickup;
            result.Data3 = isOneExistsLogistics;
            return result;
        }

        /// <summary>
        /// 餐饮订单获取物流方式
        /// </summary>
        /// <param name="productList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Result<Dictionary<string, List<OrderConfirmDeliverBModel>>, bool, bool> RepastOrderDelivery(List<OrderConfirmProductBModel> productList, SortedDictionary<string, ChooseItemBModel> itemModelSortDict)
        {
            Result<Dictionary<string, List<OrderConfirmDeliverBModel>>, bool, bool> result = new Result<Dictionary<string, List<OrderConfirmDeliverBModel>>, bool, bool>();
            result.Data2 = true;
            result.Data3 = false;
            var product = productList.FirstOrDefault().Product;
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(product.MallID, product.ShopID);
            if (shopBaseConfig == null || shopBaseConfig.ShopPickUpConfigs == null || shopBaseConfig.ShopPickUpConfigs.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前商户未配置配送方式";
                return result;
            }
            var list = new List<OrderConfirmDeliverBModel>();
            var pickUpConfigIds = shopBaseConfig.ShopPickUpConfigs.Where(x => x.PickUpConfigIDList != null).SelectMany(x => x.PickUpConfigIDList).ToList();
            var storePickUpConfigs = StorePickUpConfigBusiness.GetInstance.GetListByIds(pickUpConfigIds, true);
            var itemDict = productList.ToDictionary(x => x.Product.ID + "_" + x.ProductSpec.Item1.PropertyValueIds);
            foreach (var itemModel in itemModelSortDict)
            {
                OrderConfirmProductBModel productModel = itemDict.GetValue(itemModel.Value.ProductID + "_" + itemModel.Value.PropertyValueIds);

                #region 购买数量
                int produceQuantity = itemModel.Value.BuyQuantity;
                if (produceQuantity <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("{0}选购数量不能为0", productModel.Product.Name);
                    return result;
                }
                #endregion

                productModel.Quantity = produceQuantity;
                productModel.BackupField1 = itemModel.Value.BackupField1;
                productModel.BackupField2 = itemModel.Value.BackupField2;
                productModel.DistributerNo = itemModel.Value.DistributerNo;
                productModel.DAID = itemModel.Value.DAID;
                productModel.ChannelCode = itemModel.Value.ChannelCode;
            }
            foreach (var item in shopBaseConfig.ShopPickUpConfigs)
            {
                list.Add(new OrderConfirmDeliverBModel
                {
                    MallID = product.MallID,
                    ShopID = product.ShopID,
                    ChannelID = product.ChannelID,
                    ProductIDList = new HashSet<long>(productList.Select(x => x.Product.ID).Distinct().ToList()),
                    Amount = 0,
                    DeliverType = GetDeliverTypeForRepast(item.TimeType),
                    TransportForm = GetTransportFormForRepast(item.TimeType),
                    PrePickUp = true,
                    PickUpList = storePickUpConfigs.Where(x => item.PickUpConfigIDList.Contains(x.ID)).Select(x => new PickUpConfigModel
                    {
                        ID = x.ID,
                        Address = x.PText + x.CText + x.AText + x.Address,
                        Latitude = x.Latitude,
                        Longitude = x.Longitude
                    }).ToList()
                });
            }
            result.Data = new Dictionary<string, List<OrderConfirmDeliverBModel>>();
            result.Data.Add("repast_order", list);
            return result;
        }

        /// <summary>
        /// 配送类型转换
        /// </summary>
        /// <param name="timeType"></param>
        /// <returns></returns>
        private TransportFormType GetTransportFormForRepast(PickUpTimeType timeType)
        {
            switch (timeType)
            {
                case PickUpTimeType.PreBookHour:
                case PickUpTimeType.PreBookDay:
                    return TransportFormType.JustInTime;
                case PickUpTimeType.PreBookHourToShop:
                case PickUpTimeType.PreBookDayToShop:
                    return 0;
                case PickUpTimeType.DineIn:
                    return TransportFormType.DineIn;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// 餐饮配送类型转换
        /// </summary>
        /// <param name="timeType"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private DeliverType GetDeliverTypeForRepast(PickUpTimeType timeType)
        {
            switch (timeType)
            {
                case PickUpTimeType.PreBookHour:
                case PickUpTimeType.PreBookDay:
                    return DeliverType.JustInTime;
                case PickUpTimeType.PreBookHourToShop:
                case PickUpTimeType.PreBookDayToShop:
                    return DeliverType.StorePickup;
                case PickUpTimeType.DineIn:
                    return DeliverType.DineIn;
                default:
                    return 0;
            }
        }


        /// <summary>
        ///京东pop 商品查询库存逻辑
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="productDict"></param>
        /// <param name="userAddress"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        private Result JDPOPStockCheck(List<ProductSpec> specList, List<ChooseItemBModel> productDict, UserAddress userAddress, long mid)
        {
            var result = new Result();
            if (specList.All(x => x.ProductSource3TP != ProductSource3TP.JDInternational) || userAddress == null)
            {
                return result;
            }
            var skuIds = specList.Where(x => x.ProductSource3TP == ProductSource3TP.JDInternational).Select(x => x.Code).ToList();
            var records = jDPOPHKImportRecordRep.GetList(x => skuIds.Contains(x.SkuID) && x.Status == Status.Normal);
            skuIds = records.Select(x => x.SkuID).ToList();
            if (skuIds.Count == 0)
            {
                return result;
            }

            var _specList = specList.Where(x => skuIds.Contains(x.Code)).ToList();
            skuIds = _specList.Select(t => t.PropertyValueIds).ToList();
            var buyProducts = productDict.Where(x => skuIds.Contains(x.PropertyValueIds)).ToList();
            var request = new ThirdParty.Service.Impl.JDPOP.Request.GetSkuStockRequest();
            request.address.detailAddress = $"{userAddress.Province}{userAddress.City}{userAddress.District}{userAddress.Town}{userAddress.Address}";
            request.skuQuantityList = (from a in _specList
                                       join b in buyProducts
                                       on a.PropertyValueIds equals b.PropertyValueIds
                                       select new ThirdParty.Service.Impl.JDPOP.Request.SkuQuantityInfo
                                       {
                                           quantity = b.BuyQuantity,
                                           skuId = a.Code
                                       }).ToList();

            var res = Task.Run(async () =>
            {
                return await GetSkuStockService.GetInstance.Execute(request, mid);
            }).Result;

            if (res.BizCode != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取库存接口失败";
                return result;
            }
            if (res.Data.Exists(t => t.AreaStockState != 1))
            {
                result.Code = CodeEnum.Error;
                result.Message = "库存不足";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 校验商户是否打烊
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Result CheckShopClose(long mid, List<long> shopIds)
        {
            var result = new Result();
            if (shopIds.Count == 0)
            {
                return result;
            }
            var shopBaseConfigs = ShopBaseConfigBusiness.GetInstance.GetListByShopIds(mid, shopIds).Where(x => x.IsRegularOpen).ToList();
            if (shopBaseConfigs.Count == 0) { return result; }
            var now = DateTime.Now.TimeOfDay;
            foreach (var shopInfo in shopBaseConfigs)
            {
                if (now < shopInfo.RegularBegin.Value || now >= shopInfo.RegularEnd.Value)
                {
                    result.Code = CodeEnum.Error;
                    var shopConfig = ShopShowConfigBusiness.GetInstance.GetInfo(mid, shopInfo.ShopID);
                    result.Message = $"{shopConfig?.ShopName ?? ""}商铺已打烊";
                    return result;
                }
            }
            return result;
        }

        private Result CheckShopClose(List<long> mids, List<long> shopIds)
        {
            var result = new Result();
            if (shopIds.Count == 0)
            {
                return result;
            }
            var shopBaseConfigs = ShopBaseConfigBusiness.GetInstance.GetListByShopIds(0, mids, shopIds).Where(x => x.IsRegularOpen).ToList();
            if (shopBaseConfigs.Count == 0) { return result; }
            var now = DateTime.Now.TimeOfDay;
            foreach (var shopInfo in shopBaseConfigs)
            {
                if (now < shopInfo.RegularBegin.Value || now >= shopInfo.RegularEnd.Value)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"存在商品已下架商品";
                    return result;
                }
            }
            return result;
        }


        /// <summary>
        /// 获取京东全球购商品税费 - 确认订单使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productModelList"></param>
        /// <param name="userAddress"></param>
        /// <returns></returns>
        private Result<OrderConfirmTaxInfoBModel> GetJDWorldwideTaxInfo(long mallID, List<OrderConfirmProductBModel> productModelList, UserAddress userAddress)
        {
            Product product = productModelList.First().Product;

            List<Tuple<string, decimal, int>> tupList = productModelList.Select(x => new Tuple<string, decimal, int>(x.ProductSpec.Item1.Code, x.ProductSpec.Item2.Price, x.Quantity)).ToList();

            return GetJDWorldwideTaxInfo(mallID, product.ProductSource3TP, tupList, userAddress, needBizKey: true);
        }

        /// <summary>
        /// 获取京东全球购商品税费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productModelList"></param>
        /// <param name="userAddress"></param>
        /// <returns></returns>
        private Result<OrderConfirmTaxInfoBModel> GetJDWorldwideTaxInfo(long mallID, ProductSource3TP source3TP, List<Tuple<string, decimal, int>> productTupList, UserAddress userAddress
            , bool needOpenId = false, bool needBizKey = false)
        {
            Result<OrderConfirmTaxInfoBModel> result = new Result<OrderConfirmTaxInfoBModel>() { Data = new OrderConfirmTaxInfoBModel() };
            if (source3TP != ProductSource3TP.JDWorldwide)
            {
                return result;
            }
            List<ApiTaxParam_Sku> sku_list = productTupList.Select(x => new ApiTaxParam_Sku
            {
                skuId = x.Item1,
                skuPrice = Convert.ToDouble(x.Item2),
                freightPrice = 0,
                quantity = x.Item3
            }).ToList();

            ApiTaxParam taxParam = new ApiTaxParam()
            {
                skuList = sku_list,
                address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address()
                {
                    fullAddress = UserInfoUtil.GetDetailAddress(userAddress)
                }
            };
            var response = GetTaxInfoService.GetInstance.InvokeSync(GetTaxInfoService.GetInstance.GetRequest(taxParam, ThirdApiType.JDWorldwide), mallID, sku_list.FirstOrDefault().skuId, ThirdApiType.JDWorldwide);
            if (response.code != "0" || response.result.success == false)
            {
                result.Code = CodeEnum.JDProductGetTaxFail;
                result.Message = "税费获取失败";
                return result;
            }

            result.Data.HasTaxInfo = true;
            result.Data.TotalTax = response.result.data.totalTax;
            if (needOpenId)
            {
                try
                {
                    var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(new Mc.ClientUser.Service.ContractModel.GetUserSNSInfoRequest
                    {
                        MallID = mallID,
                        UserID = userAddress.UID,
                        SNSType = Mc.Mall.Enum.SNSType.WeiXin
                    });
                    result.Data.OpenId = res.Data?.WxMiniOpenID ?? "";
                    result.Data.WxAppId = res.Data?.APPID ?? "";
                    if (res.Code != 1 || string.IsNullOrWhiteSpace(result.Data.OpenId))
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "获取用户数据失败";
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "获取用户数据失败";
                    return result;
                }
            }
            if (needBizKey)
            {
                result.Data.BizKey = BusinessWebConfig.JDMiniPay_BizKey;
            }
            return result;
        }

        /// <summary>
        /// 起售限制与限购限制
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="tuples"></param>
        /// <param name="qtyLimitList"></param>
        /// <returns></returns>
        public Result<Dictionary<long, Tuple<int, int?>>> CheckLimit(long mid, long uid, List<Tuple<long, int>> tuples, List<QtyLimitBModel> qtyLimitList, bool isCheckStartNum = true)
        {
            var result = new Result<Dictionary<long, Tuple<int, int?>>>();
            result.Data = new Dictionary<long, Tuple<int, int?>>();
            Result<List<Tuple<long, int>>> buyLimitCheck = new Result<List<Tuple<long, int>>>();
            buyLimitCheck.Data = new List<Tuple<long, int>>();
            if (isCheckStartNum)
            {
                // 起售限制验证
                buyLimitCheck = StartNumCheck(mid, tuples);
                if (buyLimitCheck.Code != CodeEnum.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = buyLimitCheck.Message;
                    return result;
                }
            }

            // 商品限购验证
            Result<List<Tuple<long, int>>> qtcLimitCheckResult = GetProductRecordBusiness.GetInstance.QtyLimitCheck(mid, uid, qtyLimitList);
            if (qtcLimitCheckResult.Code != CodeEnum.Success)
            {
                result.Code = qtcLimitCheckResult.Code;
                result.Message = qtcLimitCheckResult.Message;
                return result;
            }
            foreach (var item in buyLimitCheck.Data)
            {
                if (result.Data.ContainsKey(item.Item1))
                {
                    result.Data[item.Item1] = new Tuple<int, int?>(item.Item2, null);
                }
                else
                {
                    result.Data.Add(item.Item1, new Tuple<int, int?>(item.Item2, null));
                }
            }
            foreach (var item in qtcLimitCheckResult.Data)
            {
                if (result.Data.ContainsKey(item.Item1))
                {
                    result.Data[item.Item1] = new Tuple<int, int?>(result.Data[item.Item1].Item1, item.Item2);
                }
                else
                {
                    result.Data.Add(item.Item1, new Tuple<int, int?>(0, item.Item2));
                }
            }
            return result;
        }



        /// <summary>
        /// 勋章专享判断
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="shopIds"></param>
        /// <param name="skuIds"></param>
        /// <returns></returns>
        public Result CheckProductMedal(long mid, long uid, List<long> shopIds, List<string> skuIds)
        {
            var result = new Result();

            var activities = PromotionBusiness.Instance.GetMedalActivites(mid, skuIds, shopIds, new List<MedalRuleType> { MedalRuleType.OnlyForVip, MedalRuleType.VipPromotion });
            if (activities.Count == 0)
            {
                return result;
            }
            var res = Task.Run(async () =>
            {
                return await GetUserMedalService.GetInstance.Execute(new ThirdParty.Service.Impl.McMedal.Request.GetUserMedalRequest
                {
                    mallID = mid,
                    userID = uid,
                }, mid, uid + "");
            }).Result;
            if (res.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取用户勋章失败";
                return result;
            }
            var rules = PromotionBusiness.Instance.GetActivityRules(mid, activities.Select(x => x.ID).ToList());

            var userMedalIds = res.Data?.Where(x => !x.Del && (x.ExpireDateTime == null || x.ExpireDateTime > DateTime.Now)).Select(x => x.MedalID).ToList();

            MemberRule limitRule = null;

            foreach (var item in activities)
            {
                //是否参与活动
                bool isJoinAct = false;
                bool isLimit = true;
                var _rules = rules.Where(x => x.ActivityId == item.ID).ToList();
                if (item.JoinType == MedalJoinType.Product)
                {
                    if (!item.JoinItems.Any(x => skuIds.Contains(x.SkuId))) { continue; }
                    isJoinAct = true;

                    foreach (var rule in _rules)
                    {
                        var rule_medalIds = rule.ConditionList.Select(x => x.Id).ToList();

                        //若其中有一个规则符合即可
                        if (rule_medalIds.Except(userMedalIds).Count() == 0)
                        {
                            isLimit = false;
                            break;
                        }
                        limitRule = rule;
                    }
                }
                else if (item.JoinType == MedalJoinType.Shop)
                {
                    if (!item.JoinItems.Any(x => shopIds.Contains(x.ShopId))) { continue; }
                    isJoinAct = true;
                    foreach (var rule in _rules)
                    {
                        var rule_medalIds = rule.ConditionList.Select(x => x.Id).ToList();
                        //若其中有一个规则符合即可
                        if (rule_medalIds.Except(userMedalIds).Count() == 0)
                        {
                            isLimit = false;
                            break;
                        }
                        limitRule = rule;
                    }
                }
                if (isJoinAct && isLimit)
                {

                    result.Code = CodeEnum.UserNoMedal;
                    List<string> descList = new List<string>();
                    foreach (var rule in _rules)
                    {
                        descList.Add(string.Join("+", rule.ConditionList.Select(x => x.Name).ToList()));
                    }
                    result.Message = string.Join(";", descList);
                    return result;
                }

            }

            return result;
        }

        /// <summary>
        /// 商品起售限制校验
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public Result<List<Tuple<long, int>>> StartNumCheck(long mid, List<Tuple<long, int>> list)
        {
            var result = new Result<List<Tuple<long, int>>>();
            var productIds = list.Select(x => x.Item1).Distinct().ToList();
            var productExpands = expandRep.GetList(x => (x.MallId == mid || x.MallId == 0) && productIds.Contains(x.ProductId));
            var productTuple = new List<Tuple<long, int>>();
            foreach (var item in productExpands)
            {
                if (item.StartNum <= 1)
                {
                    continue;
                }
                int productBuyQuantity = list.Where(x => x.Item1 == item.ProductId).Sum(x => x.Item2);
                if (item.StartNum > productBuyQuantity)
                {
                    productTuple.Add(new Tuple<long, int>(item.ProductId, item.StartNum));
                }
            }
            if (productTuple.Count > 0)
            {
                productIds = productTuple.Select(x => x.Item1).ToList();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var product = work.ProductRep.GetList(x => (x.MallID == mid || x.MallID == 0) && productIds.Contains(x.ID)).Select(x => new
                    {
                        x.ID,
                        x.Name
                    });
                    StringBuilder msg = new StringBuilder();
                    msg.Append("抱歉，");
                    foreach (var item in product)
                    {
                        var tuple = productTuple.FirstOrDefault(x => x.Item1 == item.ID);

                        msg.Append($"商品{item.Name},{tuple.Item2}件起售;");
                    }
                    result.Code = CodeEnum.Error;
                    result.Message = msg.ToString();
                }
            }
            result.Data = productTuple;
            return result;
        }

        /// <summary>
        /// 获取默认收货地址
        /// </summary>
        /// <param name="isAllJustStorePickup"></param>
        /// <param name="addrId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public UserAddress GetUserAddressByDefault(bool isAllJustStorePickup, long? addrId, long uid)
        {
            UserAddress userAddr = null;
            //若所有商品都只支持自提的话，就没必要获取收货地址
            if (!isAllJustStorePickup)
            {
                if (addrId.HasValue)
                {
                    userAddr = UserAddressRep.Get(x => x.ID == addrId && x.UID == uid && x.Status == Status.Normal);
                }
                else
                {
                    userAddr = UserAddressRep.GetListByUID(uid).Where(x => x.IsFrequent && x.Status == Status.Normal).FirstOrDefault();

                    //如果没有默认地址，则默认取第一个
                    if (userAddr == null)
                    {
                        userAddr = UserAddressRep.GetListByUID(uid).Where(x => x.Status == Status.Normal).FirstOrDefault();
                    }
                }

                //收货地址的用户敏感信息处理【单条】
                PIIHelper.HandleUserAddress(userAddr);
            }
            return userAddr;
        }

        /// <summary>
        /// 获取JD默认收货地址
        /// 如果有JD商品时，需要调用该方法
        /// </summary>
        /// <param name="isAllJustStorePickup"></param>
        /// <param name="addrId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private UserAddress GetJDUserAddressByDefault(bool isAllJustStorePickup, long? addrId, long uid)
        {
            UserAddress userAddr = null;
            //若所有商品都只支持自提的话，就没必要获取收货地址
            if (!isAllJustStorePickup)
            {
                if (addrId.HasValue)
                {
                    userAddr = UserAddressRep.Get(x => x.ID == addrId && x.UID == uid && x.Status == Status.Normal && x.IsValid);
                }
                else
                {
                    userAddr = UserAddressRep.GetListByUID(uid).Where(x => x.IsFrequent && x.Status == Status.Normal && x.IsValid).FirstOrDefault();

                    //如果没有默认地址，则默认取第一个
                    if (userAddr == null)
                    {
                        userAddr = UserAddressRep.GetListByUID(uid).Where(x => x.Status == Status.Normal && x.IsValid).FirstOrDefault();
                    }
                }
            }
            return userAddr;
        }


        /// <summary>
        /// 获取用户提交页面所对应的商品及规格信息
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shoppingCartIds">购物车ID（多个用,分割）</param>
        /// <param name="productId">商品ID</param>
        /// <param name="propertyValueIds">属性值ids</param>
        /// <param name="quantity">数量</param>
        /// <param name="backupfield1">备用字段1</param>
        /// <param name="source">跳转来源  1：购物车,2：商品详情</param>
        /// <returns></returns>
        /// <returns></returns>
        public Result<SortedDictionary<string, ChooseItemBModel>> GetProductWithSpec(long mallID, long uid, string shoppingCartIds
            , long? productId, string propertyValueIds, int? quantity, string backupfield1, string backupfield2, int source
            , string distributerNo, long daid)
        {
            var result = new Result<SortedDictionary<string, ChooseItemBModel>>();
            result.Code = CodeEnum.Error;
            result.Data = new SortedDictionary<string, ChooseItemBModel>();

            //获取分销配置
            DistributionConfig disConfig = ShoppingMall.General.GeneralService.DistributionService.GetInstance.GetConfigByMall(mallID);

            if (source == 1)
            {
                if (string.IsNullOrWhiteSpace(shoppingCartIds))
                {
                    result.Code = CodeEnum.ParameterError;
                    return result;
                }

                //购物车IDs
                long[] shoppingCartIdList = null;
                try
                {
                    shoppingCartIdList = shoppingCartIds.Split(',').Select(x => Convert.ToInt64(x)).ToArray();
                }
                catch
                {
                    result.Code = CodeEnum.ParameterError;
                    return result;
                }

                //获取其绑定的分销员编号
                string bingdingDisNo = GetDisBinding(mallID, uid, "", disConfig);

                //用户购物车列表
                List<ShoppingCart> shoppingCartList = ShoppingCartRep.GetList(x => shoppingCartIdList.Contains(x.ID) && x.UID == uid && x.Status == Status.Normal).ToList();
                foreach (var shoppingCart in shoppingCartList)
                {
                    if (string.IsNullOrWhiteSpace(shoppingCart.PropertyValueIds))
                    {
                        result.Code = CodeEnum.ItemSkuNotExist;
                        result.Message = "缺少商品规格ID";
                        return result;
                    }
                    string key = string.Format("{0}_{1}", shoppingCart.ProductID, shoppingCart.PropertyValueIds);

                    if (result.Data.ContainsKey(key))
                    {
                        result.Data[key].BuyQuantity += shoppingCart.Quantity;
                    }
                    else
                    {
                        result.Data.Add(key, new ChooseItemBModel
                        {
                            ProductID = shoppingCart.ProductID,
                            PropertyValueIds = shoppingCart.PropertyValueIds,
                            BuyQuantity = shoppingCart.Quantity,
                            BackupField1 = shoppingCart.BackupField1,
                            BackupField2 = shoppingCart.BackupField2,
                            DistributerNo = !string.IsNullOrWhiteSpace(bingdingDisNo) ? bingdingDisNo : shoppingCart.DistributerNo,
                            //获取对应分销活动ID
                            DAID = GetDaID(mallID, uid, shoppingCart.DAID, shoppingCart.PropertyValueIds, disConfig),
                            ChannelCode = shoppingCart.ChannelCode,
                            ChannelType = shoppingCart.ChannelType

                        });
                    }
                }
            }
            else
            {
                if (!productId.HasValue)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "缺少商品ID";
                    return result;
                }
                if (string.IsNullOrWhiteSpace(propertyValueIds))
                {
                    propertyValueIds = "-1";
                }

                source = 2;
                if (!quantity.HasValue)
                {
                    quantity = 1;
                }

                //获取其绑定的分销员编号
                string bingdingDisNo = GetDisBinding(mallID, uid, distributerNo, disConfig);

                string key = string.Format("{0}_{1}", productId.Value, propertyValueIds);
                result.Data.Add(key, new ChooseItemBModel
                {
                    ProductID = productId.Value,
                    PropertyValueIds = propertyValueIds,
                    BuyQuantity = quantity.Value,
                    BackupField1 = backupfield1,
                    BackupField2 = backupfield2,
                    DistributerNo = distributerNo,
                    //获取对应分销活动ID
                    DAID = GetDaID(mallID, uid, daid, propertyValueIds, disConfig)
                });
            }

            result.Code = CodeEnum.Success;
            return result;
        }

        #endregion

        #region 分销员永久绑定处理
        /// <summary>
        /// 获取指定用户对应的分销员
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="distributerNo"></param>
        /// <param name="disConfig"></param>
        /// <returns>分销员编号</returns>
        private string GetDisBinding(long mallID, long userID, string distributerNo, DistributionConfig disConfig)
        {
            //1. 如果开启了分销员自购得佣金，那么自己是分销员的话就可以自己得佣金
            if (disConfig.SelfBuyingBrokerage)
            {
                Distributer dis = distributerRep.GetByUser(mallID, userID);
                if (dis != null)
                {
                    return dis.DistributerNo;
                }
            }

            //2. 配置为不绑定的就不处理，还是走老逻辑
            if (disConfig.BindingType == Enum.Distribution.DistributionBindingType.NoBinding)
            {
                return distributerNo;
            }

            //3. 永久绑定时，需要找对应的绑定分销员
            if (disConfig.BindingType == Enum.Distribution.DistributionBindingType.Forever)
            {
                return distributionCustomerRep.GetByUserBinding(userID)?.DistributerNo;
            }

            return distributerNo;
        }

        /// <summary>
        /// 分销员永久绑定（主动绑定）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="distributerNo"></param>
        /// <returns></returns>
        public ResponseModel DisPermanentBinding(long mallID, long userID, string distributerNo)
        {
            var rawResponse = ShoppingMall.General.GeneralService.DistributionService.GetInstance.DisPermanentBinding(mallID, userID, distributerNo);
            return new ResponseModel((CodeEnum)rawResponse.Code, rawResponse.Message);
        }

        /// <summary>
        /// 获取其对应的DaID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="daID"></param>
        /// <param name="propertyValueId"></param>
        /// <param name="disConfig"></param>
        /// <returns></returns>
        private long GetDaID(long mallID, long userID, long daID, string propertyValueId, DistributionConfig disConfig)
        {
            //1. 如果开启了分销员自购得佣金，那么自己是分销员的话就需要去获取符合条件的分销活动
            if (disConfig.SelfBuyingBrokerage)
            {
                Distributer dis = distributerRep.GetByUser(mallID, userID);
                if (dis != null)
                {
                    return DistributionBusiness.GetInstance.GetDaID(mallID, propertyValueId, DisActivityType.Client);
                }
            }

            //2. 配置为不绑定的就不处理，还是走老逻辑
            if (disConfig.BindingType == Enum.Distribution.DistributionBindingType.NoBinding)
            {
                return daID;
            }

            //3. 永久绑定时，如果没有指定分销活动，则需要去获取符合条件的分销活动
            if (disConfig.BindingType == Enum.Distribution.DistributionBindingType.Forever)
            {
                if (daID > 0)
                {
                    return daID;
                }
                return DistributionBusiness.GetInstance.GetDaID(mallID, propertyValueId, DisActivityType.None);
            }

            return daID;
        }

        #endregion


        #region 提交订单

        /// <summary>
        /// 订单提交（订单根据商户和配送方式聚合）
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Result<BusinessModel.OrderSubmitModel> OrderSubmit(OrderSubmitSModel requestModel)
        {
            Result<BusinessModel.OrderSubmitModel> result = new Result<BusinessModel.OrderSubmitModel>();
            result.Data = new BusinessModel.OrderSubmitModel();
            //1秒钟 同一个用户只能下一笔订单 强制锁
            bool lockedForce = OrderRep_Redis.LockeTake(requestModel.UserID, "OS_FORCE", 1);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "下单中，请勿重复提交";
                return result;
            }
            DateTime nowTime = DateTime.Now;

            #region 对提交的信息做基本判断
            //判断是否为返回进入订单确认页面并重复提交订单
            if (requestModel.ProductModelList.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "选购商品信息不存在";
                return result;
            }
            #endregion

            #region 商场基础配置判断，判断是否合单支付

            var mallconfig = MallConfigRep.GetByMallID(requestModel.MallID);
            if (mallconfig == null || mallconfig.IsStopService)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商家暂时停止商品购买服务，请稍后再试";
                return result;
            }
            var isOpenRebate = mallconfig?.IsOpenRebate ?? false;

            #endregion

            var productIds = requestModel.ProductModelList.Select(x => x.ProductID).ToArray();
            var propertyValueIds = requestModel.ProductModelList.Select(x => x.PropertyValueIds).ToArray();

            #region 获取其对应的所有商品信息 判断商品所在的商户是否被禁用
            var productsResult = GetProductList(productIds, requestModel.MallID, mallconfig ?? new MallConfig());
            if (productsResult.Code != CodeEnum.Success)
            {
                result.Code = productsResult.Code;
                result.Message = productsResult.Message;
                return result;
            }
            List<Product> productList = productsResult.Data;
            #endregion

            //虚拟商品校验
            Result checkVirtualRes = CheckVirtual(productList, requestModel);
            if (checkVirtualRes.Code != CodeEnum.Success)
            {
                result.Code = checkVirtualRes.Code;
                result.Message = checkVirtualRes.Message;
                return result;
            }
            //西瓜券校验
            Result checkXiGuaRes = CheckXiGuanCoupon(productList, requestModel);
            if (checkXiGuaRes.Code != CodeEnum.Success)
            {
                result.Code = checkXiGuaRes.Code;
                result.Message = checkXiGuaRes.Message;
                return result;
            }
            //校验店铺是否打烊
            Result checkShopClose = CheckShopClose(requestModel.MallID, productList.Where(x => x.MallID == requestModel.MallID).Select(x => x.ShopID).ToList());
            if (checkShopClose.Code != CodeEnum.Success)
            {
                result.Code = checkShopClose.Code;
                result.Message = checkShopClose.Message;
                return result;
            }
            var otherMallProducts = productList.Where(x => x.MallID > 0 && x.MallID != requestModel.MallID).ToList();
            if (otherMallProducts.Count > 0)
            {
                checkShopClose = CheckShopClose(otherMallProducts.Select(x => x.MallID).ToList(), otherMallProducts.Select(x => x.ShopID).ToList());
                if (checkShopClose.Code != CodeEnum.Success)
                {
                    result.Code = checkShopClose.Code;
                    result.Message = checkShopClose.Message;
                    return result;
                }
            }

            //跨境商品不能与其他商品合并下单
            Result res = CheckCrossBorderProduct(productList);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            //餐饮商品 校验
            res = CheckRepastProduct(requestModel, productList);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            //福禄商品校验
            res = CheckFuluProduct(requestModel, productList);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            var productExpands = expandRep.GetList(x => productIds.Contains(x.ProductId));
            if (productExpands.Exists(x => x.TiktokProductType != 0))
            {
                result.Code = CodeEnum.Error;
                result.Message = "部分商品仅支持抖音小程序下单";
                return result;
            }

            //存在需要物流的商品
            bool existsLogistics = requestModel.ProductModelList.Exists(x => x.DeliverType == DeliverType.Logistics);

            #region 获取其选择的收货地址
            Result<UserAddress> userAddrResult = GetUserAddress(requestModel.UserID, requestModel.AddrId, existsLogistics);
            if (userAddrResult.Code != CodeEnum.Success)
            {
                result.Code = userAddrResult.Code;
                result.Message = userAddrResult.Message;
                return result;
            }
            UserAddress userAddr = userAddrResult.Data;

            #endregion


            #region 获取相关运费信息
            var deliverTemplateIDs = productList.Where(x => x.ProductSource3TP != ProductSource3TP.ChengQuan && x.ProductSource3TP != ProductSource3TP.JDJingXuan).Select(x => x.DeliverTemplateID).ToList();
            Result<List<DeliverTemplateBModel>> deliverTempResult = GetDeliverTemplate(userAddr, deliverTemplateIDs);
            if (deliverTempResult.Code != CodeEnum.Success)
            {
                result.Code = deliverTempResult.Code;
                result.Message = deliverTempResult.Message;
                return result;
            }
            List<DeliverTemplateBModel> deliverModelList = deliverTempResult.Data;
            #endregion

            #region 获取商品规格数据

            //商品规格
            var specList = ProductBusiness.GetInstance.GetListByPVIds(propertyValueIds, productIds);
            var specDict = specList.ToDictionary(x => string.Format("{0}_{1}", x.ProductID, x.PropertyValueIds));
            var productSpecIds = specDict.Select(x => x.Value.ID).ToList();
            //商品规格对应的售价
            List<ProductSpecExpenses> specExpensesList = new List<ProductSpecExpenses>();
            List<ProductSpecExpenses> specExpensesListOnPcl = new List<ProductSpecExpenses>();
            using (UnitOfWork work = new UnitOfWork())
            {
                specExpensesList = work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(requestModel.MallID, productSpecIds).ToList();

                //其它项目导入到集团的商品
                var _productIds = productList.Where(x => x.GroupID > 0 && x.MallID > 0 && x.MallID != requestModel.MallID).Select(x => x.ID).ToList();

                var _specIds = specList.Where(x => !_productIds.Contains(x.ProductID)).Select(x => x.ID).ToList();
                if (_specIds.Count > 0)
                {
                    specExpensesListOnPcl = work.ProductSpecExpensesRep.GetListWhenPCL(_specIds).ToList();
                }

                var _specIdsList = specList.Where(x => _productIds.Contains(x.ProductID)).Select(x => x.ID).ToList();
                if (_specIdsList.Count > 0)
                {
                    var otherMallIds = productList.Where(x => x.GroupID > 0 && x.MallID > 0 && x.MallID != requestModel.MallID).Select(x => x.MallID).Distinct().ToList();
                    var otherMallSpecExpenses = work.ProductSpecExpensesRep.GetList(x => _specIdsList.Contains(x.ProductSpecID) && otherMallIds.Contains(x.MallID)).ToList();
                    //var query = (from a in work.ProductSpecExpensesRep.GetReadOnlyDbSet().AsNoTracking()
                    //             join b in work.ProductSpecRep.GetReadOnlyDbSet().AsNoTracking()
                    //             on a.ProductSpecID equals b.ID
                    //             where a.MallID == b.MallID && _specIdsList.Contains(b.ID) && a.MallID > 0
                    //             select a);
                    specExpensesListOnPcl.AddRange(otherMallSpecExpenses);
                }
            }

            #endregion

            #region 校验商品预约提货数据
            Result checkPickUp = CheckPrePickUp(requestModel.ProductModelList.Where(x => x.DeliverType == DeliverType.StorePickup).ToList(), productList);
            if (checkPickUp.Code != CodeEnum.Success)
            {
                result.Code = checkPickUp.Code;
                result.Message = checkPickUp.Message;
                return result;
            }
            #endregion


            #region 获取税费
            //因为目前只有京东全球购，且只会有一个SKU，故在此处直接获取总税费，实际上应该根据sku获取和存储到OrderDetail中
            List<Tuple<string, decimal, int>> tupList = (from a in requestModel.ProductModelList
                                                         join b in specList on a.ProductID equals b.ProductID
                                                         join c in specExpensesList on b.ID equals c.ProductSpecID
                                                         select new Tuple<string, decimal, int>(b.Code, c.Price, a.Quantity)).ToList();
            var getTaxInfoResult = GetJDWorldwideTaxInfo(requestModel.MallID, productList.First().ProductSource3TP, tupList, userAddr, true);
            if (getTaxInfoResult.Code != CodeEnum.Success)
            {
                result.Code = getTaxInfoResult.Code;
                result.Message = getTaxInfoResult.Message;
                return result;
            }
            double totalTax = getTaxInfoResult.Data.TotalTax;
            #endregion

            #region 清关信息验证
            Result customClearResult = CustomClearCheck(productList, requestModel.UserID, requestModel.IdentityName, requestModel.IdentityNo);
            if (customClearResult.Code != CodeEnum.Success)
            {
                result.Code = customClearResult.Code;
                result.Message = customClearResult.Message;
                return result;
            }
            #endregion

            //起售 限购验证
            List<QtyLimitBModel> qtyLimitList = (from p in productList
                                                 join r in requestModel.ProductModelList
                                                 on p.ID equals r.ProductID
                                                 select new QtyLimitBModel
                                                 {
                                                     ProductID = p.ID,
                                                     HasQtyLimit = p.HasQtyLimit,
                                                     PeriodLimitType = p.PeriodLimitType,
                                                     QtyLimit = p.QtyLimit,
                                                     QtyLimitType = p.QtyLimitType,
                                                     Quantity = r.Quantity
                                                 }).ToList();
            Result LimitCheck = CheckLimit(requestModel.MallID, requestModel.UserID, requestModel.ProductModelList.Select(x => new Tuple<long, int>(x.ProductID, x.Quantity)).ToList(), qtyLimitList);
            if (LimitCheck.Code != CodeEnum.Success)
            {
                result.Code = LimitCheck.Code;
                result.Message = LimitCheck.Message;
                return result;
            }

            #region 校验自提商品是否过了提货时间
            var checkResult = ProductBusiness.GetInstance.CheckProductOverPickUpTime(requestModel.MallID, requestModel.ProductModelList.Where(x => x.DeliverType == DeliverType.StorePickup).Select(x => x.ProductID).ToList());
            //判断用户是否选择自提方式 并且判断是否自提有效期时段是否已过 todo
            if (checkResult.Code != CodeEnum.Success)
            {
                var _productNames = productList.Where(x => checkResult.Data.Contains(x.ID)).Select(x => x.Name).Distinct().ToList();
                result.Code = CodeEnum.Error;
                result.Message = $"{string.Join(",", _productNames)} 商品提货有效期已过，请联系商家处理";
                return result;
            }
            #endregion

            #region 获取其绑定的分销员
            DistributionConfig(requestModel);
            #endregion

            #region 并发锁
            bool locked = OrderRep_Redis.LockeTake(requestModel.UserID, "OS");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            #endregion 

            //订单交易
            OrderTrade orderTradeModel = GetOrderTrade(requestModel.MallID, requestModel.UserID, nowTime, isOpenRebate);

            //订单列表
            /*
             *orderGroupByKeyFormat的格式化规范为：ShopID_渠道_物流枚举_发货方式
             *1：假设是快递则最后的发货方式为具体物流枚举
             *2：假设是自提则中间的物流枚举为空字符串
             *3：商户自建商品的渠道为0 
             */
            var orderGroupByKeyFormat = "{0}_{1}_{2}_{3}";
            Dictionary<string, Order> orderDictForShopAndTransportFormType = new Dictionary<string, Order>();
            //订单详情列表
            List<OrderDetail> orderDetailList = new List<OrderDetail>();

            var shopIds = productList.Select(x => x.ShopID).ToList();

            //获取商品对应的所有商户
            var mallIds = productList.Select(x => x.MallID).Distinct().ToList();
            mallIds.Add(requestModel.MallID);
            var shopList = ShopBusiness.GetInstance.GetListByIds(shopIds, mallIds);

            ////库存接口
            //List<DeductInventoryConfig> deductInventoryConfigList = DeductInventoryConfigRep.GetList(x => x.MallID == requestModel.MallID).ToList();

            //#region 提交的商品里出现多个第三方接口，暂不支持 _TODO
            //if (deductInventoryConfigList.Select(x => x.Type).Distinct().Count() > 1)
            //{
            //    result.Code = CodeEnum.NoSupportManyDeductInventoryConfig;
            //    result.Message = "提交的商品里出现多个第三方接口，暂不支持";
            //    return result;
            //}
            //DeductInventoryConfig deductInveConfig = deductInventoryConfigList.FirstOrDefault();
            //#endregion

            //会员验证

            var mallCardResult = GetCardNo(requestModel.UserID, requestModel.MallID);
            string cardNo = mallCardResult.Data?.CardNo ?? "";

            //库存校验
            Result checkStore = CheckStore(specList, requestModel, userAddr, productList);
            if (checkStore.Code != CodeEnum.Success)
            {
                //解除并发锁
                OrderRep_Redis.LockRelease(requestModel.UserID, "OS");
                result.Code = checkStore.Code;
                result.Message = checkStore.Message;
                return result;
            }

            //需要更新本地库存的商品ProductSpec列表<购买数量，ProductSpec>
            List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall = new List<Tuple<int, ProductSpecBModel>>();
            //需要更新本地保存的第三方库存的商品ProductSpec列表<购买数量，ProductSpec>
            List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Third = new List<Tuple<int, ProductSpecBModel>>();

            ////物流费用计算聚合（按照商品聚合）（key：商品ID，value：商品对应物流实体）
            //Dictionary<long, OrderConfirmDeliverBModel> deliverTypeDict = new Dictionary<long, OrderConfirmDeliverBModel>();
            /*
             * 物流费用计算聚合
             * 因为同一个商户下，不同商品在配置了同一个运费模板时，需要聚合在一起计算运费
             * 所以此处 聚合规格调整为：按照 商户加运费模板加运输方式 进行聚合
             * key：shopID_deliverTemplateID_DeliverType
             * 更新：因为引入JD等第三方商品后，需要按渠道来拆单，所以变更key
             * key: shopID_ChannelID_deliverTemplateID_DeliverType
             * value：运费实体集合
             */
            string deliverTypeDictKeyFormat = "{0}_{1}_{2}_{3}";
            Dictionary<string, OrderConfirmDeliverBModel> deliverTypeDict = new Dictionary<string, OrderConfirmDeliverBModel>();

            //订单关联的商品
            Dictionary<Order, //订单             
                List<long>    //商品ID
                > orderWithItemDict = new Dictionary<Order, List<long>>();

            //当前提交订单时需要的支付方式
            HavePay havePay = new HavePay();

            #region 获取秒杀价（只能用入参指定的秒杀活动，指定秒杀活动无效时，则相当于无秒杀）

            var propertyValueIdsDict = new Dictionary<string, long>();
            foreach (var item in requestModel.ProductModelList.Where(t => t.SeckillID > 0))
            {
                propertyValueIdsDict.Add(item.PropertyValueIds, item.SeckillID);
            }
            //调整秒杀价格库存
            var seckillPrices = SeckillBusiness.GetInstance.GetCurSeckillPrices(requestModel.MallID, propertyValueIdsDict, specList);

            #endregion

            #region 遍历提交购买的商品
            List<GroupPriceSModel> gPriceModels = new List<GroupPriceSModel>();
            #region 获取商户的基础配置
            var shopBaseConfigs = shopBaseConfigRep.GetList(o => shopIds.Contains(o.ShopID));
            #endregion
            foreach (var productModel in requestModel.ProductModelList)
            {
                var productSpec = specDict.GetValue(string.Format("{0}_{1}", productModel.ProductID, productModel.PropertyValueIds));
                #region 拼团价格获取和基础数据校验
                var groupPriceInfo = GroupBusiness.GetInstance.GetGroupPriceInfo(productModel.ProductID, productModel.PropertyValueIds, productModel.GAID, productModel.GLadderID, productModel.GOrderID, productSpec, requestModel.UserID, false);
                if (groupPriceInfo.Code != CodeEnum.Success)
                {
                    result.Code = groupPriceInfo.Code;
                    result.Message = groupPriceInfo.Message;
                    return result;
                }
                if (groupPriceInfo.Data != null)
                {
                    gPriceModels.Add(groupPriceInfo.Data);
                }
                #endregion

                #region 选购商品信息数据检查
                var product = productList.FirstOrDefault(i => i.ID == productModel.ProductID);
                Result productResult = ProductCheck(product, nowTime);
                if (productResult.Code != CodeEnum.Success)
                {
                    result.Code = productResult.Code;
                    result.Message = productResult.Message;
                    return result;
                }
                #endregion

                #region 选购商品Spec数据检查

                Result productSpecResult = ProductSpecCheck(product, productSpec, productModel);
                if (productSpecResult.Code != CodeEnum.Success)
                {
                    result.Code = productSpecResult.Code;
                    result.Message = productSpecResult.Message;
                    return result;
                }
                #endregion

                #region 京东速配检查，运力以及公里数校验

                if (productModel.TransportFormType == TransportFormType.JDSend)
                {
                    var checkJDSendResult = CheckJDSend(product.Name, product.MallID, product.ShopID, userAddr);
                    if (checkJDSendResult.Code != CodeEnum.Success)
                    {
                        result.Code = checkJDSendResult.Code;
                        result.Message = checkJDSendResult.Message;
                        return result;
                    }
                }

                #endregion

                //获取对应商户
                var shop = shopList.FirstOrDefault(x => x.ShopID == product.ShopID);
                //获取选购商品售价
                var productSpecExpenses = specExpensesList.Where(x => x.ProductSpecID == productSpec.ID).FirstOrDefault();
                var productSpecExpensesPCL = specExpensesListOnPcl.Where(x => x.ProductSpecID == productSpec.ID).FirstOrDefault();

                #region 获取选择的物流模板
                Result<DeliverTemplateBModel, DeliverTemplateDetail> deliverResult = GetDeliverTemplate(product, deliverModelList, existsLogistics, productModel);
                if (deliverResult.Code != CodeEnum.Success)
                {
                    result.Code = deliverResult.Code;
                    result.Message = deliverResult.Message;
                    return result;
                }
                DeliverTemplateBModel deliverTemplateModel = deliverResult.Data;
                DeliverTemplateDetail deliverInfoModel = deliverResult.Data2;
                #endregion

                //生成订单实体
                Order order = GetOrderEntity(mallconfig, product, productModel, orderGroupByKeyFormat, orderDictForShopAndTransportFormType, userAddr, shop, requestModel, nowTime, cardNo);

                #region 扣库存分类
                //if (deductInveConfig != null && deductInveConfig.Type != InventoryThirdType.Mall)
                //{
                //    order.InventoryThirdType = deductInveConfig.Type;
                //    specToUpdateQuaList_Third.Add(new Tuple<int, ProductSpecBModel>(productModel.Quantity, productSpec));
                //}
                //else
                //{
                //    order.InventoryThirdType = InventoryThirdType.Mall;
                //    specToUpdateQuaList_Mall.Add(new Tuple<int, ProductSpecBModel>(productModel.Quantity, productSpec));
                //}

                order.InventoryThirdType = InventoryThirdType.Mall;
                specToUpdateQuaList_Mall.Add(new Tuple<int, ProductSpecBModel>(productModel.Quantity, productSpec));
                #endregion

                #region 获取订单详情实体
                var orderDetailResult = GetOrderDetailEntity(product, productSpec, order, productSpecExpenses, productModel, orderDetailList, cardNo, shop.ShopCode, requestModel, nowTime, seckillPrices, groupPriceInfo.Data, totalTax);
                if (orderDetailResult.Code != CodeEnum.Success)
                {
                    result.Code = orderDetailResult.Code;
                    result.Message = orderDetailResult.Message;
                    return result;
                }

                OrderDetail orderDetail = orderDetailResult.Data;
                #endregion

                //订单关联商品ID
                if (!orderWithItemDict.ContainsKey(order))
                {
                    orderWithItemDict[order] = new List<long>();
                }
                orderWithItemDict[order].Add(product.ID);

                //运费处理
                decimal? costprice = productSpecExpensesPCL != null ? productSpecExpensesPCL.CostPrice : productSpecExpenses.CostPrice;
                GetDeliverInfo(deliverTypeDict, deliverTypeDictKeyFormat, product, productSpecExpenses.SumPrice, costprice, productModel, deliverTemplateModel, deliverInfoModel, productSpec);

                // Order实体赋值
                OrderInit(order, orderDetail, shopBaseConfigs);

            }
            #endregion

            //验证起送价
            Result startAmountRes = CheckStartAmount(requestModel.MallID, orderDictForShopAndTransportFormType, orderDetailList, requestModel.DeliveryInfo);
            if (startAmountRes.Code != CodeEnum.Success)
            {
                OrderRep_Redis.LockRelease(requestModel.UserID, "OS");
                result.Code = startAmountRes.Code;
                result.Message = startAmountRes.Message;
                return result;
            }
            var groupCheckRes = CheckGroupAcoount(requestModel, mallconfig, orderDictForShopAndTransportFormType);
            if (groupCheckRes.Code != CodeEnum.Success)
            {
                OrderRep_Redis.LockRelease(requestModel.UserID, "OS");
                result.Code = groupCheckRes.Code;
                result.Message = groupCheckRes.Message;
                return result;
            }
            List<PlatformBrokerageConfig> platformBrokerageConfigList = groupCheckRes.Data;

            // 券核销 并计算优惠详细信息
            var list = new PromotionDetailList();

            Result<Tuple<List<OrderPromotionDetail>, Dictionary<long, decimal>, Dictionary<string, decimal>>> promotionList = GetPromotions(requestModel, orderTradeModel, orderDictForShopAndTransportFormType, seckillPrices, gPriceModels, mallconfig, orderDetailList, out list, platformBrokerageConfigList: platformBrokerageConfigList);
            if (promotionList.Code != CodeEnum.Success)
            {
                OrderRep_Redis.LockRelease(requestModel.UserID, "OS");
                result.Code = promotionList.Code;
                result.Message = promotionList.Message;
                return result;
            }

            //计算物流价格
            //（可能需要）将商品价格替换为优惠后的金额
            DeliverToPromition(deliverTypeDict, orderDetailList);
            var deliverTypeDictRes = DeliverTemplateBusiness.GetInstance.CalculateFreight(deliverTypeDict, userAddr);
            if (deliverTypeDictRes.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                OrderRep_Redis.LockRelease(requestModel.UserID, "OS");
                result.Code = deliverTypeDictRes.Code;
                result.Message = deliverTypeDictRes.Message;
                return result;
            }
            deliverTypeDict = deliverTypeDictRes.Data;

            //重新计算订单主表的总金额
            GetOrderTotal(orderDictForShopAndTransportFormType, orderDetailList, promotionList.Data.Item1);

            // 将打包费添加到相关字段,一定要在优惠计算之后，保证打包费不影响优惠计算,打包费不参与任何优惠
            GetOrderParkingFee(orderDictForShopAndTransportFormType, orderDetailList);

            #region 汇总订单金额
            //这里会计算运费 以及totalprice3得价格
            var sumResult = PriceSum(orderDictForShopAndTransportFormType, deliverTypeDict, orderWithItemDict, orderTradeModel);
            if (sumResult.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = sumResult.Code;
                result.Message = sumResult.Message;
                return result;
            }
            #endregion



            #region 提取支付方式
            if (orderTradeModel.TotalAmount > 0)
            {
                havePay.HaveCash = true;
            }
            if (orderTradeModel.TotalPoints > 0)
            {
                havePay.HavePoint = true;
            }
            #endregion

            #region order的支付方式处理
            foreach (var orderValue in orderDictForShopAndTransportFormType.Values)
            {
                orderValue.PayType = PayType.NoSelect;
                orderValue.MemberPay = havePay.HavePoint;
            }
            #endregion

            orderTradeModel.PayType = PayType.NoSelect;
            orderTradeModel.MemberPay = havePay.HavePoint;

            orderTradeModel.Status = Status.Normal;
            orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processing);

            #region 有积分抵扣时 先判断用户积分是否充足
            //string err = string.Empty;
            var checkPointResult = CheckPoint(havePay, mallCardResult, requestModel.promotionData, orderTradeModel, requestModel.UserID, requestModel.MallID, requestModel.UseBonus);
            if (checkPointResult.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = checkPointResult.Code;
                result.Message = checkPointResult.Message;
                return result;
            }
            #endregion

            #region 保存订单交易数据
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTradeModel = work.OrderTradeRep.Insert(orderTradeModel);
                work.Save();
            }
            if (orderTradeModel == null || orderTradeModel.ID == 0)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = CodeEnum.Error;
                result.Message = "提交订单失败";
                return result;
            }
            #endregion

            string errMessage = string.Empty;


            #region Mall库存，扣除猫酷库存
            var mallcooInventoryResult = MallcooInventory(requestModel.MallID, productList, specToUpdateQuaList_Mall, orderTradeModel
                , orderDictForShopAndTransportFormType, orderDetailList, orderWithItemDict, mallconfig);
            if (mallcooInventoryResult.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = mallcooInventoryResult.Code;
                result.Message = mallcooInventoryResult.Message;
                return result;
            }

            #endregion

            #region 保存优惠详情
            //保存订单优惠详情  重新赋值orderId
            //var initOPDetailRes = GetOrderPromotionDetail(requestModel, list, orderDetailList, seckillPrices, isOpenRebate);
            SaveOrderPromotion(promotionList.Data.Item1, orderDetailList, gPriceModels, mallconfig);
            #endregion

            //记录用户购买商品数量
            GetProductRecordBusiness.GetInstance.QtyLimitUpdateCount(requestModel.MallID, requestModel.UserID, qtyLimitList);




            //保存渠道码信息
            SaveChannelCode(requestModel.ProductModelList, orderDetailList, productList, requestModel.RechargeMobile, productExpands);

            //新增订单交易扩展信息
            AddOrderTradeExpand(mallconfig, orderTradeModel, orderWithItemDict, requestModel.GdtVid, requestModel.AgreementType);

            //处理订单拓展信息
            SaveOrderExpand(orderTradeModel, requestModel, orderDictForShopAndTransportFormType.Values.ToList(), mallconfig, productExpands, shopBaseConfigs, orderDetailList);

            #region 保存订单商品快照
            SaveOrderSnpshoot(orderTradeModel.OrderTradeNo, productList);
            #endregion

            #region 保存订单明细的物流模板重要信息
            SaveDeliverTemplate(deliverModelList, orderDetailList, productList);
            #endregion

            #region 现金支付（创建支付单）

            var cashPayResult = CashPayMain(orderTradeModel, orderDetailList, requestModel, havePay, nowTime, orderWithItemDict, mallconfig, promotionList.Data.Item2, promotionList.Data.Item3, shopBaseConfigs, isOpenRebate, platformBrokerageConfigList);
            #endregion
            if (cashPayResult.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = cashPayResult.Code;
                result.Message = cashPayResult.Message;
                AddUnPayOrderCancelTask(orderDictForShopAndTransportFormType.Values.ToList(), 1);
                return result;
            }
            #region 积分支付
            //如果商品是混合支付（xx元+xx积分），则必须要先创建支付单成功，若不是混合支付，则按正常流程走
            if (cashPayResult.Code == CodeEnum.Success)
            {
                errMessage = MemberPointPay(cardNo, orderTradeModel, orderDetailList, orderDictForShopAndTransportFormType, requestModel, havePay, nowTime);
            }
            #endregion
            #region 不需要支付
            if (!havePay.HavePoint && !havePay.HaveCash)
            {
                OrderNoPay(orderTradeModel, requestModel.MallID, nowTime, orderDetailList, orderDictForShopAndTransportFormType, cardNo, shopBaseConfigs, requestModel.ProductModelList, requestModel.DeliveryInfo);
            }
            #endregion

            #region 订单相关流程已经处理完成，更新所有订单的处理状态
            var orderCompleteResult = OrderComplete(requestModel.UserID, requestModel.UserName, errMessage, orderTradeModel, orderDetailList, orderDictForShopAndTransportFormType);

            bool isJDInternationalTrade = orderWithItemDict.All(x => x.Key.ProductSource3TP == ProductSource3TP.JDInternational);
            if (isJDInternationalTrade && orderTradeModel.TotalAmount > 5000)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = CodeEnum.Error;
                result.Message = "跨境商品订单总额不能超过5000元";
                AddUnPayOrderCancelTask(orderDictForShopAndTransportFormType.Values.ToList());
                return result;
            }
            if (orderCompleteResult.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = orderCompleteResult.Code;
                result.Message = orderCompleteResult.Message;
                AddUnPayOrderCancelTask(orderDictForShopAndTransportFormType.Values.ToList());
                return result;
            }
            #endregion


            //清除购物车中的商品
            ShoppingCarClear(requestModel.ShoppingCartIdsStr, requestModel.UserID);

            //无金额直接交易成功
            if (!havePay.HaveCash)
            {
                // 添加支付成功事件
                orderEventTaskRep.AddTask(orderTradeModel.MallID, orderTradeModel.ID, OrderEventType.Paid);

                //无现金支付 更新优惠明细的 OrderTime值
                orderPromotionDetailRep.UpdateOrderPromotion(orderDetailList.Select(x => x.OrderID).ToList());
            }

            //解除并发锁
            OrderRep_Redis.LockRelease(requestModel.UserID, "OS");

            //添加order未支付 15分钟后自动取消任务 （需要金额支付的情况）
            if (havePay.HaveCash)
            {
                AddUnPayOrderCancelTask(orderDictForShopAndTransportFormType.Values.ToList());
            }
            //保存预约提货相关数据，自提信息会在支付成功后写入以及拼团成功写入
            SavePrePickUpData(orderTradeModel, requestModel.ProductModelList, orderDictForShopAndTransportFormType.Values.ToList(), requestModel.DeliveryInfo);
            result.Data.OrderTrade = orderTradeModel;
            if (requestModel.OrderType == OrderType.Group)
            {
                result.Data.Order = orderDictForShopAndTransportFormType.Values.FirstOrDefault();
            }

            //添加订阅消息授权记录
            msgAuthApplyRecordRep.InsertRecord(orderTradeModel.MallID, orderTradeModel.UID, orderTradeModel.ID, Enum.SubscribeMsgNodeType.Order_Pay, requestModel.MsgAuthApplyId);

            //卡券类商品 保存资金解冻配置
            SaveThawConfig(orderDictForShopAndTransportFormType.Values.ToList());

            //订单生成任务，保存订单优惠类型
            SaveOrderCreateTask(orderTradeModel.MallID, orderTradeModel.ID);

            //生成抖音下单所需 参数
            //result.Data.TiktokOrderParam = SetTiktokOrderParam(orderTradeModel, orderDictForShopAndTransportFormType,orderDetailList);
            return result;
        }

        /// <summary>
        /// 集团渠道账户配置校验
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="mallconfig"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <returns></returns>
        private Result<List<PlatformBrokerageConfig>> CheckGroupAcoount(OrderSubmitSModel requestModel, MallConfig mallconfig, Dictionary<string, Order> orderDictForShopAndTransportFormType)
        {
            var result = new Result<List<PlatformBrokerageConfig>>();
            result.Data = new List<PlatformBrokerageConfig>();
            var groupChannelIds = orderDictForShopAndTransportFormType.Values.Where(x => (x.SourceMallID > 0 || (x.SourceMallID == 0 && x.GroupID > 0)) && x.ChannelID > 0).Select(x => x.ChannelID).Distinct().ToList();
            if (groupChannelIds.Count == 0)
            {
                return result;
            }
            var platformBrokerageConfigList = platformBrokerageConfigRep.GetByChannelIds(mallconfig.GroupID, mallconfig.MallID, groupChannelIds);
            //var platformBrokerageDict = platformBrokerageConfigList.GroupBy(x => x.ProductChannelID).ToDictionary(x => x.Key, x => x.Select(x => x.MchID).ToList());
            if (platformBrokerageConfigList.Count != groupChannelIds.Count)
            {
                result.Code = CodeEnum.Error;
                result.Message = "收款账号配置错误，请联系商场人员";
                return result;
            }
            result.Data = platformBrokerageConfigList;
            return result;
        }

        /// <summary>
        /// 福禄商品验证
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        private Result CheckFuluProduct(OrderSubmitSModel requestModel, List<Product> productList)
        {
            Result result = new Result();
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.Fulu) && !productList.All(x => x.ProductSource3TP == ProductSource3TP.Fulu))
            {
                result.Code = CodeEnum.Error;
                result.Message = "跨境商品暂不支持与其他商户商品合并结算";
                return result;
            }

            return result;
        }

        /// <summary>
        /// 餐饮商品校验
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        private Result CheckRepastProduct(OrderSubmitSModel requestModel, List<Product> productList)
        {
            Result result = new Result();
            if (!productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut))
            {
                return result;
            }
            if (productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut) && productList.Exists(x => x.ProductPrepaidType != ProductPrepaidType.TakeOut))
            {
                result.Code = CodeEnum.Error;
                result.Message = "餐饮商品不能与其它商品一起下单";
                return result;
            }
            if (requestModel.DeliveryInfo == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择配送方式";
                return result;
            }
            requestModel.ProductModelList.ForEach(x => x.DeliverType = DeliverType.StorePickup);

            if (requestModel.DeliveryInfo.TransportForm != 0 && requestModel.DeliveryInfo.TransportForm != TransportFormType.DineIn && requestModel.DeliveryInfo.TransportForm != TransportFormType.JustInTime)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择正确的配送方式";
                return result;
            }
            if (string.IsNullOrWhiteSpace(requestModel.DeliveryInfo.PickUpStartTime) || string.IsNullOrWhiteSpace(requestModel.DeliveryInfo.PickUpEndTime) || requestModel.DeliveryInfo.PickUpDay < 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择预约时间";
                return result;
            }
            if (requestModel.DeliveryInfo.TransportForm == TransportFormType.JustInTime && requestModel.DeliveryInfo.PickUpAddrID <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择自提点";
                return result;
            }

            TimeSpan? startTime = null;
            try
            {
                startTime = TimeSpan.Parse(requestModel.DeliveryInfo.PickUpStartTime);
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误，预约提货时间有误";
                return result;
            }
            if (startTime == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误，预约提货时间有误";
                return result;
            }
            TimeSpan? endTime = null;
            try
            {
                endTime = TimeSpan.Parse(requestModel.DeliveryInfo.PickUpEndTime);
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误，预约提货时间有误";
                return result;
            }
            if (endTime == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误，预约提货时间有误";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 计算起送价
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Result CheckStartAmount(long mallID, Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailList, DeliveryMode deliveryInfo)
        {
            var result = new Result();
            if (!orderDetailList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut) || deliveryInfo.TransportForm != TransportFormType.JustInTime)
            {
                return result;
            }
            var shopId = orderDetailList.FirstOrDefault().ShopID;
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mallID, shopId) ?? new ShopBaseConfig();
            if (shopBaseConfig.StartAmount <= 0)
            {
                return result;
            }
            decimal orderAmount = orderDictForShopAndTransportFormType.Sum(x => x.Value.TotalPrice) + orderDetailList.Sum(x => x.ParkingFee);
            if (orderAmount < shopBaseConfig.StartAmount)
            {
                result.Code = CodeEnum.Error;
                result.Message = $"差{shopBaseConfig.StartAmount - orderAmount}起送";
            }
            return result;
        }

        /// <summary>
        /// 保存物流模板重要信息
        /// </summary>
        /// <param name="deliverModelList"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="productList"></param>
        private void SaveDeliverTemplate(List<DeliverTemplateBModel> deliverModelList, List<OrderDetail> orderDetailList, List<Product> productList)
        {
            if (deliverModelList == null || !deliverModelList.Any() || orderDetailList == null || !orderDetailList.Any() || productList == null || !productList.Any())
            {
                return;
            }

            foreach (OrderDetail orderDetail in orderDetailList)
            {
                Product product = productList.FirstOrDefault(x => x.ID == orderDetail.ProductID);
                if (product == null)
                {
                    continue;
                }

                DeliverTemplateBModel deliverTempModel = deliverModelList.FirstOrDefault(x => x.DeliverTemplate.ID == product.DeliverTemplateID);
                if (deliverTempModel == null)
                {
                    continue;
                }

                //保存物流模板重要信息
                orderDetailExpandRep.UpdateForDeliverTemp(orderDetail.ID, product.DeliverTemplateID, deliverTempModel.DeliverTemplate.ShoulderFreightType, deliverTempModel.DeliverTemplate.SatisfyPinkageType);
            }
        }

        #region 将物流上记录的商品总价格替换为优惠后的金额

        /// <summary>
        /// 获取用于物流费用计算的商品优惠价格
        /// </summary>
        /// <param name="result"></param>
        /// <param name="orderConfirmModel"></param>
        /// <returns></returns>
        public Result<Dictionary<string, List<OrderConfirmDeliverBModel>>> CalculateFreightForPromition(Result<List<OrderConfirmProductBModel>, UserAddress, Dictionary<string, List<OrderConfirmDeliverBModel>>, OrderConfirmJudgeBModel, OrderConfirmTaxInfoBModel> result, OrderConfirmResponse orderConfirmModel)
        {
            //将商品价格替换为优惠后的金额
            List<OrderDetail> orderDetailForDeliverList = new List<OrderDetail>();
            foreach (var product in orderConfirmModel.OrderConfirmProductList)
            {
                decimal totalPrice;
                //秒杀和非秒杀使用的最终商品价格字段不一样，所以要单独判断
                if (product.ProductSpecPrice2 >= 0 || product.ProductSpecBonus2 > 0)
                {
                    totalPrice = product.ProductSpecPrice2 * product.Quantity;
                }
                else
                {
                    totalPrice = product.ProductSpecPrice * product.Quantity;
                }

                orderDetailForDeliverList.Add(new OrderDetail()
                {
                    ProductID = product.ProductID,
                    PropertyValueIds = product.PropertyValueIds,
                    SubTotalPrice = totalPrice
                });
            }
            OrderBusiness.GetInstance.DeliverToPromition(result.Data3, orderDetailForDeliverList);
            //餐饮订单不需要计算物流费用
            if (result.Data.Exists(x => x.Product.ProductPrepaidType == ProductPrepaidType.TakeOut))
            {
                var res = new Result<Dictionary<string, List<OrderConfirmDeliverBModel>>>();
                res.Data = result.Data3;
                return res;
            }
            //计算物流价格
            var CalculateFreightRes = DeliverTemplateBusiness.GetInstance.CalculateFreight(result.Data3, result.Data2);
            return CalculateFreightRes;
        }

        /// <summary>
        /// 将物流上记录的商品总价格替换为优惠后的金额
        /// </summary>
        /// <param name="deliverDic"></param>
        /// <param name="orderDetailList"></param>
        public void DeliverToPromition(Dictionary<string, List<OrderConfirmDeliverBModel>> deliverDic, List<OrderDetail> orderDetailList)
        {
            foreach (var dt in deliverDic.Values)
            {
                foreach (var ftm in dt)
                {
                    if (ftm.ShoulderFreightType != ShoulderFreightType.CustomFreight || ftm.SatisfyPinkageType != SatisfyPinkageType.DiscountPrice)
                    {
                        continue;
                    }

                    List<OrderDetail> odForProductList = orderDetailList.Where(x => ftm.ProductIDList.Contains(x.ProductID)).ToList();

                    // - DiscountPrice 是因为积分动态抵扣的情况下该字段表示要减少的金额，其它情况无值
                    ftm.SumSkuMarketPrice = odForProductList.Sum(x => x.SubTotalPrice) - odForProductList.Sum(x => (decimal)x.DiscountPrice);
                }
            }
        }

        /// <summary>
        /// 将物流上记录的商品总价格替换为优惠后的金额
        /// </summary>
        /// <param name="deliverDic"></param>
        /// <param name="orderDetailList"></param>
        public void DeliverToPromition(Dictionary<string, OrderConfirmDeliverBModel> deliverDic, List<OrderDetail> orderDetailList)
        {
            Dictionary<string, List<OrderConfirmDeliverBModel>> deliverListDic = new Dictionary<string, List<OrderConfirmDeliverBModel>>();

            foreach (var dt in deliverDic)
            {
                deliverListDic.Add(dt.Key, new List<OrderConfirmDeliverBModel>() { dt.Value });
            }

            DeliverToPromition(deliverListDic, orderDetailList);
        }
        #endregion

        /// <summary>
        /// 西瓜券校验
        /// </summary>
        /// <param name="productList"></param>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        private Result CheckXiGuanCoupon(List<Product> productList, OrderSubmitSModel requestModel)
        {
            var result = new Result();
            if (productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.Coupon && x.ProductPlatform == ProductPlatformEnum.XGCoupon) && productList.Exists(x => x.ProductPrepaidType != ProductPrepaidType.Coupon || x.ProductPlatform != ProductPlatformEnum.XGCoupon))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "当前商品不支持合并下单";
                return result;
            }
            if (productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.Coupon && x.ProductPlatform == ProductPlatformEnum.XGCoupon) && requestModel.AgreementType != 1)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "请同意相关隐私协议";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 生成抖音下单所需 参数
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string SetTiktokOrderParam(OrderTrade orderTradeModel, Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailList)
        {
            var order = orderDictForShopAndTransportFormType.Values.FirstOrDefault();
            if (order.DataSource != DataSource.TiktokApplet)
            {
                return string.Empty;
            }

            var param = new TiktokCreateOrderModel();
            var orderDetail = orderDetailList.FirstOrDefault();
            ProductDeliveryChannels productDeliveryChannel = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                productDeliveryChannel = work.ProductDeliveryChannels.Get(x => x.ProductID == orderDetail.ProductID && x.Status != Status.Deleted && !x.IsDeleted);
            }
            var photo = PhotoBusiness.GetInstance.GetDefaultPhoto(orderDetail.ProductID, ShoppingMall.Enum.PhotoType.ProductPhoto);
            param.goodsList.Add(new Goods
            {
                goodsId = productDeliveryChannel?.ThirdProductID ?? "",
                goodsName = orderDetail.ProductName,
                price = orderDetail.Price * 100,
                quantity = orderDetail.Quantity,
                goodsPhoto = ImageUtility.GetPhotoUrl(photo?.Url ?? "")
            });
            param.note = order.ClientRemark;
            param.payment.totalAmount = orderTradeModel.TotalAmount * 100;
            param.callbackData.pay_order_id = orderTradeModel.PayOrderID;

            return JsonConvert.SerializeObject(param);
        }

        /// <summary>
        /// 虚拟商品校验
        /// </summary>
        /// <param name="productList"></param>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        private Result CheckVirtual(List<Product> productList, OrderSubmitSModel requestModel)
        {
            var result = new Result();
            if (productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.Virtual && x.ProductPlatform == ProductPlatformEnum.Fulu))
            {
                foreach (var item in requestModel.ProductModelList)
                {
                    item.DeliverType = DeliverType.Virtual;
                }
                if (productList.Exists(x => x.ProductPrepaidType != ProductPrepaidType.Virtual || x.ProductPlatform != ProductPlatformEnum.Fulu))
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "当前商品不支持合并下单";
                    return result;
                }
                //var recharge = requestModel.RechargeList?.FirstOrDefault(x => x.Code.ToLower() == "chargeaccount") ?? null;
                //if (productList.Exists(x => x.PlatformLimitType == PlatformLimitTypeEnum.OrderUser) && recharge != null && recharge.Value == requestModel.Mobile)
                //{
                //    result.Code = CodeEnum.ParameterError;
                //    result.Message = "仅支持当前用户手机号充值";
                //    return result;
                //}
                return result;
            }
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.ChengQuan) && productList.Exists(x => x.ProductSource3TP != ProductSource3TP.ChengQuan))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "充值商品不支持合并下单";
                return result;
            }
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.ChengQuan) && string.IsNullOrEmpty(requestModel.RechargeMobile))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "请填写充值账号";
                return result;
            }
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.JDJingXuan) && productList.Exists(x => x.ProductSource3TP != ProductSource3TP.JDJingXuan))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "充值商品不支持合并下单";
                return result;
            }
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.JDJingXuan) && string.IsNullOrEmpty(requestModel.RechargeMobile))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "请填写充值账号";
                return result;
            }
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.ChengQuan || x.ProductSource3TP == ProductSource3TP.JDJingXuan))
            {
                foreach (var item in requestModel.ProductModelList)
                {
                    item.DeliverType = DeliverType.Virtual;
                }
            }
            if (!productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.Virtual && x.ProductPlatform == ProductPlatformEnum.AllinPay))
            {
                return result;
            }
            if (productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.Virtual && x.ProductPlatform == ProductPlatformEnum.AllinPay) && productList.Exists(x => x.ProductPrepaidType != ProductPrepaidType.Virtual || x.ProductPlatform != ProductPlatformEnum.AllinPay))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "当前商品不支持合并下单";
                return result;
            }
            if (string.IsNullOrEmpty(requestModel.RechargeMobile))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "请填写充值手机号";
                return result;
            }
            requestModel.RechargeMobile = requestModel.RechargeMobile.Trim();
            if (productList.Exists(x => x.PlatformLimitType == PlatformLimitTypeEnum.OrderUser) && requestModel.RechargeMobile != requestModel.Mobile)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "仅支持当前用户手机号充值";
                return result;
            }

            foreach (var item in requestModel.ProductModelList)
            {
                item.DeliverType = DeliverType.Virtual;
            }
            return result;
        }

        /// <summary>
        /// 添加打包费
        /// </summary>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        private void GetOrderParkingFee(Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailList)
        {
            foreach (var item in orderDictForShopAndTransportFormType.Values)
            {
                item.TotalPrice += item.ParkingFee;
                item.TotalPrice2 += item.ParkingFee;
                item.TotalPrice3 += item.ParkingFee;
            }
            foreach (var orderDetail in orderDetailList)
            {
                orderDetail.SubTotalPrice += orderDetail.ParkingFee;
                orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.ParkingFee + Convert.ToDecimal(orderDetail.SubTotalPrice2));
            }
        }

        /// <summary>
        /// 校验跨境商品 不能与其他的商品合并支付
        /// </summary>
        /// <param name="productList"></param>
        /// <returns></returns>
        private Result CheckCrossBorderProduct(List<Product> productList)
        {
            Result result = new Result();
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.JDInternational) && !productList.All(x => x.ProductSource3TP == ProductSource3TP.JDInternational))
            {
                result.Code = CodeEnum.Error;
                result.Message = "跨境商品暂不支持与其他商户商品合并结算";
                return result;
            }
            if (productList.Exists(x => x.ProductSource3TP == ProductSource3TP.JDWorldwide) && !productList.All(x => x.ProductSource3TP == ProductSource3TP.JDWorldwide))
            {
                result.Code = CodeEnum.Error;
                result.Message = "跨境商品暂不支持与其他商户商品合并结算";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 订单生成任务
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void SaveOrderCreateTask(long mallId, long orderTradeId)
        {
            orderCreateEventTaskRep.Insert(new OrderCreateEventTask(mallId, orderTradeId));
        }

        /// <summary>
        /// 保存预约提货相关数据
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="productModelList"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void SavePrePickUpData(OrderTrade orderTradeModel, List<OrderProductSModel> productModelList, List<Order> orders, DeliveryMode deliveryInfo)
        {
            var list = new List<OrderPrePickUpRecord>();
            if (orders.Exists(x => x.OrderType == OrderType.TakeOut))
            {
                foreach (var item in productModelList)
                {
                    var entity = new OrderPrePickUpRecord(orderTradeModel.MallID, orderTradeModel.ID);
                    entity.PickUpDay = deliveryInfo.PickUpDay;
                    entity.PickUpStartTime = deliveryInfo.PickUpStartTime;
                    entity.PickUpEndTime = deliveryInfo.PickUpEndTime;
                    entity.PickUpAddrID = deliveryInfo.PickUpAddrID;
                    entity.TransportForm = deliveryInfo.TransportForm;
                    entity.ProductID = item.ProductID;
                    list.Add(entity);
                }
                orderPrePickUpRecordRep.InsertBatch(list);
                return;
            }
            var productModels = productModelList.Where(x => x.DeliverType == DeliverType.StorePickup && x.PickUpAddrID > 0).ToList();
            if (productModels.Count == 0)
            {
                return;
            }

            foreach (var item in productModels)
            {
                var entity = new OrderPrePickUpRecord(orderTradeModel.MallID, orderTradeModel.ID);
                entity.PickUpDay = item.PickUpDay;
                entity.PickUpStartTime = item.PickUpStartTime;
                entity.PickUpEndTime = item.PickUpEndTime;
                entity.PickUpAddrID = item.PickUpAddrID;
                entity.ProductID = item.ProductID;
                list.Add(entity);
            }
            orderPrePickUpRecordRep.InsertBatch(list);
        }

        /// <summary>
        /// 校验预约提货相关信息
        /// </summary>
        /// <param name="orderProductSModels"></param>
        /// <returns></returns>
        private Result CheckPrePickUp(List<OrderProductSModel> orderProductSModels, List<Product> productList)
        {
            if (orderProductSModels.Count == 0 || productList.Exists(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut)) { return new Result(); }

            var productIDs = orderProductSModels.Select(x => x.ProductID).Distinct().ToList();
            var list = ProductPickUpConfigBusiness.GetInstance.GetList(productIDs).Where(x => x.TimeType == PickUpTimeType.PreBookHour || x.TimeType == PickUpTimeType.PreBookDay).ToList();
            if (list.Count == 0) { return new Result(); }
            var result = new Result();
            foreach (var item in list)
            {
                var smodel = orderProductSModels.FirstOrDefault(x => x.ProductID == item.ProductID);
                //if (string.IsNullOrEmpty(smodel.PickUpStartTime) || string.IsNullOrEmpty(smodel.PickUpEndTime) || smodel.PickUpDay < 0 || smodel.PickUpAddrID <= 0)
                if (smodel.PickUpAddrID <= 0)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "请选择自提预约相关信息";
                    return result;
                }
                TimeSpan? startTime = null;
                //try
                //{
                //    startTime = TimeSpan.Parse(smodel.PickUpStartTime);
                //}
                //catch (Exception ex)
                //{
                //    result.Code = CodeEnum.ParameterError;
                //    result.Message = "参数错误，预约提货时间有误";
                //    return result;
                //}
                //if (startTime == null)
                //{
                //    result.Code = CodeEnum.ParameterError;
                //    result.Message = "参数错误，预约提货时间有误";
                //    return result;
                //}
                //TimeSpan? endTime = null;
                //try
                //{
                //    endTime = TimeSpan.Parse(smodel.PickUpEndTime);
                //}
                //catch (Exception ex)
                //{
                //    result.Code = CodeEnum.ParameterError;
                //    result.Message = "参数错误，预约提货时间有误";
                //    return result;
                //}
                //if (endTime == null)
                //{
                //    result.Code = CodeEnum.ParameterError;
                //    result.Message = "参数错误，预约提货时间有误";
                //    return result;
                //}
            }

            return result;
        }


        /// <summary>
        /// 新增订单交易扩展信息
        /// </summary>
        /// <param name="mallconfig"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="agreementType">同意协议类型</param>
        private void AddOrderTradeExpand(ShoppingMall.Entity.MallConfig mallconfig, OrderTrade orderTradeModel, Dictionary<Order, List<long>> orderWithItemDict, string gdtVid, int agreementType)
        {
            //新增订单交易对应的扩展信息
            Order firstOrder = orderWithItemDict.Keys.First();
            OrderTradeExpand otExpand = new OrderTradeExpand(mallconfig.MallID, orderTradeModel.ID, mallconfig.ProductMoney, mallconfig.ProductBonus);
            if (firstOrder.ProductSource3TP == ProductSource3TP.JDInternational || firstOrder.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                var config = platformBrokerageConfigRep.GetOne(firstOrder.MallID, firstOrder.ChannelID) ?? new PlatformBrokerageConfig();
                otExpand.JDInternationalShopID = config.MchID;
                if (config.AccountType == PayAccountType.SingleShop)
                {
                    otExpand.JDInternationalShopID = config.ShopIDList?.FirstOrDefault() ?? 0;
                }
            }
            otExpand.GdtVid = gdtVid;
            otExpand.AgreementType = agreementType;
            orderTradeExpandRep.Add(otExpand);
        }

        /// <summary>
        /// 获取其对应的分销员和分销活动
        /// </summary>
        /// <param name="requestModel"></param>
        private void DistributionConfig(OrderSubmitSModel requestModel)
        {
            //获取分销配置
            DistributionConfig disConfig = ShoppingMall.General.GeneralService.DistributionService.GetInstance.GetConfigByMall(requestModel.MallID);
            string bingdingDisNo = GetDisBinding(requestModel.MallID, requestModel.UserID, "", disConfig);
            foreach (OrderProductSModel productModel in requestModel.ProductModelList)
            {
                if (!string.IsNullOrWhiteSpace(bingdingDisNo))
                {
                    productModel.DistributerNo = bingdingDisNo;
                }
                //获取其对应的DaID
                productModel.DAID = GetDaID(requestModel.MallID, requestModel.UserID, productModel.DAID, productModel.PropertyValueIds, disConfig);
            }
        }


        /// <summary>
        /// 优惠核销 返回优惠明细
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="seckillPrices"></param>
        /// <param name="gPriceModels"></param>
        /// <param name="mallconfig"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="foldMember">是否支持叠加会员折扣</param>
        /// <returns></returns>
        public Result<Tuple<List<OrderPromotionDetail>, Dictionary<long, decimal>, Dictionary<string, decimal>>> GetPromotions(OrderSubmitSModel requestModel,
            OrderTrade orderTradeModel, Dictionary<string, Order> orderDictForShopAndTransportFormType,
            List<SeckillPricesSModel> seckillPrices, List<GroupPriceSModel> gPriceModels, ShoppingMall.Entity.MallConfig mallconfig,
            List<OrderDetail> orderDetailList, out PromotionDetailList list, bool foldMember = false, List<PlatformBrokerageConfig> platformBrokerageConfigList = null)
        {
            list = new PromotionDetailList();
            var result = new Result<Tuple<List<OrderPromotionDetail>, Dictionary<long, decimal>, Dictionary<string, decimal>>>();

            var res = DeductPromtion(requestModel.promotionData, orderDetailList, orderTradeModel.OrderTradeNo, orderTradeModel.ID, requestModel.UserID, requestModel.MallID, requestModel.ProductModelList, mallconfig, requestModel.UseBonus);
            if (!res.Item1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "券核销失败";
                return result;
            }
            list = res.Item2;
            //如果有积分抵扣需要重新计算优惠金额
            if (res.Item3) { GetOrderRecount(orderDictForShopAndTransportFormType, orderDetailList); }

            var promotionList = GetOrderPromotionDetail(requestModel, orderDictForShopAndTransportFormType.Values.ToList(), list, orderDetailList, seckillPrices, gPriceModels, mallconfig, foldMember, orderTradeModel.OrderTradeNo, platformBrokerageConfigList: platformBrokerageConfigList);
            if (promotionList.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData) || requestModel.UseBonus > 0 || promotionList.Data?.Item1?.Count > 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                }
                result.Code = promotionList.Code;
                result.Message = promotionList.Message;
                return result;
            }

            return promotionList;
        }

        /// <summary>
        /// 不需要支付处理
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="mallID"></param>
        /// <param name="nowTime"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="cardNo"></param>
        /// <param name="shopBaseConfigs"></param>
        public void OrderNoPay(OrderTrade orderTradeModel, long mallID, DateTime nowTime, List<OrderDetail> orderDetailList, Dictionary<string, Order> orderDictForShopAndTransportFormType, string cardNo, List<ShopBaseConfig> shopBaseConfigs, List<OrderProductSModel> productModelList, DeliveryMode deliveryInfo = null)
        {
            orderTradeModel.OrderPayStatus = OrderPayStatus.Payed;
            //将当前的所有订单置为已支付订单
            MemberPayOrderTrade(mallID, orderTradeModel.ID, orderTradeModel.OrderTradeNo, orderTradeModel.TotalPoints, orderTradeModel.OrderPayStatus, nowTime);
            #region 获取自提相关信息
            var productPickUpConfig = ProductPickUpConfigBusiness.GetInstance.GetList(orderDetailList.Select(o => o.ProductID).ToList());
            #endregion

            foreach (var order in orderDictForShopAndTransportFormType.Values)
            {
                //订单支付成功处理
                OrderPayComplete(order, cardNo, orderDetailList.Where(o => o.OrderID == order.ID).ToList(), shopBaseConfigs, productPickUpConfig, productModelList, deliveryInfo);
            }
        }

        /// <summary>
        /// 校验用户积分
        /// </summary>
        /// <param name="havePay"></param>
        /// <param name="mallCardResult"></param>
        /// <param name="promotionData"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<decimal> CheckPoint(HavePay havePay, Result<MallCard> mallCardResult, string promotionData, OrderTrade orderTradeModel, long userID, long mallID, decimal usePoints, bool isCustom = false)
        {
            var result = new Result<decimal>();
            if (!havePay.HavePoint) { return result; }

            if (mallCardResult.Code != CodeEnum.Success)
            {
                result.Code = mallCardResult.Code;
                result.Message = mallCardResult.Message;

                return result;
            }
            var userBonus = (decimal)MemberBusiness.GetInstance.GetUserBonus_Real(userID, mallID);
            result.Data = userBonus;
            if (userBonus <= 0 || userBonus < orderTradeModel.TotalPoints)
            {
                result.Code = CodeEnum.UserMemberPointIsNotEnough;
                if (isCustom)
                {
                    result.Message = string.Format("会员积分不足，您当前拥有的酒币：{0}，需要抵扣的酒币：{1}", userBonus, orderTradeModel.TotalPoints);
                }
                else
                {
                    result.Message = string.Format("会员积分不足，您当前拥有的积分：{0}，需要抵扣的积分：{1}", userBonus, orderTradeModel.TotalPoints);
                }
                return result;
            }
            return result;
        }

        /// <summary>
        /// Order实体赋值
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        public void OrderInit(Order order, OrderDetail orderDetail, List<ShopBaseConfig> shopBaseConfigs)
        {
            order.BackTotalPoints += (decimal)orderDetail.BackPoints;
            //兑换积分
            order.OrderPoints = 0;
            //order.OrderPointsDeductionPrice += orderDetail.DiscountPrice;
            order.TotalPoints += orderDetail.SubTotalPoints;
            order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
            //销售金额
            order.TotalPrice += orderDetail.SubTotalPrice;
            order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
            //订单折扣
            order.TotalDiscountPrice += orderDetail.DiscountPrice * orderDetail.Quantity;
            order.TotalDiscountPoints += orderDetail.DiscountPoints * orderDetail.Quantity;

            //订单税费
            order.TotalTax += orderDetail.TaxAmount;

            //订单中是否有预付卡商品（默认没有）
            if (orderDetail.ProductPrepaidType == ProductPrepaidType.Card)
            {
                order.IsPrepaidCard = true;
            }

            #region 自提订单需要检查是否需要备货
            if (order.DeliverType == DeliverType.StorePickup)
            {
                long shopId = order.ShopID;
                if (order.SourceShopID > 0)
                {
                    shopId = order.SourceShopID;
                }
                order.IsOpenStockUp = shopBaseConfigs?.FirstOrDefault(o => o.ShopID == shopId)?.IsOpenStockUp ?? false;
                order.IsOpenRefund = shopBaseConfigs?.FirstOrDefault(o => o.ShopID == shopId)?.IsOpenRefund ?? false;
            }
            #endregion

            //打包费
            order.ParkingFee += orderDetail.ParkingFee;
        }

        /// <summary>
        /// 获取会员卡号
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<MallCard> GetCardNo(long userID, long mallID)
        {
            return MemberBusiness.GetInstance.GetMallCard(userID, mallID);
        }

        /// <summary>
        /// 获取OrderTrade
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="nowTime"></param>
        /// <param name="isOpenRebate"></param>
        /// <returns></returns>
        public OrderTrade GetOrderTrade(long mallID, long userID, DateTime nowTime, bool isOpenRebate)
        {
            OrderTrade orderTradeModel = new OrderTrade();
            orderTradeModel.CreateTime = nowTime;
            orderTradeModel.UpdateTime = nowTime;
            orderTradeModel.SumPrice = 0;
            orderTradeModel.TotalAmount = 0;
            orderTradeModel.TotalPoints = 0;
            orderTradeModel.MallID = mallID;
            orderTradeModel.OrderPayStatus = OrderPayStatus.Unpay;
            orderTradeModel.UID = userID;
            orderTradeModel.OrderMode = OrderMode.Order;
            orderTradeModel.OrderTradeNo = AutoIncrementedBusiness.GetInstance.GetOrderTradeNo(mallID);//编号需要先生成
            orderTradeModel.IsCombinePay = isOpenRebate;
            return orderTradeModel;
        }

        /// <summary>
        /// 获取运费模板
        /// </summary>
        /// <param name="userAddr"></param>
        /// <param name="deliverTemplateIDs"></param>
        /// <returns></returns>
        public Result<List<DeliverTemplateBModel>> GetDeliverTemplate(UserAddress userAddr, List<long> deliverTemplateIDs)
        {
            var result = new Result<List<DeliverTemplateBModel>>();
            List<DeliverTemplateBModel> deliverModelList = null;
            if (userAddr == null) { return result; }
            var DeliverTemplateResult = DeliverTemplateBusiness.GetInstance.GetDeliverTemplateForCityID(deliverTemplateIDs, userAddr.ProvinceID, userAddr.CityID, userAddr.DistrictID);
            if (DeliverTemplateResult.Code == CodeEnum.Success)
            {
                deliverModelList = DeliverTemplateResult.Data;
            }
            else
            {
                result.Code = DeliverTemplateResult.Code;
                result.Message = DeliverTemplateResult.Message;
                return result;
            }
            result.Data = deliverModelList;
            return result;
        }

        /// <summary>
        /// 获取用户地址
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="addrId"></param>
        /// <param name="existsLogistics"></param>
        /// <returns></returns>
        public Result<UserAddress> GetUserAddress(long uid, long? addrId, bool existsLogistics)
        {
            var result = new Result<UserAddress>();
            UserAddress userAddr = null;
            if (addrId.HasValue && addrId.Value > 0)
            {
                //用户地址
                userAddr = UserAddressRep.GetByUidAndId(uid, addrId.Value);
                if (userAddr == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "用户地址信息不存在";
                    return result;
                }
                userAddr.UserName = string.IsNullOrWhiteSpace(userAddr.UserName) ? "" : RepositoryConfig.GetEnCodeParam(userAddr.UserName);
            }
            //存在非上门自提的商品时，必须要配置收货地址
            if (existsLogistics && userAddr == null)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "抱歉，有选中商品不支持自提，请先填写收货地址";
                return result;
            }
            result.Data = userAddr;
            return result;
        }

        /// <summary>
        /// 获取商品信息
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public Result<List<Product>> GetProductList(long[] productIds, long mallId)
        {
            var result = new Result<List<Product>>();
            using (UnitOfWork work = new UnitOfWork())
            {
                result.Data = work.ProductRep.GetListByIds(productIds).ToList();
            }
            if (result.Data == null || result.Data.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "您选择的商品中有还未上架或已下架的商品，请确认后重试";
                return result;
            }
            //获取禁用商户列表(集团商品时)
            var _mallIds = result.Data.Where(x => x.MallID > 0).Select(x => x.MallID).ToList();
            var shopIds = result.Data.Where(x => x.MallID > 0).Select(x => x.ShopID).ToList();

            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopId(_mallIds, shopIds);
            if (bannedShopIds.Count > 0)
            {
                result.Code = CodeEnum.ItemNotExist;
                result.Message = "您选择的商品中有还未上架或已下架的商品，请确认后重试";
                return result;
            }

            return result;
        }

        /// <summary>
        /// 获取商品信息
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public Result<List<Product>> GetProductList(long[] productIds, long mallId, MallConfig mallconfig)
        {
            var result = GetProductList(productIds, mallId);

            if (!mallconfig.IsUsePCL && result.Data != null && result.Data.Exists(x => x.ShopID == RepositoryConfig.VirtulShopID))
            {
                result.Code = CodeEnum.Error;
                result.Message = "您选择的商品中有还未上架或已下架的商品，请确认后重试";
                return result;
            }
            if (!mallconfig.IsUseGroup && result.Data != null && result.Data.Exists(x => x.GroupID > 0 && x.MallID != mallId))
            {
                result.Code = CodeEnum.Error;
                result.Message = "您选择的商品中有还未上架或已下架的商品，请确认后重试";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 保存渠道码信息
        /// </summary>
        /// <param name="productModelList"></param>
        /// <param name="orderDetailList"></param>
        private void SaveChannelCode(List<OrderProductSModel> productModelList, List<OrderDetail> orderDetailList, List<Product> productList, string rechargeMobile, List<ProductExpand> productExpands)
        {
            foreach (var item in orderDetailList)
            {
                OrderDetailExpand expand = GetThirdSku(productExpands, item, rechargeMobile);
                OrderProductSModel pSModel = productModelList.FirstOrDefault(x => x.ProductID == item.ProductID);
                if (pSModel == null || string.IsNullOrEmpty(pSModel.ChannelCode))
                {
                    if (expand != null)
                    {
                        orderDetailExpandRep.UpdateForProductExpand(expand.OrderDetailID, expand.ThirdSkuList, expand.RechargeMobile);
                    }
                    continue;
                }
                expand = expand ?? new OrderDetailExpand();
                expand.MallID = item.MallID;
                expand.OrderDetailID = item.ID;
                expand.OrderID = item.OrderID;
                expand.ChannelType = pSModel.ChannelType == 0 ? ChannelTypeEnum.DGP : pSModel.ChannelType;
                expand.ChannelCode = pSModel.ChannelCode;
                var product = productList.FirstOrDefault(x => x.ID == item.ProductID);
                expand.PlatformLimitType = product?.PlatformLimitType ?? 0;

                orderDetailExpandRep.UpdateForChannelCode(expand.OrderDetailID, expand.ChannelType, expand.ChannelCode, expand.PlatformLimitType);
            }
        }

        /// <summary>
        /// 保存商品第三方关联skuid 与充值手机号
        /// </summary>
        /// <param name="productExpands"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private OrderDetailExpand GetThirdSku(List<ProductExpand> productExpands, OrderDetail orderDetail, string rechargeMobile)
        {
            var productExpand = productExpands.FirstOrDefault(x => x.ProductId == orderDetail.ProductID);
            if ((productExpand == null || productExpand.ThirdSkuList == null || productExpand.ThirdSkuList.Count == 0) && string.IsNullOrWhiteSpace(rechargeMobile))
            {
                return null;
            }

            var expand = new OrderDetailExpand();
            expand = new OrderDetailExpand();
            expand.MallID = orderDetail.MallID;
            expand.OrderDetailID = orderDetail.ID;
            expand.OrderID = orderDetail.OrderID;
            expand.ThirdSkuList = productExpand?.ThirdSkuList ?? new List<ThirdSku>();
            expand.RechargeMobile = rechargeMobile;
            return expand;
        }
        #region 库存校验
        /// <summary>
        /// 库存校验（TODO：可以用抽象工厂处理）
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <param name="userAddr"></param>
        /// <returns></returns>
        public Result CheckStore(List<ProductSpecBModel> specList, OrderSubmitSModel requestModel, UserAddress userAddr, List<Product> productList, bool selfBuy = false)
        {
            Result result;

            //京东VOP商品的库存校验、可采校验
            result = CheckJDVOP(specList, requestModel, userAddr);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            //京东江湖商品的地址、库存校验
            result = CheckJDStore(specList, requestModel, userAddr);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            //京东开普勒/京东全球购 商品的库存校验
            result = CheckJDCPTStore(specList, requestModel, userAddr);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            //校验海库京东POP 商品库存
            result = JDPOPStockCheck(
                specList.Select(t => new ProductSpec { ProductID = t.ProductID, PropertyValueIds = t.PropertyValueIds, Code = t.Code, ProductSource3TP = t.ProductSource3TP }).ToList()
            , requestModel.ProductModelList.Select(t => new ChooseItemBModel { ProductID = t.ProductID, PropertyValueIds = t.PropertyValueIds, BuyQuantity = t.Quantity, }).ToList()
            , userAddr, requestModel.MallID);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            ////昂捷库存校验（TODO：昂捷实时接口只支持单商品，沟通后暂不要在此校验了）
            //result = CheckRMISStore(specList, requestModel);

            //享库存商品库存校验 享库存不能走购物车 需要实时获取库存信息 享库存 接口性能问题 不能实时调用
            //result = CheckXKCUNStore(specList, requestModel, productList);
            //if (result.Code != CodeEnum.Success)
            //{
            //    return result;
            //}


            //校验福禄商品
            Result checkFuluStockRes = FuluStockCheck(specList.Select(t => new ProductSpec { ProductID = t.ProductID, PropertyValueIds = t.PropertyValueIds, Code = t.Code, ProductSource3TP = t.ProductSource3TP }).ToList()
                , requestModel.ProductModelList.Select(t => new ChooseItemBModel { ProductID = t.ProductID, PropertyValueIds = t.PropertyValueIds, BuyQuantity = t.Quantity, }).ToList()
                , requestModel.MallID, productList.Select(x => new OrderConfirmProductBModel { Product = x }).ToList());
            if (checkFuluStockRes.Code != CodeEnum.Success)
            {
                result.Code = checkFuluStockRes.Code;
                result.Message = checkFuluStockRes.Message;
                return result;
            }
            return result;
        }



        /// <summary>
        /// 享库存 库存校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        private Result CheckXKCUNStore(List<ProductSpecBModel> specList, OrderSubmitSModel requestModel, List<Product> productList)
        {
            Result result = new Result();
            var spec = specList.FirstOrDefault();
            if (spec.ProductSource3TP != ProductSource3TP.XKCUN)
            {
                return result;
            }
            var product = productList.FirstOrDefault(x => x.ID == spec.ProductID);

            return CheckXCUN(product.MallID, product.Code, specList.FirstOrDefault().PropertyValueIds, requestModel.ProductModelList.FirstOrDefault().Quantity);
        }

        /// <summary>
        /// 享库存校验
        /// </summary>
        /// <param name="product"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        private Result CheckXCUN(long mallId, string productCode, string propertyValueIds, int quantity)
        {
            Result result = new Result();
            var res = Task.Run(async () =>
            {
                return await GetProductDetailService.GetInstance.Execute(new ThirdParty.Service.Impl.XKCUN.Request.GetProductDetailRequest
                {
                    goods_id = productCode
                }, mallId);
            }).Result;
            if (res.code != 1 || res.data == null)
            {
                result.Code = CodeEnum.ProductNoStock;
                result.Message = "库存不足";
                return result;
            }

            if ((res.data.distribution?.is_distribution_under ?? 2) != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商品已下架，请重新选择";
                return result;
            }

            if (res.data.goods_sku.FirstOrDefault().stock_num < quantity)
            {
                result.Code = CodeEnum.ProductNoStock;
                result.Message = "库存不足";
                return result;
            }
            return result;
        }

        #region 京东江湖商品的地址、库存校验
        /// <summary>
        /// 京东江湖商品的地址、库存校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <param name="userAddr"></param>
        /// <returns></returns>
        private Result CheckJDStore(List<ProductSpecBModel> specList, OrderSubmitSModel requestModel, UserAddress userAddr)
        {
            Result result = new Result();

            if (specList.Any(x => x.ProductSource3TP == ProductSource3TP.JD))
            {
                var jdSpecs = specList.Where(x => x.ProductSource3TP == ProductSource3TP.JD).ToList();
                var checkUserDepth = RegionBusiness.GetInstance.VerifyIsDeepest(userAddr.DistrictID, userAddr.TownID);
                if (checkUserDepth == false)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "收货地址信息不完整(缺少四级地址)，请重新编辑收货地址";
                    return result;
                }

                List<JDProductCheckBModel> jdProductCheckList = ModelConverter.ConvertObject<List<ProductSpecBModel>, List<JDProductCheckBModel>>(jdSpecs);

                foreach (var spec in jdProductCheckList)
                {
                    var specModel = requestModel.ProductModelList.FirstOrDefault(x => x.PropertyValueIds == spec.PropertyValueIds);

                    spec.Quantity = specModel == null ? 0 : specModel.Quantity;
                }

                var checkJDStockRes = JDProductSpecCheck(jdProductCheckList, userAddr);

                if (checkJDStockRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDStockRes.Code;
                    result.Message = checkJDStockRes.Message;
                    return result;
                }
            }

            return result;
        }
        #endregion

        #region 京东开普勒商品的库存校验
        /// <summary>
        /// 京东开普勒商品的库存校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <param name="userAddr"></param>
        /// <returns></returns>
        private Result CheckJDCPTStore(List<ProductSpecBModel> specList, OrderSubmitSModel requestModel, UserAddress userAddr)
        {
            Result result = new Result();

            if (specList.Any(x => x.ProductSource3TP == ProductSource3TP.JDCPT || x.ProductSource3TP == ProductSource3TP.JDWorldwide))
            {
                var jdSpecs = specList.Where(x => x.ProductSource3TP == ProductSource3TP.JDCPT || x.ProductSource3TP == ProductSource3TP.JDWorldwide).ToList();
                ProductSource3TP source3TP = jdSpecs.FirstOrDefault().ProductSource3TP;

                List<JDProductCheckBModel> jdProductCheckList = ModelConverter.ConvertObject<List<ProductSpecBModel>, List<JDProductCheckBModel>>(jdSpecs);

                foreach (var spec in jdProductCheckList)
                {
                    var specModel = requestModel.ProductModelList.FirstOrDefault(x => x.PropertyValueIds == spec.PropertyValueIds);

                    spec.Quantity = specModel == null ? 0 : specModel.Quantity;
                }

                //校验商品上下架
                Result checkJDCPTSaleRes = JDCPTProductSaleStatus(jdProductCheckList, requestModel.MallID, source3TP);
                if (checkJDCPTSaleRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDCPTSaleRes.Code;
                    result.Message = checkJDCPTSaleRes.Message;
                    return result;
                }

                //校验商品库存
                var checkJDStockRes = JDCPTProductSpecCheck(jdProductCheckList, userAddr, requestModel.MallID, source3TP);

                if (checkJDStockRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDStockRes.Code;
                    result.Message = checkJDStockRes.Message;
                    return result;
                }


            }

            return result;
        }


        #endregion

        #region 京东VOP商品的库存校验、可采校验
        /// <summary>
        /// 京东VOP商品的库存校验、可采校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <param name="userAddr"></param>
        /// <returns></returns>
        private Result CheckJDVOP(List<ProductSpecBModel> specList, OrderSubmitSModel requestModel, UserAddress userAddr)
        {
            Result result = new Result();

            if (specList.Any(x => x.ProductSource3TP == ProductSource3TP.JDVOP))
            {
                var jdSpecs = specList.Where(x => x.ProductSource3TP == ProductSource3TP.JDVOP).ToList();

                List<JDProductCheckBModel> jdProductCheckList = ModelConverter.ConvertObject<List<ProductSpecBModel>, List<JDProductCheckBModel>>(jdSpecs);

                foreach (var spec in jdProductCheckList)
                {
                    var specModel = requestModel.ProductModelList.FirstOrDefault(x => x.PropertyValueIds == spec.PropertyValueIds);

                    spec.Quantity = specModel == null ? 0 : specModel.Quantity;
                }

                Result checkJDCPTSaleRes = JDVOPProductSaleStatus(jdProductCheckList, userAddr);
                if (checkJDCPTSaleRes.Code != CodeEnum.Success)
                {
                    result.Code = checkJDCPTSaleRes.Code;
                    result.Message = checkJDCPTSaleRes.Message;
                    return result;
                }
            }

            return result;
        }

        #endregion

        #region 昂捷库存校验
        /// <summary>
        /// 昂捷库存校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        private Result CheckRMISStore(List<ProductSpecBModel> specList, OrderSubmitSModel requestModel)
        {
            Result result = new Result();
            if (!specList.Any(x => x.ProductSource3TP == ProductSource3TP.RMIS))
            {
                return result;
            }

            //获取昂捷商品的真实库存
            var rmisSpecs = GetRMISTrueStore(requestModel.MallID, specList);

            //库存校验
            result = CheckRMISQuantity(rmisSpecs, requestModel);

            return result;
        }

        /// <summary>
        /// 获取昂捷商品真实库存
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="specList">购买的商品规则集合</param>
        /// <returns></returns>
        private List<ProductSpecBModel> GetRMISTrueStore(long mallID, List<ProductSpecBModel> specList)
        {
            var rmisSpecs = specList.Where(x => x.ProductSource3TP == ProductSource3TP.RMIS).ToList();
            IEnumerable<string> skuCodes = rmisSpecs.Select(x => x.Code);

            //获取其在昂捷中对应的真实库存
            Dictionary<string, int> rmisSkuDic = RMISBusiness.GetInstance.GetGdsStores(mallID, skuCodes);
            foreach (var sku in rmisSpecs)
            {
                if (rmisSkuDic.ContainsKey(sku.Code))
                {
                    sku.StoreCount = rmisSkuDic[sku.Code];
                }
                else
                {
                    sku.StoreCount = 0;
                }
            }

            return rmisSpecs;
        }

        /// <summary>
        /// 校验昂捷库存是否充足
        /// </summary>
        /// <param name="rmisSpecs">昂捷商品规格集合</param>
        /// <param name="requestModel">提交订单接口入参</param>
        /// <returns></returns>
        private Result CheckRMISQuantity(List<ProductSpecBModel> rmisSpecs, OrderSubmitSModel requestModel)
        {
            Result result = new Result();
            foreach (var skuInfo in requestModel.ProductModelList)
            {
                ProductSpecBModel rmisSpec = rmisSpecs.FirstOrDefault(x => x.ProductID == skuInfo.ProductID && x.PropertyValueIds == skuInfo.PropertyValueIds);
                if (rmisSpec == null)
                {
                    result.Code = CodeEnum.ItemSkuNotExist;
                    result.Message = string.Format("{0} 未找到，请返回重试", skuInfo.ProductName);
                    return result;
                }
                if (skuInfo.Quantity > rmisSpec.StoreCount)
                {
                    result.Code = CodeEnum.ProductNoStock;
                    result.Message = string.Format("{0} 库存不足，请重新选择其它商品购买", skuInfo.ProductName);
                    return result;
                }
            }

            return result;
        }
        #endregion

        #endregion

        /// <summary>

        /// <summary>
        /// 保存优惠明细
        /// </summary>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="orderDetails"></param>
        public void SaveOrderPromotion(List<OrderPromotionDetail> orderPromotionDetails, List<OrderDetail> orderDetails,
            List<GroupPriceSModel> gPriceModels, ShoppingMall.Entity.MallConfig mallConfig)
        {
            if (orderPromotionDetails == null || orderPromotionDetails.Count == 0)
            {
                return;
            }
            orderPromotionDetails.ForEach(o =>
            {
                var info = orderDetails.FirstOrDefault(x => x.PropertyValueIds == o.PropertyValueIds);

                o.ProductMoney = mallConfig.ProductMoney;
                o.ProductBonus = mallConfig.ProductBonus;
                o.OrderID = info.OrderID;
                o.OrderDetailId = info.ID;
                o.OrderNo = info.OrderNo;
            });
            orderPromotionDetailRep.InsertBatch(orderPromotionDetails);
        }

        /// <summary>
        /// 京东速配的商品检查
        /// </summary>
        /// <param name="ProductName"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="useraddr"></param>
        /// <returns></returns>
        private Result CheckJDSend(string ProductName, long mallID, long shopID, UserAddress useraddr)
        {
            Result result = new Result();

            if (useraddr == null)
            {
                result.Code = CodeEnum.UserAddressError;
                result.Message = "抱歉小主，快递小哥鞭长莫及，无法及时赶到";
                return result;
            }

            #region 获取商户的京东速配配置信息
            var jdsendConfig = JDSendConfigRep.GetByMallIDShopID(mallID, shopID);

            if (jdsendConfig == null)
            {
                result.Code = CodeEnum.JDSendConfigNull;
                result.Message = "抱歉小主，快递小哥鞭长莫及，无法及时赶到";
                return result;
            }

            #endregion

            #region 获取用户收获地址的经纬度坐标
            string userAddress = UserInfoUtil.GetDetailAddress(useraddr);
            GeoCodeResponse userAddressInfo = GISService.GetInstance.InvokeGeoCoder(userAddress);

            if (userAddressInfo.status != 0)
            {
                result.Code = CodeEnum.UserAddressError;
                result.Message = "抱歉小主，快递小哥鞭长莫及，无法及时赶到";
                return result;
            }

            #endregion

            #region 京东速配运力校验
            CheckPushWaybillRequest request = new CheckPushWaybillRequest()
            {
                receiverLatitude = userAddressInfo.result.location.lat,
                receiverLongitude = userAddressInfo.result.location.lng,
                receiverAddress = userAddress,
                agingType = 2,
                shopType = "VA",
                originPlatformVendorCode = mallID.ToString(),
                originPlatformShopCode = shopID.ToString(),

            };

            var checkResponse = JDSendService.GetInstance.InvokeJDSendAPI2<CheckPushWaybillResponse>(request, JDUrlConfig.CheckPushWaybill);

            if (checkResponse.response.content.resultCode == 3)
            {
                result.Code = CodeEnum.CheckPushWaybillFail3;
                result.Message = "抱歉小主，当前暂无快递小哥可供调遣";
                return result;
            }
            else if (checkResponse.response.content.resultCode == 1)
            {
                result.Code = CodeEnum.CheckPushWaybillFail1;
                result.Message = "抱歉小主，当前暂无快递小哥可供调遣";
                return result;
            }
            else if (checkResponse.response.content.resultCode != 0)
            {
                result.Code = CodeEnum.CheckPushWaybillFailOther;
                result.Message = "抱歉小主，当前暂无快递小哥可供调遣";
                return result;
            }

            #endregion

            #region 判断是否在10公里以内
            DistanceResponse distanceResponse = GISService.GetInstance.InvokeDistanc("driving", jdsendConfig.Latitude + "," + jdsendConfig.Longitude,
                userAddressInfo.result.location.lat + "," + userAddressInfo.result.location.lng);

            if (distanceResponse.status != 0 || distanceResponse.result.elements.FirstOrDefault().distance >= 10000)
            {
                result.Code = CodeEnum.OutScope;
                result.Message = "抱歉小主，快递小哥鞭长莫及，无法及时赶到";
                return result;
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 选购商品运费处理
        /// </summary>
        /// <param name="deliverTypeDict">运费聚合字典</param>
        /// <param name="deliverTypeDictKeyFormat">运费聚合key规范</param>
        /// <param name="product">数据库中查询到的商品实体</param>
        /// <param name="sumPrice">选中规格总价</param>
        /// <param name="costPrice">选中规格成本价</param>
        /// <param name="productModel">从前端传入的商品信息实体</param>
        /// <param name="deliverTemplateModel">物流模板实体</param>
        /// <param name="deliverInfoModel">物流模板明细实体</param>
        public void GetDeliverInfo(Dictionary<string, OrderConfirmDeliverBModel> deliverTypeDict, string deliverTypeDictKeyFormat
            , Product product, decimal sumPrice, decimal? costPrice, OrderProductSModel productModel, DeliverTemplateBModel deliverTemplateModel, DeliverTemplateDetail deliverInfoModel, ProductSpecBModel productSpec)
        {
            #region 运费处理

            #region 运费按照商品聚合
            OrderConfirmDeliverBModel orderConfirmDeliver;
            string deliverTypeDictKey = string.Format(deliverTypeDictKeyFormat, product.ShopID, product.ChannelID, product.DeliverTemplateID, (int)product.DeliverType);
            if (!deliverTypeDict.ContainsKey(deliverTypeDictKey))
            {
                orderConfirmDeliver = new OrderConfirmDeliverBModel();
                deliverTypeDict[deliverTypeDictKey] = orderConfirmDeliver;
            }
            else
            {
                orderConfirmDeliver = deliverTypeDict[deliverTypeDictKey];
            }
            #endregion

            //自提
            if (productModel.DeliverType == DeliverType.StorePickup)
            {
                orderConfirmDeliver.ShoulderFreightType = ShoulderFreightType.CustomFreight;
            }
            else if (productModel.DeliverType == DeliverType.Coupon || productModel.DeliverType == DeliverType.Virtual)
            {
                orderConfirmDeliver.ShoulderFreightType = ShoulderFreightType.SellersShoulderFreight;
            }
            else if (productModel.DeliverType != 0)
            {
                orderConfirmDeliver.ShoulderFreightType = deliverTemplateModel.DeliverTemplate.ShoulderFreightType;
                orderConfirmDeliver.SatisfyPinkageType = deliverTemplateModel.DeliverTemplate.SatisfyPinkageType;
            }
            if (productModel.TransportFormType != null)
            {
                orderConfirmDeliver.TransportForm = (TransportFormType)productModel.TransportFormType;
            }
            else
            {
                orderConfirmDeliver.DeliverType = productModel.DeliverType;
            }
            orderConfirmDeliver.DeliverTemplateDetail = deliverInfoModel;
            orderConfirmDeliver.Quantity += productModel.Quantity;
            orderConfirmDeliver.MallID = product.MallID;
            orderConfirmDeliver.ShopID = product.ShopID;
            orderConfirmDeliver.SourceType = product.ProductSource3TP;
            //sku总价求和
            orderConfirmDeliver.SumSkuMarketPrice += sumPrice * productModel.Quantity;
            //保存所拥有的商品的ID
            if (orderConfirmDeliver.ProductIDList == null)
            {
                orderConfirmDeliver.ProductIDList = new HashSet<long>();
            }
            orderConfirmDeliver.ProductIDList.Add(product.ID);

            #region  保存所有用的JDSkus

            if (orderConfirmDeliver.JDSkus == null)
            {
                orderConfirmDeliver.JDSkus = new Dictionary<long, List<Tuple<string, int, decimal?>>>();
            }
            if ((productSpec.ProductSource3TP == ProductSource3TP.JD || productSpec.ProductSource3TP == ProductSource3TP.JDCPT || productSpec.ProductSource3TP == ProductSource3TP.JDWorldwide) && productSpec.SkuGroupCode > 0)
            {
                if (orderConfirmDeliver.JDSkus.ContainsKey(productSpec.SkuGroupCode))
                {
                    orderConfirmDeliver.JDSkus[productSpec.SkuGroupCode].Add(new Tuple<string, int, decimal?>(productSpec.Code, productModel.Quantity, costPrice) { });
                }
                else
                {
                    orderConfirmDeliver.JDSkus.Add(productSpec.SkuGroupCode, new List<Tuple<string, int, decimal?>>() { new Tuple<string, int, decimal?>(productSpec.Code, productModel.Quantity, costPrice) });
                }
            }
            if (productSpec.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                if (orderConfirmDeliver.JDSkus.ContainsKey(-99))
                {
                    orderConfirmDeliver.JDSkus[-99].Add(new Tuple<string, int, decimal?>(productSpec.Code, productModel.Quantity, costPrice) { });
                }
                else
                {
                    orderConfirmDeliver.JDSkus.Add(-99, new List<Tuple<string, int, decimal?>>() { new Tuple<string, int, decimal?>(productSpec.Code, productModel.Quantity, costPrice) });
                }
            }

            #endregion

            #endregion
        }

        /// <summary>
        /// 清除购物车中的商品
        /// </summary>
        /// <param name="shoppingCartIdsStr">购物车主键ID字符串，多个用“,”分割</param>
        /// <param name="uid">用户ID</param>
        private void ShoppingCarClear(string shoppingCartIdsStr, long uid)
        {
            if (!string.IsNullOrWhiteSpace(shoppingCartIdsStr))
            {
                var temp = shoppingCartIdsStr.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                List<long> shoppingCartIds = new List<long>();
                foreach (var t in temp)
                {
                    long shoppingCartId = 0;
                    if (long.TryParse(t, out shoppingCartId))
                    {
                        shoppingCartIds.Add(shoppingCartId);
                    }
                }
                ShoppingCartRep.UpdateStatus(uid, shoppingCartIds);
            }
        }

        /// <summary>
        /// 完成订单流程
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="uName">用户名</param>
        /// <param name="errMessage">错误信息</param>
        /// <param name="orderTradeModel">订单交易实体</param>
        /// <param name="orderDetailList">订单明细集合</param>
        /// <param name="orderDictForShopAndTransportFormType">按照配送分组的订单字典</param>
        /// <returns></returns>
        public Result OrderComplete(long uid, string uName, string errMessage, OrderTrade orderTradeModel, List<OrderDetail> orderDetailList
            , Dictionary<string, Order> orderDictForShopAndTransportFormType)
        {
            Result result = new Result();

            #region 完成订单流程
            bool orderSuccess = true;
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, uid, uName, orderTradeModel.OrderProcessState, orderTradeModel.PayOrderID);
                    //订单处理集合
                    List<Tuple<long, OrderProcessState>> orderTupList = new List<Tuple<long, OrderProcessState>>();
                    foreach (var order in orderDictForShopAndTransportFormType.Values)
                    {
                        orderTupList.Add(new Tuple<long, OrderProcessState>(order.ID, order.OrderProcessState));
                        if (order.OrderProcessState != (OrderProcessState.Processed | OrderProcessState.Succes))
                        {
                            orderSuccess = false;
                        }

                        //保存订单历史记录
                        AddOneOrderHistory(order.ID, uid, uName, "发起支付中心支付", OrderOperateType.PayOrder_Create);

                        work.OrderRep.UpdateOrderStatus(orderTupList);

                        //订单详情处理集合
                        List<Tuple<long, OrderProcessState>> odTupList = new List<Tuple<long, OrderProcessState>>();
                        foreach (var od in orderDetailList)
                        {
                            odTupList.Add(new Tuple<long, OrderProcessState>(od.ID, od.OrderProcessState));
                        }
                        work.OrderDetailRep.UpdateOrderStatus(odTupList);

                        work.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                var odID = orderTradeModel != null ? orderTradeModel.ID : 0;
                string logContent = string.Format("去完成订单流程时出错（OrderTradeID：{0}），错误信息：{1}", odID, ex.ToString());
                SetOrderLog("订单更新所有订单处理状态失败", logContent);
                errMessage = "订单处理出错，请稍后重试";
            }
            #endregion

            //提示订单生成失败
            if (orderTradeModel.OrderProcessState != (OrderProcessState.Processed | OrderProcessState.Succes) || !orderSuccess)
            {
                result.Code = CodeEnum.Error;
                result.Message = errMessage;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 积分支付
        /// </summary>
        /// <param name="cardNo">会员卡号</param>
        /// <param name="orderTradeModel">订单交易实体</param>
        /// <param name="shopList">商户集合</param>
        /// <param name="orderDetailList">订单详情集合</param>
        /// <param name="orderDictForShopAndTransportFormType">按照配送分组的订单字典</param>
        /// <param name="requestModel">前端请求入参实体</param>
        /// <param name="havePay">需要使用的支付方式</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public string MemberPointPay(string cardNo, OrderTrade orderTradeModel, List<OrderDetail> orderDetailList
            , Dictionary<string, Order> orderDictForShopAndTransportFormType, OrderSubmitSModel requestModel, HavePay havePay, DateTime nowTime, bool isCustom = false)
        {
            string errMessage = string.Empty;
            if (!havePay.HavePoint)
            {
                return errMessage;
            }
            //订单都生成成功且保存进数据库了，才能开始进行积分支付
            if (orderTradeModel.OrderProcessState != (OrderProcessState.Processed | OrderProcessState.Succes))
            {
                return errMessage;
            }

            var mbResult = MemberBusiness.GetInstance.ModifyVIPBonus(requestModel.UserID, requestModel.MallID, -orderTradeModel.TotalPoints, orderTradeModel.OrderTradeNo, isCustom);
            if (mbResult.ModifyOK)
            {
                #region 积分支付成功后做订单支付操作
                //如果只有积分支付的话，则是已支付，如果是 xx元+xx积分 则是已支付积分，等待支付现金
                OrderPayStatus payStatus = OrderPayStatus.Payed;
                if (havePay.HaveCash)
                {
                    payStatus = OrderPayStatus.Unpay;
                }
                orderTradeModel.OrderPayStatus = payStatus;
                //将当前的所有订单置为已支付订单
                MemberPayOrderTrade(requestModel.MallID, orderTradeModel.ID, orderTradeModel.OrderTradeNo, orderTradeModel.TotalPoints, payStatus, nowTime);
                #endregion

                #region 支付完成处理
                if (payStatus == OrderPayStatus.Payed)
                {

                    List<long> mallIds = new List<long>() { orderTradeModel.MallID };
                    mallIds.AddRange(orderDictForShopAndTransportFormType.Values.Where(x => x.SourceMallID > 0).Select(x => x.SourceMallID).ToList());
                    List<long> shopIds = orderDetailList.Select(o => o.ShopID).ToList();
                    shopIds.AddRange(orderDictForShopAndTransportFormType.Values.Where(x => x.SourceShopID > 0).Select(x => x.SourceShopID).ToList());
                    long groupId = orderDictForShopAndTransportFormType.Values.Where(x => x.GroupID > 0).FirstOrDefault()?.GroupID ?? 0;

                    var shopBaseConfigs = ShopBaseConfigBusiness.GetInstance.GetListByShopIds(groupId, mallIds, shopIds);
                    var productPickUpConfig = ProductPickUpConfigBusiness.GetInstance.GetList(orderDetailList.Select(o => o.ProductID).ToList());
                    foreach (var order in orderDictForShopAndTransportFormType.Values)
                    {
                        //订单支付成功处理
                        OrderPayComplete(order, cardNo, orderDetailList.Where(o => o.OrderID == order.ID).ToList(), shopBaseConfigs, productPickUpConfig, requestModel.ProductModelList, requestModel.DeliveryInfo);
                    }
                }
                #endregion
            }
            else //如果积分扣除失败，则将订单交易表状态置为已处理完成但处理失败的状态
            {
                //订单处理中心会自动去退还库存
                var ops = (OrderProcessState.Processed | OrderProcessState.UnSucces); //已处理完成但订单生成失败
                foreach (var order in orderDictForShopAndTransportFormType.Values)
                {
                    order.OrderProcessState = ops;
                }
                foreach (var od in orderDetailList)
                {
                    od.OrderProcessState = ops;
                }

                orderTradeModel.OrderProcessState = ops;
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, orderTradeModel.UpdatorID, orderTradeModel.Updator, orderTradeModel.OrderProcessState, orderTradeModel.PayOrderID);
                    work.Save();
                }
                errMessage = (isCustom ? "酒币扣除失败，" : "积分扣除失败，") + mbResult.Message;
            }
            return errMessage;
        }

        /// <summary>
        /// 订单支付完成的数据处理
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="cardNo">会员卡号</param>
        public void OrderPayComplete(Order order, String cardNo, List<OrderDetail> orderDetails, List<ShopBaseConfig> shopBaseConfigs, List<ProductPickUpConfig> productPickUpConfigs, List<OrderProductSModel> productModelList, DeliveryMode deliveryInfo)
        {
            DateTime nowTime = DateTime.Now;
            var deliveryCoupon = new DeliveryCoupon();
            var isCouponOrder = orderDetails.Any(x => x.ProductPrepaidType == ProductPrepaidType.Coupon);//是否为电子券订单
            using (UnitOfWork work = new UnitOfWork())
            {
                OrderStatus toupdateOrderStatus = OrderStatus.Payed;

                #region 享库存| JD江湖订单|JD开普勒订单 | 电子券 非拼团订单，支付成功后，直接置为已受理
                if (order.ProductSource3TP == ProductSource3TP.XKCUN || order.ProductSource3TP == ProductSource3TP.JD
                    || order.ProductSource3TP == ProductSource3TP.JDCPT || order.ProductSource3TP == ProductSource3TP.JDWorldwide
                    || order.ProductSource3TP == ProductSource3TP.JDVOP || (isCouponOrder && order.OrderType != OrderType.Group)
                    || (order.ProductSource3TP == ProductSource3TP.AllinPay && order.OrderType != OrderType.Group) || order.ProductSource3TP == ProductSource3TP.Fulu)
                {
                    toupdateOrderStatus = OrderStatus.Accepted;
                }
                #endregion

                //将Order变更为已支付状态
                work.OrderRep.PayOrder(nowTime, order.ID, toupdateOrderStatus);
                //生成提货券
                deliveryCoupon = CreateItemCoupon(order, nowTime);
                //累积商品规格的销售数 SaleCount
                ProductBusiness.GetInstance.UpdateProductSpecSaleCount(order.ID);
                //将OrderDetail变更为已支付状态（处理完成且成功）（注：不需要在此处处理，下面的订单流程完成处理状态中会对订单状态进行处理）

                work.Save();
            }

            #region 分销生成任务表，该任务优先级比较高，需要放在前面，优先生成
            var exsitDisOrderDetail = orderDetails.Exists(x => x.DAID > 0 && string.IsNullOrEmpty(x.DistributionNo) == false);
            if (exsitDisOrderDetail)
            {
                disCreateTaskRepo.AddTask(order.ID);
            }

            #endregion

            #region 自提订单添加自提明细
            AddOrderPickUpDetail(order, deliveryCoupon, orderDetails, shopBaseConfigs, productPickUpConfigs, productModelList, deliveryInfo);
            #endregion

            #region 用于JD或者第三方商品创建订单
            //京东全球购在支付成功后才去第三方创建订单
            if (order.ProductSource3TP != ProductSource3TP.None && order.ProductSource3TP != ProductSource3TP.MallCoo && order.ProductSource3TP != ProductSource3TP.JDWorldwide)
            {
                ThirdPartyOrderBuyTask tpobTask = new ThirdPartyOrderBuyTask()
                {
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    OrderID = order.ID,
                    OrderNo = order.OrderNo,
                    ProductSource3TPP = order.ProductSource3TP,
                    OrderMode = OrderMode.Order,
                    ExplainTime = DateTime.Now,
                    Creator = order.Updator,
                    Updator = order.Updator,
                    CreatorID = order.UpdatorID,
                    UpdatorID = order.UpdatorID,
                    UpdateTime = order.UpdateTime,
                };
                //京东开普勒的订单延迟两个小时执行，因为抖店可能下单支付后会去退单
                if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                {
                    tpobTask.ExplainTime = DateTime.Now.AddHours(2);
                }
                ThirdPartyOrderBuyTaskBusiness.GetInstance.Add(tpobTask);
            }

            #endregion

            #region 用户下单提醒任务
            ShopMessageSendTaskRep.Add(new Entity.ShopMessage.ShopMessageSendTask
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderId = order.ID
            });
            #endregion

            #region 订单推入MQ任务

            PostSaleToMQTaskRep.AddTask(order.ID);
            #endregion

            #region 商户微信模板消息推送
            var shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.ShopID == order.ShopID);
            if (shopBaseConfig != null && shopBaseConfig.IsOpenMgMessage)
            {
                order.PayTime = nowTime;//需要支付时间
                MPMessageTaskBusiness.GetInstance.SetMPMessageTaskForOrder(order, orderDetails);
            }
            #endregion

            #region 自提订单添加消息提示
            //自提并且没有开启备货功能
            if (order.DeliverType == DeliverType.StorePickup && !order.IsOpenStockUp)
            {
                ClientMessageTaskBusiness.GetInstance.AddTask(order);
            }

            #endregion

            #region 电子券订单，需要生成发券任务
            if (isCouponOrder)
            {
                // 电子券参与拼团时，券需要在拼团成功后发券
                if (order.OrderType != OrderType.Group)
                {
                    var pidList = orderDetails.Select(x => x.ProductID).Distinct().ToList();
                    sendCouponTaskRepo.AddTask(order.ID, pidList);
                }

                AddCouponPickUpDetail(order, orderDetails, productPickUpConfigs);
            }

            #endregion

            #region 京东国际（海库）添加2小时后推送发货单任务
            if (order.ProductSource3TP == ProductSource3TP.JDInternational)
            {
                jdhkCreateDeliveryTaskRep.Add(order.MallID, order.ID);
            }
            #endregion
        }

        /// <summary>
        /// 现金支付
        /// </summary>
        /// <param name="orderTradeModel">订单交易实体</param>
        /// <param name="orderDetailList">订单明细集合</param>
        /// <param name="requestModel">前端请求入参实体</param>
        /// <param name="havePay">需要使用的支付方式</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public Result CashPay(OrderTrade orderTradeModel, List<OrderDetail> orderDetailList, OrderSubmitSModel requestModel, HavePay havePay, DateTime nowTime, ShoppingMall.Entity.MallConfig mallConfig)
        {
            Result result = new Result();

            if (!havePay.HaveCash)
            {
                return result;
            }
            //涉及到集团商品 必须要走合单支付
            if (orderDetailList.Exists(x => x.SourceMallID > 0))
            {
                result.Code = CodeEnum.Error;
                result.Message = "支付方式有误，请联系商场";
                return result;
            }
            string completePay_Url = requestModel.CompletePay_Url.Replace("{MallID}", requestModel.MallID.ToString());
            completePay_Url = completePay_Url.Replace("{TradeNo}", orderTradeModel.OrderTradeNo);
            var payOrderRequest = new Mc.PayCenter.Protocol.Std.PayOrderRequest()
            {
                OrderNo = orderTradeModel.OrderTradeNo,
                Amount = orderTradeModel.TotalAmount,
                MallId = requestModel.MallID,
                OrderDes = $"电商{orderTradeModel.OrderTradeNo}",
                UserId = requestModel.UserID,
                ExpireMintues = requestModel.Pay_ExpireMintues,
                PayTarget = 8,
                ReturnUrl = completePay_Url,
                CreateTime = nowTime,
                OrderType = "积分商城订单"
            };
            //添加支付路由
            SetRoutParam(payOrderRequest, orderDetailList, mallConfig);
            #region 拼接订单描述
            StringBuilder sb_ExtendStr = new StringBuilder();
            foreach (var orderDetail in orderDetailList)
            {
                var key = string.Format("{0}[{1}]", orderDetail.ProductName, orderDetail.PropertyValueNames);
                var value = string.Format("数量 x {0}", orderDetail.Quantity);
                sb_ExtendStr.Append(string.Format("\"{0}\":\"{1}\",", key, value));
                //payOrderRequest.Body.Add(key, value);
            }
            payOrderRequest.ExtendStr = sb_ExtendStr.ToString();
            if (!string.IsNullOrEmpty(payOrderRequest.ExtendStr))
            {
                payOrderRequest.ExtendStr = "{" + payOrderRequest.ExtendStr.TrimEnd(',') + "}";
            }
            #endregion

            var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
            if (payOrderResponse.Code != (int)CodeEnum.Success)
            {
                //将订单交易表的状态调整为：处理完成且失败的订单
                orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);

                result.Code = (CodeEnum)payOrderResponse.Code;
                result.Message = payOrderResponse.Message;
                return result;
            }
            orderTradeModel.PayOrderID = payOrderResponse.Data.PayOrderId;

            return result;
        }

        /// <summary>
        /// 添加支付路由(仅支持普通支付)
        /// </summary>
        /// <param name="payOrderRequest"></param>
        /// <param name="mallConfig"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void SetRoutParam(PayOrderRequest payOrderRequest, List<OrderDetail> orderDetailList, ShoppingMall.Entity.MallConfig mallConfig)
        {
            var shoppIds = orderDetailList.Select(x => x.ShopID).Distinct().ToList();
            if (string.IsNullOrEmpty(mallConfig.XHPayChannelId))
            {
                return;
            }
            //开启路由支付时，必须要传RouteParam 参数
            payOrderRequest.RouteParam = new Dictionary<string, string>();
            if (shoppIds.Count == 1)
            {
                payOrderRequest.RouteParam.Add("channelid", payOrderRequest.MallId.ToString());
                return;
            }
            payOrderRequest.RouteParam.Add("channelid", mallConfig.XHPayChannelId);
        }

        /// <summary>
        /// 现金支付-合单支付
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="productList">商品集合</param>
        /// <param name="specToUpdateQuaList_Mall">本商场中需要处理库存的商品规格分组</param>
        /// <param name="orderTradeModel">订单交易实体</param>
        /// <param name="orderDictForShopAndTransportFormType">按照配送分组的订单字典</param>
        /// <param name="orderDetailList">订单明细集合</param>
        /// <param name="orderWithItemDict">按照订单分组的商品ID字典</param>
        /// <returns></returns>
        /// <param name="orderWithItemDict"></param>
        /// <returns></returns>
        private Result CashPayNew(OrderTrade orderTradeModel, List<OrderDetail> orderDetailList, OrderSubmitSModel requestModel, DateTime nowTime,
            Dictionary<Order, List<long>> orderWithItemDict, ShoppingMall.Entity.MallConfig mallconfig, Dictionary<long, decimal> shopScDic, List<ShopBaseConfig> shopBaseConfigs)
        {
            Result result = new Result();

            #region 拼接支付接口基础入参

            string completePay_Url = requestModel.CompletePay_Url.Replace("{MallID}", requestModel.MallID.ToString());
            completePay_Url = completePay_Url.Replace("{TradeNo}", orderTradeModel.OrderTradeNo);
            var payOrderRequest = new CombineOrderRequest()
            {
                OrderNo = orderTradeModel.OrderTradeNo,
                Amount = orderTradeModel.TotalAmount,
                MallId = requestModel.MallID,
                OrderDes = $"电商{orderTradeModel.OrderTradeNo}",
                UserId = requestModel.UserID,
                ExpireMintues = requestModel.Pay_ExpireMintues,
                PayTarget = 8,
                ReturnUrl = completePay_Url,
                CreateTime = nowTime,
                OrderType = "积分商城订单"
            };

            #region 拼接订单描述
            StringBuilder sb_ExtendStr = new StringBuilder();
            foreach (var orderDetail in orderDetailList)
            {
                var key = string.Format("{0}[{1}]", orderDetail.ProductName, orderDetail.PropertyValueNames);
                var value = string.Format("数量 x {0}", orderDetail.Quantity);
                sb_ExtendStr.Append(string.Format("\"{0}\":\"{1}\",", key, value));
                //payOrderRequest.Body.Add(key, value);
            }
            payOrderRequest.ExtendStr = sb_ExtendStr.ToString();
            if (!string.IsNullOrEmpty(payOrderRequest.ExtendStr))
            {
                payOrderRequest.ExtendStr = "{" + payOrderRequest.ExtendStr.TrimEnd(',') + "}";
            }
            #endregion

            #endregion

            #region 拼接新接口入参

            var ordersByShop = orderWithItemDict.Keys.ToList().GroupBy(x => x.ShopID);
            var shopIds = orderWithItemDict.Keys.Select(x => x.ShopID).Distinct().ToList();
            var rebateConfigDic = RebateConfigRep.GetByShopIDs(requestModel.MallID, shopIds).GroupBy(x => x.ShopID).ToDictionary(x => x.Key);

            decimal totalJDSendPostFee = 0;//所有商户维度的京东速配运费,京东自营商品的运费都需要合并提交

            payOrderRequest.CombineOrderNo = orderTradeModel.OrderTradeNo;
            payOrderRequest.TotalAmount = orderTradeModel.TotalAmount;
            payOrderRequest.PaymentOrderList = new List<SubPaymentOrder>();
            List<SubPaymentOrder> paymentOrderList = new List<SubPaymentOrder>();

            List<TradeRebate> tradeRebateList = new List<TradeRebate>();

            List<OrderDetailRebate> orderDetailRebateList = new List<OrderDetailRebate>();

            foreach (var orders in ordersByShop)
            {
                var scAmount = shopScDic.ContainsKey(orders.Key) ? shopScDic[orders.Key] : 0;//商户补差总金额

                var rebateConfig = rebateConfigDic.ContainsKey(orders.Key) ? rebateConfigDic[orders.Key].FirstOrDefault() : new RebateConfig();

                decimal TotalAmount_ShopNoPostFee = orders.Sum(x => x.TotalPrice);//未包含运费

                //所有运费，商户物流运费 + 京东速配运费 + 京东自营运费
                decimal TotalPostFee = orders.Sum(x => x.PostFee);
                //所有京东速配的运费
                decimal TotalPostFee_JDSend = orders.Where(x => x.TransportFormType == TransportFormType.JDSend).ToList().Sum(x => x.PostFee);
                //所有京东自营的运费（京东江湖 + 京东开普勒 ） 注意：VOP订单不计入该运费，因为VOP运费需要与商品金额一起进入到VOP专项收款账号中
                decimal TotalPostFee_JDProduct = orders.Where(x => x.ProductSource3TP == ProductSource3TP.JD || x.ProductSource3TP == ProductSource3TP.JDCPT || x.ProductSource3TP == ProductSource3TP.JDWorldwide).ToList().Sum(x => x.PostFee);
                //商户自费物流运费=总运费 - 京东自营运费(江湖商品 + 开普勒商品) - 京东速配运费
                decimal TotalPostFee_Shop = TotalPostFee - TotalPostFee_JDSend - TotalPostFee_JDProduct;
                //合并京东速配运费+京东商品运费
                totalJDSendPostFee += (TotalPostFee_JDSend + TotalPostFee_JDProduct);

                //判断是否为VOP订单交易，根据拆单逻辑，所有VOP商品属于某个渠道channelID,那么VOP订单不可能跟其它类型订单同时出现
                var isVopTrade = orders.Any(x => x.ProductSource3TP == ProductSource3TP.JDVOP);
                //判断是否为京东国际订单交易，京东国际只能买单个商品（不能加购物车，所以如果有京东国际商品，一定是该渠道）
                bool isJDInternationalTrade = orders.Any(x => x.ProductSource3TP == ProductSource3TP.JDInternational);
                long productChannelID = orderWithItemDict.Keys.First().ChannelID;

                var mainAccount = GetMainAccount(orders.Key, mallconfig, isJDInternationalTrade, productChannelID);//获取商户维度主账号
                var isShareAmount = false;//此次只做合单，不做分账, 注意： 如果以后要做分账功能，VOP订单已经做了单独的分账逻辑，需要分开处理
                string tradeRebateNo = AutoIncrementedBusiness.GetInstance.GetTradeRebateNo(requestModel.MallID, orders.Key);


                #region 商户维度交易单提交，包含商户订单金额+商户普通运费

                #region 生成商户维度tradeRebate交易数据

                TradeRebate tradeRebate = new TradeRebate();
                tradeRebate.MallID = requestModel.MallID;
                tradeRebate.ShopID = orders.Key;
                tradeRebate.OrderTradeID = orderTradeModel.ID;
                tradeRebate.TradeRebateNo = tradeRebateNo;
                tradeRebate.Amount = TotalAmount_ShopNoPostFee + TotalPostFee_Shop;
                tradeRebate.SCAmount = scAmount;
                tradeRebate.RebateRateList = rebateConfig.RebateRateList;
                tradeRebate.PlatformAccount = mallconfig.PlatformAccount.HasValue ? mallconfig.PlatformAccount.Value.ToString() : "";
                tradeRebate.MallMainAccount = mallconfig.MallMainAccount.HasValue ? mallconfig.MallMainAccount.Value.ToString() : "";
                tradeRebate.JDSendPostFeeAccount = mallconfig.JDSendPostFeeAccount.HasValue ? mallconfig.JDSendPostFeeAccount.Value.ToString() : "";
                tradeRebate.VOPPayAccount = mallconfig.PlatformAccount;
                tradeRebate.TradeRebateType = isVopTrade ? TradeRebateType.JDVOP : TradeRebateType.Shop;
                tradeRebateList.Add(tradeRebate);//本地记录
                #endregion

                if (TotalAmount_ShopNoPostFee + TotalPostFee_Shop > 0)
                {
                    SubPaymentOrder subPaymentOrder = new SubPaymentOrder()
                    {
                        OrderNo = tradeRebateNo,//订单的商户维度TradeRebateNo
                        Amount = TotalAmount_ShopNoPostFee + TotalPostFee_Shop,//商户维度对应的所有订单金额，包含所有运费(商家运费+京东速配运费)
                        OrderDes = $"电商-{tradeRebateNo}",
                        MchId = mainAccount.Item2,//如果是公共商品库商户，则ShopId为空
                        ShopId = mainAccount.Item1,//如果是普通商户，则ShopID不为空
                        SharingDataExtend = new SharingDataExtend()
                        {
                            NeedShare = true,
                            NeedFreeze = true,
                            SharingData = new List<SharingData>()
                        },
                        FundOverseaDataExtend = new FundOverseaDataExtend
                        {
                            NeedFundOversea = isJDInternationalTrade
                        }
                    };

                    //补差
                    if (scAmount > 0)
                    {
                        subPaymentOrder.SubsidyDataExtend = new SubsidyDataExtend()
                        {
                            SubsidyAmount = scAmount,
                            NeedSubsidy = true,
                            Description = "电商补差",
                            SubsidyBusiness = Mc.PayCenter.Enum.Std.SubsidyBusiness.Shopping
                        };
                    }

                    paymentOrderList.Add(subPaymentOrder);//支付中心支付

                    #region 如果是分账支付方式，则需要指定分账比例
                    if (isShareAmount)
                    {
                        var orderIds = orders.Select(x => x.ID);
                        var orderDetails = orderDetailList.Where(x => orderIds.Contains(x.OrderID)).ToList();

                        #region 计算分佣金额

                        List<SharingData> sharingDataList = new List<SharingData>();//提交支付单使用
                        foreach (var rebateRate in rebateConfig.RebateRateList)
                        {
                            if (rebateRate.IsMainAccount)
                            {
                                continue;
                            }
                            var shareAmount = Math.Floor(Convert.ToDecimal(TotalAmount_ShopNoPostFee * Convert.ToDecimal(rebateRate.Rate))) / 100;  //分佣金额，按比例计算后向下取整，保留两位小数;运费不参与分账

                            #region 生成一条SharingData， 用于提交支付单入参
                            Mc.PayCenter.Protocol.Std.SharingData SharingData = new Mc.PayCenter.Protocol.Std.SharingData()
                            {
                                SubMchId = rebateRate.AccountID.ToString(),//分佣账号
                                Amount = shareAmount
                            };
                            sharingDataList.Add(SharingData);

                            #endregion

                            #region 将该笔分佣按金额比例平分到所有的OrderDetail上
                            int index = 0;
                            foreach (var orderDetail in orderDetails)
                            {
                                var detailRebateRate = orderDetail.SubTotalPrice / TotalAmount_ShopNoPostFee * 100;
                                var shareAmount_detail = Math.Floor(Convert.ToDecimal(shareAmount * Convert.ToDecimal(detailRebateRate))) / 100;

                                //最后一笔的分佣应该直接用总额 减去 其它分佣
                                if (index == orderDetails.Count - 1)
                                {
                                    shareAmount_detail = shareAmount - orderDetailRebateList.Where(x => x.SubMchId == rebateRate.AccountID).Sum(x => x.Amount);
                                }

                                OrderDetailRebate orderDetailRebate = new OrderDetailRebate()
                                {
                                    MallID = requestModel.MallID,
                                    ShopID = orders.Key,
                                    OrderDetailID = orderDetail.ID,
                                    TradeRebateNo = tradeRebateNo,
                                    SubMchId = rebateRate.AccountID,//分佣账号
                                    SubShopId = 0,
                                    SubMchName = rebateRate.AccountName.ToString(),
                                    Amount = shareAmount_detail,
                                    ReturnAmount = 0,
                                    IsMainAccount = false,
                                    RebateRecordType = RebateRecordType.Rebate
                                };

                                index++;
                                orderDetailRebateList.Add(orderDetailRebate);
                            }

                            #endregion
                        }

                        #region 为每条订单明细新增一条主账号分佣信息

                        foreach (var orderDetail in orderDetails)
                        {
                            var orderDetail_TotalShare = orderDetailRebateList.Where(x => x.OrderDetailID == orderDetail.ID).Sum(x => x.Amount);//订单明细总的分佣金额
                            var mainAccountShare = orderDetail.SubTotalPrice - orderDetail_TotalShare;//订单明细剩余金额全部进入分佣主账号中

                            OrderDetailRebate orderDetailRebate = new OrderDetailRebate()
                            {
                                MallID = requestModel.MallID,
                                ShopID = orders.Key,
                                OrderDetailID = orderDetail.ID,
                                TradeRebateNo = tradeRebateNo,
                                SubMchId = mainAccount.Item1,
                                SubShopId = mainAccount.Item2,
                                SubMchName = "主账号",
                                Amount = mainAccountShare,//该订单明细主账号分佣金额
                                ReturnAmount = 0,
                                IsMainAccount = true,//标记该分账明细为主账号分账明细
                                RebateRecordType = RebateRecordType.Rebate
                            };

                            orderDetailRebateList.Add(orderDetailRebate);
                        }

                        #endregion

                        #endregion

                        subPaymentOrder.SharingDataExtend.SharingData = sharingDataList;
                    }

                    #endregion
                }

                #endregion
            }

            #region 京东速配运费提交，必须全部进入到平台账户中,并成一条新的TradeRebate记录，方便退款和后续的对账

            if (totalJDSendPostFee > 0)
            {
                string tradeRebateNo_JDPostFee = AutoIncrementedBusiness.GetInstance.GetTradeRebateNo(requestModel.MallID, requestModel.MallID);

                #region 生成京东速配的tradeRebate交易数据

                TradeRebate tradeRebate_JDPostFee = new TradeRebate();
                tradeRebate_JDPostFee.MallID = requestModel.MallID;
                tradeRebate_JDPostFee.TradeRebateNo = tradeRebateNo_JDPostFee;
                tradeRebate_JDPostFee.OrderTradeID = orderTradeModel.ID;
                tradeRebate_JDPostFee.Amount = totalJDSendPostFee;
                tradeRebate_JDPostFee.JDSendPostFeeAccount = mallconfig.JDSendPostFeeAccount.Value.ToString();
                tradeRebate_JDPostFee.TradeRebateType = TradeRebateType.JDSendPostFee;

                #endregion

                SubPaymentOrder subPO_JDSendPostFee = new SubPaymentOrder()
                {
                    OrderNo = tradeRebateNo_JDPostFee,
                    Amount = totalJDSendPostFee,
                    OrderDes = "电商运费",
                    MchId = mallconfig.JDSendPostFeeAccount.Value,
                    ShopId = 0,
                    SharingDataExtend = new SharingDataExtend()
                    {
                        NeedShare = false,//京东速配运费不参与分账
                        NeedFreeze = true,
                        SharingData = new List<SharingData>()
                    }
                };

                tradeRebateList.Add(tradeRebate_JDPostFee);
                paymentOrderList.Add(subPO_JDSendPostFee);
            }

            #endregion

            payOrderRequest.PaymentOrderList = paymentOrderList;

            #endregion

            #region 发起支付，并处理结果集

            var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
            if (payOrderResponse.Code != (int)CodeEnum.Success)
            {
                //将订单交易表的状态调整为：处理完成且失败的订单
                orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);

                result.Code = (CodeEnum)payOrderResponse.Code;
                result.Message = payOrderResponse.Message;
                return result;
            }
            else
            {
                //更新交易分账表的PayOrderId
                foreach (var tradeRebate in tradeRebateList)
                {
                    var paymentOrder = payOrderResponse.Data.PaymentOrderList.Where(x => x.OrderNo == tradeRebate.TradeRebateNo).FirstOrDefault();
                    if (paymentOrder != null)
                    {
                        tradeRebate.PayOrderId = paymentOrder.PayOrderId;
                    }
                }
            }
            orderTradeModel.PayOrderID = payOrderResponse.Data.PayOrderId;
            TradeRebateRep.InsertBatch(tradeRebateList);//插入交易分账表
            if (orderDetailRebateList.Count > 0)
            {
                OrderDetailRebateRep.InsertBatch(orderDetailRebateList);//插入交易分账明细表
            }

            #region 更新订单表Order中的TradeRebateNo
            using (UnitOfWork work = new UnitOfWork())
            {
                List<Tuple<long, string>> orderTupList = new List<Tuple<long, string>>();
                foreach (var item in orderWithItemDict)
                {
                    var tradeRebate = tradeRebateList.Where(x => x.ShopID == item.Key.ShopID).FirstOrDefault();

                    if (tradeRebate != null)
                    {
                        orderTupList.Add(new Tuple<long, string>(item.Key.ID, tradeRebate.TradeRebateNo));
                    }

                }
                work.OrderRep.UpdateOrderTradeRebateRef(orderTupList);
            }
            #endregion

            #endregion

            return result;
        }

        /// <summary>
        /// 支付主方法 1.常规支付 2.合单支付
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="requestModel"></param>
        /// <param name="havePay"></param>
        /// <param name="nowTime"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="mallConfig"></param>
        /// <param name="shopScDic">商户补差金额集合 </param>
        /// <param name="isOpenRebate">是否开启合单分账</param>
        /// <param name="productChannelID">商场渠道ID</param>
        /// <returns></returns>
        public Result CashPayMain(OrderTrade orderTradeModel, List<OrderDetail> orderDetailList, OrderSubmitSModel requestModel, HavePay havePay, DateTime nowTime,
            Dictionary<Order, List<long>> orderWithItemDict, ShoppingMall.Entity.MallConfig mallConfig, Dictionary<long, decimal> shopScDic, Dictionary<string, decimal> groupScDic
            , List<ShopBaseConfig> shopBaseConfigs, bool isOpenRebate, List<PlatformBrokerageConfig> platformBrokerageConfigList)
        {
            Result result = new Result();
            if (!havePay.HaveCash)
            {
                return result;
            }
            bool isJDInternationalTrade = orderWithItemDict.All(x => x.Key.ProductSource3TP == ProductSource3TP.JDInternational);
            //京东国际不能与其他的商品合并支付，并且只能走合单支付
            //抖音小程序也不能走合单支付
            if ((isOpenRebate || isJDInternationalTrade) && requestModel.DataSource != DataSource.TiktokApplet)
            {
                if (isJDInternationalTrade && orderTradeModel.TotalAmount > 5000)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "跨境商品订单总额不能超过5000元";
                    return result;
                }
                var orders = orderWithItemDict.Keys.ToList();
                if (orders.Exists(x => x.GroupID > 0))
                {
                    result = CashPayNewForGroup(orderTradeModel, orderDetailList, requestModel, nowTime, orderWithItemDict, mallConfig, groupScDic, shopBaseConfigs, platformBrokerageConfigList);//合单支付模式
                }
                else
                {
                    result = CashPayNew(orderTradeModel, orderDetailList, requestModel, nowTime, orderWithItemDict, mallConfig, shopScDic, shopBaseConfigs);//合单支付模式
                }
            }
            else
            {
                result = CashPay(orderTradeModel, orderDetailList, requestModel, havePay, nowTime, mallConfig);//普通支付
            }

            return result;
        }

        /// <summary>
        /// 仅有集团产品参与支付逻辑
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="requestModel"></param>
        /// <param name="nowTime"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="mallconfig"></param>
        /// <param name="groupScDic"></param>
        /// <param name="shopBaseConfigs"></param>
        /// <param name="platformBrokerageConfigList"></param>
        /// <returns></returns>
        private Result CashPayNewForGroup(OrderTrade orderTradeModel, List<OrderDetail> orderDetailList, OrderSubmitSModel requestModel, DateTime nowTime, Dictionary<Order, List<long>> orderWithItemDict
            , MallConfig mallconfig, Dictionary<string, decimal> groupScDic, List<ShopBaseConfig> shopBaseConfigs, List<PlatformBrokerageConfig> platformBrokerageConfigList)
        {
            Result result = new Result();

            #region 拼接支付接口基础入参

            string completePay_Url = requestModel.CompletePay_Url.Replace("{MallID}", requestModel.MallID.ToString());
            completePay_Url = completePay_Url.Replace("{TradeNo}", orderTradeModel.OrderTradeNo);
            var payOrderRequest = new CombineOrderRequest()
            {
                OrderNo = orderTradeModel.OrderTradeNo,
                Amount = orderTradeModel.TotalAmount,
                MallId = requestModel.MallID,
                OrderDes = $"电商{orderTradeModel.OrderTradeNo}",
                UserId = requestModel.UserID,
                ExpireMintues = requestModel.Pay_ExpireMintues,
                PayTarget = 8,
                ReturnUrl = completePay_Url,
                CreateTime = nowTime,
                OrderType = "积分商城订单"
            };

            #region 拼接订单描述
            StringBuilder sb_ExtendStr = new StringBuilder();
            foreach (var orderDetail in orderDetailList)
            {
                var key = string.Format("{0}[{1}]", orderDetail.ProductName, orderDetail.PropertyValueNames);
                var value = string.Format("数量 x {0}", orderDetail.Quantity);
                sb_ExtendStr.Append(string.Format("\"{0}\":\"{1}\",", key, value));
                //payOrderRequest.Body.Add(key, value);
            }
            payOrderRequest.ExtendStr = sb_ExtendStr.ToString();
            if (!string.IsNullOrEmpty(payOrderRequest.ExtendStr))
            {
                payOrderRequest.ExtendStr = "{" + payOrderRequest.ExtendStr.TrimEnd(',') + "}";
            }
            #endregion

            #endregion

            #region 拼接新接口入参

            Dictionary<string, List<Order>> orderDict = new Dictionary<string, List<Order>>();
            var platformBrokerageDict = platformBrokerageConfigList.GroupBy(x => x.ProductChannelID).ToDictionary(x => x.Key, x => x.Select(t => t.MchID).FirstOrDefault());
            foreach (var order in orderWithItemDict.Keys)
            {
                string key = order.ShopID + "_";
                if (platformBrokerageDict.ContainsKey(order.ChannelID))
                {
                    key += platformBrokerageDict[order.ChannelID];
                }
                if (orderDict.ContainsKey(key))
                {
                    orderDict[key].Add(order);
                }
                else
                {
                    orderDict.Add(key, new List<Order> { order });
                }
            }

            var shopIds = orderWithItemDict.Keys.Select(x => x.ShopID).Distinct().ToList();
            var rebateConfigDic = RebateConfigRep.GetByShopIDs(requestModel.MallID, shopIds).GroupBy(x => x.ShopID).ToDictionary(x => x.Key);

            decimal totalJDSendPostFee = 0;//所有商户维度的京东速配运费,京东自营商品的运费都需要合并提交

            payOrderRequest.CombineOrderNo = orderTradeModel.OrderTradeNo;
            payOrderRequest.TotalAmount = orderTradeModel.TotalAmount;
            payOrderRequest.PaymentOrderList = new List<SubPaymentOrder>();
            List<SubPaymentOrder> paymentOrderList = new List<SubPaymentOrder>();

            List<TradeRebate> tradeRebateList = new List<TradeRebate>();
            foreach (var item in orderDict)
            {
                var orders = item.Value;
                var scAmount = groupScDic.ContainsKey(item.Key) ? groupScDic[item.Key] : 0;//商户补差总金额
                var shopId = orders.FirstOrDefault().ShopID;
                var rebateConfig = rebateConfigDic.ContainsKey(shopId) ? rebateConfigDic[shopId].FirstOrDefault() : new RebateConfig();

                decimal TotalAmount_ShopNoPostFee = orders.Sum(x => x.TotalPrice);//未包含运费

                //所有运费，商户物流运费 + 京东速配运费 + 京东自营运费
                decimal TotalPostFee = orders.Sum(x => x.PostFee);
                //所有京东速配的运费
                decimal TotalPostFee_JDSend = orders.Where(x => x.TransportFormType == TransportFormType.JDSend).ToList().Sum(x => x.PostFee);
                //所有京东自营的运费（京东江湖 + 京东开普勒 ） 注意：VOP订单不计入该运费，因为VOP运费需要与商品金额一起进入到VOP专项收款账号中
                decimal TotalPostFee_JDProduct = orders.Where(x => x.ProductSource3TP == ProductSource3TP.JD || x.ProductSource3TP == ProductSource3TP.JDCPT || x.ProductSource3TP == ProductSource3TP.JDWorldwide).ToList().Sum(x => x.PostFee);
                //商户自费物流运费=总运费 - 京东自营运费(江湖商品 + 开普勒商品) - 京东速配运费
                decimal TotalPostFee_Shop = TotalPostFee - TotalPostFee_JDSend - TotalPostFee_JDProduct;
                //合并京东速配运费+京东商品运费
                totalJDSendPostFee += (TotalPostFee_JDSend + TotalPostFee_JDProduct);

                //判断是否为VOP订单交易，根据拆单逻辑，所有VOP商品属于某个渠道channelID,那么VOP订单不可能跟其它类型订单同时出现
                var isVopTrade = orders.Any(x => x.ProductSource3TP == ProductSource3TP.JDVOP);
                //判断是否为京东国际订单交易，京东国际只能买单个商品（不能加购物车，所以如果有京东国际商品，一定是该渠道）
                bool isJDInternationalTrade = orders.Any(x => x.ProductSource3TP == ProductSource3TP.JDInternational);
                long productChannelID = orders!.FirstOrDefault()!.ChannelID;

                var mainAccount = GetMainAccount(shopId, mallconfig, isJDInternationalTrade, productChannelID);//获取商户维度主账号



                string tradeRebateNo = AutoIncrementedBusiness.GetInstance.GetTradeRebateNo(requestModel.MallID, shopId);


                #region 商户维度交易单提交，包含商户订单金额+商户普通运费

                #region 生成商户维度tradeRebate交易数据
                var platfromBrokerage = platformBrokerageConfigList.FirstOrDefault(x => x.ProductChannelID == productChannelID);
                TradeRebate tradeRebate = new TradeRebate();
                tradeRebate.MallID = requestModel.MallID;
                tradeRebate.ShopID = shopId;
                tradeRebate.OrderTradeID = orderTradeModel.ID;
                tradeRebate.TradeRebateNo = tradeRebateNo;
                tradeRebate.OrderNoList = orders.Select(x => x.OrderNo).ToList();
                tradeRebate.Amount = TotalAmount_ShopNoPostFee + TotalPostFee_Shop;
                tradeRebate.SCAmount = scAmount;
                tradeRebate.RebateRateList = rebateConfig!.RebateRateList;
                tradeRebate.PlatformAccount = mallconfig.PlatformAccount.HasValue ? mallconfig.PlatformAccount.Value.ToString() : "";
                tradeRebate.MallMainAccount = mallconfig.MallMainAccount.HasValue ? mallconfig.MallMainAccount.Value.ToString() : "";


                tradeRebate.JDSendPostFeeAccount = mallconfig.JDSendPostFeeAccount.HasValue ? mallconfig.JDSendPostFeeAccount.Value.ToString() : "";
                tradeRebate.VOPPayAccount = mallconfig.PlatformAccount;
                tradeRebate.TradeRebateType = isVopTrade ? TradeRebateType.JDVOP : TradeRebateType.Shop;

                //集团公共库 收款账号配置
                if (orders.Exists(x => x.GroupID > 0))
                {
                    if (!platformBrokerageDict.ContainsKey(productChannelID))
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "支付账号配置有问题";
                        return result;
                    }
                    mainAccount = new Tuple<long, long>(0, platformBrokerageDict[productChannelID]);
                    tradeRebate.ChannelAccount = mainAccount.Item2.ToString() ?? "";

                    //long.TryParse(mallconfig.MallBrokerageMerchant, out long accountID);
                    //var platformBrokerageConfig = platformBrokerageConfigList.FirstOrDefault(x => x.ProductChannelID == productChannelID);
                    //tradeRebate.RebateRateList.Add(new RebateRate
                    //{
                    //    AccountID = accountID,
                    //    AccountName = mallconfig.MallBrokerageMerchantName,
                    //    AccountType = AccountType.Mall,
                    //    Rate = platformBrokerageConfig!.BrokerageScale
                    //});
                }
                tradeRebateList.Add(tradeRebate);//本地记录
                #endregion

                if (TotalAmount_ShopNoPostFee + TotalPostFee_Shop > 0)
                {
                    SubPaymentOrder subPaymentOrder = new SubPaymentOrder()
                    {
                        OrderNo = tradeRebateNo,//订单的商户维度TradeRebateNo
                        Amount = TotalAmount_ShopNoPostFee + TotalPostFee_Shop,//商户维度对应的所有订单金额，包含所有运费(商家运费+京东速配运费)
                        OrderDes = $"电商-{tradeRebateNo}",
                        MchId = mainAccount.Item2,//如果是公共商品库商户，则ShopId为空
                        ShopId = mainAccount.Item1,//如果是普通商户，则ShopID不为空
                        SharingDataExtend = new SharingDataExtend()
                        {
                            NeedShare = true,
                            NeedFreeze = true,
                            SharingData = new List<SharingData>()
                        },
                        FundOverseaDataExtend = new FundOverseaDataExtend
                        {
                            NeedFundOversea = isJDInternationalTrade
                        }
                    };

                    //补差
                    if (scAmount > 0)
                    {
                        subPaymentOrder.SubsidyDataExtend = new SubsidyDataExtend()
                        {
                            SubsidyAmount = scAmount,
                            NeedSubsidy = true,
                            Description = "电商补差",
                            SubsidyBusiness = Mc.PayCenter.Enum.Std.SubsidyBusiness.Shopping
                        };
                    }

                    paymentOrderList.Add(subPaymentOrder);//支付中心支付

                }

                #endregion
            }

            #region 京东速配运费提交，必须全部进入到平台账户中,并成一条新的TradeRebate记录，方便退款和后续的对账

            if (totalJDSendPostFee > 0)
            {
                string tradeRebateNo_JDPostFee = AutoIncrementedBusiness.GetInstance.GetTradeRebateNo(requestModel.MallID, requestModel.MallID);

                #region 生成京东速配的tradeRebate交易数据

                TradeRebate tradeRebate_JDPostFee = new TradeRebate();
                tradeRebate_JDPostFee.MallID = requestModel.MallID;
                tradeRebate_JDPostFee.TradeRebateNo = tradeRebateNo_JDPostFee;
                tradeRebate_JDPostFee.OrderTradeID = orderTradeModel.ID;
                tradeRebate_JDPostFee.Amount = totalJDSendPostFee;
                tradeRebate_JDPostFee.JDSendPostFeeAccount = mallconfig?.JDSendPostFeeAccount?.ToString() ?? "";
                tradeRebate_JDPostFee.TradeRebateType = TradeRebateType.JDSendPostFee;

                #endregion

                SubPaymentOrder subPO_JDSendPostFee = new SubPaymentOrder()
                {
                    OrderNo = tradeRebateNo_JDPostFee,
                    Amount = totalJDSendPostFee,
                    OrderDes = "电商运费",
                    MchId = mallconfig?.JDSendPostFeeAccount ?? 0,
                    ShopId = 0,
                    SharingDataExtend = new SharingDataExtend()
                    {
                        NeedShare = false,//京东速配运费不参与分账
                        NeedFreeze = true,
                        SharingData = new List<SharingData>()
                    }
                };

                tradeRebateList.Add(tradeRebate_JDPostFee);
                paymentOrderList.Add(subPO_JDSendPostFee);
            }

            #endregion

            payOrderRequest.PaymentOrderList = paymentOrderList;

            #endregion

            #region 发起支付，并处理结果集

            var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
            if (payOrderResponse.Code != (int)CodeEnum.Success)
            {
                //将订单交易表的状态调整为：处理完成且失败的订单
                orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);

                result.Code = (CodeEnum)payOrderResponse.Code;
                result.Message = payOrderResponse.Message;
                return result;
            }
            else
            {
                //更新交易分账表的PayOrderId
                foreach (var tradeRebate in tradeRebateList)
                {
                    var paymentOrder = payOrderResponse.Data.PaymentOrderList.Where(x => x.OrderNo == tradeRebate.TradeRebateNo).FirstOrDefault();
                    if (paymentOrder != null)
                    {
                        tradeRebate.PayOrderId = paymentOrder.PayOrderId;
                    }
                }
            }
            orderTradeModel.PayOrderID = payOrderResponse.Data.PayOrderId;
            TradeRebateRep.InsertBatch(tradeRebateList);//插入交易分账表

            #region 更新订单表Order中的TradeRebateNo
            using (UnitOfWork work = new UnitOfWork())
            {
                List<Tuple<long, string>> orderTupList = new List<Tuple<long, string>>();
                foreach (var item in orderWithItemDict)
                {
                    var tradeRebate = tradeRebateList.Where(x => x.OrderNoList.Contains(item.Key.OrderNo)).FirstOrDefault();

                    if (tradeRebate != null)
                    {
                        orderTupList.Add(new Tuple<long, string>(item.Key.ID, tradeRebate.TradeRebateNo));
                    }

                }
                work.OrderRep.UpdateOrderTradeRebateRef(orderTupList);
            }
            #endregion

            #endregion

            return result;
        }

        /// <summary>
        /// 获取合单主账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallConfig"></param>
        /// <param name="isJDInternationalTrade">是否为京东国际订单交易</param>
        /// <param name="productChannelID">商品渠道ID</param>
        /// <returns></returns>
        private Tuple<long, long> GetMainAccount(long shopId, ShoppingMall.Entity.MallConfig mallConfig, bool isJDInternationalTrade, long productChannelID)
        {
            long ShopId = 0;//用于商场商户的收款主账号，此时MchId为空
            long MchId = 0;//用于无实际shopID的公共商品库商品主账号，此时ShopId为空

            //公共商品库订单，主账号走单独逻辑
            if (shopId == RepositoryConfig.VirtulShopID)
            {
                if (isJDInternationalTrade)
                {
                    var conifg = platformBrokerageConfigRep.GetOne(mallConfig.MallID, productChannelID) ?? new PlatformBrokerageConfig();
                    if (conifg.AccountType == PayAccountType.Platform)
                    {
                        MchId = conifg.MchID;
                    }
                    else
                    {
                        ShopId = conifg.ShopIDList?.FirstOrDefault() ?? 0;
                    }
                }
                else
                {
                    //公共商品库订单，主账号应该取商场层配置的平台账号
                    MchId = mallConfig.PlatformAccount.HasValue ? mallConfig.PlatformAccount.Value : 0;
                    ShopId = 0;
                }
            }
            else
            {
                MchId = 0;
                ShopId = shopId;
            }

            return new Tuple<long, long>(ShopId, MchId);
        }

        /// <summary>
        /// 扣除猫酷库存
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="productList">商品集合</param>
        /// <param name="specToUpdateQuaList_Mall">本商场中需要处理库存的商品规格分组</param>
        /// <param name="orderTradeModel">订单交易实体</param>
        /// <param name="orderDictForShopAndTransportFormType">按照配送分组的订单字典</param>
        /// <param name="orderDetailList">订单明细集合</param>
        /// <param name="orderWithItemDict">按照订单分组的商品ID字典</param>
        /// <returns></returns>
        public Result MallcooInventory(long mid, List<Product> productList, List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall, OrderTrade orderTradeModel
            , Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailList, Dictionary<Order, List<long>> orderWithItemDict, MallConfig mallconfig)
        {
            Result result = new Result();
            if (specToUpdateQuaList_Mall.Count > 0)
            {
                //Mall库存，扣除库存
                var resultDeductInventory = DeductInventoryMall(specToUpdateQuaList_Mall, mid, productList);
                if (resultDeductInventory.Code != CodeEnum.Success)
                {
                    //修改订单交易为未成功
                    orderTradeModel.OrderProcessState = OrderProcessState.UnSucces | OrderProcessState.Processed;
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, orderTradeModel.UpdatorID, orderTradeModel.Updator, orderTradeModel.OrderProcessState, orderTradeModel.PayOrderID);
                        work.Save();
                    }
                    result.Code = resultDeductInventory.Code;
                    result.Message = resultDeductInventory.Message;
                    return result;
                }
                //筛选及保存订单和订单详细的数据
                var orderList = orderDictForShopAndTransportFormType.Values.Where(x => x.InventoryThirdType == InventoryThirdType.Mall).ToList();
                if (orderList != null && orderList.Count > 0)
                {
                    var resultCreateOrder = ScreenOrder(orderTradeModel, orderList, orderDetailList, orderWithItemDict, Code.CodeEnum.Success, mallconfig);
                    if (resultCreateOrder.Code != CodeEnum.Success)
                    {
                        result.Code = resultCreateOrder.Code;
                        result.Message = resultCreateOrder.Message;
                        return result;
                    }

                }
            }
            return result;
        }

        /// <summary>
        /// 订单总金额汇总
        /// </summary>
        /// <param name="orderDictForShopAndTransportFormType">按照配送分组的订单字典</param>
        /// <param name="deliverTypeDict">运费聚合字典</param>
        /// <param name="orderWithItemDict">按照订单分组的商品ID字典</param>
        /// <param name="orderTradeModel">订单交易实体</param>
        /// <returns></returns>
        public Result PriceSum(Dictionary<string, Order> orderDictForShopAndTransportFormType, Dictionary<string, OrderConfirmDeliverBModel> deliverTypeDict
            , Dictionary<Order, List<long>> orderWithItemDict, OrderTrade orderTradeModel)
        {
            Result result = new Result();
            foreach (var order in orderDictForShopAndTransportFormType.Values)
            {
                #region 计算物流费用
                /**
                 * 若用户选择的所有商品都是 仅积分支付，且没有运费，则只需积分支付就行
                 * 若选择的所有商品都是 仅积分支付，且有运费，则是 xx元+xx积分 混合支付
                 */
                order.PostFee = deliverTypeDict.Values.Where(x => x.ProductIDList.FirstOrDefault(m => orderWithItemDict[order].Contains(m)) != 0).Select(x => x.Amount).Sum();
                order.JDSendPostFee = deliverTypeDict.Values.Where(x => x.ProductIDList.FirstOrDefault(m => orderWithItemDict[order].Contains(m)) != 0).Select(x => x.JDSendAmount).Sum();
                order.OrlPostFee = deliverTypeDict.Values.Where(x => x.ProductIDList.FirstOrDefault(m => orderWithItemDict[order].Contains(m)) != 0).Select(x => x.OrlAmount).Sum();
                #endregion

                order.TotalPrice3 = order.TotalPrice2 + order.PostFee + order.TotalTax;
                if (order.PostFeeToBonus.HasValue)
                {
                    order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus.Value;
                }
                else
                {
                    order.TotalPoints3 = order.TotalPoints2;
                }

                //若Order待支付的 积分 和 金额 都为0，则不提交订单并返回提示
                //优惠券场景可以积分为0金额为0的情况
                //if (order.TotalPrice3 <= 0 && order.TotalPoints3 <= 0)
                //{
                //    result.Code = CodeEnum.Error;
                //    result.Message = "订单价格异常，提交订单失败";
                //    return result;
                //}

                //订单交易表
                orderTradeModel.SumPrice += (order.TotalPrice + order.OrderPointsDeductionPrice);
                orderTradeModel.TotalAmount += order.TotalPrice3;
                if (order.TotalPoints3.HasValue)
                {
                    orderTradeModel.TotalPoints += order.TotalPoints3.Value;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取订单详情实体
        /// </summary>
        /// <param name="product">数据库中的商品实体</param>
        /// <param name="productSpec">商品规格实体</param>
        /// <param name="order">订单实体</param>
        /// <param name="productSpecExpenses">商品规格扩展实体</param>
        /// <param name="productModel">前端传入的商品实体</param>
        /// <param name="orderDetailList">订单明细集合</param>
        /// <param name="cardNo">会员卡号</param>
        /// <param name="requestModel">前端请求入参实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="shopCode">商户编号</param>
        /// <returns></returns>
        public Result<OrderDetail> GetOrderDetailEntity(Product product, ProductSpecBModel productSpec, Order order, ProductSpecExpenses productSpecExpenses
            , OrderProductSModel productModel, List<OrderDetail> orderDetailList, string cardNo, string shopCode, OrderSubmitSModel requestModel, DateTime nowTime
            , List<SeckillPricesSModel> seckillPrices, GroupPriceSModel gPriceModel, double totalTax)
        {
            Result<OrderDetail> result = new Result<OrderDetail>();
            OrderDetail orderDetail = new OrderDetail();

            decimal orlSalePrice = 0;
            decimal orlSalePoint = 0;
            var seckillPriceModel = seckillPrices?.FirstOrDefault(t => t.PropertyValueIds == productSpec.PropertyValueIds);

            // 拼团处理
            if (gPriceModel != null)
            {
                orlSalePrice = productSpecExpenses.SumPrice;//拼团的原支付金额取sku的销售价
                orlSalePoint = 0;//拼团的原支付积分设置为0
                productSpecExpenses.Price = gPriceModel.Price;//拼团的实际需支付金额取活动中配置的金额
                productSpecExpenses.Points = gPriceModel.Points;//拼团的实际需支付积分取活动中配置的积分
            }
            // 秒杀处理
            else if (seckillPriceModel != null && seckillPriceModel.SeckillPrice < productSpecExpenses.SumPrice)
            {
                // 秒杀的原销售价
                orlSalePrice = productSpecExpenses.SumPrice;

                // 秒杀价
                productSpecExpenses.Price = seckillPriceModel.SKPrice;

                // 秒杀的原积分
                orlSalePoint = 0;

                // 秒杀积分
                productSpecExpenses.Points = seckillPriceModel.SKPoints;
            }
            //订单详情
            else
            {
                if (seckillPriceModel != null)
                {
                    seckillPrices.Remove(seckillPriceModel);
                }

                #region 获取商品折扣后的价格
                //ProductPriceDiscountRateBModel ppdrBModel = new ProductPriceDiscountRateBModel()
                //{
                //    ShopID = product.ShopID,
                //    IsOpenCLDiscount = product.IsOpenCLDiscount,
                //    ProductSpecPrice = productSpecExpenses.Price,
                //    ProductSpecBonus = productSpecExpenses.Points,
                //};
                orlSalePrice = productSpecExpenses.Price;
                orlSalePoint = productSpecExpenses.Points;
                ///有优惠券的情况不需要计算 会员等级折扣
                //if (string.IsNullOrEmpty(requestModel.promotionData))
                //{
                //    ProductPriceRate(product.MallID, requestModel.UserID, ppdrBModel);
                //    productSpecExpenses.Price = ppdrBModel.ProductSpecPrice2;
                //    productSpecExpenses.Points = ppdrBModel.ProductSpecBonus2;
                //}

                //if (ppdrBModel.CardLevelDRConfig != null)
                //{
                //    orderDetail.DiscountRate = ppdrBModel.CardLevelDRConfig.DiscountRate;
                //}
                //orderDetail.DiscountPrice = ppdrBModel.DiscountPrice;
                //orderDetail.DiscountPoints = ppdrBModel.DiscountBonus;
                #endregion
            }

            //订单详情
            result.Data = orderDetail;
            orderDetail.CreateTime = nowTime;
            orderDetail.PropertyIds = productSpec.PropertyIds;
            orderDetail.PropertyNames = productSpec.PropertyNames;
            orderDetail.PropertyValueIds = productSpec.PropertyValueIds;
            orderDetail.PropertyValueNames = productSpec.PropertyValueNames;
            orderDetail.UID = requestModel.UserID;
            orderDetail.UserName = requestModel.UserName;
            orderDetail.ProductID = product.ID;
            orderDetail.ProductName = product.Name;
            orderDetail.ProductSpecCode = productSpec.Code;
            orderDetail.OrlSalePrice = orlSalePrice;
            orderDetail.OrlSalePoint = orlSalePoint;
            //商品备用字段
            orderDetail.ProductRemark1 = product.Remark1;
            orderDetail.ProductRemark2 = product.Remark2;

            orderDetail.OrderNo = order.OrderNo;
            orderDetail.VipCode = cardNo;
            orderDetail.MallID = order.MallID;
            orderDetail.ShopID = order.ShopID;
            orderDetail.ShopCode = order.ShopCode;
            orderDetail.SourceMallID = order.SourceMallID;
            orderDetail.SourceShopID = order.SourceShopID;

            //商品编码
            orderDetail.ProductCode = product.Code;


            orderDetail.MarketPrice = productSpecExpenses.MarketPrice;
            orderDetail.Price = productSpecExpenses.SumPrice;

            orderDetail.Quantity = productModel.Quantity;
            orderDetail.BackQuantity = 0;

            orderDetail.ExpensesType = product.ExpensesType;
            orderDetail.OrderDetailNbr = Guid.NewGuid().ToString("n");
            //积分 或 积分+现金 支付
            if (orderDetail.ExpensesType == ExpensesType.Points || orderDetail.ExpensesType == ExpensesType.CashAndPoints)
            {
                orderDetail.Points = productSpecExpenses.Points;
                orderDetail.SubTotalPoints = orderDetail.Points * productModel.Quantity;
                orderDetail.BackPoints = 0;
                orderDetail.SubTotalPoints2 = (double)orderDetail.SubTotalPoints - orderDetail.BackPoints;
            }
            //现金 或 积分+现金 支付
            if (orderDetail.ExpensesType == ExpensesType.Cash || orderDetail.ExpensesType == ExpensesType.CashAndPoints)
            {
                orderDetail.SalePrice = productSpecExpenses.Price;
                orderDetail.SubTotalPrice = orderDetail.SalePrice * orderDetail.Quantity;
                orderDetail.BackPrice = 0;
                orderDetail.SubTotalPrice2 = (double)orderDetail.SubTotalPrice - orderDetail.BackPrice;
            }
            //商品积分 和 商品价格 至少得有一个大于0
            if (orderDetail.SubTotalPoints2 <= 0 && orderDetail.SubTotalPrice2 <= 0)
            {
                result.Code = CodeEnum.ItemPriceIsWrong;
                result.Message = "商品售价异常";
                return result;
            }

            //订单详情保存成本价
            orderDetail.CostPrice = productSpecExpenses.CostPrice;


            orderDetail.Status = Status.Normal;
            orderDetail.OrderDetailStatus = OrderDetailStatus.Normal;
            orderDetail.OrderMode = OrderMode.Order;
            //商品类别
            orderDetail.ProductPrepaidType = product.ProductPrepaidType;
            orderDetail.OrderProcessState = (OrderProcessState)(OrderProcessState.Processing | OrderProcessState.UnSucces);

            //备用字段
            orderDetail.DistributionID = productModel.BackupField1;
            orderDetail.DistributionRoomID = productModel.BackupField2;

            //分销字段
            orderDetail.DistributionNo = productModel.DistributerNo;
            orderDetail.DAID = productModel.DAID;

            //sku税费
            orderDetail.TaxAmount = Convert.ToDecimal(totalTax);

            //打包费
            orderDetail.ParkingFee = product.ParkingFee * productModel.Quantity;
            //堂食无打包费
            if (product.ProductPrepaidType == ProductPrepaidType.TakeOut && requestModel.DeliveryInfo != null && requestModel.DeliveryInfo.TransportForm == TransportFormType.DineIn)
            {
                orderDetail.ParkingFee = 0;
            }

            orderDetail.ProductPlatform = product.ProductPlatform;
            orderDetailList.Add(orderDetail);

            return result;
        }

        /// <summary>
        /// 获取订单实体
        /// </summary>
        /// <param name="product">数据库中的商品实体</param>
        /// <param name="productModel">前端传入的商品实体</param>
        /// <param name="orderGroupByKeyFormat">订单分组的key规范</param>
        /// <param name="orderDictForShopAndTransportFormType">按照配送分组的订单字典</param>
        /// <param name="userAddr">用户收货地址</param>
        /// <param name="shop">商户实体</param>
        /// <param name="requestModel">前端请求入参实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public Order GetOrderEntity(MallConfig mallConfig, Product product, OrderProductSModel productModel, string orderGroupByKeyFormat
            , Dictionary<string, Order> orderDictForShopAndTransportFormType, UserAddress userAddr, ShopShowConfig shop, OrderSubmitSModel requestModel
            , DateTime nowTime, string cardNo)
        {
            Order order = null;

            var orderGroupByKey = "";

            #region 配送信息
            //物流
            if (productModel.DeliverType == DeliverType.Logistics)
            {
                orderGroupByKey = string.Format(orderGroupByKeyFormat, product.ShopID, product.ChannelID, productModel.TransportFormType, DeliverType.Logistics);
            }
            //电子券
            else if (productModel.DeliverType == DeliverType.Coupon)
            {
                orderGroupByKey = string.Format(orderGroupByKeyFormat, product.ShopID, "", "", DeliverType.Coupon);
            }
            //虚拟商品
            else if (productModel.DeliverType == DeliverType.Virtual)
            {
                orderGroupByKey = string.Format(orderGroupByKeyFormat, product.ShopID, "", "", DeliverType.Virtual);
            }
            //自提
            else
            {
                orderGroupByKey = string.Format(orderGroupByKeyFormat, product.ShopID, product.ChannelID, "", DeliverType.StorePickup);
            }
            #endregion

            //京东国际海库，需要按照仓库编码 拆单
            if (product.ProductSource3TP == ProductSource3TP.JDInternational)
            {
                orderGroupByKey = $"{orderGroupByKey}_{product.WarehouseCode}";
            }

            if (orderDictForShopAndTransportFormType.ContainsKey(orderGroupByKey))
            {
                order = orderDictForShopAndTransportFormType[orderGroupByKey];
                return order;
            }

            order = new Order();
            order.CreateTime = nowTime;
            order.Mobile = requestModel.Mobile;
            order.CardNo = cardNo;

            #region 收货地址
            if (userAddr != null)
            {
                //配送地址
                order.SendAddress = "";

                order.Province = userAddr.Province;
                order.ProvinceID = userAddr.ProvinceID;
                order.City = userAddr.City;
                order.CityID = userAddr.CityID;
                order.District = userAddr.District;
                order.DistrictID = userAddr.DistrictID;
                order.Town = userAddr.Town;
                order.TownID = userAddr.TownID;
                order.ReceiveAddress = userAddr.Address;
                order.Receiver = userAddr.UserName;
                order.ReceiverPhone = userAddr.Mobile;
                order.ZipCode = userAddr.ZipCode;
            }
            else
            { //若没有收货地址，则将当前用户的姓名和手机号当作收货人信息保存
                order.Receiver = requestModel.UserName;
                order.ReceiverPhone = requestModel.Mobile;
            }
            #endregion

            order.OrderStatus = OrderStatus.Unpay;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;//第三方订单状态
            order.OrderPayStatus = OrderPayStatus.Unpay;
            order.LogisticsStatus = LogisticsStatus.UnSend;
            order.ProductSource3TP = product.ProductSource3TP;//订单的商品来源(订单已经按商品渠道拆分过，所以同一个订单下的商品来源应该是一致的)
            order.IsComment = false;

            order.UID = requestModel.UserID;
            order.UserName = requestModel.UserName;
            order.GroupID = requestModel.MallID != product.MallID ? product.GroupID : 0;
            order.MallID = requestModel.MallID;// 集团商品中如是其它商场的
            order.ShopID = product.ShopID;
            order.ShopCode = shop.ShopCode;
            order.ChannelID = product.ChannelID;
            if (productModel.TransportFormType != null)
            {
                order.TransportFormType = (TransportFormType)productModel.TransportFormType;
            }
            order.DeliverType = productModel.DeliverType;

            order.OrderPoints = 0;
            order.OrderPointsDeductionPrice = 0;
            order.TotalPrice = 0;
            order.TotalPoints = 0;
            order.PostFee = 0;
            order.BackTotalPrice = 0;

            order.InvoiceIssuedType = InvoiceIssuedType.Ordinary;
            order.Status = Status.Normal;
            order.DataSource = requestModel.DataSource;

            //客户备注
            order.ClientRemark = productModel.ClientRemark;
            //真实姓名和身份证号
            order.IdentityName = requestModel.IdentityName;
            order.IdentityNo = requestModel.IdentityNo;

            //用户预约配送时间
            order.SBDTimeStart = productModel.SBDTimeStart;
            order.SBDTimeEnd = productModel.SBDTimeEnd;

            //订单
            order.OrderProcessState = (OrderProcessState)(OrderProcessState.Processing | OrderProcessState.UnSucces);
            //在此时还没有调用第三方接口·
            order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;

            order.OrderNo = AutoIncrementedBusiness.GetInstance.GetOrderNo(requestModel.MallID);

            order.OrderType = requestModel.OrderType;

            //判断是否为项目导入到集团的商品，并且不是本商场下单
            if (product.MallID > 0 && product.GroupID > 0 && product.MallID != mallConfig.MallID)
            {
                var groupConfig = ShopBaseConfigBusiness.GetInstance.GetByGroupID(mallConfig.GroupID) ?? new ShopBaseConfig();
                order.ShopID = groupConfig.ShopID;
                order.SourceMallID = product.MallID;
                order.SourceShopID = product.ShopID;
                order.ShopCode = "";
            }

            if (product.ProductPrepaidType == ProductPrepaidType.TakeOut)
            {
                order.OrderType = OrderType.TakeOut;
            }
            orderDictForShopAndTransportFormType.Add(orderGroupByKey, order);

            return order;
        }

        /// <summary>
        /// 获取用户选择的物流模板
        /// </summary>
        /// <param name="product">商品实体</param>
        /// <param name="deliverModelList">运费模板集合</param>
        /// <param name="existsNotStorePickup">存在非自提的商品</param>
        /// <param name="productModel">前端传入的商品实体</param>
        /// <returns></returns>
        public Result<DeliverTemplateBModel, DeliverTemplateDetail> GetDeliverTemplate(Product product, List<DeliverTemplateBModel> deliverModelList
            , bool existsNotStorePickup, OrderProductSModel productModel)
        {
            Result<DeliverTemplateBModel, DeliverTemplateDetail> result = new Result<DeliverTemplateBModel, DeliverTemplateDetail>();

            //包含物流方式
            //bool isChecked = (int)((int)(product.DeliverType) & (int)DeliverType.Logistics) == (int)DeliverType.Logistics;
            bool isChecked = (int)(product.DeliverType & DeliverType.Logistics) == (int)DeliverType.Logistics;
            if (isChecked && existsNotStorePickup)
            {
                result.Data = deliverModelList.FirstOrDefault(x => x.DeliverTemplate.ID == product.DeliverTemplateID && product.DeliverType != DeliverType.StorePickup);
                if (result.Data == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("{0}商品缺少运费模板配置", product.Name);
                    return result;
                }
            }

            //物流
            if (productModel.DeliverType == DeliverType.Logistics)
            {
                //deliverInfoModel = deliverTemplateModel.DeliverTemplate.DetailList.FirstOrDefault(f => f.TransportFormType == productModel.TransportFormType);
                //上面一行只是从该商品对应的运费模板中获取了对应物流方式的第一个或者默认的模板，有可能该物流模板对应物流方式有多个配置详细（1：上海：2：湖北：3：湖北的武汉一共就是三条物流详细）

                //获取用户当前物流方式下的收货地址对应的运费模板详细
                result.Data2 = result.Data.DeliverTemplateDetailBModelList.FirstOrDefault(x => x.DeliverTemplateDetail.TransportFormType == productModel.TransportFormType).DeliverTemplateDetail;

                if (result.Data2 == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("{0}商品缺少运费模板配置", product.Name);
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 选购的商品基础信息验证
        /// </summary>
        /// <param name="product">商品实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public Result ProductCheck(Product product, DateTime nowTime)
        {
            Result result = new Result();
            //选购商品信息
            if (product == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = string.Format("选购商品信息不存在");
                return result;
            }

            product.OnSaleStatus = ProductHelper.GetSaleStatus(product.OnSaleStatus, product.PutawayStartTime, product.PutawayEndTime);

            if (product.OnSaleStatus != OnSaleStatus.OnSale)
            {
                result.Code = CodeEnum.Error;
                result.Message = string.Format("{0} 还未上架，暂时无法购买", product.Name);
                return result;
            }

            return result;
        }
        /// <summary>
        /// 商品对应的规格基本信息验证
        /// </summary>
        /// <param name="product">商品实体</param>
        /// <param name="productSpec">商品规格实体</param>
        /// <param name="productModel">前端传入的商品实体</param>
        /// <returns></returns>
        public Result ProductSpecCheck(Product product, ProductSpecBModel productSpec, OrderProductSModel productModel)
        {
            Result result = new Result();
            //选购商品Spec数据
            if (productSpec == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = string.Format("选购商品信息不存在");
                return result;
            }
            else if (productModel.Quantity > productSpec.StoreCount)
            {
                result.Code = CodeEnum.Error;
                if (!string.IsNullOrWhiteSpace(productSpec.PropertyValueNames))
                {
                    result.Message = string.Format("选购商品{0}({1})库存不足", product.Name, productSpec.PropertyValueNames);
                }
                else
                {
                    result.Message = string.Format("选购商品{0}库存不足", product.Name);
                }
                return result;
            }

            if (!productSpec.IsSale)
            {
                result.Code = CodeEnum.Error;
                result.Message = string.Format("选购商品{0}的规格“{1}”已取消售卖", product.Name, productSpec.PropertyValueNames);
                return result;
            }

            return result;
        }

        /// <summary>
        ///  江湖商品规格校验
        ///  1. 用户地址检查
        ///  2. 库存校验
        /// </summary>
        /// <param name="productSpecs"></param>
        /// <param name="productModels"></param>
        /// <param name="useraddress"></param>
        /// <returns></returns>
        private Result JDProductSpecCheck(List<JDProductCheckBModel> jdCheckList, UserAddress useraddress)
        {
            Result result = new Result();
            if (jdCheckList.Count <= 0)
            {
                return result;
            }

            if (useraddress == null)
            {
                return result;
            }

            #region 用户地址检查和映射

            GetJDAddressFromAddressRequest getJDAddressFromAddressRequest = new GetJDAddressFromAddressRequest(useraddress.UID)
            {
                address = UserInfoUtil.GetDetailAddress(useraddress)
            };

            var JDRegionMap = JDOrderService.GetInstance.InvokeJDAPI<GetJDAddressFromAddressResponse>(getJDAddressFromAddressRequest, JDUrlConfig.GetJDAddressFromAddress, true, 2);

            if (JDRegionMap.success == false
                || JDRegionMap.value.provinceId <= 0
                || JDRegionMap.value.cityId <= 0
                || JDRegionMap.value.countyId <= 0)
            {
                result.Code = CodeEnum.JDProductAddressFail;
                result.Message = "地址转换失败，请修改地址";
                return result;
            }

            #endregion

            var productSpecsByGroup = jdCheckList.GroupBy(x => x.SkuGroupCode);

            foreach (var specs in productSpecsByGroup)
            {
                #region 构建库存查询请求

                StockQueryRequest request = new StockQueryRequest()
                {
                    groupCode = specs.Key,
                    province = (int)JDRegionMap.value.provinceId,
                    city = (int)JDRegionMap.value.cityId,
                    county = (int)JDRegionMap.value.countyId,
                    town = (int)JDRegionMap.value.townId
                };

                List<Sku> skus = new List<Sku>();
                foreach (var spec in specs)
                {
                    skus.Add(new Sku()
                    {
                        skuId = spec.Code,
                        num = spec.Quantity
                    });
                }
                request.skus = skus;
                #endregion

                var response = JDProductService.GetInstance.InvokeJDAPI<Dictionary<string, bool>>(request, JDUrlConfig.StockQuery);

                if (response.success == false || response.value.Count <= 0)
                {
                    result.Code = CodeEnum.JDProductNoStock;
                    result.Message = "库存查询失败,商品组：" + specs.Key;
                    return result;
                }

                var noStockSkus = response.value.Where(x => x.Value == false).ToList();

                if (noStockSkus.Count > 0)
                {
                    var noStockSkuIds = noStockSkus.Select(x => x.Key).ToList();
                    var noStockSpecs = jdCheckList.Where(x => noStockSkuIds.Contains(x.Code)).ToList();
                    var noStockNames = string.Join("、", noStockSpecs.Select(x => x.PropertyValueNames));

                    result.Code = CodeEnum.JDProductNoStock;
                    result.Message = "规格（" + noStockNames + "）库存不足";
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 开普勒商品规格校验
        /// </summary>
        /// <param name="jdCheckList"></param>
        /// <param name="useraddress"></param>
        /// <returns></returns>
        private Result JDCPTProductSpecCheck(List<JDProductCheckBModel> jdCPTCheckList, UserAddress useraddress, long mallID, ProductSource3TP source3TP)
        {
            Result result = new Result();
            if (jdCPTCheckList.Count <= 0)
            {
                return result;
            }

            if (useraddress == null)
            {
                return result;//地址未传时，不做校验
            }

            #region 构建库存查询请求

            List<SkuQuantity> skuQuantityList = new List<SkuQuantity>();

            foreach (var spec in jdCPTCheckList)
            {
                skuQuantityList.Add(new SkuQuantity
                {
                    quantity = spec.Quantity,
                    skuId = Convert.ToInt64(spec.Code)
                });
            }

            AreaStockStateParam stockStateParam = new AreaStockStateParam()
            {
                address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address()
                {
                    fullAddress = UserInfoUtil.GetDetailAddress(useraddress)
                },
                skuQuantityList = skuQuantityList
            };

            CPT_QueryAreaStockStateRequest stockStateRequest = new CPT_QueryAreaStockStateRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(JDCPTUtil.GetByProductSource3tp(source3TP)),
                stockStateParam = stockStateParam
            };

            #endregion

            var queryStockStateResponse = QueryAreaStockService.GetInstance.InvokeSync(stockStateRequest, mallID, "", JDCPTUtil.GetByProductSource3tp(source3TP));

            if (queryStockStateResponse.code != "0" || queryStockStateResponse.result.success == false)
            {
                result.Code = CodeEnum.JDProductNoStock;
                result.Message = "库存校验失败：" + queryStockStateResponse.result.errMsg;
                return result;
            }

            var noStockSkus = queryStockStateResponse.result.stockStateList.Where(x => x.areaStockState != 1).ToList();

            if (noStockSkus.Count > 0)
            {
                var noStockSkuIds = noStockSkus.Select(x => x.skuQuantity.skuId.ToString()).ToList();
                var noStockSpecs = jdCPTCheckList.Where(x => noStockSkuIds.Contains(x.Code)).ToList();
                var noStockNames = string.Join("、", noStockSpecs.Select(x => x.PropertyValueNames));

                result.Code = CodeEnum.JDProductNoStock;
                result.Message = "规格（" + noStockNames + "）库存不足";
                return result;
            }

            return result;
        }

        /// <summary>
        /// 开普勒商品上下架校验
        /// </summary>
        /// <param name="jdProductCheckList"></param>
        /// <returns></returns>
        private Result JDCPTProductSaleStatus(List<JDProductCheckBModel> jdProductCheckList, long mallID, ProductSource3TP source3TP)
        {
            var result = new Result();
            var res = GetSkuDetailService.GetInstance.InvokeSync(GetSkuDetailService.GetInstance.GetRequest(jdProductCheckList.Select(x => x.Code).ToList(), JDCPTUtil.GetByProductSource3tp(source3TP)), mallID, jdProductCheckList.FirstOrDefault()?.Code, JDCPTUtil.GetByProductSource3tp(source3TP));
            if (res.code != "0" || res.result == null || res.result.success == false || res.result.data == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商品信息异常，请联系相关工作人员";
                return result;
            }
            var offlineList = res.result.data.Where(x => x.skuBaseInfo.skuStatus == 0).Select(x => x.skuBaseInfo.skuName).ToList();
            if (offlineList.Count > 0)
            {
                result.Code = CodeEnum.ItemSkuNotExist;
                foreach (var item in offlineList)
                {
                    int index = offlineList.IndexOf(item);
                    result.Message += (item.Length <= 10 ? item : item.Substring(0, 10) + "...");
                    if (index != offlineList.Count - 1)
                    {
                        result.Message += ";";
                    }
                }
                result.Message += " 已下架，请重新选择";
            }

            return result;

        }

        /// <summary>
        /// 京东VOP库存、可售校验
        /// </summary>
        /// <param name="jdProductCheckList"></param>
        /// <returns></returns>
        private Result JDVOPProductSaleStatus(List<JDProductCheckBModel> jdProductCheckList, UserAddress useraddress)
        {
            var result = new Result();
            //当用户还没有配置过收货地址时，useraddress为空会导致报错
            if (useraddress == null)
            {
                return result;
            }

            //商品信息集合
            List<SkuNumBaseGoodsReq> skuNumInfoList = new List<SkuNumBaseGoodsReq>();
            foreach (var item in jdProductCheckList)
            {
                skuNumInfoList.Add(new SkuNumBaseGoodsReq()
                {
                    skuNumber = item.Quantity,
                    skuId = item.Code
                });
            }

            //根据userAddress转换京东VOP需要的省市区ID
            string address = UserInfoUtil.GetDetailAddress(useraddress);
            JDVOPRpcResult<QueryAreaFourIdOpenRespModel> queryAreaIdResponse = JDVOPService.GetInstance.QueryAreaIdByDetailStr(0, address);
            if (!queryAreaIdResponse.Success
                 || queryAreaIdResponse.Result.ProvinceId <= 0
                 || queryAreaIdResponse.Result.CityId <= 0
                 || queryAreaIdResponse.Result.CountyId <= 0)
            {
                result.Code = CodeEnum.JDProductAddressFail;
                result.Message = "地址转换失败，请修改地址";
                return result;
            }
            AreaBaseInfoGoodsReq areaInfo = new AreaBaseInfoGoodsReq()
            {
                provinceId = queryAreaIdResponse.Result.ProvinceId,
                cityId = queryAreaIdResponse.Result.CityId,
                countyId = queryAreaIdResponse.Result.CountyId,
                townId = queryAreaIdResponse.Result.TownId,
            };

            #region 商品可采校验
            JDVOPRpcResult<List<GetSkuCanSaleModel>> canSaleCheckResponse = JDVOPService.GetInstance.GetSkusAllSaleState(0, skuNumInfoList, areaInfo);
            if (!canSaleCheckResponse.Success)
            {
                result.Code = CodeEnum.VOP_SaleStateCheckFail;
                result.Message = "商品信息异常，请联系相关工作人员";
                return result;
            }

            var canNotPurchaseList = canSaleCheckResponse.Result.Where(x => x.CanPurchase == false).ToList();
            if (canNotPurchaseList.Count > 0)
            {
                result.Code = CodeEnum.VOP_SaleStateCheckFail;
                foreach (var item in canNotPurchaseList)
                {
                    int index = canNotPurchaseList.IndexOf(item);
                    var sku = jdProductCheckList.FirstOrDefault(x => x.Code.Equals(item.SkuId));
                    if (sku != null && sku.PropertyValueNames.Length > 0)
                    {
                        result.Message += (sku.PropertyValueNames.Length <= 10 ? sku.PropertyValueNames : (sku.PropertyValueNames.Substring(0, 10) + "..."));
                    }
                    if (index != canNotPurchaseList.Count - 1)
                    {
                        result.Message += ";";
                    }
                }
                result.Message += " 已下架，请重新选择";
            }
            #endregion

            #region 商品库存校验
            JDVOPRpcResult<List<GetNewStockByIdModel>> storeCheckResponse = JDVOPService.GetInstance.GetNewStockById(0, areaInfo, skuNumInfoList);
            if (!storeCheckResponse.Success)
            {
                result.Code = CodeEnum.VOP_StoreCheckFail;
                result.Message = "库存校验失败：" + storeCheckResponse.ResultMessage;
                return result;
            }
            var noStockSkus = storeCheckResponse.Result.Where(x => x.StockStateType == 34 || x.StockStateType == 99).ToList();

            if (noStockSkus.Count > 0)
            {
                var noStockSkuIds = noStockSkus.Select(x => x.SkuId.ToString()).ToList();
                var noStockSpecs = jdProductCheckList.Where(x => noStockSkuIds.Contains(x.Code)).ToList();
                var noStockNames = string.Join("、", noStockSpecs.Select(x => x.PropertyValueNames));

                result.Code = CodeEnum.VOP_StoreCheckFail;
                result.Message = "规格（" + noStockNames + "）库存不足";
                return result;
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 清关信息验证
        /// </summary>
        /// <param name="productList">商品集合</param>
        /// <param name="uid">用户ID</param>
        /// <param name="identityName"></param>
        /// <param name="identityNo"></param>
        /// <returns></returns>
        public Result CustomClearCheck(List<Product> productList, long uid, string identityName, string identityNo)
        {
            Result result = new Result();
            //是否需要填写清关信息
            bool hasCustomClear = false;
            foreach (Product product in productList)
            {
                if (product.HasCustomClear)
                {
                    hasCustomClear = true;
                    break;
                }
            }

            if (!hasCustomClear)
            {
                return result;
            }

            //超出限制时必须要填写真实姓名和身份证号
            if (string.IsNullOrWhiteSpace(identityName))
            {
                result.Code = CodeEnum.Error;
                result.Message = "请填写真实姓名";
                return result;
            }
            if (string.IsNullOrWhiteSpace(identityNo))
            {
                result.Code = CodeEnum.Error;
                result.Message = "请填写身份证号";
                return result;
            }
            //若真实姓名或身份证号填写了，则验证其格式是否符合规范
            if (!string.IsNullOrWhiteSpace(identityName))
            {
                //验证真实姓名是否符合要求的格式（2到20位汉字）
                Regex reg_IdentityName = new Regex("^[\u4E00-\u9FA5]{2,20}$");
                if (!(reg_IdentityName.Match(identityName).Success))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "您输入的姓名不正确，请重新输入";
                    return result;
                }
            }
            if (!string.IsNullOrWhiteSpace(identityNo))
            {
                //验证身份证号是否符合规则要求
                if (!CommonHelper.CheckIDCard(identityNo))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "您输入的身份证号不正确，请重新输入";
                    return result;
                }
            }

            #region 保存用户填写的清关信息到数据库中
            CustomClearanceInfo ccInfo = new CustomClearanceInfo()
            {
                UserID = uid,
                IdentityName = identityName,
                IdentityNo = identityNo,
                UpdateTime = DateTime.Now
            };
            CustomClearanceInfoRep.InsertOrUpdateByUid(ccInfo);
            #endregion

            return result;
        }

        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="orderDictForShop"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private Result CreateOrder(long orderTradeID, string orderTradeNo, List<Order> orderList, List<OrderDetail> orderDetailList, Dictionary<Order, List<long>> orderWithItemDict, MallConfig mallconfig)
        {
            Result result = new Result();

            List<OrderExpand> orderExpandList = new List<OrderExpand>();
            var shopIds = orderList.Where(x => x.ShopID != RepositoryConfig.VirtulShopID).Select(x => x.ShopID).Distinct().ToList();
            var shopShowConfigs = ShopShowConfigRep.GetList(x => shopIds.Contains(x.ShopID));



            //插入订单
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var order in orderList)
                {

                    order.OrderTradeID = orderTradeID;
                    order.OrderTradeNo = orderTradeNo;
                    Order oModel = work.OrderRep.Add(order);
                    work.Save();
                    if (oModel == null || oModel.ID == 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "提交订单失败";
                        return result;
                    }
                    orderDetailList.ForEach(o =>
                    {
                        if (orderWithItemDict[order].Contains(o.ProductID))
                        {
                            o.OrderID = order.ID;
                            o.OrderNo = order.OrderNo;
                            o.OrderTradeID = orderTradeID;
                            o.OrderTradeNo = orderTradeNo;
                        }
                    });

                    //保存订单历史记录
                    AddOneOrderHistory(order.ID, order.UID, order.UserName, "创建猫酷订单", OrderOperateType.Order_Create);

                    orderExpandList.Add(GetOrderExpandEntity(order, mallconfig, shopShowConfigs));
                }

                //插入订单详情
                foreach (var item in orderDetailList)
                {
                    OrderDetail dModel = work.OrderDetailRep.Add(item);
                    work.Save();
                    if (dModel == null || dModel.ID == 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "提交订单失败";
                        return result;
                    }
                }

                //插入订单详情对应得扩展信息
                AddOrderDetailExpands(orderDetailList);
            }


            //新增订单扩展OrderExpand
            orderExpandRep.AddBatch(orderExpandList);

            return result;
        }

        /// <summary>
        /// 插入订单详情对应得扩展信息
        /// </summary>
        /// <param name="orderDetailList"></param>
        private void AddOrderDetailExpands(List<OrderDetail> orderDetailList)
        {
            List<OrderDetailExpand> odExpandList = new List<OrderDetailExpand>(orderDetailList.Count);
            foreach (OrderDetail od in orderDetailList)
            {
                OrderDetailExpand expand = new OrderDetailExpand()
                {
                    OrderID = od.OrderID,
                    OrderDetailID = od.ID,
                    MallID = od.MallID,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                odExpandList.Add(expand);
            }
            orderDetailExpandRep.AddBatch(odExpandList);
        }

        /// <summary>
        /// 获取订单扩展表实体
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private OrderExpand GetOrderExpandEntity(Order order, MallConfig mallconfig, List<ShopShowConfig> shopShowConfigs)
        {
            var shopShowConfig = shopShowConfigs.FirstOrDefault(x => x.ShopID == order.ShopID) ?? new ShopShowConfig();
            return new OrderExpand()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderID = order.ID,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                ProductBonus = mallconfig.ProductBonus,
                ProductMoney = mallconfig.ProductMoney,
                IsMallShop = shopShowConfig.IsMallShop
            };
        }

        /// <summary>
        /// 非第三方库存
        /// </summary>
        /// <param name="skuToUpdateQuaList">item1：productID，item2：商品规格</param>
        /// <param name="mid"></param>
        /// <returns></returns>
        public Result DeductInventoryMall(List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList, long mid, List<Product> productList)
        {
            Result result = new Result();
            List<Tuple<int, ProductSpec, bool, long, string, PutTypeEnum>> list = new List<Tuple<int, ProductSpec, bool, long, string, PutTypeEnum>>();
            foreach (var item in specToUpdateQuaList)
            {
                list.Add(new Tuple<int, ProductSpec, bool, long, string, PutTypeEnum>(item.Item1, Web.Util.ModelConverter.ConvertObject<ProductSpecBModel, ProductSpec>(item.Item2), item.Item2.IsAct, item.Item2.ActId, item.Item2.ActItemId + "", item.Item2.ActType));
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var res = work.ProductSpecRep.FindAndModifyForSubtractStoreCount(list);
                if (res.Count != 0)
                {
                    result.Code = CodeEnum.Error;
                    var str = "";
                    foreach (var item in res)
                    {
                        var spec = specToUpdateQuaList.Select(o => o.Item2).FirstOrDefault(o => o.ID == item);
                        var product = productList.FirstOrDefault(o => o.ID == spec.ProductID);
                        str += string.Format("商品{0}({1})库存不足", product.Name, spec.PropertyValueNames);
                    }
                    result.Message = str;
                }
            }
            return result;
        }

        /// <summary>
        /// 第三方库存（锁定单张订单的库存）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="order">订单实体</param>
        /// <param name="orderDetailList">属于该订单的订单详细实体集合</param>
        /// <returns></returns>
        //private Result ReservationInventory(long mid, Order order, List<OrderDetail> orderDetailList, Shop shopInfo, string vipCardNo)
        //{
        //    Result result = new Result();
        //    Inventory.ItemInventory itemInven = new Inventory.ItemInventory();
        //    List<Inventory.Model.Sales> saleList = new List<Inventory.Model.Sales>();
        //    foreach (var od in orderDetailList.Where(x => x.OrderNo == order.OrderNo))
        //    {
        //        Inventory.Model.Sales sale = new Inventory.Model.Sales()
        //        {
        //            Quantity = od.Quantity,
        //            SkuCode = od.ProductSpecCode
        //        };
        //        saleList.Add(sale);
        //    }
        //    var r = itemInven.Reservation(mid, saleList, shopInfo.ShopCode, order.CreateTime, order.OrderNo, vipCardNo);
        //    if (r.Code == Inventory.CodeEnum.Success)
        //    {
        //        order.OrderThirdPartyProcess = OrderThirdPartyProcess.Reservation;
        //    }
        //    else
        //    {
        //        order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;
        //        result.Code = CodeEnum.Error;
        //        result.Message = r.Message;
        //    }
        //    return result;
        //}

        /// <summary>
        /// 筛选订单并创建（本地或第三方库存）
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderList"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="resultCode"></param>
        /// <returns></returns>
        public Result ScreenOrder(OrderTrade orderTradeModel, List<Order> orderList, List<OrderDetail> orderDetailList, Dictionary<Order, List<long>> orderWithItemDict, CodeEnum resultCode, MallConfig mallconfig)
        {
            Result result = new Result();
            //保存订单及订单详细的数据
            var orderNoList = orderList.Select(x => x.OrderNo);
            var odList = orderDetailList.Where(x => orderNoList.Contains(x.OrderNo)).ToList();
            var resultCreateOrder = CreateOrder(orderTradeModel.ID, orderTradeModel.OrderTradeNo, orderList, odList, orderWithItemDict, mallconfig);
            if (resultCreateOrder.Code == CodeEnum.Success)
            {
                //订单和订单的处理状态都改为已成功加已处理完成
                var ops = (OrderProcessState.Processed | OrderProcessState.UnSucces);
                if (resultCode == CodeEnum.Success)
                {
                    ops = (OrderProcessState.Processed | OrderProcessState.Succes);
                }
                foreach (var oMall in orderList)
                {
                    oMall.OrderProcessState = ops;
                }
                foreach (var odMall in orderDetailList)
                {
                    odMall.OrderProcessState = ops;
                }
                //OrderTrade、所有Order、所有OrderDetail都更新到数据库中成功，则将订单交易表的处理状态变更为已处理加成功的状态
                orderTradeModel.OrderProcessState = ops;
            }
            else
            {
                result.Code = resultCreateOrder.Code;
                result.Message = resultCreateOrder.Message;
                return result;
            }
            return result;
        }

        #endregion

        #region 订单预检查

        /// <summary>
        /// 订单预检查
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="shoppingCartIdsStr"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <param name="backupfield1"></param>
        /// <param name="backupfield2"></param>
        /// <returns></returns>
        public ResponseModel<OrderPreCheckResponse> OrderPreCheck(long uid, long mid, long productId, string skuId)
        {
            var response = new ResponseModel<OrderPreCheckResponse>();
            response.Data = new OrderPreCheckResponse()
            {
                IsSucess = false,
            };

            #region Start: 并发锁,防止用户重复查询
            bool locked = OrderRep_Redis.LockTake_PreCheck(uid, productId, 10);
            if (!locked)
            {
                response.Data.MessageTitle = "查询异常";
                response.Data.Message = "正在查询中，请勿重复操作";
                return response;
            }
            #endregion

            //从缓存中获取数据
            string cacheKey = $"OrderBusinessService_OrderPreCheck_{mid}_{uid}_{productId}_{skuId}";
            bool getCache = memoryCache.Value.TryGetValue(cacheKey, out ResponseModel<OrderPreCheckResponse> cacheResponse);
            if (getCache)
            {
                OrderRep_Redis.LockRelease_PreCheck(uid, productId);
                return cacheResponse;
            }

            #region 1.判断商场是否打开了关闭部分服务的配置
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            if (mallConfig != null && mallConfig.IsStopService)
            {
                response.Data.MessageTitle = "当前不支持购买";
                response.Data.Message = "商家暂时停止商品购买服务，请稍后再试";
                OrderRep_Redis.LockRelease_PreCheck(uid, productId);
                return response;
            }
            #endregion

            #region 2.商品配置的会员权限检查

            ResponseModel<bool> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRights(uid, productId, mid);
            if (checkVipRightsResponse.Data)
            {
                response.Data.NeedOpenCard = true;
                response.Data.MessageTitle = "以下卡等级可购买";
                response.Data.Message = checkVipRightsResponse.Message;
                return response;
            }
            if (checkVipRightsResponse.Code != CodeEnum.Success)
            {
                response.Data.MessageTitle = "以下卡等级可购买";
                response.Data.Message = checkVipRightsResponse.Message;
                response.Data.ForbidBuy = true;
                OrderRep_Redis.LockRelease_PreCheck(uid, productId);
                return response;
            }

            #endregion

            #region 3.勋章验证
            Result checkMedalResult = CheckUserMedal(mid, uid, skuId, productId);
            if (checkMedalResult.Code != CodeEnum.Success)
            {
                response.Data.MessageTitle = "仅限以一下勋章购买";
                response.Data.Message = checkMedalResult.Message;
                OrderRep_Redis.LockRelease_PreCheck(uid, productId);
                return response;
            }
            #endregion

            #region End: 解除并发锁

            OrderRep_Redis.LockRelease_PreCheck(uid, productId);

            #endregion

            response.Data.IsSucess = true;

            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(5, IntervalType.Second).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, response, expireTime);

            return response;
        }



        /// <summary>
        /// 勋章专享验证
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="skuId"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        private Result CheckUserMedal(long mid, long uid, string skuId, long productId)
        {
            if (!string.IsNullOrWhiteSpace(skuId))
            {
                var shopIds = new List<long>();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var product = work.ProductRep.Get(x => x.ID == productId);
                    shopIds.Add(product.ShopID);
                }
                return CheckProductMedal(mid, uid, shopIds, new List<string> { skuId });
            }
            return new Result();
        }

        #endregion

        #endregion

        #region 生成提货券
        /// <summary>
        /// 生成提货券
        /// </summary>
        /// <param name="ordercollect"></param>
        public DeliveryCoupon CreateItemCoupon(Order order, DateTime dt)
        {
            //根据订单生成提货券
            if (order.DeliverType == DeliverType.StorePickup)
            {
                //商户配置项
                var shopName = GetShopName(order.ShopID);

                DeliveryCoupon itemcoupon = new DeliveryCoupon();
                itemcoupon.CreateTime = dt;
                itemcoupon.StartValidityTime = dt;
                //if (shop.CouponValidityDays.HasValue)
                //{
                //    itemcoupon.EndValidityTime = dt.AddDays(shop.CouponValidityDays.Value);
                //}
                //else
                //{
                itemcoupon.EndValidityTime = null;
                //}

                itemcoupon.ShopID = order.SourceShopID > 0 ? order.SourceShopID : order.ShopID;
                itemcoupon.MallID = order.SourceMallID > 0 ? order.SourceMallID : order.MallID;
                itemcoupon.UID = order.UID;
                itemcoupon.UMobile = order.ReceiverPhone;
                itemcoupon.Name = shopName + "提货券";
                itemcoupon.OrderID = order.ID;
                itemcoupon.OrderNo = order.OrderNo;
                itemcoupon.PayStatus = DeliveryCouponPayStatus.PaySuccess;
                itemcoupon.UseStatus = DeliveryCouponUseStatus.UnUse;
                itemcoupon.UpdateTime = dt;

                DeliveryCouponRepAcknowledged.Insert(itemcoupon);

                //防止第三方接口出问题
                try
                {
                    var codeResult = UniqueCodeAPIClient.GetInstance.GetNum10ByID(UCodeType.ShoppingMallDeliveryCoupon, itemcoupon.ID);
                    if (codeResult.Code == Mc.UniqueCode.Code.CodeEnum.Success)
                    {
                        itemcoupon.VCode = System.Configuration.ConfigurationManager.AppSettings["PickUpPrefix"] + codeResult.Data;
                        DeliveryCouponRepAcknowledged.UpdateVCode(itemcoupon.ID, itemcoupon.VCode);
                    }
                }
                catch { }

                return itemcoupon;
            }
            return new DeliveryCoupon();
        }
        /// <summary>
        /// 获取商户名称
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        private string GetShopName(long shopId)
        {
            var info = ShopShowConfigRep.Get(o => o.ShopID == shopId && o.MallID > 1);
            if (info != null)
            {
                return info.ShopName;
            }
            try
            {
                var shop = ShopBusiness.GetInstance.Get(shopId);
                return shop.Name;
            }
            catch (Exception e)///失败返回shopId
            {
                return shopId + "";
            }
        }
        #endregion


        /// <summary>
        /// 刷新所有没有VCode的提货券
        /// </summary>
        public ResponseModel<List<string>> FlushCouponVCode()
        {
            List<DeliveryCoupon> noVcodeList = DeliveryCouponRep.GetList(x => x.VCode == null || x.VCode == "").ToList();
            List<string> messageList = new List<string>();
            if (noVcodeList != null && noVcodeList.Count > 0)
            {
                foreach (var dc in noVcodeList)
                {
                    var codeResult = UniqueCodeAPIClient.GetInstance.GetNum10ByID(UCodeType.ShoppingMallDeliveryCoupon, dc.ID);
                    if (codeResult.Code == Mc.UniqueCode.Code.CodeEnum.Success)
                    {
                        dc.VCode = codeResult.Data;
                        DeliveryCouponRep.UpdateVCode(dc.ID, dc.VCode);
                    }
                    string message = string.Format("_id为{0}的提货券{1}（OrderID：{2}）的VCode({3})更新成功", dc.ID, dc.Name, dc.OrderID, dc.VCode);
                    messageList.Add(message);
                }
            }
            else
            {
                messageList.Add("当前没有需要刷新VCode的提货券");
            }
            ResponseModel<List<string>> response = new ResponseModel<List<string>>() { Data = messageList };
            return response;
        }

        #region 根据订单Id来修改该订单是否已评价
        /// <summary>
        /// 根据订单Id来修改该订单是否已评价
        /// </summary>
        /// <param name="orderID">订单Id</param>
        /// <param name="isComment">是否评价</param>
        public void UpdateForIsCommentById(long orderID, bool isComment)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateForIsCommentById(orderID, isComment);
                work.Save();
            }
        }
        #endregion

        #region 确认收货
        /// <summary>
        /// 确认收货
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="uName">用户姓名</param>
        /// <param name="orderId">订单Id</param>
        /// <returns>1为成功，0为失败</returns>
        public int ConfirmReceive(long uid, string uName, long orderId)
        {
            //保存订单历史记录
            var orderHistory = AddOld(orderId, uid, uName);

            OrderBusiness.GetInstance.AddOneOrderHistory(orderId, uid, uName, "用户确认收货", OrderOperateType.Order_Recieve);

            int count = 0;
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                count = work.OrderRep.ConfirmReceive(uid, uName, orderId);
                order = work.OrderRep.Get(orderId);
                order.ReceiptTime = DateTime.Now;
            }
            if (count < 1)
            {
                return count;
            }

            AddNew(orderHistory);

            #region 消费积分添加

            AddConsume(orderHistory);

            #endregion

            #region 分销奖励解冻任务

            DistributionBusiness.GetInstance.AddDisReleaseTasks(orderId, DateTime.Now);

            #endregion

            #region 推进分账任务
            BrokerageShareTask shareTask = generalBrokerageShareTaskRep.ProcessTask(orderId, DateTime.Now);
            //如果没有分账任务时才需要去做交易分账解冻，否则就会重复解冻导致问题
            if (shareTask == null)
            {
                #region 交易分账解冻

                TradeRebateBusiness.GetInstance.CreateTradeRebateThawTask(orderHistory.OldOrder);

                #endregion
            }
            #endregion

            #region 开普勒订单、京东VOP确认收货
            if (orderHistory.OldOrder.ProductSource3TP == ProductSource3TP.JDCPT)
            {
                var skuMappingList = OrderSkuMappingBusiness.GetInstance.GetListByOrderId(orderId);
                var jdOrderIds = skuMappingList.Select(x => x.ThirdPartyOrderNo).Distinct().ToList();

                foreach (var jdOrderId in jdOrderIds)
                {
                    CPT_ConfirmDeliveryRequest confirmDeliveryRequest = new CPT_ConfirmDeliveryRequest()
                    {
                        customerId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTCustomerID"]),
                        clientPort = "8080",
                        channelId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTChannelID"]),
                        traceId = Guid.NewGuid().ToString(),
                        clientIp = "127.0.0.1",
                        appKey = ConfigurationManager.AppSettings["JDCPTApp_key"],
                        pin = ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                        orderId = Convert.ToInt64(jdOrderId)
                    };

                    var getLogisticresponse = ConfirmDeliveryService.GetInstance.InvokeSync(confirmDeliveryRequest, orderHistory.OldOrder.MallID, jdOrderId, ThirdApiType.JDCPT);

                    if (getLogisticresponse.code == "0" && getLogisticresponse.result.success)
                    {
                        //1. 非自营订单才需要调此接口，自营订单调此接口会抛出4002：订单类型不正确，无需重试的错误
                        //1.1 但是我们无法区分该订单是何类型订单，可直接调此接口，接口抛错，我们不再处理
                        //订单状态：‘待用户确认收货’状态
                        //非自营订单如果未调‘确认收货API’， 无法售后。 一定时间后，JD侧会自动确认收货，此时才能售后
                    }
                }
            }
            else if (orderHistory.OldOrder.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                var skuMappingList = OrderSkuMappingBusiness.GetInstance.GetListByOrderId(orderId);
                var jdOrderIds = skuMappingList.Select(x => x.ThirdPartyOrderNo).Distinct().ToList();

                foreach (var jdOrderId in jdOrderIds)
                {
                    JDVOPRpcResult<bool> getDeliveryInfoRes = JDVOPService.GetInstance.VopOrderConfirmReceiveByOrder(orderHistory.OldOrder.MallID, Convert.ToInt64(jdOrderId));

                    if (getDeliveryInfoRes.Success && getDeliveryInfoRes.Result != null)
                    {
                        //1. 非自营订单才需要调此接口，自营订单调此接口会抛出4002：订单类型不正确，无需重试的错误
                        //1.1 但是我们无法区分该订单是何类型订单，可直接调此接口，接口抛错，我们不再处理
                        //订单状态：‘待用户确认收货’状态
                        //非自营订单如果未调‘确认收货API’， 无法售后。 一定时间后，JD侧会自动确认收货，此时才能售后
                    }
                }
            }
            #endregion

            //添加开票任务
            if (!CustomHelper.IsCustomOrder(orderHistory.OldOrder.OrderType))
            {
                InvoiceService.GetInstance.AddInvoiceTask(order);
            }

            //添加消息推送任务
            MQMessagePushBusiness.GetInstance.InsertForConfirmReceipt(order);

            return count;
        }

        /// <summary>
        /// 添加消费积分
        /// </summary>
        /// <param name="orderHistory"></param>
        /// <param name="orderId"></param>
        public void AddConsume(OrderHistory orderHistory)
        {
            //品鉴箱押金订单不做消费积分
            if (orderHistory.OldOrder.OrderType == OrderType.CustomTastWineBoxDeposit)
            {
                return;
            }
            if (orderHistory.OldOrder.PayType != PayType.NoSelect && orderHistory.OldOrder.TotalPrice2 > 0)
            {
                //如何该商户开启了消费积分，则新增一条消费积分的任务表，并标识该订单为已经消费积分过(任务中标识)
                var shopConfig = ShopShowConfigRep.GetShopConfigByShopID(orderHistory.OldOrder.MallID, orderHistory.OldOrder.ShopID);
                if (shopConfig != null && shopConfig.IsConsume)
                {
                    //创建一条消费积分任务
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = orderHistory.OldOrder.ID
                    };

                    ConsumeTaskRep.Insert(consumeTask);
                }
            }
        }

        #endregion

        #region 取消订单

        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public Result CancelOrder(long uid, string uName, long mid, long orderTradeId)
        {
            Result result = new Result();
            #region 并发锁
            bool locked = OrderRep_Redis.LockeTake(orderTradeId, "CancelOrder");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            #endregion 
            //将未修改的订单信息保存在订单历史表中
            var orderHistoryList = AddOldForCancelOrder(orderTradeId, uid, uName);

            #region 基础数据获取及校验
            OrderTrade orderTrade = null;
            Order order = null;
            List<OrderDetail> orderDetailList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTrade = work.OrderTradeRep.GetOrderTradeById(orderTradeId, mid, uid);
                if (orderTrade == null)
                {
                    result.Code = CodeEnum.OrderCollectIsNotExists;
                    result.Message = "订单不存在[01]";
                    //解除并发锁
                    OrderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
                    return result;
                }
                //支付状态
                if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay)
                {
                    result.Code = CodeEnum.OrderCollectOrderPayStatusError;
                    result.Message = "只能取消未支付订单";
                    OrderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
                    return result;
                }


                //获取订单交易对应的所有订单详细
                order = work.OrderRep.GetList(x => x.OrderTradeID == orderTradeId).FirstOrDefault();

                if (order.OrderStatus == OrderStatus.SystemClose || order.OrderStatus == OrderStatus.AuditClose)
                {
                    result.Code = CodeEnum.OrderCollectOrderPayStatusError;
                    result.Message = "订单已取消，请勿重复";
                    OrderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
                    return result;
                }

                orderDetailList = work.OrderDetailRep.GetListOrderDetailByOrderTradeId(orderTradeId).ToList();
                if (order == null || orderDetailList == null || orderDetailList.Count == 0)
                {
                    result.Code = CodeEnum.OrderCollectIsNotExists;
                    result.Message = "订单不存在[02]";
                    OrderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
                    return result;
                }
            }
            #endregion

            //TransactionScope 中不能有多个Context
            //注：现在的配置只支持单数据库的本地事务（若要连接多个数据库做事务管理则需要打开服务和防火墙之类的配置）
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //退库存（包括本地库存和第三方库存）
                    //var orderTradeCount = work.OrderTradeRep.CancelOrderTrade(orderTradeId, uid, uName);
                    //if (orderTradeCount != 1)
                    //{
                    //    result.Code = CodeEnum.Error;
                    //    result.Message = "订单取消失败";
                    //    return result;
                    //}

                    //定制单取消还库存 单独处理
                    if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation)
                    {
                        //退库存（包括本地库存和第三方库存）
                        ReturnInventroy(order, orderDetailList);
                    }
                    else
                    {
                        CustomReturnInventroy(order, orderDetailList, work);
                    }

                    //退积分（如果有使用积分支付的话）
                    work.OrderRep.CancelOrder(uid, uName, orderTradeId);

                    //删除订单详细
                    //work.OrderDetailRep.CancelOrderDetail(uid, uName, orderTradeId);

                    //保存订单历史记录
                    AddOneOrderHistory(order.ID, uid, uName, "用户取消订单", OrderOperateType.Order_Cancel);

                    //保存订单历史记录数据
                    AddNewForCancelOrder(orderHistoryList, orderTradeId);

                    //提交事务
                    scope.Complete();

                    //取消定制订单
                    CancelCustomOrder(order, uid, uName);

                    //退积分（如果有使用积分支付的话）
                    ReturnBonus(orderTrade, order);

                    //重置用户对于该商品的购买数量记录
                    ProductCommonBusiness.GetInstance.QtyLimitUpdateCountReset(orderTrade.OrderTradeNo, orderDetailList);
                    //券回滚 
                    orderCancelRollbackCoupon(mid, uid, orderTrade, orderDetailList);

                    #region 拼团订单参团时，需要回滚剩余可参与人数
                    if (order.OrderType == OrderType.Group)
                    {
                        GroupBusiness.GetInstance.ResetGroupOrder(order.OrderNo);
                        GroupBusiness.GetInstance.CloseGroupJoin(order.OrderNo);//关闭拼团参与
                    }
                    #endregion

                }
            }
            //涉及到满减预算需要归还
            moneyOffBudgetReturnRep.Insert(new MoneyOffBudgetReturnTask(mid, orderTrade.OrderTradeNo, 0, 0, 1));
            memberBudgetReturnTaskRep.Insert(new MemberBudgetReturnTask(order.MallID, order.OrderTradeNo, order.ID, 0, 1));
            DelUnPayOrderCancelTask(orderDetailList.Select(x => x.OrderID).Distinct().ToList());
            result.Message = "取消订单成功";
            OrderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
            return result;
        }



        /// <summary>
        /// 取消定制订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="updateID"></param>
        /// <param name="updator"></param>
        private void CancelCustomOrder(Order order, long updateID, string updator)
        {
            if (!CustomHelper.IsCustomOrder(order.OrderType))
            {
                return;
            }
            //取消订单
            CustomOrderRep.Cancel(order.OrderTradeID, updateID, updator);
            var task = new DrpOrderCreateTask(order.MallID, order.OrderTradeID, true);
            task.UID = order.UID;
            drpOrderCreateTaskRep.Insert(task);
            //只要存在售后，分销侧 展示已售后
            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(order.MallID, order.OrderTradeID, 0, COrderStatus.UserClose));
        }

        /// <summary>
        /// 定制单取消
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="work"></param>
        private void CustomReturnInventroy(Order order, List<OrderDetail> orderDetailList, UnitOfWork work)
        {

            var task = new DrpReturnStockTask();
            task.OrderTradeID = order.OrderTradeID;
            task.UID = order.UID;
            task.ReturnType = 1;
            task.MallID = order.MallID;
            drpReturnStockTaskRep.Insert(task);
        }

        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="uid"></param>
        /// <param name="orderTrade"></param>
        /// <param name="orderDetailList"></param>
        private void orderCancelRollbackCoupon(long mid, long uid, OrderTrade orderTrade, List<OrderDetail> orderDetailList)
        {
            var orderDetailIds = orderDetailList.Select(o => o.ID);
            List<OrderPromotionDetail> orderPromotionDetail = orderPromotionDetailRep.GetList(o => orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order);
            bool isPromotion = false;
            var promotions = orderPromotionDetail.SelectMany(o => o.PromotionItems);
            if (promotions.Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers || o.Type == PromotionType.PointsCash || o.Type == PromotionType.MemberPromotion).Count() > 0)
            {
                isPromotion = true;
            }
            if (isPromotion)
            {
                OrderRollBack(mid, uid, orderTrade.OrderTradeNo);
            }
        }
        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="orderTrade"></param>
        private void ReturnBonus(OrderTrade orderTrade, Order order)
        {
            if (!orderTrade.MemberPay)
            {
                //没有积分支付方式时，无需做积分退还操作
                return;
            }

            #region 将退还积分任务添加到定时任务中
            var isCustom = CustomHelper.IsCustomOrder(order.OrderType);
            BonusReturnTask brTaskEntity = new BonusReturnTask()
            {
                Bonus = (double)orderTrade.TotalPoints,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = orderTrade.OrderTradeNo,
                OrderTradeNo = orderTrade.OrderTradeNo,
                MallID = orderTrade.MallID,
                UserID = orderTrade.UID,
                Reason = isCustom ? "订单取消（用户手动取消）退还酒币" : "订单取消（用户手动取消）退还积分"
            };
            BonusReturnTaskRep.Insert(brTaskEntity);
            #endregion

            #region 将退还积分保存在订单交易流水中
            OrderTradeDetail tradeDetail = new OrderTradeDetail()
            {
                MallID = orderTrade.MallID,
                MemberPay = true,
                TradePipelineType = TradePipelineType.ManualRefund,
                OrderTradeID = orderTrade.ID,
                OrderTradeNo = orderTrade.OrderTradeNo,
                UpdateTime = DateTime.Now,
                PayType = Mc.Mall.Enum.PayType.NoSelect,
                TotalPoints = orderTrade.TotalPoints,
                Desc = brTaskEntity.Reason
            };
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderTradeDetailRep.Add(tradeDetail);
            }
            #endregion
        }

        /// <summary>
        /// 退库存（包括本地库存和第三方库存）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        private void ReturnInventroy(Order order, List<OrderDetail> orderDetailList)
        {
            var returnInventory = new InventoryReturnNew();
            returnInventory.MallID = order.MallID;
            returnInventory.ShopID = order.ShopID;
            returnInventory.ShopCode = order.ShopCode;
            returnInventory.OrderNo = order.OrderNo;
            returnInventory.VipCode = orderDetailList[0].VipCode;
            returnInventory.ThirdType = order.InventoryThirdType.HasValue ? order.InventoryThirdType.Value : InventoryThirdType.Mall;

            foreach (var orderDetail in orderDetailList)
            {
                var returnItem = new ReturnItem()
                {
                    ProductID = orderDetail.ProductID,
                    PropertyValueIds = orderDetail.PropertyValueIds,
                    ItemSkuCode = orderDetail.ProductSpecCode,
                    Price = orderDetail.Price,
                    Quantity = orderDetail.Quantity,
                    OrderTime = orderDetail.CreateTime,
                };
                returnInventory.ReturnItemList.Add(returnItem);
            }
            InventoryReturnNewRep.Insert(returnInventory);
        }

        /// <summary>
        /// 一次修改多个Order时保存订单历史记录（专为取消订单服务）
        /// </summary>
        /// <param name="orderTradeId"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <returns></returns>
        private List<OrderHistory> AddOldForCancelOrder(long orderTradeId, long uid, string uName)
        {

            List<OrderHistory> orderHistoryList = new List<OrderHistory>();
            //对应的订单集合
            List<Order> orderList = null;
            //订单对应的订单详细集合
            List<OrderDetail> orderDetailList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderList = work.OrderRep.GetList(x => x.OrderTradeID == orderTradeId).ToList();
                orderDetailList = work.OrderDetailRep.GetList(x => x.OrderTradeID == orderTradeId).ToList();
            }
            foreach (var order in orderList)
            {
                OrderHistory orderHistory = new OrderHistory();
                orderHistory.Creator = uName;
                orderHistory.CreatorID = uid;
                orderHistory.OldOrder = order;
                orderHistory.OldOrderDetailList.AddRange(orderDetailList.Where(x => x.OrderID == order.ID).ToList());
                orderHistoryList.Add(orderHistory);
            }
            return orderHistoryList;
        }

        /// <summary>
        /// 一次修改多个Order时保存订单历史记录（专为取消订单服务）
        /// </summary>
        /// <param name="orderHistoryList"></param>
        /// <param name="orderTradeId"></param>
        private Result AddNewForCancelOrder(IEnumerable<OrderHistory> orderHistoryList, long orderTradeId)
        {
            Result result = new Result();
            if (orderHistoryList != null && orderHistoryList.Count() > 0)
            {
                //对应的订单集合
                List<Order> orderList = null;
                //订单对应的订单详细集合
                List<OrderDetail> orderDetailList = null;
                using (UnitOfWork work = new UnitOfWork())
                {
                    //不要加任何状态，因为查询的是已经被取消的订单
                    orderList = work.OrderRep.GetList(x => x.OrderTradeID == orderTradeId, readPreference: EntityFramework.Repository.ReadPreference.Primary).ToList();
                    orderDetailList = work.OrderDetailRep.GetList(x => x.OrderTradeID == orderTradeId, readPreference: EntityFramework.Repository.ReadPreference.Primary).ToList();
                }
                foreach (var order in orderList)
                {
                    OrderHistory orderHistory = orderHistoryList.FirstOrDefault(x => x.OldOrder.ID == order.ID);
                    orderHistory.NewOrder = order;
                    orderHistory.NewOrderDetailList.AddRange(orderDetailList.Where(x => x.OrderID == order.ID).ToList());
                }
                //将订单历史集合中的所有数据保存到数据库中
                OrderHistoryRep.InsertBatch(orderHistoryList);
            }
            else
            {
                result.Code = CodeEnum.Error;
                result.Message = "订单历史记录不存在";
            }
            return result;
        }

        /// <summary>
        /// 非第三方库存
        /// </summary>
        /// <returns>ture成功</returns>
        private bool ReturnInventoryShoppingMall(UnitOfWork work, long orderTradeId)
        {
            //获取订单交易对应的所有订单详细
            var orderDetailList = work.OrderDetailRep.GetListOrderDetailByOrderTradeId(orderTradeId).ToList();
            //获取其所有需要归还库存的对应规格
            var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).ToList();
            var productIds = orderDetailList.Select(x => x.ProductID).ToList();
            var productSpecList = work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIds, productIds).ToList();

            //商品Id集合<商品规格Id,商品Id>
            Dictionary<long, long> productIdDic = new Dictionary<long, long>();

            //Tuple<商品规格Id，需要归还的库存数量>
            List<Tuple<long, int>> inventoryList = new List<Tuple<long, int>>();
            foreach (var orderDetail in orderDetailList)
            {
                var productSpec = productSpecList.Where(x => x.PropertyValueIds == orderDetail.PropertyValueIds && x.ProductID == orderDetail.ProductID).FirstOrDefault();
                if (productSpec != null)
                {
                    //long：ProductSpecId，int：归还数量
                    Tuple<long, int> tuple = new Tuple<long, int>(productSpec.ID, orderDetail.Quantity);
                    inventoryList.Add(tuple);

                    productIdDic.Add(productSpec.ID, productSpec.ProductID);
                }
            }
            //归还库存
            var result = work.ProductSpecRep.AddStoreCount(inventoryList, productIdDic);
            return result;
        }

        #endregion

        #region 根据订单交易Id集合获取对应的订单集合
        /// <summary>
        /// 根据订单交易Id集合获取对应的订单集合
        /// </summary>
        /// <param name="orderTradeIds">订单交易Id集合</param>
        /// <returns></returns>
        public List<Order> GetListOrderByOrderTradeIds(IEnumerable<long> orderTradeIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetListOrderByOrderTradeIds(orderTradeIds).ToList();
            }
        }
        #endregion

        #region 订单历史相关

        /// <summary>
        /// 新增一条订单历史，不包含oldOrder,newOlder信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="logContent"></param>
        /// <param name="orderOperateType"></param>
        public void AddOneOrderHistory(long orderID, long uid, string uName, string logContent, OrderOperateType orderOperateType)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.Creator = uName;
            orderHistory.CreatorID = uid;
            orderHistory.OrderID = orderID;
            orderHistory.OrderLogContent = logContent;
            orderHistory.OrderOperateType = orderOperateType;

            OrderHistoryRep.Insert(orderHistory);
        }

        public OrderHistory AddOld(long orderID, long uid, string uName)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.Creator = uName;
            orderHistory.CreatorID = uid;
            using (var work = new UnitOfWork())
            {
                orderHistory.OldOrder = work.OrderRep.Get(orderID);
                orderHistory.OldOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
            }
            return orderHistory;
        }

        public Result AddNew(OrderHistory orderHistory)
        {
            Result result = new Result();
            if (orderHistory != null)
            {
                using (var work = new UnitOfWork())
                {
                    var orderID = orderHistory.OldOrder.ID;
                    orderHistory.NewOrder = work.OrderRep.Get(orderID);
                    orderHistory.NewOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
                }
                OrderHistoryRep.Insert(orderHistory);
            }
            else
            {
                result.Code = CodeEnum.Error;
                result.Message = "订单历史记录不存在";
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 订单Id获取订单实体
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public Order GetOrderById(long mallID, long uid, long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetOrderById(mallID, uid, orderId);
            }
        }

        #region 订单详情页面专用方法

        /// <summary>
        /// 根据订单Id来查询订单对应的详细信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        /// <returns></returns>
        public OrderJoinBModel GetOrderDetail(long uid, long? orderId, long? orderTradeId, string orderTradeNo)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                //订单交易表
                IQueryable<OrderTrade> orderTrade = null;
                //订单表
                IQueryable<Order> order = null;
                //订单详细表
                IQueryable<OrderDetail> orderDetail = null;
                if (orderTradeId.HasValue && orderTradeId != 0)
                {
                    //订单交易表
                    orderTrade = work.OrderTradeRep.GetList(x => x.UID == uid && x.ID == orderTradeId.Value);

                    //订单表
                    order = work.OrderRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.OrderTradeID == orderTradeId.Value);
                    //订单详细表（x.OrderMode == OrderMode.Order只查询下单数据，不查询订单数据）
                    orderDetail = work.OrderDetailRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.OrderMode == OrderMode.Order && x.OrderTradeID == orderTradeId.Value);
                }
                else if (orderId.HasValue && orderId != 0)
                {
                    //订单交易表
                    orderTrade = work.OrderTradeRep.GetList(x => x.UID == uid);//此处待考量
                    //订单表
                    order = work.OrderRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.ID == orderId.Value);//此处待考量
                    //订单详细表（x.OrderMode == OrderMode.Order只查询下单数据，不查询订单数据）
                    orderDetail = work.OrderDetailRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.OrderMode == OrderMode.Order && x.OrderID == orderId.Value);
                }
                else if (string.IsNullOrEmpty(orderTradeNo) == false)
                {
                    orderTrade = work.OrderTradeRep.GetList(x => x.UID == uid && x.OrderTradeNo == orderTradeNo); //此处待考量

                    //订单表
                    order = work.OrderRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.OrderTradeNo == orderTradeNo);

                    //订单详细表（x.OrderMode == OrderMode.Order只查询下单数据，不查询订单数据）
                    orderDetail = work.OrderDetailRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.OrderMode == OrderMode.Order && x.OrderTradeNo == orderTradeNo);
                }
                if (orderTrade == null || order == null || orderDetail == null)
                {
                    return null;
                }
                var query = from a in orderTrade
                            join b in order
                            on a.ID equals b.OrderTradeID
                            join c in orderDetail
                            on b.ID equals c.OrderID
                            select new
                            {
                                OrderTrade = a,
                                Order = b,
                                OrderDetail = c
                            };
                var queryList = query.ToList();
                if (queryList != null && queryList.Count() > 0)
                {
                    OrderJoinBModel orderBModel = new OrderJoinBModel();
                    orderBModel.OrderList = new List<Order>();
                    orderBModel.OrderDetailList = new List<OrderDetail>();
                    foreach (var item in queryList)
                    {
                        //非重复的Order则添加进来
                        if (orderBModel.OrderList.Where(x => x.ID == item.Order.ID).FirstOrDefault() == null)
                        {
                            orderBModel.OrderList.Add(item.Order);
                        }
                        orderBModel.OrderDetailList.Add(item.OrderDetail);
                    }
                    //查询其对应的订单交易信息（不管对应几条，都是一样的订单交易信息，所以取第一条就行了）
                    orderBModel.OrderTrade = queryList[0].OrderTrade;
                    return orderBModel;
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// 根据订单主Id获取其对应的所有有效订单明细信息
        /// </summary>
        /// <param name="orderID">订单Id</param>
        /// <returns></returns>
        public List<OrderDetailSModel> GetActiveOrderDetailByOrderID(long orderId)
        {
            var sModelList = OrderBusiness.GetInstance.GetDetailList(orderId);
            List<OrderDetailSModel> data = new List<OrderDetailSModel>();
            List<OrderDetailSModel> response = new List<OrderDetailSModel>();
            data = sModelList.Select(x => ModelConverter.ConvertObject<OrderDetail, OrderDetailSModel>(x)).ToList();

            var productIds = data.Select(x => x.ProductID).ToList();

            //获取商品封面图片
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);

            //获取所有的退单申请
            var returnOrderList = ReturnOrderBusiness.GetInstance.GetListByOrderIds(new List<long>() { orderId });

            var canCommnet = true;
            foreach (var model in data)
            {
                canCommnet = true;

                if (returnOrderList != null && returnOrderList.Count > 0)
                {
                    var returnOrder = returnOrderList.Where(x => x.OrderDetailID == model.ID).OrderByDescending(x => x.CreateTime).FirstOrDefault();

                    if (returnOrder != null)
                    {
                        //存在异常退单状态的订单明细，不支持评价
                        if (returnOrder.ReturnOrderStatus != ReturnOrderStatus.Canceled
                            && returnOrder.ReturnOrderStatus != ReturnOrderStatus.Reject
                            && returnOrder.ReturnOrderStatus != ReturnOrderStatus.Returned
                            && returnOrder.ReturnOrderStatus != ReturnOrderStatus.ReturnFail)
                        {
                            canCommnet = false;
                        }

                        //全部退款完成的订单明细，不支持评价
                        if (returnOrder.ReturnOrderStatus == ReturnOrderStatus.Returned)
                        {
                            var returnOrderDetail = OrderBusiness.GetInstance.GetDetailByID(returnOrder.ReturnOrderDetailID);

                            if (returnOrderDetail != null)
                            {
                                if (returnOrderDetail.BackQuantity == returnOrderDetail.Quantity)
                                {
                                    canCommnet = false;
                                }
                                else
                                {
                                    model.Quantity = returnOrderDetail.Quantity - returnOrderDetail.BackQuantity;
                                }
                            }
                        }

                    }
                }

                var pList = photoList.Where(x => x.RID == model.ProductID).ToList();
                if (pList.Count > 0)
                {
                    model.Photo = ImageUtility.GetPhotoUrl((pList[0] as ShoppingMall.Entity.Photo).Url);
                }

                if (canCommnet)
                {
                    response.Add(model);
                }
            }

            return response;
        }

        /// <summary>
        /// 根据ID获取订单明细
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <returns></returns>
        public OrderDetail GetOrderDetailByID(long? orderDetailID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                //订单详细
                OrderDetail orderDetail = null;
                if (orderDetailID.HasValue && orderDetailID != 0)
                {
                    orderDetail = work.OrderDetailRep.Get(orderDetailID.Value);

                }
                return orderDetail;
            }
        }

        /// <summary>
        /// 根据ID获取订单明细 集合
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <returns></returns>
        public List<OrderDetail> GetOrderDetailByDetailID(long orderDetailID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {

                var orderDetail = work.OrderDetailRep.Get(x => x.ID == orderDetailID);
                return work.OrderDetailRep.GetList(x => x.OrderID == orderDetail.OrderID && x.OrderMode == OrderMode.Order).ToList();
            }
        }
        #endregion

        #region 临时记录订单操作日志（查看错误用）


        public ResponseModel SetOrderLog(string logName, string logContent)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                OrderLog orderLog = new OrderLog
                {
                    logName = logName,
                    logContent = logContent
                };
                OrderLogRep.Insert(orderLog);

                if (orderLog == null || orderLog.ID == 0)
                {
                    response.Code = CodeEnum.Error;
                    response.Message = "保存日志出错";
                }
            }
            catch (Exception ex) { }
            return response;
        }

        #endregion

        #region 商品限购（针对用户做判断）
        /// <summary>
        /// 商品限购
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="productID">购买的商品ID</param>
        /// <param name="productCount">购买的商品数量</param>
        /// <returns></returns>
        //public ResponseModel QtyProductByUID(long uid, long productID, int productCount)
        //{
        //    ResponseModel response = new ResponseModel();
        //    using (UnitOfWork work = new UnitOfWork())
        //    {
        //        //商品表
        //        var product = work.ProductRep.Get(productID);
        //        if (product.HasQtyLimit)
        //        {
        //            //订单表（不包括手动取消或系统自动关闭的订单）
        //            var orderList = work.OrderRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && x.OrderStatus != OrderStatus.SystemClose);
        //            //订单详细表
        //            var orderDetailList = work.OrderDetailRep.GetList(x => x.UID == uid && x.Status == Status.Normal && x.OrderMode == OrderMode.Order && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));

        //            var query = from o in orderList
        //                        join od in orderDetailList on o.ID equals od.OrderID
        //                        where od.ProductID == product.ID
        //                        select new
        //                        {
        //                            OrderID = o.ID,
        //                            ProductID = od.ProductID,
        //                            PropertyIds = od.PropertyIds,
        //                            Quantity = od.Quantity
        //                        };
        //            var queryList = query.ToList();
        //            var buySumCount = 0;
        //            if (queryList != null && queryList.Count > 0)
        //            {
        //                buySumCount = queryList.Sum(x => x.Quantity);
        //            }
        //            if ((buySumCount + productCount) > product.QtyLimit)
        //            {
        //                response.Code = CodeEnum.QtyProductIsWrong;
        //                response.Message = string.Format("抱歉，已超过“{0}”限购数量，无法购买（限购 {1} {2}）", product.Name, product.QtyLimit, product.Unit);
        //            }
        //        }
        //    }
        //    return response;
        //}
        #endregion


        #region 商品会员权限限制（针对商品的会员权限和用户级别来判断）
        /// <summary>
        /// 商品会员权限限制
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="productID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ResponseModel<bool> CheckVipRights(long uid, long productID, long mallID)
        {
            ResponseModel<bool> response = new ResponseModel<bool>();
            List<string> allSupportCardLevels = new List<string>();
            using (UnitOfWork work = new UnitOfWork())
            {
                //商品的会员权限表表
                var productVipRights = ProductAuthBusiness.GetInstance.GetVipRight(work, mallID, productID);

                //未查到会员权限记录时，表示未做配置，则不作限制
                if (productVipRights == null || (string.IsNullOrEmpty(productVipRights.MallCardLevels) && string.IsNullOrEmpty(productVipRights.VIPCardLevels)))
                {
                    return response;
                }
                List<string> MallCardLevelIDList = string.IsNullOrEmpty(productVipRights.MallCardLevels) ? new List<string>() : productVipRights.MallCardLevels.Split(',').ToList();

                List<string> VipCardLevelIDList = string.IsNullOrEmpty(productVipRights.VIPCardLevels) ? new List<string>() : productVipRights.VIPCardLevels.Split(',').ToList();

                var mallCardResult = MemberBusiness.GetInstance.GetUserMallCardInfo(uid, mallID);
                //判断是否开卡
                if (mallCardResult.Code != CodeEnum.Success)
                {
                    response.Data = true;
                }
                //1.商场基础等级配置判断
                if (MallCardLevelIDList.Count > 0)
                {

                    if (mallCardResult.Data != null)
                    {
                        if (mallCardResult.Data.Data.CardTypeID.HasValue && MallCardLevelIDList.Contains(mallCardResult.Data.Data.CardTypeID.Value.ToString()))
                        {
                            return response;
                        }
                    }
                }

                //2.付费会员卡等级配置判断
                if (VipCardLevelIDList.Count > 0)
                {
                    var vipCardResult = MemberBusiness.GetInstance.GetVIPCardInfoByUID(uid, mallID);

                    if (vipCardResult.Data != null && vipCardResult.Data.MemberPlusStatus == Mc.MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                    {
                        if (VipCardLevelIDList.Contains(vipCardResult.Data.CardLevelID.ToString()))
                        {
                            return response;
                        }
                    }
                }

                #region 购买权限不足时，返回所有配置的卡级名称，空格隔开

                var VipCardList = MemberBusiness.GetInstance.GetVIPConfigByMallID(mallID);
                if (VipCardList.Data != null)
                {
                    VipCardList.Data.CardLevelList.ForEach(x =>
                    {
                        if (VipCardLevelIDList.Contains(x.ID.ToString()))
                        {
                            allSupportCardLevels.Add(x.CardLevelName);
                        }
                    });
                }

                var MallCardList = MemberBusiness.GetInstance.GetMemberCardConfig(mallID);
                if (MallCardList.Data != null)
                {
                    MallCardList.Data.Data.ForEach(x =>
                    {
                        if (MallCardLevelIDList.Contains(x.ID.ToString()))
                        {
                            allSupportCardLevels.Add(x.Title);
                        }
                    });
                }

                #endregion
            }

            response.Code = CodeEnum.UserNoPermission;
            response.Message = String.Join("、", allSupportCardLevels.ToArray());
            return response;
        }

        /// <summary>
        /// 商品会员权限限制并返回会员等级
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="productID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ResponseModel<Tuple<bool, int, string>> CheckVipRightsAndLevel(long uid, long productID, long mallID)
        {
            ResponseModel<Tuple<bool, int, string>> response = new ResponseModel<Tuple<bool, int, string>>();

            List<string> allSupportCardLevels = new List<string>();
            using (UnitOfWork work = new UnitOfWork())
            {
                //商品的会员权限表表
                var productVipRights = ProductAuthBusiness.GetInstance.GetVipRight(work, mallID, productID);

                var mallCardResult = MemberBusiness.GetInstance.GetUserMallCardInfo(uid, mallID);
                //未查到会员权限记录时，表示未做配置，则不作限制
                if (productVipRights == null || (string.IsNullOrEmpty(productVipRights.MallCardLevels) && string.IsNullOrEmpty(productVipRights.VIPCardLevels)))
                {
                    response.Data = new Tuple<bool, int, string>(false, (int)(mallCardResult.Data?.Data?.CardLevel ?? 0), mallCardResult.Data?.Data?.CardTitle ?? "");
                    return response;
                }
                List<string> MallCardLevelIDList = string.IsNullOrEmpty(productVipRights.MallCardLevels) ? new List<string>() : productVipRights.MallCardLevels.Split(',').ToList();

                List<string> VipCardLevelIDList = string.IsNullOrEmpty(productVipRights.VIPCardLevels) ? new List<string>() : productVipRights.VIPCardLevels.Split(',').ToList();


                //判断是否开卡
                if (mallCardResult.Code != CodeEnum.Success)
                {
                    response.Data = new Tuple<bool, int, string>(true, 0, "");
                }
                //1.商场基础等级配置判断
                if (MallCardLevelIDList.Count > 0)
                {

                    if (mallCardResult.Data != null)
                    {
                        if (mallCardResult.Data.Data.CardTypeID.HasValue && MallCardLevelIDList.Contains(mallCardResult.Data.Data.CardTypeID.Value.ToString()))
                        {
                            response.Data = new Tuple<bool, int, string>(false, (int)mallCardResult.Data.Data.CardLevel, mallCardResult.Data.Data.CardTitle);
                            return response;
                        }
                    }
                }

                //2.付费会员卡等级配置判断
                if (VipCardLevelIDList.Count > 0)
                {
                    var vipCardResult = MemberBusiness.GetInstance.GetVIPCardInfoByUID(uid, mallID);

                    if (vipCardResult.Data != null && vipCardResult.Data.MemberPlusStatus == Mc.MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                    {
                        if (VipCardLevelIDList.Contains(vipCardResult.Data.CardLevelID.ToString()))
                        {
                            response.Data = new Tuple<bool, int, string>(false, (int)mallCardResult.Data.Data.CardLevel, mallCardResult.Data.Data.CardTitle);
                            return response;
                        }
                    }
                }

                #region 购买权限不足时，返回所有配置的卡级名称，空格隔开

                var VipCardList = MemberBusiness.GetInstance.GetVIPConfigByMallID(mallID);
                if (VipCardList.Data != null)
                {
                    VipCardList.Data.CardLevelList.ForEach(x =>
                    {
                        if (VipCardLevelIDList.Contains(x.ID.ToString()))
                        {
                            allSupportCardLevels.Add(x.CardLevelName);
                        }
                    });
                }

                var MallCardList = MemberBusiness.GetInstance.GetMemberCardConfig(mallID);
                if (MallCardList.Data != null)
                {
                    MallCardList.Data.Data.ForEach(x =>
                    {
                        if (MallCardLevelIDList.Contains(x.ID.ToString()))
                        {
                            allSupportCardLevels.Add(x.Title);
                        }
                    });
                }

                #endregion
            }

            response.Code = CodeEnum.UserNoPermission;
            response.Message = String.Join("、", allSupportCardLevels.ToArray());
            return response;
        }

        /// <summary>
        /// 获取会员卡登记
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Tuple<int, string> GetMemberLevel(long mid, long uid)
        {

            var mallCardResult = MemberBusiness.GetInstance.GetUserMallCardInfo(uid, mid);
            //判断是否开卡
            if (mallCardResult.Code != CodeEnum.Success)
            {
                return new Tuple<int, string>(0, "");
            }

            return new Tuple<int, string>((int)(mallCardResult.Data?.Data?.CardLevel ?? Mc.ClientUser.Enum.CardLevel.Level0), mallCardResult.Data?.Data?.CardTitle ?? "");

        }

        #endregion

        #region 确认订单 商品折扣价格计算
        /// <summary>
        /// 确认订单 商品折扣价格计算 单商品
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ppdRateBModel">商品购买价格基本信息</param>
        public void ProductPriceRate(long mallID, long userID, ProductPriceDiscountRateBModel ppdRateBModel)
        {
            List<ProductPriceDiscountRateBModel> ppdRateBModelList = new List<ProductPriceDiscountRateBModel>() { ppdRateBModel };
            ProductPriceRate(mallID, userID, ppdRateBModelList);
        }

        /// <summary>
        /// 确认订单 商品折扣价格计算
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ppdRateBModelList">商品购买价格基本信息集合</param>
        public void ProductPriceRate(long mallID, long userID, List<ProductPriceDiscountRateBModel> ppdRateBModelList)
        {
            IEnumerable<long> shopIDs = ppdRateBModelList.Select(x => x.ShopID);

            //获取所有商户对应的营销活动配置
            List<ShopMarketingConfig> smConfigList = ShopMarketingConfigBusiness.GetInstance.GetListByShopIDs(mallID, shopIDs);
            if (smConfigList == null) { smConfigList = new List<ShopMarketingConfig>(); }

            //获取用户对应的 商场会员等级 和 付费会员等级
            UserCardLevelBModel uclModel = OrderBusiness.GetInstance.GetUserCardLevel(mallID, userID);

            foreach (var product in ppdRateBModelList)
            {
                //先计算商品总的价格
                product.ProductSpecPrice2 = product.ProductSpecPrice;
                product.ProductSpecBonus2 = product.ProductSpecBonus;

                //1. 如果商品自身没有开启会员等级折扣，则无需处理商品价格
                if (!product.IsOpenCLDiscount)
                {
                    continue;
                }

                //2. 用户本身没有任何卡级，则也不需要做折扣处理
                if (string.IsNullOrEmpty(uclModel.MallCardLevelID) && string.IsNullOrEmpty(uclModel.VipCardLevelID))
                {
                    continue;
                }

                ShopMarketingConfig smConfig = smConfigList.FirstOrDefault(x => x.ShopID == product.ShopID);
                //3. 获取商户是否需要做卡级折扣优惠，如果做，则返回符合要求的最佳折扣率
                Result<decimal, CardLevelDRConfig> getDiscountRateResult = OrderBusiness.GetInstance.GetDiscountRateByCardLevel(uclModel, smConfig);
                if (getDiscountRateResult.Code != CodeEnum.Success)
                {
                    continue;
                }
                product.CardLevelDRConfig = getDiscountRateResult.Data2;
                #region 4. 开始计算商品折扣优惠

                #region 计算商品售卖金额
                if (product.ProductSpecPrice > 0)
                {
                    //计算出该商品折扣后的售卖金额
                    product.ProductSpecPrice2 = product.ProductSpecPrice * getDiscountRateResult.Data;
                    //保留两位小数，舍弃第三位及之后的小数
                    product.ProductSpecPrice2 = Math.Floor((product.ProductSpecPrice2 * 100)) / 100;
                    //保证最小值必须是0.01
                    if (product.ProductSpecPrice2 < 0.01m)
                    {
                        product.ProductSpecPrice2 = 0.01m;
                    }
                    //计算出该商品实际优惠的金额
                    product.DiscountPrice = product.ProductSpecPrice - product.ProductSpecPrice2;
                }
                #endregion

                #region 计算商品售卖积分
                if (product.ProductSpecBonus > 0)
                {
                    //计算出该商品折扣后的售卖积分
                    product.ProductSpecBonus2 = product.ProductSpecBonus * getDiscountRateResult.Data;
                    //积分必须是整数，所以向下取整
                    product.ProductSpecBonus2 = Math.Floor(product.ProductSpecBonus2);
                    //保证最小值必须是1
                    if (product.ProductSpecBonus2 < 1)
                    {
                        product.ProductSpecBonus2 = 1;
                    }
                    //计算出该商品实际优惠的总积分
                    product.DiscountBonus = product.ProductSpecBonus - product.ProductSpecBonus2;
                }
                #endregion

                #endregion

            }
        }
        #endregion

        #region 获取用户的会员卡级（包括商场会员卡级 和 付费会员卡级）
        /// <summary>
        /// 获取用户的会员卡级（包括商场会员卡级 和 付费会员卡级）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public UserCardLevelBModel GetUserCardLevel(long mallID, long userID)
        {
            UserCardLevelBModel uclModel = new UserCardLevelBModel();

            if (mallID <= 0 || userID <= 0)
            {
                return uclModel;
            }

            #region 商场会员卡等级
            var mallCardResult = MemberBusiness.GetInstance.GetUserMallCardInfo(userID, mallID);
            if (mallCardResult.Data != null && mallCardResult.Data.Data != null && mallCardResult.Data.Data.CardTypeID.HasValue)
            {
                uclModel.MallCardLevelID = mallCardResult.Data.Data.CardTypeID.ToString();
            }
            #endregion

            #region 付费会员卡等级
            var vipCardResult = MemberBusiness.GetInstance.GetVIPCardInfoByUID(userID, mallID);
            if (vipCardResult.Data != null && vipCardResult.Data.MemberPlusStatus == Mc.MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
            {
                uclModel.VipCardLevelID = vipCardResult.Data.CardLevelID.ToString();
            }
            #endregion

            return uclModel;
        }
        #endregion

        #region 根据用户卡级获取其对应的折扣率
        /// <summary>
        /// 根据用户卡级获取其对应的折扣率
        /// </summary>
        /// <param name="uclModel">用户卡级Model</param>
        /// <param name="smConfig">商户营销活动配置</param>
        /// <returns></returns>
        public Result<decimal, CardLevelDRConfig> GetDiscountRateByCardLevel(UserCardLevelBModel uclModel, ShopMarketingConfig smConfig)
        {
            Result<decimal, CardLevelDRConfig> result = new Result<decimal, CardLevelDRConfig>();
            //商户没有配置过或未开启会员等级折扣，则不需要做商品价格折扣计算
            if (smConfig == null || !smConfig.IsOpenCLDiscount || smConfig.CardLevelDRConfigList == null)
            {
                result.Code = CodeEnum.Error;
                return result;
            }

            #region 获取用户应该使用的折扣率
            //两种会员卡级，哪个优惠大就使用哪个
            //根据商场会员卡级获取
            if (!string.IsNullOrEmpty(uclModel.MallCardLevelID))
            {
                var cldrConfig = smConfig.CardLevelDRConfigList.FirstOrDefault(x => x.MembershipType == MembershipType.MallCard && x.CardLevelID == uclModel.MallCardLevelID);
                if (cldrConfig != null)
                {
                    result.Data = Convert.ToDecimal(cldrConfig.DiscountRate);
                    result.Data2 = cldrConfig;
                }
            }
            //根据付费会员卡级获取
            if (!string.IsNullOrEmpty(uclModel.VipCardLevelID))
            {
                var cldrConfig = smConfig.CardLevelDRConfigList.FirstOrDefault(x => x.MembershipType == MembershipType.VipCard && x.CardLevelID == uclModel.VipCardLevelID);
                if (cldrConfig != null && Convert.ToDecimal(cldrConfig.DiscountRate) < result.Data)
                {
                    result.Data = Convert.ToDecimal(cldrConfig.DiscountRate);
                    result.Data2 = cldrConfig;
                }
            }
            //防止折扣率配置异常
            if (result.Data <= 0) { result.Data = 1; }
            #endregion

            return result;
        }
        #endregion

        #region 保存订单优惠明细
        /// <summary>
        /// 重新计算order 表的总金额
        /// </summary>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailist"></param>
        /// <param name="list"></param>
        public void GetOrderTotal(Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailist, List<OrderPromotionDetail> list)
        {
            if (list == null || list.Count <= 0)
            {
                return;
            }
            foreach (var item in orderDictForShopAndTransportFormType)
            {
                Order order = item.Value;
                var orderDetailList = orderDetailist.Where(o => o.OrderNo == order.OrderNo).ToList();
                var orderPromotionDetail = list.Where(o => o.OrderNo == order.OrderNo).ToList();
                if (orderPromotionDetail.Count == 0)
                {
                    continue;
                }
                //修改订单总价以及总优惠价格
                //销售金额
                decimal orderAmount = 0;
                decimal OrderPoints = 0;
                decimal orderPromotion = 0;
                decimal orderPromotionPoints = 0;
                orderDetailList.ForEach(x =>
                {
                    orderAmount += x.SubTotalPrice;
                    OrderPoints += x.SubTotalPoints;
                });
                if (orderPromotionDetail != null && orderPromotionDetail.Count > 0)
                {
                    orderPromotionDetail.ForEach(x =>
                    {
                        //秒杀的优惠再之前已经计算好了
                        orderPromotion += x.PromotionItems.Sum(s => s.SubPromotionPrice);
                        orderPromotionPoints += x.PromotionItems.Sum(s => s.SubPromotionPoints);
                    });
                }
                order.TotalPrice = orderAmount;
                order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                order.TotalPoints = OrderPoints;
                order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
                //订单折扣
                order.TotalDiscountPrice = orderPromotion;
                order.TotalDiscountPoints = orderPromotionPoints;
            }

        }
        /// <summary>
        /// 保存订单优惠详情
        /// </summary>
        /// <param name="list"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        public Result<Tuple<List<OrderPromotionDetail>, Dictionary<long, decimal>, Dictionary<string, decimal>>> GetOrderPromotionDetail(OrderSubmitSModel requestModel, List<Order> orders, PromotionDetailList list, List<OrderDetail> orderDetailList
            , List<SeckillPricesSModel> seckillPrices, List<GroupPriceSModel> gPriceModels, ShoppingMall.Entity.MallConfig mallconfig, bool foldMember = false, string orderTradeNo = "", List<PlatformBrokerageConfig> platformBrokerageConfigList = null)
        {
            var result = new Result<Tuple<List<OrderPromotionDetail>, Dictionary<long, decimal>, Dictionary<string, decimal>>>();
            //计算满减预算
            var moneyOffPromotions = CalculateMoneyOffBudget(list.moneyOffDeatils, orderDetailList);
            try
            {
                List<DiscountCoupon> discountCoupons = FilterDiscountCoupon(list.promotionDetails);
                List<OrderPromotionDetail> OrderPromotionDetailList = new List<OrderPromotionDetail>();
                Dictionary<long, decimal> ShopSCAmountDic = new Dictionary<long, decimal>();
                FilterPromotionDetailBModel(orderDetailList, list.promotionDetails);
                FilterPromotionDetailBModel(orderDetailList, list.moneyOffDeatils);
                Dictionary<string, List<PromotionItem>> productPromotion = CalculateProductCouponDiscount(discountCoupons, orderDetailList, list.promotionDetails, seckillPrices, list.moneyOffDeatils);
                orderDetailList = orderDetailList.OrderBy(x => x.SubTotalPrice).ToList();
                foreach (var item in orderDetailList)
                {
                    var promotionList = GetPromotionItem(item, discountCoupons, orderDetailList, list, moneyOffPromotions, productPromotion, seckillPrices, gPriceModels, foldMember, culcOver: true);
                    if (promotionList == null || promotionList.Count == 0)
                    {
                        continue;
                    }
                    var info = new OrderPromotionDetail();
                    info.CreateTime = DateTime.Now;
                    info.UpdateTime = DateTime.Now;
                    info.Updator = item.Updator;
                    info.UpdatorID = item.UpdatorID;
                    info.OrderID = item.OrderID;
                    info.OrderDetailId = item.ID;
                    info.MallID = item.MallID;
                    info.ShopID = item.ShopID;
                    info.PropertyValueIds = item.PropertyValueIds;
                    info.OrderNo = item.OrderNo;
                    info.OrderDetailNbr = item.OrderDetailNbr;
                    info.Type = OrderPromotionDetailType.Order;
                    info.PromotionItems = promotionList;
                    OrderPromotionDetailList.Add(info);

                    #region 重新计算订单明细中的 SubTotalPrice
                    item.SubTotalPrice = item.OrlSalePrice.Value * item.Quantity - info.PromotionItems.Sum(o => o.SubPromotionPrice);
                    item.SubTotalPrice2 = (double)item.SubTotalPrice - item.BackPrice;
                    item.SubTotalPoints = item.OrlSalePoint.Value * item.Quantity - info.PromotionItems.Sum(o => o.SubPromotionPoints);
                    item.SubTotalPoints2 = (double)item.SubTotalPoints - item.BackPoints;
                    #endregion
                }


                //OrderPromotionDetailList = OrderPriceBusiness.GetInstance.GetBestPromotion(requestModel, list, OrderPromotionDetailList, orderDetailList);
                var moneyOffPromotionList = OrderPromotionDetailList.Where(x => x.PromotionItems != null && x.PromotionItems.Count > 0).SelectMany(x => x.PromotionItems).Where(x => x.OpenBudget).ToList();
                //预算扣除
                var res = BudgetBusiness.GetInstance.DeductBudget(requestModel.MallID, orderTradeNo, OrderPromotionDetailList);
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }

                //积分抵现
                if (requestModel.UseBonus > 0)
                {
                    //用户实际剩余积分
                    decimal userPoints = (decimal)MemberBusiness.GetInstance.GetUserBonus_Real(requestModel.UserID, requestModel.MallID);
                    var pointsCashRes = PromotionByPointsCashService.GetInstance.GetOrderPromotion(new GetExtendOutResultRequest
                    {
                        MallID = mallconfig.MallID,
                        UID = requestModel.UserID,
                        UseBonusType = 1,
                        UsePoints = requestModel.UseBonus,
                        UserPoints = userPoints,
                        OrderTradeNo = orderTradeNo
                    }, orderDetailList, OrderPromotionDetailList, true);

                    if (pointsCashRes.ShowTypeDict.Where(x => x.Key != 999).Count() > 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = pointsCashRes.ShowTypeDict.FirstOrDefault().Value;
                        return result;
                    }

                }

                //计算补差金额
                var shopSCAmountRes = InitSCDetails(requestModel.MallID, OrderPromotionDetailList, orderDetailList, mallconfig);

                //收款账号维度的补差金额
                var orderSCAmountDict = InitSCDetailsForGroup(requestModel.MallID, orders, OrderPromotionDetailList, orderDetailList, mallconfig, platformBrokerageConfigList: platformBrokerageConfigList);

                ShopSCAmountDic = shopSCAmountRes.Item1;
                result.Data = new Tuple<List<OrderPromotionDetail>, Dictionary<long, decimal>, Dictionary<string, decimal>>(OrderPromotionDetailList, ShopSCAmountDic, orderSCAmountDict);
                result.Code = CodeEnum.Success;
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;

        }

        /// <summary>
        /// 满减预算模式 计算
        /// </summary>
        /// <param name="moneyOffDeatils"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderTradeNo">交易单号</param>
        /// <param name="isBudget">是否扣预算</param>
        /// <returns></returns>
        private List<MoneyOffBudgetDeatilBModel> CalculateMoneyOffBudget(List<MoneyOffDetailBModel> moneyOffDeatils, List<OrderDetail> orderDetailList)
        {
            List<MoneyOffBudgetDeatilBModel> list = new List<MoneyOffBudgetDeatilBModel>();
            if (moneyOffDeatils == null || moneyOffDeatils.Count == 0) { return list; }
            var moneyOffIds = moneyOffDeatils.Select(x => x.MoneyOffID).ToList();
            var moneyOffs = moneyOffRep.GetList(x => moneyOffIds.Contains(x.ID) && x.OpenBudget && x.Status == Status.Normal && x.IsOnline);
            foreach (var item in moneyOffDeatils)
            {
                var moneyOff = moneyOffs.FirstOrDefault(x => x.ID == item.MoneyOffID);
                if (moneyOff == null || !moneyOff.OpenBudget) { continue; }

                //走总库存
                if (item.BudgetList.Count == 0)
                {
                    MoneyOffBudgetDeatilBModel model = ModelConverter.ConvertObject<MoneyOffDetailBModel, MoneyOffBudgetDeatilBModel>(item);
                    var _productAmount = orderDetailList.Where(x => item.PropertyValueIdList.Contains(x.PropertyValueIds)).Sum(x => x.SubTotalPrice);
                    var _promotion = Convert.ToInt64(item.DiscountPrice * 100);
                    if (_promotion > _productAmount * 100)
                    {
                        _promotion = Convert.ToInt64(_productAmount * 100);
                    }
                    model.TheoryDiscountPrice = item.TheoryPrice;
                    if (moneyOff.RemainBudget < _promotion)
                    {
                        _promotion = moneyOff.RemainBudget;
                    }
                    model.DiscountPrice = Convert.ToDecimal(_promotion * 1.0 / 100);
                    list.Add(model);
                    continue;
                }
                var _orderDetailList = orderDetailList.Where(x => item.ShopIDList.Contains(x.ShopID)).ToList();
                //总商户商品支付金额
                var totalAmount = _orderDetailList.Sum(x => x.SubTotalPrice);
                //单商户预算，扣单商户预算,无预算的优先计算
                var _shopMoneyOffBudgets = item.BudgetList.Where(x => item.ShopIDList.Contains(x.ShopID)).OrderBy(x => x.RemainBudget).ToList();
                var count = _shopMoneyOffBudgets.Count;
                var totalPromotion = item.DiscountPrice;
                var totalTheoryPromotion = item.TheoryPrice;
                var index = 0;
                decimal _totalPromotion = 0;
                decimal _totalTheoryPromotion = 0;
                foreach (var shopBudget in _shopMoneyOffBudgets)
                {
                    ++index;
                    MoneyOffBudgetDeatilBModel m = ModelConverter.ConvertObject<MoneyOffDetailBModel, MoneyOffBudgetDeatilBModel>(item);
                    var productAmount = _orderDetailList.Where(x => x.ShopID == shopBudget.ShopID).Sum(x => x.SubTotalPrice);
                    if (productAmount == 0) { continue; }
                    var shopPromotion = Math.Floor(totalPromotion * productAmount * 100 / totalAmount) / 100;
                    var shopTheoryPromotion = Math.Floor(totalTheoryPromotion * productAmount * 100 / totalAmount) / 100;
                    if (shopPromotion > productAmount)
                    {
                        shopPromotion = productAmount;
                    }
                    if (index == count)
                    {
                        shopPromotion = totalPromotion - _totalPromotion;
                        shopTheoryPromotion = totalTheoryPromotion - _totalTheoryPromotion;
                    }
                    _totalPromotion += shopPromotion;
                    _totalTheoryPromotion += shopTheoryPromotion;
                    var _shopPromotion = Convert.ToInt64(shopPromotion * 100);
                    m.TheoryDiscountPrice = shopTheoryPromotion;
                    m.ShopIDList = new List<long> { shopBudget.ShopID };
                    m.PropertyValueIdList = _orderDetailList.Where(x => x.ShopID == shopBudget.ShopID).Select(x => x.PropertyValueIds).ToList();
                    m.BudgetID = shopBudget.ID;
                    if (shopBudget.RemainBudget <= 0)
                    {
                        m.DiscountPrice = 0;
                        list.Add(m);
                        continue;
                    }
                    if (shopBudget.RemainBudget < _shopPromotion)
                    {
                        _shopPromotion = shopBudget.RemainBudget;
                    }

                    var realShopPromotion = Convert.ToDecimal(_shopPromotion * 1.0) / 100;
                    m.DiscountPrice = realShopPromotion;
                    list.Add(m);
                }
            }
            return list;
        }

        /// <summary>
        /// 获取使用的券获取哦那个
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private List<DiscountCoupon> FilterDiscountCoupon(List<PromotionDetailBModel> list)
        {
            List<string> couponList = list.Select(o => o.CouponCode).ToList();
            List<string> groupCouponList = list.Select(o => o.GroupCouponCode).Distinct().ToList();
            List<DiscountCoupon> discountCoupons = discountCouponRep.GetList(o => ((couponList.Contains(o.CouponCode) && o.CouponCategory == CouponCategoryEnum.Mall)
            || (groupCouponList.Contains(o.CouponCode) && o.CouponCategory == CouponCategoryEnum.Group))
            && o.DiscountCouponStatus != DiscountCouponStatus.deleted);
            return discountCoupons;
        }

        /// <summary>
        /// 计算商品的优惠金额
        /// </summary>
        /// <param name="item"></param>
        /// <param name="discountCoupons"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="PromotionList"></param>
        /// <returns></returns>
        private List<PromotionItem> GetPromotionItem(OrderDetail item, List<DiscountCoupon> discountCoupons, List<OrderDetail> orderDetailList,
            PromotionDetailList promotionList, List<MoneyOffBudgetDeatilBModel> moneyOffPromotions, Dictionary<string, List<PromotionItem>> couponPromotionDict, List<SeckillPricesSModel> seckillPrices = null, List<GroupPriceSModel> gPriceModels = null,
            bool foldMember = false, bool culcOver = true)
        {
            var result = new List<PromotionItem>();

            #region 拼团优惠
            var gPriceModel = gPriceModels?.FirstOrDefault(t => t.ProductID == item.ProductID && t.PropertyValueIds == item.PropertyValueIds);
            if (gPriceModel != null)
            {
                result.Add(new PromotionItem
                {
                    //需求上，需要使用拼团价GroupPrice，而不是用拼团支付价Price来计算拼团优惠
                    //但是后续的Order,OrderDetail上的价格和积分需要通过用户实际支付的Price来计算
                    //所以，此处暂时使用Price来计算优惠，在后台计算拼团优惠时，需要将积分换算成金额来计算拼团优惠
                    PromotionPrice = (item.Price - gPriceModel.Price) * item.Quantity,
                    PromotionPoints = (0 - gPriceModel.Points) * item.Quantity,
                    SubPromotionPrice = (item.Price - gPriceModel.Price) * item.Quantity,
                    SubPromotionPoints = (0 - gPriceModel.Points) * item.Quantity,
                    Type = PromotionType.Group,
                    RefId = gPriceModel.GAID,
                });

                return GetMemberPromotion(item, orderDetailList, promotionList, culcOver, result);//触发拼团优惠后，需要直接返回，不再计算其它优惠，注意： 拼团不与秒杀、优惠券、满减、会员等级折扣叠加使用
            }

            #endregion

            #region 秒杀优惠
            var seckillPriceModel = seckillPrices?.FirstOrDefault(t => t.ProductID == item.ProductID && t.PropertyValueIds == item.PropertyValueIds);
            if (seckillPriceModel != null)
            {
                result.Add(new PromotionItem
                {
                    //与拼团方式相同
                    PromotionPrice = (item.Price - seckillPriceModel.SKPrice) * item.Quantity,
                    PromotionPoints = (0 - seckillPriceModel.SKPoints) * item.Quantity,
                    SubPromotionPrice = (item.Price - seckillPriceModel.SKPrice) * item.Quantity,
                    SubPromotionPoints = (0 - seckillPriceModel.SKPoints) * item.Quantity,
                    Type = PromotionType.Seckill,
                    RefId = seckillPriceModel.SeckillID,
                });
            }
            #endregion

            #region 会员等级折扣
            if (foldMember || (seckillPriceModel == null && (promotionList == null || (promotionList.promotionDetails.Count == 0 && promotionList.moneyOffDeatils.Count == 0))))
            {
                if (item.DiscountPrice > 0 || item.DiscountPoints > 0)
                {
                    result.Add(new PromotionItem
                    {
                        CouponID = 0,
                        PromotionPrice = item.DiscountPrice * item.Quantity,
                        PromotionPoints = item.DiscountPoints * item.Quantity,
                        SubPromotionPrice = item.DiscountPrice * item.Quantity,
                        SubPromotionPoints = item.DiscountPoints * item.Quantity,
                        Type = PromotionType.Member,
                        CouponCode = "",
                        RefId = 0,
                        ShopIds = new List<long>(),
                        VCode = ""
                    });
                }
            }
            #endregion

            #region 优惠券计算 优惠券与满减、勋章、会员优惠
            if (seckillPriceModel == null && promotionList != null && (promotionList.promotionDetails.Count > 0 || promotionList.moneyOffDeatils.Count > 0 || promotionList.medalBModels.Count > 0))
            {
                if (promotionList.promotionDetails.Count > 0)
                {
                    if (couponPromotionDict.ContainsKey(item.PropertyValueIds + item.OrderDetailNbr))
                    {
                        var promotions = couponPromotionDict[item.PropertyValueIds + item.OrderDetailNbr];

                        result.AddRange(promotions);
                    }
                    //CalculateCoupon(item, orderDetailList, discountCoupons, promotionList.promotionDetails, result);
                }
                if (promotionList.moneyOffDeatils.Count > 0)
                {
                    List<long> budgetMoneyOffIds = new List<long>();
                    //预算模式
                    if (moneyOffPromotions.Count > 0)
                    {
                        CalculateMoneyOff(item, orderDetailList, moneyOffPromotions, result);
                        budgetMoneyOffIds = moneyOffPromotions.Select(x => x.MoneyOffID).ToList();
                    }

                    CalculateMoneyOff(item, orderDetailList, promotionList.moneyOffDeatils, result, budgetMoneyOffIds);
                }

                if (promotionList.medalBModels.Count > 0)
                {
                    CalculateMedal(item, orderDetailList, promotionList.medalBModels, result);
                }
            }

            return GetMemberPromotion(item, orderDetailList, promotionList, culcOver, result);
            #endregion
        }

        /// <summary>
        /// 会员权益优惠计算
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="promotionList"></param>
        /// <param name="culcOver"></param>
        /// <param name="result"></param>
        /// <param name="seckillPriceModel"></param>
        /// <returns></returns>
        private static List<PromotionItem> GetMemberPromotion(OrderDetail item, List<OrderDetail> orderDetailList, PromotionDetailList promotionList, bool culcOver, List<PromotionItem> result)
        {
            if (promotionList?.memberBModels.Count > 0)
            {
                OrderPriceBusiness.GetInstance.CalculateMember(item, orderDetailList, promotionList.memberBModels, result);
            }
            if (culcOver)
            {
                return OrderPriceBusiness.GetInstance.GetProtionItemByOver(item.OrlSalePrice.Value * item.Quantity, result);
            }
            return result;
        }



        /// <summary>
        /// 计算优惠券金额
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="discountCoupons"></param>
        /// <param name="promotionList"></param>
        /// <param name="result"></param>
        [Obsolete("废弃")]
        private void CalculateCoupon(OrderDetail item, List<OrderDetail> orderDetailList, List<DiscountCoupon> discountCoupons, List<PromotionDetailBModel> promotionList, List<PromotionItem> result)
        {
            foreach (var pt in promotionList)
            {
                if (pt.SkuIdList.Contains(item.PropertyValueIds))
                {
                    decimal price = item.OrlSalePrice.Value * item.Quantity;

                    decimal Amount = orderDetailList.Where(o => pt.SkuIdList.Contains(o.PropertyValueIds)).Sum(o => o.Quantity * o.OrlSalePrice.Value);
                    decimal promotion = 0;
                    if (price == 0)
                    {
                        pt.Index++;
                        continue;
                    }
                    if (pt.SkuIdList.Count == pt.Index + 1)
                    {//判断是否是最后一个
                        promotion = pt.DiscountPrice - pt.Amount;
                    }
                    else
                    {
                        promotion = Math.Floor(price * pt.DiscountPrice * 100 / Amount) / 100;
                        pt.Amount += promotion;
                    }
                    pt.Index++;
                    if (promotionList.IndexOf(pt) + 1 == promotionList.Count)
                    {
                        if (promotion + result.Sum(o => o.SubPromotionPrice) == 0)
                        {
                            promotion = (decimal)0.01;
                            pt.Amount += promotion;
                        }
                    }

                    result.Add(new PromotionItem
                    {
                        CouponID = pt.CouponID,
                        PromotionPrice = promotion,
                        PromotionPoints = 0,
                        SubPromotionPrice = promotion,
                        SubPromotionPoints = 0,
                        Type = GetPromotionType(pt.CouponType),
                        CouponCode = pt.CouponCode,
                        RefId = discountCoupons.FirstOrDefault(o => o.CouponCode == pt.CouponCode && o.DiscountCouponStatus != DiscountCouponStatus.deleted).ID,
                        ShopIds = pt.ShopIds,
                        VCode = pt.VCode

                    });
                }
            }
        }
        /// <summary>
        /// 计算满减优惠金额
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="promotionList"></param>
        /// <param name="result"></param>
        private void CalculateMoneyOff(OrderDetail item, List<OrderDetail> orderDetailList, List<MoneyOffDetailBModel> promotionList, List<PromotionItem> result, List<long> budgetMoneyOffIds)
        {
            foreach (var pt in promotionList)
            {
                if (budgetMoneyOffIds.Contains(pt.MoneyOffID)) { continue; }
                if (pt.PropertyValueIdList.Contains(item.PropertyValueIds))
                {
                    decimal price = item.OrlSalePrice.Value * item.Quantity;

                    decimal Amount = orderDetailList.Where(o => pt.PropertyValueIdList.Contains(o.PropertyValueIds)).Sum(o => o.Quantity * o.OrlSalePrice.Value);
                    decimal promotion = 0;
                    if (price == 0)
                    {
                        pt.Index++;
                        continue;
                    }
                    if (pt.PropertyValueIdList.Count == pt.Index + 1)
                    {//判断是否是最后一个
                        promotion = pt.DiscountPrice - pt.Amount;
                    }
                    else
                    {
                        promotion = Math.Floor(price * pt.DiscountPrice * 100 / Amount) / 100;
                        pt.Amount += promotion;
                    }
                    pt.Index++;
                    if (promotionList.IndexOf(pt) + 1 == promotionList.Count)
                    {
                        if (promotion + result.Sum(o => o.SubPromotionPrice) == 0)
                        {
                            promotion = (decimal)0.01;
                            pt.Amount += promotion;
                        }
                    }

                    result.Add(new PromotionItem
                    {
                        CouponID = 0,
                        PromotionPrice = promotion,
                        PromotionPoints = 0,
                        SubPromotionPrice = promotion,
                        SubPromotionPoints = 0,
                        Type = GetMoneyOffType(pt.MoneyOffType),
                        CouponCode = "",
                        RefId = pt.MoneyOffID,
                        ShopIds = pt.ShopIDList,
                        VCode = "",
                        JsonStr = pt.DiscountRuleJsonStr
                    });
                }
            }
        }

        /// <summary>
        /// 计算满减优惠金额 预算模式
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="moneyOffPromotions"></param>
        /// <param name="result"></param>
        private void CalculateMoneyOff(OrderDetail item, List<OrderDetail> orderDetailList, List<MoneyOffBudgetDeatilBModel> promotionList, List<PromotionItem> result)
        {
            foreach (var pt in promotionList)
            {
                if (pt.PropertyValueIdList.Contains(item.PropertyValueIds))
                {
                    decimal price = item.OrlSalePrice.Value * item.Quantity;

                    decimal Amount = orderDetailList.Where(o => pt.PropertyValueIdList.Contains(o.PropertyValueIds)).Sum(o => o.Quantity * o.OrlSalePrice.Value);
                    decimal promotion = 0;//实际优惠
                    decimal theoryPromotion = 0;//理论优惠
                    if (price == 0)
                    {
                        pt.Index++;
                        continue;
                    }
                    if (pt.PropertyValueIdList.Count == pt.Index + 1)
                    {//判断是否是最后一个
                        promotion = pt.DiscountPrice - pt.Amount;
                        theoryPromotion = pt.TheoryDiscountPrice - pt.TheoryAmount;
                    }
                    else
                    {
                        //实际优惠
                        promotion = Math.Floor(price * pt.DiscountPrice * 100 / Amount) / 100;
                        pt.Amount += promotion;

                        //理论优惠
                        theoryPromotion = Math.Floor(price * pt.TheoryDiscountPrice * 100 / Amount) / 100;
                        pt.TheoryAmount += theoryPromotion;
                    }
                    pt.Index++;
                    if (promotionList.IndexOf(pt) + 1 == promotionList.Count)
                    {
                        if (promotion + result.Sum(o => o.SubPromotionPrice) == 0)
                        {
                            promotion = (decimal)0.01;
                            pt.Amount += promotion;
                            pt.TheoryAmount += promotion;
                        }
                    }

                    result.Add(new PromotionItem
                    {
                        CouponID = 0,
                        OpenBudget = true,
                        PromotionPrice = promotion,
                        TheoryPromotionPrice = theoryPromotion,
                        PromotionPoints = 0,
                        SubPromotionPrice = promotion,
                        SubPromotionPoints = 0,
                        Type = GetMoneyOffType(pt.MoneyOffType),
                        CouponCode = "",
                        RefId = pt.MoneyOffID,
                        RefItemId = pt.BudgetID,
                        ShopIds = pt.ShopIDList,
                        VCode = "",
                        JsonStr = pt.DiscountRuleJsonStr
                    });
                }
            }
        }


        /// <summary>
        /// 计算勋章优惠
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="promotionList"></param>
        /// <param name="result"></param>
        private void CalculateMedal(OrderDetail item, List<OrderDetail> orderDetailList, List<MedalBModel> promotionList, List<PromotionItem> result)
        {
            foreach (var pt in promotionList)
            {
                if (pt.SkuIdList.Contains(item.PropertyValueIds))
                {
                    decimal price = item.OrlSalePrice.Value * item.Quantity;

                    decimal Amount = orderDetailList.Where(o => pt.SkuIdList.Contains(o.PropertyValueIds)).Sum(o => o.Quantity * o.OrlSalePrice.Value);
                    decimal promotion = 0;
                    if (price == 0)
                    {
                        pt.Index++;
                        continue;
                    }
                    if (pt.SkuIdList.Count == pt.Index + 1)
                    {//判断是否是最后一个
                        promotion = pt.DiscountPrice - pt.Amount;
                    }
                    else
                    {
                        promotion = Math.Floor(price * pt.DiscountPrice * 100 / Amount) / 100;
                        pt.Amount += promotion;
                    }
                    pt.Index++;
                    if (promotionList.IndexOf(pt) + 1 == promotionList.Count)
                    {
                        if (promotion + result.Sum(o => o.SubPromotionPrice) == 0)
                        {
                            promotion = (decimal)0.01;
                            pt.Amount += promotion;
                        }
                    }

                    result.Add(new PromotionItem
                    {
                        CouponID = 0,
                        PromotionPrice = promotion,
                        PromotionPoints = 0,
                        SubPromotionPrice = promotion,
                        SubPromotionPoints = 0,
                        Type = PromotionType.Medal,
                        CouponCode = "",
                        RefId = pt.ActivityId,
                        ShopIds = pt.ShopIdList,
                        VCode = "",
                        JsonStr = pt.RuleStr,
                        MedalEntity = new MedalEntity
                        {
                            RuleType = pt.Medals.FirstOrDefault().RuleType,
                            Medals = pt.Medals.Select(x => new MedalList
                            {
                                MedalId = x.Id,
                                MedalName = x.Name
                            }).ToList()
                        }
                    });
                }
            }
        }

        /// <summary>
        /// 判断商品的优惠金额是否超过商品的实付价格
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="promotionItems"></param>
        public PromotionType GetMoneyOffType(long type)
        {
            PromotionType promotionType = 0;
            switch (type)
            {
                case (int)MoneyOffType.FullMoney:
                    promotionType = PromotionType.FullMoney;
                    break;
                case (int)MoneyOffType.FullQuantity:
                    promotionType = PromotionType.FullQuantity;
                    break;
                default:
                    throw new Exception("优惠类型错误");
            }
            return promotionType;
        }
        /// <returns></returns>
        /// 获取优惠券类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public PromotionType GetPromotionType(long type)
        {
            PromotionType promotionType = 0;
            switch (type)
            {
                case (int)CouponType.Vouchers:
                    promotionType = PromotionType.Vouchers;
                    break;
                case (int)CouponType.DiscountCoupon:
                    promotionType = PromotionType.DiscountCoupon;
                    break;
                case (int)PromotionType.FullMoney:
                    promotionType = PromotionType.FullMoney;
                    break;
                case (int)PromotionType.FullQuantity:
                    promotionType = PromotionType.FullQuantity;
                    break;
                default:
                    throw new Exception("优惠类型错误");
            }
            return promotionType;
        }
        /// <summary>
        /// 判断商品的优惠金额是否超过商品的实付价格
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="promotionItems"></param>
        /// <returns></returns>
        public List<PromotionItem> GetProtionItemByOver(decimal amount, List<PromotionItem> promotionItems)
        {
            if (promotionItems.Exists(x => x.Type == PromotionType.FullQuantity || x.Type == PromotionType.FullMoney))
            {
                amount -= promotionItems.Where(x => x.Type == PromotionType.FullQuantity || x.Type == PromotionType.FullMoney).Sum(x => x.PromotionPrice);
            }
            var _promotionItems = promotionItems.Where(x => x.Type != PromotionType.FullQuantity && x.Type != PromotionType.FullMoney).ToList();
            decimal promotionAmount = _promotionItems.Sum(o => o.SubPromotionPrice);
            if (amount < promotionAmount)//如果优惠金额大于商品的实付金额 那么实际优惠金额为商品的实付金额
            {
                var list = new List<PromotionItem>();
                decimal discountAmount = 0;
                _promotionItems = _promotionItems.OrderBy(x => x.PromotionPrice).ToList();
                foreach (var item in _promotionItems)
                {
                    var index = _promotionItems.IndexOf(item);
                    decimal discountPrice = 0;
                    if (index == _promotionItems.Count - 1)
                    {
                        discountPrice = amount - discountAmount;
                    }
                    else
                    {
                        //按照顺序扣减
                        discountPrice = amount - item.SubPromotionPrice > 0 ? item.SubPromotionPrice : item.SubPromotionPrice - amount;
                        discountAmount += discountPrice;
                    }
                    list.Add(new PromotionItem
                    {
                        CouponID = item.CouponID,
                        SubPromotionPrice = discountPrice,
                        SubPromotionPoints = item.SubPromotionPoints,
                        PromotionPrice = discountPrice,
                        PromotionPoints = item.SubPromotionPoints,
                        Type = item.Type,
                        CouponCode = item.CouponCode,
                        RefId = item.RefId,
                        ShopIds = item.ShopIds,
                        VCode = item.VCode,
                        JsonStr = item.JsonStr,
                        OpenBudget = item.OpenBudget,
                        RefItemId = item.RefItemId,
                        TheoryPromotionPrice = item.TheoryPromotionPrice
                    });
                }
                list.AddRange(promotionItems.Where(x => x.Type == PromotionType.FullQuantity || x.Type == PromotionType.FullMoney).ToList());
                return list;
            }

            return promotionItems;
        }

        /// <summary>
        /// 保存到回滚task 任务表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="list"></param>
        public void OrderRollBack(long mallId, long userId, string orderTradNo)
        {
            //插入到优惠券回滚表,由任务去回滚
            var info = new CouponRollbackTask();
            info.MallID = mallId;
            info.UID = userId;
            info.OrderTradNo = orderTradNo;
            info.Timce = 0;
            couponRollbackTaskRep.Insert(info);
            moneyOffBudgetReturnRep.Insert(new MoneyOffBudgetReturnTask(mallId, orderTradNo, 0, 0, 1));
            pointsCashBudgetReturnTaskRep.Insert(new Entity.PointsCash.PointsCashBudgetReturnTask(mallId, 1, orderTradNo, 0, 0));
            memberBudgetReturnTaskRep.Insert(new MemberBudgetReturnTask(mallId, orderTradNo, 0, 0, 1));
        }
        #endregion

        #region 获取优惠明细

        /// <summary>
        /// 获取优惠明细
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public OrderPromotionDetail GetOrderPromotionDetail(OrderDetail orderDetail, OrderPromotionDetailType type = OrderPromotionDetailType.Order)
        {
            return orderPromotionDetailRep.Get(o => o.OrderID == orderDetail.OrderID && o.OrderDetailId == orderDetail.ID && o.Type == type);
        }

        /// <summary>
        /// 根据订单ID 获取所有的优惠明细
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderDetailIds"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<OrderPromotionDetail> GetOrderPromotionDetailList(List<long> orderIds, OrderPromotionDetailType type = OrderPromotionDetailType.Order)
        {
            return orderPromotionDetailRep.GetList(o => orderIds.Contains(o.OrderID) && o.Type == type);
        }

        /// <summary>
        /// 根据orderId 获取优惠明细
        /// </summary>
        /// <param name="orderIds"></param>
        /// <param name="returnOrderIds"></param>
        /// <returns></returns>
        public List<OrderPromotionDetail> GetOrderPromotionDeatilByOrderIds(List<long> orderIds, List<long> returnOrderIds)
        {
            return orderPromotionDetailRep.GetList(o => (orderIds.Contains(o.OrderID) && o.Type == OrderPromotionDetailType.Order) || (returnOrderIds.Contains(o.ReturnOrderID) && o.Type == OrderPromotionDetailType.OrderBack));
        }

        /// <summary>
        /// 用户选择优惠券实时计算实际优惠金额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="UID"></param>
        /// <param name="list"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        public Tuple<List<PromotionItem>, bool, List<OrderDetail>, List<OrderPromotionDetail>, PointsCashPromotionDto> GetPromotionPrice(long mallId, long UID, PromotionDetailList list, List<ExtendIn_Items> extendIn
            , bool memberDiscount, string extendInStr, List<DiscountIn_Items> discountInData, decimal userPoints, decimal useBonus, int useBonusType, long gaID, long gLadderID, long gOrderID, bool isGroup)
        {
            var orderPromotionList = new List<OrderPromotionDetail>();
            var promotionList = new List<PromotionItem>();
            List<DiscountCoupon> discountCoupons = FilterDiscountCoupon(list.promotionDetails);
            var specExpensesList = new List<ProductSpecExpenses>();
            var productSpecList = new List<ProductSpec>();
            var products = new List<Product>();
            var skuIds = extendIn.Select(o => o.PropertyValueIds).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                productSpecList = work.ProductSpecRep.GetListByPropertyValueIds(skuIds).ToList();
                specExpensesList = work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(mallId, productSpecList.Select(o => o.ID)).ToList();
                products = work.ProductRep.GetListByIds(specExpensesList.Select(o => o.ProductID)).ToList();
            }

            var orderDetailList = new List<OrderDetail>();
            foreach (var x in extendIn)
            {
                var productSpec = productSpecList.FirstOrDefault(o => o.PropertyValueIds == x.PropertyValueIds);
                var productSpecExpenses = specExpensesList.FirstOrDefault(o => o.ProductSpecID == productSpec.ID);
                var _product = products.FirstOrDefault(x => x.ID == productSpec.ProductID);

                long sourceMallID = 0;
                long sourceShopID = 0;

                if (_product.MallID > 0 && _product.GroupID > 0 && _product.MallID != mallId)
                {
                    sourceMallID = _product.MallID;
                    sourceShopID = _product.ShopID;
                }
                var item = new OrderDetail
                {
                    MallID = mallId,
                    ShopID = x.ShopID,
                    SalePrice = productSpecExpenses.Price,
                    SubTotalPrice = productSpecExpenses.Price * x.BuyCount,
                    Quantity = x.BuyCount,
                    ProductID = productSpecExpenses.ProductID,
                    OrlSalePrice = productSpecExpenses.Price,
                    Price = productSpecExpenses.SumPrice,
                    UID = UID,
                    PropertyValueIds = x.PropertyValueIds,
                    OrderDetailNbr = Guid.NewGuid().ToString("n"),
                    SourceMallID = sourceMallID,
                    SourceShopID = sourceShopID,
                };

                //if (memberDiscount)
                //{
                //    var bModelList = new List<ProductPriceDiscountRateBModel>();
                //    var product = products.FirstOrDefault(t => t.ID == productSpec.ProductID);
                //    ProductPriceDiscountRateBModel ppdrBModel = new ProductPriceDiscountRateBModel()
                //    {
                //        ShopID = product.ShopID,
                //        IsOpenCLDiscount = product.IsOpenCLDiscount,
                //        ProductSpecPrice = productSpecExpenses.Price,
                //        ProductSpecBonus = productSpecExpenses.Points,
                //    };
                //    ProductPriceRate(mallId, UID, ppdrBModel);
                //    item.SalePrice = ppdrBModel.ProductSpecPrice2;
                //    item.SubTotalPrice = ppdrBModel.ProductSpecPrice2 * item.Quantity;

                //}
                orderDetailList.Add(item);
            }

            FilterPromotionDetailBModel(orderDetailList, list.promotionDetails);
            FilterPromotionDetailBModel(orderDetailList, list.moneyOffDeatils);

            #region 获取秒杀sku
            List<Tuple<long, string>> fiterList = extendIn.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var SeckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallId, fiterList);

            var filterPropertyValueIds = ProductBusiness.GetInstance.FiterGroupSku(mallId, SeckillPropertyValueIds);
            if (filterPropertyValueIds.Count > 0)
            {
                throw new Exception("当前存在商品不可参与秒杀");
            }
            #endregion

            #region 优惠计算

            Dictionary<string, List<PromotionItem>> productPromotion = CalculateProductCouponDiscount(discountCoupons, orderDetailList.Where(x => !SeckillPropertyValueIds.Contains(x.PropertyValueIds)).ToList(), list.promotionDetails, new List<SeckillPricesSModel>(), list.moneyOffDeatils);
            //计算满减预算
            var moneyOffPromotions = CalculateMoneyOffBudget(list.moneyOffDeatils, orderDetailList);
            orderDetailList = orderDetailList.OrderBy(x => x.SubTotalPrice).ToList();
            List<GroupPriceSModel> gPriceModels = null;
            if (isGroup)
            {
                gPriceModels = new List<GroupPriceSModel>();
                var item = extendIn.FirstOrDefault();
                long productId = productSpecList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds)?.ProductID ?? 0;
                var groupPriceInfo = GroupBusiness.GetInstance.GetGroupPriceInfo(productId, item.PropertyValueIds, gaID, gLadderID, gOrderID, null, UID, false);

                if (groupPriceInfo.Data != null)
                {
                    gPriceModels.Add(groupPriceInfo.Data);
                }
            }
            //调整秒杀价格库存
            var seckillPrices = SeckillBusiness.GetInstance.GetCurSeckillPrices(mallId, SeckillPropertyValueIds);
            foreach (var item in orderDetailList)
            {
                List<PromotionItem> promotions = new List<PromotionItem>();
                //if (SeckillPropertyValueIds.Contains(item.PropertyValueIds))
                //{
                //    promotions = GetMemberPromotion(item, orderDetailList, list, false, promotions);
                //}
                //else
                //{
                //}
                promotions = GetPromotionItem(item, discountCoupons, orderDetailList, list, moneyOffPromotions, couponPromotionDict: productPromotion, gPriceModels: gPriceModels, seckillPrices: seckillPrices, culcOver: true);

                //#region 会员折扣
                //var productSpec = productSpecList.FirstOrDefault(o => o.PropertyValueIds == item.PropertyValueIds);
                //var productSpecExpenses = specExpensesList.FirstOrDefault(o => o.ProductSpecID == productSpec.ID);
                //var product = products.FirstOrDefault(o => o.ID == productSpecExpenses.ProductID);
                //ProductPriceDiscountRateBModel ppdrBModel = new ProductPriceDiscountRateBModel()
                //{
                //    ShopID = product.ShopID,
                //    IsOpenCLDiscount = product.IsOpenCLDiscount,
                //    ProductSpecPrice = productSpecExpenses.Price,
                //    ProductSpecBonus = productSpecExpenses.Points,
                //};
                ////添加会员折扣
                //ProductPriceRate(mallId, UID, ppdrBModel);
                //item.DiscountPrice = ppdrBModel.DiscountPrice;
                //item.DiscountPoints = ppdrBModel.DiscountBonus;
                //#endregion


                orderPromotionList.Add(new OrderPromotionDetail
                {
                    ShopID = item.ShopID,
                    MallID = mallId,
                    PropertyValueIds = item.PropertyValueIds,
                    Type = OrderPromotionDetailType.Order,
                    PromotionItems = promotions,
                    OrderDetailNbr = item.OrderDetailNbr
                });

                #region 重新计算订单明细中的 SubTotalPrice

                item.SubTotalPrice = item.OrlSalePrice.Value * item.Quantity - promotions.Sum(o => o.SubPromotionPrice);

                #endregion
            }

            #endregion
            //if (isGroup && gaID > 0 && gLadderID > 0)
            //{
            //    var orderDetail = orderDetailList.FirstOrDefault();
            //    //long productId = orderDetail.ProductID;
            //    //string propertyValueIds = orderDetail.PropertyValueIds;
            //    //var groupPriceInfo = GroupBusiness.GetInstance.GetGroupPriceInfo(productId, propertyValueIds, gaID, gLadderID, gOrderID, null, UID);
            //    if (gPriceModels?.FirstOrDefault() != null)
            //    {
            //        var groupPriceInfo = gPriceModels.FirstOrDefault();
            //        orderDetail.SubTotalPrice = groupPriceInfo.Price * orderDetail.Quantity;
            //        orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice);
            //        orderDetail.SubTotalPoints = groupPriceInfo.Points * orderDetail.Quantity;
            //        orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints);
            //    }
            //}

            //if (!isGroup && SeckillPropertyValueIds.Count > 0)
            //{
            //    //var seckillPriceList = SeckillBusiness.GetInstance.GetCurSeckillPrices(mallId, SeckillPropertyValueIds);
            //    var seckillPriceList = seckillPrices.Where(x => SeckillPropertyValueIds.Contains(x.PropertyValueIds)).ToList();
            //    foreach (var item in seckillPriceList)
            //    {
            //        var orderDetail = orderDetailList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
            //        orderDetail.SubTotalPrice = item.SKPrice * orderDetail.Quantity;
            //        orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice);
            //        orderDetail.SubTotalPoints = item.SKPoints * orderDetail.Quantity;
            //        orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints);
            //    }
            //}

            //最佳优惠计算
            //orderPromotionList = OrderPriceBusiness.GetInstance.GetBestPromotion(orderPromotionList, orderDetailList, extendIn, list, discountInData);

            promotionList.AddRange(orderPromotionList.SelectMany(x => x.PromotionItems).ToList());
            //积分抵现需要在所有优惠计算完成之后计算 
            var pointsCashModel = PromotionByPointsCashService.GetInstance.GetOrderPromotion(new GetExtendOutResultRequest
            {
                MallID = mallId,
                DiscountInData = discountInData,
                UID = UID,
                ExtendIn = extendInStr,
                UserPoints = userPoints,
                UsePoints = useBonus,
                UseBonusType = useBonusType
            }, orderDetailList, orderPromotionList, false, isGroup, SeckillPropertyValueIds);
            pointsCashModel.ShowTypeDict = pointsCashModel.ShowTypeDict?.Where(x => x.Key != 999).ToDictionary(x => x.Key, x => x.Value) ?? new Dictionary<int, string>();
            promotionList.AddRange(orderPromotionList.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.PointsCash).ToList());
            #region 补差
            var mallconfig = MallConfigRep.GetByMallID(mallId);
            //useBonusType=0 时表示获取最大的积分优惠，实际用户没有选择
            if (useBonusType == 0 && promotionList.Count > 0)
            {
                foreach (var item in orderPromotionList)
                {
                    if (!item.PromotionItems.Any(x => x.Type == PromotionType.PointsCash))
                    {
                        continue;
                    }
                    var orderDetail = orderDetailList.FirstOrDefault(x => x.OrderDetailNbr == item.OrderDetailNbr);
                    orderDetail.SubTotalPrice += item.PromotionItems?.Where(x => x.Type == PromotionType.PointsCash)?.Sum(t => t.SubPromotionPrice) ?? 0;

                    item.PromotionItems = item.PromotionItems.Where(x => x.Type != PromotionType.PointsCash).ToList();
                }
            }
            var res = InitSCDetails(mallId, orderPromotionList, orderDetailList, mallconfig, notCulcPointsCash: useBonusType == 0);
            #endregion

            return new Tuple<List<PromotionItem>, bool, List<OrderDetail>, List<OrderPromotionDetail>, PointsCashPromotionDto>(promotionList, res.Item2, orderDetailList, orderPromotionList, pointsCashModel);
        }



        /// <summary>
        /// 过滤金额为0 的sku 不参与优惠计算
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="list"></param>
        private void FilterPromotionDetailBModel(List<OrderDetail> orderDetails, List<PromotionDetailBModel> list)
        {
            foreach (var item in list)
            {
                #region 计算值初始化
                item.Index = 0;
                item.Amount = 0;
                #endregion
                List<string> skuIds = new List<string>();
                foreach (var it in item.SkuIdList)
                {
                    var info = orderDetails.FirstOrDefault(o => o.PropertyValueIds == it);
                    if (info?.OrlSalePrice > 0)
                    {
                        skuIds.Add(info.PropertyValueIds);
                    }
                }
                item.SkuIdList = skuIds;
            }
        }

        private void FilterPromotionDetailBModel(List<OrderDetail> orderDetails, List<MoneyOffDetailBModel> list)
        {
            foreach (var item in list)
            {
                #region 计算值初始化
                item.Index = 0;
                item.Amount = 0;
                #endregion
                List<string> skuIds = new List<string>();
                foreach (var it in item.PropertyValueIdList)
                {
                    var info = orderDetails.FirstOrDefault(o => o.PropertyValueIds == it);
                    if (info?.OrlSalePrice > 0)
                    {
                        skuIds.Add(info.PropertyValueIds);
                    }
                }
                item.PropertyValueIdList = skuIds;
            }
        }
        #endregion

        #region 优惠核心

        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="orderTradNo"></param>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <param name="OrderRecord"></param>
        /// <param name="RightsID"></param>
        /// <param name="productSModels"></param>
        /// <returns>item1 表示是否成功;item2 表示优惠明细;item3 表示是否有积分抵扣；需要重新计算价格</returns>
        public Tuple<bool, PromotionDetailList, bool> DeductPromtion(string promotionData, List<OrderDetail> orderDetailList, string orderTradNo, long orderTradeId, long userId, long mallId, List<OrderProductSModel> productSModels, ShoppingMall.Entity.MallConfig mallconfig, decimal useBonus)
        {
            var promotionDeatailList = new PromotionDetailList();
            //#region 获取秒杀的商品 PropertyValueIds
            //List<Tuple<long, string>> fiterList = productSModels.Select(o => new Tuple<long, string>(o.SeckillID, o.PropertyValueIds)).ToList();
            //var SeckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallId, fiterList);
            //#endregion
            #region 核销ExtendField参数
            var request = new ExtendIn();
            request.ExtendIn_Items = new List<ExtendIn_Items>();
            foreach (var item in orderDetailList)
            {

                //if (SeckillPropertyValueIds.Contains(item.PropertyValueIds))
                //{
                //    continue;
                //}
                var product = productSModels.FirstOrDefault(o => o.PropertyValueIds == item.PropertyValueIds);
                request.ExtendIn_Items.Add(new ExtendIn_Items
                {
                    BuyCount = item.Quantity,
                    Price = item.OrlSalePrice.Value,
                    Points = item.OrlSalePoint.Value,
                    SumPrice = item.Price,
                    ShopID = item.ShopID,
                    PropertyValueIds = item.PropertyValueIds,
                    RefID = product.SeckillID
                });
            }
            List<ExtendIn_Items> extendInItems = request.ExtendIn_Items;


            request.CouponAndMoneyOff = HandleCouponAndMoneyOff(mallconfig, userId, promotionData, request);

            var ExtendField = JsonConvert.SerializeObject(request);
            #endregion
            //满减智能计算最优惠
            List<int> orderRecords = new List<int>() { DataDict.MoneyOff_FullMoney, DataDict.MoneyOff_FullQuantity };
            List<PromotionData> param = new List<PromotionData>();
            if (!string.IsNullOrEmpty(promotionData))
            {
                param = JsonConvert.DeserializeObject<List<PromotionData>>(promotionData);
                orderRecords.AddRange(param.Select(x => Convert.ToInt32(x.OrderRecord)).ToList());
                orderRecords = orderRecords.Distinct().ToList();
            }
            var rightsIDs = param.Where(x => x.OrderRecord == DataDict.CouponFold.ToString() || x.OrderRecord == DataDict.CouponNoFold.ToString()).Select(x => x.RightsID).ToList();
            var vcodeList = new List<string>();
            foreach (var rightsID in rightsIDs)
            {
                vcodeList.AddRange(rightsID.Split(',').ToList());
            }
            ExtendOutModel outModel = GetMoneyOffByAuto(mallId, userId, vcodeList, ExtendField, orderRecords, orlExtendIn: true);
            List<ExtendOut> outList = outModel.ExtendOuts;
            ExtendField = outModel.ExtendIn;
            List<Mc.Park.DiscountService.ContractModel.DeductRightsModel> couponDeductList = new List<Mc.Park.DiscountService.ContractModel.DeductRightsModel>();
            if (!string.IsNullOrEmpty(promotionData))
            {
                #region 核销rightsList参数
                var rightsList = new List<Mc.Park.DiscountService.ContractModel.RightsModel>();
                param.ForEach(x =>
                {
                    rightsList.Add(new Mc.Park.DiscountService.ContractModel.RightsModel
                    {
                        Amount = x.Amount,
                        OrderRecord = x.OrderRecord,
                        RightsID = x.RightsID,
                        RightsType = 0,
                    });
                });
                #endregion
                #region 核销
                var result = Task.Run(async () =>
                {
                    return await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DeductDiscounts(new Mc.Park.DiscountService.ContractModel.DeductDiscountRequest
                    {
                        BusiType = 1,
                        BusinessID = orderTradNo,
                        UID = userId,
                        MallID = mallId,
                        ExtendFields = ExtendField,
                        rightsList = rightsList
                    });
                }).Result;
                #endregion

                if (result.Code != 1 || !result.Data.IsSuc)
                {
                    return new Tuple<bool, PromotionDetailList, bool>(false, promotionDeatailList, false);
                }

                couponDeductList = result.Data.DeductResultList;
            }

            var dataList = new List<ExtendOut>();

            try
            {
                foreach (var item in couponDeductList)
                {
                    if (string.IsNullOrWhiteSpace(item.ExtendFields))
                    {
                        continue;
                    }
                    dataList.Add(JsonConvert.DeserializeObject<ExtendOut>(item.ExtendFields));
                }


            }
            catch (Exception e)
            {
                OrderRollBack(mallId, userId, orderTradNo);
                return new Tuple<bool, PromotionDetailList, bool>(false, promotionDeatailList, false);
            }

            var discountInData = JsonConvert.DeserializeObject<List<DiscountIn_Items>>(promotionData ?? "") ?? new List<DiscountIn_Items>();

            outList.AddRange(dataList);
            PromotionByMemberService.GetInstance.GetExtendOutResult(
                   new GetExtendOutResultRequest
                   {
                       MallID = mallId,
                       DiscountInData = discountInData,
                       UID = userId,
                       ExtendIn = JsonConvert.SerializeObject(new ExtendIn
                       {
                           ExtendIn_Items = extendInItems,
                           CouponAndMoneyOff = request.CouponAndMoneyOff
                       }),
                       VCodes = new List<string>(),
                       UserPoints = 0,
                       UsePoints = useBonus,
                       UseBonusType = 1
                   }, outList);


            if (outList.Count > 0)
            {
                //var moneyOffList = outList.Where(x => x.ExtendOut_MoneyOffItems != null).SelectMany(x => x.ExtendOut_MoneyOffItems).ToList();
                //foreach (var item in moneyOffList)
                //{
                //    List<MoneyOffBudgetDetailBModel> bugdetList = new List<MoneyOffBudgetDetailBModel>();
                //    if (item.BudgetList != null && item.BudgetList.Count > 0)
                //    {
                //        bugdetList = ModelConverter.ConvertObject<List<ExtendOut_MoneyOffBudget>, List<MoneyOffBudgetDetailBModel>>(item.BudgetList);
                //    }
                //    promotionDeatailList.moneyOffDeatils.Add(new MoneyOffDetailBModel
                //    {
                //        DiscountPrice = (decimal)item.Amount,
                //        DiscountRuleJsonStr = item.DiscountRule,
                //        MoneyOffID = item.MoneyOffID,
                //        MoneyOffType = item.MoneyOffType,
                //        PropertyValueIdList = item.PropertyValueIdList,
                //        ShopIDList = item.ShopIDList,
                //        BudgetList = bugdetList,
                //        TheoryPrice = item.TheoryAmount,
                //    });
                //}
                var memberPromotionList = outList.Where(x => x.ExtendOut_Members != null).SelectMany(x => x.ExtendOut_Members).ToList();
                foreach (var it in memberPromotionList)
                {
                    promotionDeatailList.memberBModels.Add(new MemberBModel
                    {
                        DiscountPrice = it.Amount,
                        TheoryDiscountPrice = it.TheoryAmount,
                        ShopIdList = it.ShopIdList,
                        SkuIdList = it.SkuIdList,
                        ActivityId = it.ActivityId,
                        OpenBudget = it.OpenBudget,
                        RuleStr = it.RuleStr,
                        FoldPromotionList = it.FoldPromotionList,
                        Members = it.MemberDtos.Select(g => new MemberDto
                        {
                            Id = g.ID,
                            Name = g.Name,
                            RuleType = g.RuleType,
                            IsPro = g.IsPro
                        }).ToList()
                    });
                }
            }
            outList.ForEach(o =>
            {
                //优惠券
                o.ExtendOut_Coupons?.ForEach(x =>
                {
                    promotionDeatailList.promotionDetails?.Add(new PromotionDetailBModel
                    {
                        CouponCode = x.RuleNo,
                        CouponID = x.CouponID,
                        CouponType = x.CouponType,
                        DiscountPrice = x.Amount,
                        Discount = x.Discount,
                        ShopIds = x.ShopIDList,
                        SkuIdList = x.PropertyValueIdList,
                        VCode = x.VCode,
                        VerificationType = x.VerificationType,
                        GroupCouponCode = x.GroupRuleNo,
                        CouponCategory = (CouponCategoryEnum)x.CouponCategory
                    });
                });
                //满减满折
                o.ExtendOut_MoneyOffItems?.ForEach(x =>
                {
                    List<MoneyOffBudgetDetailBModel> bugdetList = new List<MoneyOffBudgetDetailBModel>();
                    if (x.BudgetList != null && x.BudgetList.Count > 0)
                    {
                        bugdetList = ModelConverter.ConvertObject<List<ExtendOut_MoneyOffBudget>, List<MoneyOffBudgetDetailBModel>>(x.BudgetList);
                    }
                    promotionDeatailList.moneyOffDeatils.Add(new MoneyOffDetailBModel
                    {
                        DiscountPrice = (decimal)x.Amount,
                        DiscountRuleJsonStr = x.DiscountRule,
                        MoneyOffID = x.MoneyOffID,
                        MoneyOffType = x.MoneyOffType,
                        PropertyValueIdList = x.PropertyValueIdList,
                        ShopIDList = x.ShopIDList,
                        BudgetList = bugdetList,
                        TheoryPrice = x.TheoryAmount,
                    });

                });
                //积分抵扣
                o.ExtendOut_PointsItems?.ForEach(x =>
                {
                    //这里直接修改订单明细中得商品实际需要支付得金额以及积分，后面会中心计算订单得价格
                    var info = orderDetailList.FirstOrDefault(t => t.PropertyValueIds == x.PropertyValueIds);
                    if (info != null)
                    {
                        info.SubTotalPrice += Math.Abs(x.Amount);
                        info.SubTotalPoints -= Math.Abs(x.Points);
                        info.SubTotalPrice2 = Convert.ToDouble(info.SubTotalPrice);
                        info.SubTotalPoints2 = Convert.ToDouble(info.SubTotalPoints);
                        //这里算得积分可能会有误差 退款得时候需要注意
                        info.Points = Math.Ceiling(info.SubTotalPoints / info.Quantity);
                        info.SalePrice = Math.Floor(info.SubTotalPrice * 100 / info.Quantity) / 100;
                    }

                });
                //勋章
                o.ExtendOut_MedalItems?.ForEach(x =>
                {
                    promotionDeatailList.medalBModels.Add(new MedalBModel
                    {
                        SkuIdList = x.SkuIdList,
                        ActivityId = x.ActivityId,
                        DiscountPrice = x.Amount,
                        Medals = x.MedalDtos.Select(t => new MedalDto
                        {
                            Id = t.MedalID,
                            Name = t.MedalName,
                            RuleType = t.RuleType
                        }).ToList(),
                        RuleStr = x.RuleStr,
                        ShopIdList = x.ShopIdList
                    });
                });

            });


            return new Tuple<bool, PromotionDetailList, bool>(true, promotionDeatailList, dataList.Where(o => o.ExtendOut_PointsItems != null).SelectMany(o => o.ExtendOut_PointsItems)?.Count() > 0);
        }

        /// <summary>
        /// 判断是否有优惠券与满减叠加的券
        /// </summary>
        /// <param name="mallconfig"></param>
        /// <param name="userId"></param>
        /// <param name="promotionData"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private bool HandleCouponAndMoneyOff(ShoppingMall.Entity.MallConfig mallconfig, long userId, string promotionData, ExtendIn request)
        {
            //如没有优惠信息，则按照是否开启满减与优惠券叠加来判断
            if (!mallconfig.CouponAndMoneyOff || string.IsNullOrEmpty(promotionData))
            {
                return PromotionBusiness.Instance.HandleShowMoneyOff(mallconfig.MallID, userId, JsonConvert.SerializeObject(request));
            }
            var param = JsonConvert.DeserializeObject<List<PromotionData>>(promotionData);
            if (param!.Count == 0)
            {
                return PromotionBusiness.Instance.HandleShowMoneyOff(mallconfig.MallID, userId, JsonConvert.SerializeObject(request));
            }
            param = param.Where(x => x.OrderRecord == DataDict.CouponFold.ToString() || x.OrderRecord == DataDict.CouponNoFold.ToString()).ToList();
            if (param.Count == 0)
            {
                return false;
            }
            List<string> vcodeList = new List<string>();

            foreach (var item in param)
            {
                vcodeList.AddRange(item.RightsID.Split(',').ToList());
            }
            var res = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponList(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam
            {
                MallID = mallconfig.MallID,
                UserID = userId,
                VCodeList = vcodeList,
                PageSize = vcodeList.Count
            });
            if (res.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                throw new Exception("获取券信息失败:" + res.Message);
            }
            if (res.Data == null || res.Data.Count == 0)
            {
                throw new Exception("获取券信息失败");
            }
            var couponCodeList = res.Data.Select(x => x.RuleNo).Distinct().ToList();
            var discountList = discountCouponRep.GetList(x => x.MallID == mallconfig.MallID && couponCodeList.Contains(x.CouponCode) && x.DiscountCouponStatus == DiscountCouponStatus.Online, readPreference: ReadPreference.PrimaryPreferred);
            return discountList.All(x => x.CouponAndMoneyOff);
        }

        /// <summary>
        /// 券回滚
        /// </summary>
        /// <param name="orderTradNo"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        [Obsolete("废弃")]
        private void RollbackPromotion(string orderTradNo, long mallId, long userId)
        {
            var result = Mc.Park.DiscountService.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountService.ContractModel.RollBackDiscountRequest
            {
                BusinessID = orderTradNo,
                BusiType = 1,
                MallID = mallId,
                UID = userId
            }).Result;
        }

        #endregion

        #region 补差

        /// <summary>
        /// 枚举值转换
        /// </summary>
        private Dictionary<PromotionType, RefType> SCTypeDic = new Dictionary<PromotionType, RefType>() {
            { PromotionType.Vouchers,RefType.DiscountCoupon},
            { PromotionType.DiscountCoupon,RefType.DiscountCoupon},
            { PromotionType.Seckill,RefType.SecKill},
            { PromotionType.FullMoney,RefType.MoneyOff},
            { PromotionType.FullQuantity,RefType.MoneyOff},
            { PromotionType.Group,RefType.Group },
            { PromotionType.Medal,RefType.Medal },
            { PromotionType.PointsCash,RefType.PointsCash },
            { PromotionType.MemberPromotion,RefType.Member },
        };

        /// <summary>
        /// 初始化补差明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="opDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="isOpenRebate"></param>
        /// <returns></returns>
        private Tuple<Dictionary<long, decimal>, bool> InitSCDetails(long mallID, List<OrderPromotionDetail> opDetailList, List<OrderDetail> orderDetailList, ShoppingMall.Entity.MallConfig mallConfig, bool notCulcPointsCash = false)
        {


            //商户维度补差金额
            Dictionary<long, decimal> ShopSCAmountDic = new Dictionary<long, decimal>();

            bool isCompensation = false;

            //集团公共库下，如有非本商场的商品需要单独处理
            if (orderDetailList.Exists(x => x.SourceMallID > 0))
            {
                return new Tuple<Dictionary<long, decimal>, bool>(ShopSCAmountDic, isCompensation);
            }

            #region 基础数据校验
            var isOpenRebate = mallConfig?.IsOpenRebate ?? false;
            if (isOpenRebate == false || opDetailList.Count <= 0)
            {
                return new Tuple<Dictionary<long, decimal>, bool>(ShopSCAmountDic, isCompensation);
            }

            #endregion

            #region 获取所有当前生效中的补差活动 allActiveSC

            List<long> refIds = opDetailList.SelectMany(o => o.PromotionItems).Select(o => o.RefId).ToList();
            var activeTime = opDetailList.FirstOrDefault().CreateTime == DateTime.MinValue ? DateTime.Now : opDetailList.FirstOrDefault().CreateTime;
            Dictionary<string, SCActivity> allActiveSC = scActivityRep.GetActiveSCByRefIds(mallID, refIds, activeTime);
            if (allActiveSC.Count <= 0)
            {
                //不存在任何生效中的补差活动
                return new Tuple<Dictionary<long, decimal>, bool>(ShopSCAmountDic, isCompensation);
            }
            #endregion

            var opDetailsGroupByShop = opDetailList.GroupBy(x => x.ShopID).ToDictionary(x => x.Key);//根据ShopId， Group所有OrderPromotionDetail

            foreach (var opDetailsByShop in opDetailsGroupByShop)
            {
                if (opDetailsByShop.Value.Any() == false) continue;

                //总的优惠内容, Key值为RefType_RefID的键值
                Dictionary<string, SCItemBModel> scItemBMobleDic = new Dictionary<string, SCItemBModel>();

                #region 以RefType_RefID为键值 汇总 商户下的优惠金额

                foreach (var opDetail in opDetailsByShop.Value)
                {
                    foreach (var pItem in opDetail.PromotionItems)
                    {
                        if (pItem.PromotionPrice <= 0) continue;//优惠金额为0时不参与计算
                        if (SCTypeDic.ContainsKey(pItem.Type) == false) continue;//不识别的类型
                        if (notCulcPointsCash && pItem.Type == PromotionType.PointsCash)
                        {
                            continue;//首次获取不计算补差
                        }
                        var key = (int)SCTypeDic[pItem.Type] + "_" + pItem.RefId;
                        if (allActiveSC.ContainsKey(key) == false) continue;//没有对应的补差活动

                        var activeSC = allActiveSC[key];//当前匹配的补差活动

                        #region 获取补差比例
                        double scRate = -1;
                        if (activeSC.SCRateType == SCRateType.ByMall)
                        {
                            scRate = activeSC.SCMallRate;
                        }
                        else if (activeSC.SCRateType == SCRateType.ByShop)
                        {
                            var shopRateSetting = activeSC.SCShopRateList.FirstOrDefault(x => x.ID == opDetailsByShop.Key);

                            scRate = shopRateSetting != null ? shopRateSetting.Rate : -1;
                        }
                        else if (activeSC.SCRateType == SCRateType.BySku)
                        {
                            var skuRateSetting = activeSC.SCSkuRateList.FirstOrDefault(x => x.PropertyValueIds == opDetail.PropertyValueIds);

                            scRate = skuRateSetting != null ? skuRateSetting.Rate : -1;
                        }
                        else if (activeSC.SCRateType == SCRateType.ByShopAndSku)//按商户或者商品补差
                        {
                            //商品下单后优先执行商品配置的补差比例。保证最小配置的补差规则颗粒度
                            var skuRateSetting = activeSC.SCSkuRateList.FirstOrDefault(x => x.PropertyValueIds == opDetail.PropertyValueIds);
                            if (skuRateSetting == null)
                            {
                                var shopRateSetting = activeSC.SCShopRateList.FirstOrDefault(x => x.ID == opDetailsByShop.Key);
                                scRate = shopRateSetting != null ? shopRateSetting.Rate : -1;
                            }
                            else
                            {
                                scRate = skuRateSetting.Rate;
                            }
                        }

                        if (scRate == -1) continue;//未匹配到补差比例配置，直接退出

                        #endregion
                        key = key + "_" + opDetail.PropertyValueIds;//重新设置key值
                        var promotionPrice = pItem.PromotionPrice;
                        if (pItem.Type == PromotionType.Group || pItem.Type == PromotionType.Seckill)
                        {
                            //* 拼团的优惠=金额优惠部分 + 积分优惠部分按积分兑换比例换算过来的价值
                            promotionPrice += ProductHelper.GetPriceByPoint(mallConfig.ProductMoney, mallConfig.ProductBonus, pItem.SubPromotionPoints);
                        }

                        if (scItemBMobleDic.ContainsKey(key))
                        {
                            scItemBMobleDic[key].TotalPromotionPrice += promotionPrice;
                            scItemBMobleDic[key].PromotionItemList.Add(pItem);
                        }
                        else
                        {
                            scItemBMobleDic.Add(key, new SCItemBModel()
                            {
                                SCID = activeSC.ID,
                                RefID = activeSC.RefID,
                                RefType = activeSC.RefType,
                                TotalPromotionPrice = promotionPrice,
                                SCRate = scRate,
                                PromotionItemList = new List<PromotionItem>() { pItem }
                            });
                        }
                    }
                }

                #endregion

                isCompensation = CalSCAmount(scItemBMobleDic, opDetailsByShop.Value.ToList(), orderDetailList, notCulcPointsCash: notCulcPointsCash);

                #region 汇总改商户总补差金额
                var totalSCAmountByShop = opDetailsByShop.Value.SelectMany(x => x.PromotionItems).Sum(x => x.SCAmount);
                ShopSCAmountDic.Add(opDetailsByShop.Key, totalSCAmountByShop);
                #endregion
            }

            return new Tuple<Dictionary<long, decimal>, bool>(ShopSCAmountDic, isCompensation);
        }

        /// <summary>
        /// 集团公共库（有其它商场商品一起下单处理）--初始化补差明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="opDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="isOpenRebate"></param>
        /// <returns></returns>
        private Dictionary<string, decimal> InitSCDetailsForGroup(long mallID, List<Order> orders, List<OrderPromotionDetail> opDetailList
            , List<OrderDetail> orderDetailList, ShoppingMall.Entity.MallConfig mallConfig, bool notCulcPointsCash = false, List<PlatformBrokerageConfig> platformBrokerageConfigList = null)
        {

            //商户维度补差金额
            Dictionary<string, decimal> ShopSCAmountDic = new Dictionary<string, decimal>();

            //集团公共库下，如有如全是本商场的商品无需处理
            if (orderDetailList.All(x => x.SourceMallID == 0))
            {
                return ShopSCAmountDic;
            }
            bool isCompensation = false;
            #region 基础数据校验
            var isOpenRebate = mallConfig?.IsOpenRebate ?? false;
            if (isOpenRebate == false || opDetailList.Count <= 0)
            {
                return ShopSCAmountDic;
            }

            #endregion

            #region 获取所有当前生效中的补差活动 allActiveSC

            List<long> refIds = opDetailList.SelectMany(o => o.PromotionItems).Select(o => o.RefId).ToList();
            var activeTime = opDetailList.FirstOrDefault().CreateTime == DateTime.MinValue ? DateTime.Now : opDetailList.FirstOrDefault().CreateTime;
            Dictionary<string, SCActivity> allActiveSC = scActivityRep.GetActiveSCByRefIds(mallID, refIds, activeTime);
            if (allActiveSC.Count <= 0)
            {
                //不存在任何生效中的补差活动
                return ShopSCAmountDic;
            }
            #endregion

            platformBrokerageConfigList = platformBrokerageConfigList ?? new List<PlatformBrokerageConfig>();

            var platformBrokerageDict = platformBrokerageConfigList.GroupBy(x => x.ProductChannelID).ToDictionary(x => x.Key, x => x.Select(x => x.MchID).FirstOrDefault());

            Dictionary<string, List<Order>> orderDict = new Dictionary<string, List<Order>>();

            foreach (var order in orders)
            {
                string key = order.ShopID + "_";
                if (platformBrokerageDict.ContainsKey(order.ChannelID))
                {
                    key += platformBrokerageDict[order.ChannelID];
                }
                if (orderDict.ContainsKey(key))
                {
                    orderDict[key].Add(order);
                }
                else
                {
                    orderDict.Add(key, new List<Order> { order });
                }
            }

            foreach (var item in orderDict)
            {
                var orderList = item.Value;
                var orderNos = orderList.Select(x => x.OrderNo).ToList();
                var opDetails = opDetailList.Where(x => orderNos.Contains(x.OrderNo)).ToList();
                if (opDetails.Any() == false)
                {
                    continue;
                }
                //总的优惠内容, Key值为RefType_RefID的键值
                Dictionary<string, SCItemBModel> scItemBMobleDic = new Dictionary<string, SCItemBModel>();

                foreach (var opDetail in opDetails)
                {
                    foreach (var pItem in opDetail.PromotionItems)
                    {
                        if (pItem.PromotionPrice <= 0) continue;//优惠金额为0时不参与计算
                        if (SCTypeDic.ContainsKey(pItem.Type) == false) continue;//不识别的类型
                        if (notCulcPointsCash && pItem.Type == PromotionType.PointsCash)
                        {
                            continue;//首次获取不计算补差
                        }
                        var key = (int)SCTypeDic[pItem.Type] + "_" + pItem.RefId;
                        if (allActiveSC.ContainsKey(key) == false) continue;//没有对应的补差活动

                        var activeSC = allActiveSC[key];//当前匹配的补差活动
                        var order = orders.FirstOrDefault(x => x.OrderNo == opDetail.OrderNo);

                        var shopId = opDetail.ShopID;

                        #region 获取补差比例
                        double scRate = -1;
                        if (activeSC.SCRateType == SCRateType.ByMall)
                        {
                            scRate = activeSC.SCMallRate;
                        }
                        else if (activeSC.SCRateType == SCRateType.ByShop)
                        {
                            //集团虚拟商品订单无法获取到shopId
                            var shopRateSetting = activeSC.SCShopRateList.FirstOrDefault(x => x.ID == shopId);

                            scRate = shopRateSetting != null ? shopRateSetting.Rate : -1;
                        }
                        else if (activeSC.SCRateType == SCRateType.BySku)
                        {
                            var skuRateSetting = activeSC.SCSkuRateList.FirstOrDefault(x => x.PropertyValueIds == opDetail.PropertyValueIds);

                            scRate = skuRateSetting != null ? skuRateSetting.Rate : -1;
                        }
                        else if (activeSC.SCRateType == SCRateType.ByShopAndSku)//按商户或者商品补差
                        {
                            //商品下单后优先执行商品配置的补差比例。保证最小配置的补差规则颗粒度
                            var skuRateSetting = activeSC.SCSkuRateList.FirstOrDefault(x => x.PropertyValueIds == opDetail.PropertyValueIds);
                            if (skuRateSetting == null)
                            {
                                //集团虚拟商品订单无法获取到shopId
                                var shopRateSetting = activeSC.SCShopRateList.FirstOrDefault(x => x.ID == shopId);
                                scRate = shopRateSetting != null ? shopRateSetting.Rate : -1;
                            }
                            else
                            {
                                scRate = skuRateSetting.Rate;
                            }
                        }

                        if (scRate == -1) continue;//未匹配到补差比例配置，直接退出

                        #endregion
                        key = key + "_" + opDetail.PropertyValueIds;//重新设置key值
                        var promotionPrice = pItem.PromotionPrice;
                        if (pItem.Type == PromotionType.Group || pItem.Type == PromotionType.Seckill)
                        {
                            //* 拼团的优惠=金额优惠部分 + 积分优惠部分按积分兑换比例换算过来的价值
                            promotionPrice += ProductHelper.GetPriceByPoint(mallConfig.ProductMoney, mallConfig.ProductBonus, pItem.SubPromotionPoints);
                        }

                        if (scItemBMobleDic.ContainsKey(key))
                        {
                            scItemBMobleDic[key].TotalPromotionPrice += promotionPrice;
                            scItemBMobleDic[key].PromotionItemList.Add(pItem);
                        }
                        else
                        {
                            scItemBMobleDic.Add(key, new SCItemBModel()
                            {
                                SCID = activeSC.ID,
                                RefID = activeSC.RefID,
                                RefType = activeSC.RefType,
                                TotalPromotionPrice = promotionPrice,
                                SCRate = scRate,
                                PromotionItemList = new List<PromotionItem>() { pItem }
                            });
                        }
                    }
                }

                isCompensation = CalSCAmountForGroup(scItemBMobleDic, opDetails, orderDetailList, notCulcPointsCash: notCulcPointsCash);

                var totalSCAmountByShop = opDetails.SelectMany(x => x.PromotionItems).Sum(x => x.SCAmount);
                ShopSCAmountDic.Add(item.Key, totalSCAmountByShop);
            }
            return ShopSCAmountDic;
        }

        /// <summary>
        /// 计算补差金额，并需要在商品有补差但是支付0元时，强制支付0.01元
        /// </summary>
        /// <param name="scItemBMobleDic"></param>
        /// <param name="opDetailsByShop"></param>
        /// <param name="orderDetailList"></param>
        /// <returns>是否强制支付过0.01元</returns>
        private bool CalSCAmountForGroup(Dictionary<string, SCItemBModel> scItemBMobleDic, List<OrderPromotionDetail> opDetailsByShop, List<OrderDetail> orderDetailList, bool notCulcPointsCash = false)
        {
            bool isCompensation = false;

            #region 按比例将补差分摊到每个订单明细上

            foreach (var scItemBModel in scItemBMobleDic)
            {
                var totalSCAmountByRef = scItemBModel.Value.GetTotalSCAmount();//当前活动总补差金额

                var promotionItemList = scItemBModel.Value.PromotionItemList;
                decimal totalAmountToCal = 0;//已计算的补差分摊总额
                for (int i = 0; i < promotionItemList.Count; i++)
                {
                    var promotionItem = promotionItemList[i];
                    if (promotionItem.PromotionPrice == 0) continue;

                    #region 计算补差分配金额
                    decimal scAmount = 0;

                    if (i == promotionItemList.Count - 1)
                    {
                        //判断最后一个：总的补差金额 - 已计算的补差分摊总额
                        scAmount = totalSCAmountByRef - totalAmountToCal;
                    }
                    else
                    {
                        scAmount = Math.Floor(totalSCAmountByRef * promotionItem.PromotionPrice * 100 / scItemBModel.Value.TotalPromotionPrice) / 100;
                        totalAmountToCal += scAmount;
                    }

                    #endregion
                    promotionItem.SCID = scItemBModel.Value.SCID;
                    promotionItem.SCRate = scItemBModel.Value.SCRate;
                    promotionItem.SCAmount = scAmount;
                    promotionItem.SubSCAmount = scAmount;
                    promotionItem.BackSCAmount = 0;
                }
            }

            #endregion

            #region 存在补差时，对应商品最低优惠至0.01元
            var orderNoList = opDetailsByShop.Select(x => x.OrderNo).ToList();
            foreach (var opDetail in opDetailsByShop)
            {
                if (opDetail.PromotionItems != null && opDetail.PromotionItems.Count > 0)
                {
                    var odDetail = orderDetailList.FirstOrDefault(x => x.PropertyValueIds == opDetail.PropertyValueIds); //订单明细

                    var totalSCAmount_OrderDetial = opDetail.PromotionItems.Sum(x => x.SCAmount); //当前订单明细总补差金额
                    //当前商户金额
                    decimal shopAmount = orderDetailList.Where(x => orderNoList.Contains(x.OrderNo)).Sum(x => x?.SubTotalPrice) ?? 0;
                    //如果单sku的订单明细（补差金额大于0 并且 实际支付金额等于0)， 则需要强制支付0.01元
                    if (shopAmount == 0 && totalSCAmount_OrderDetial > 0 && odDetail.SubTotalPrice == 0 && (!notCulcPointsCash || !opDetail.PromotionItems.Exists(x => x.Type == PromotionType.PointsCash && x.SubPromotionPrice > 0)))
                    {
                        isCompensation = true;//标记存在强制支付0.01元的重新计算情况
                        //优先计算积分动态抵扣优惠
                        PromotionItem tarPromotionItem = opDetail.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.PointsCash && x.SubPromotionPrice > 0);
                        if (tarPromotionItem == null || !scItemBMobleDic.ContainsKey((int)SCTypeDic[tarPromotionItem.Type] + "_" + tarPromotionItem.RefId + "_" + opDetail.PropertyValueIds))
                        {
                            //重新计算优惠
                            tarPromotionItem = opDetail.PromotionItems.Where(x => x.SCAmount > 0).OrderByDescending(x => x.PromotionPrice).FirstOrDefault();
                        }
                        tarPromotionItem.PromotionPrice -= (decimal)0.01;
                        tarPromotionItem.SubPromotionPrice -= (decimal)0.01;
                        if (tarPromotionItem.Type == PromotionType.PointsCash && tarPromotionItem.RateMoney == Convert.ToDecimal(0.01))
                        {
                            tarPromotionItem.PromotionPoints += tarPromotionItem.RatePoints;
                            tarPromotionItem.SubPromotionPoints += tarPromotionItem.RatePoints;
                            odDetail.SubTotalPoints -= tarPromotionItem.RatePoints;
                            odDetail.SubTotalPoints2 = Convert.ToDouble(odDetail.SubTotalPoints);
                        }
                        //重新计算订单明细的SubTotalPrice
                        odDetail.SubTotalPrice = odDetail.OrlSalePrice.Value * odDetail.Quantity - opDetail.PromotionItems.Sum(o => o.SubPromotionPrice);
                        odDetail.SubTotalPrice2 = (double)odDetail.SubTotalPrice - odDetail.BackPrice;

                        //总优惠金额需要扣除掉
                        var scItemBModel = scItemBMobleDic[(int)SCTypeDic[tarPromotionItem.Type] + "_" + tarPromotionItem.RefId + "_" + opDetail.PropertyValueIds];
                        scItemBModel.TotalPromotionPrice -= (decimal)0.01;
                    }
                }
            }

            #endregion

            if (isCompensation)
            {
                //递归计算，确保补差时，单商品最低优惠至0.01元
                CalSCAmountForGroup(scItemBMobleDic, opDetailsByShop, orderDetailList);
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 计算补差金额，并需要在商品有补差但是支付0元时，强制支付0.01元
        /// </summary>
        /// <param name="scItemBMobleDic"></param>
        /// <param name="opDetailsByShop"></param>
        /// <param name="orderDetailList"></param>
        /// <returns>是否强制支付过0.01元</returns>
        private bool CalSCAmount(Dictionary<string, SCItemBModel> scItemBMobleDic, List<OrderPromotionDetail> opDetailsByShop, List<OrderDetail> orderDetailList, bool notCulcPointsCash = false)
        {
            bool isCompensation = false;

            #region 按比例将补差分摊到每个订单明细上

            foreach (var scItemBModel in scItemBMobleDic)
            {
                var totalSCAmountByRef = scItemBModel.Value.GetTotalSCAmount();//当前活动总补差金额

                var promotionItemList = scItemBModel.Value.PromotionItemList;
                decimal totalAmountToCal = 0;//已计算的补差分摊总额
                for (int i = 0; i < promotionItemList.Count; i++)
                {
                    var promotionItem = promotionItemList[i];
                    if (promotionItem.PromotionPrice == 0) continue;

                    #region 计算补差分配金额
                    decimal scAmount = 0;

                    if (i == promotionItemList.Count - 1)
                    {
                        //判断最后一个：总的补差金额 - 已计算的补差分摊总额
                        scAmount = totalSCAmountByRef - totalAmountToCal;
                    }
                    else
                    {
                        scAmount = Math.Floor(totalSCAmountByRef * promotionItem.PromotionPrice * 100 / scItemBModel.Value.TotalPromotionPrice) / 100;
                        totalAmountToCal += scAmount;
                    }

                    #endregion

                    promotionItem.SCID = scItemBModel.Value.SCID;
                    promotionItem.SCRate = scItemBModel.Value.SCRate;
                    promotionItem.SCAmount = scAmount;
                    promotionItem.SubSCAmount = scAmount;
                    promotionItem.BackSCAmount = 0;
                }
            }

            #endregion

            #region 存在补差时，对应商品最低优惠至0.01元
            foreach (var opDetail in opDetailsByShop)
            {
                if (opDetail.PromotionItems != null && opDetail.PromotionItems.Count > 0)
                {
                    var odDetail = orderDetailList.FirstOrDefault(x => x.PropertyValueIds == opDetail.PropertyValueIds); //订单明细

                    var totalSCAmount_OrderDetial = opDetail.PromotionItems.Sum(x => x.SCAmount); //当前订单明细总补差金额
                    //当前商户金额
                    decimal shopAmount = orderDetailList.Where(x => x.ShopID == opDetail.ShopID).Sum(x => x?.SubTotalPrice) ?? 0;
                    //如果单sku的订单明细（补差金额大于0 并且 实际支付金额等于0)， 则需要强制支付0.01元
                    if (shopAmount == 0 && totalSCAmount_OrderDetial > 0 && odDetail.SubTotalPrice == 0 && (!notCulcPointsCash || !opDetail.PromotionItems.Exists(x => x.Type == PromotionType.PointsCash && x.SubPromotionPrice > 0)))
                    {
                        isCompensation = true;//标记存在强制支付0.01元的重新计算情况
                        //优先计算积分动态抵扣优惠
                        PromotionItem tarPromotionItem = opDetail.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.PointsCash && x.SubPromotionPrice > 0);
                        if (tarPromotionItem == null || !scItemBMobleDic.ContainsKey((int)SCTypeDic[tarPromotionItem.Type] + "_" + tarPromotionItem.RefId + "_" + opDetail.PropertyValueIds))
                        {
                            //重新计算优惠
                            tarPromotionItem = opDetail.PromotionItems.Where(x => x.SCAmount > 0).OrderByDescending(x => x.PromotionPrice).FirstOrDefault();
                        }
                        tarPromotionItem.PromotionPrice -= (decimal)0.01;
                        tarPromotionItem.SubPromotionPrice -= (decimal)0.01;
                        if (tarPromotionItem.Type == PromotionType.PointsCash && tarPromotionItem.RateMoney == Convert.ToDecimal(0.01))
                        {
                            tarPromotionItem.PromotionPoints += tarPromotionItem.RatePoints;
                            tarPromotionItem.SubPromotionPoints += tarPromotionItem.RatePoints;
                            odDetail.SubTotalPoints -= tarPromotionItem.RatePoints;
                            odDetail.SubTotalPoints2 = Convert.ToDouble(odDetail.SubTotalPoints);
                        }
                        //重新计算订单明细的SubTotalPrice
                        odDetail.SubTotalPrice = odDetail.OrlSalePrice.Value * odDetail.Quantity - opDetail.PromotionItems.Sum(o => o.SubPromotionPrice);
                        odDetail.SubTotalPrice2 = (double)odDetail.SubTotalPrice - odDetail.BackPrice;

                        //总优惠金额需要扣除掉
                        var scItemBModel = scItemBMobleDic[(int)SCTypeDic[tarPromotionItem.Type] + "_" + tarPromotionItem.RefId + "_" + opDetail.PropertyValueIds];
                        scItemBModel.TotalPromotionPrice -= (decimal)0.01;
                    }
                }
            }

            #endregion

            if (isCompensation)
            {
                //递归计算，确保补差时，单商品最低优惠至0.01元
                CalSCAmount(scItemBMobleDic, opDetailsByShop, orderDetailList);
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        public List<string> GetCartSkus(long userId, List<long> shoppingCartIds)
        {
            var shoppingCarts = ShoppingCartRep.GetList(x => shoppingCartIds.Contains(x.ID) && x.UID == userId && x.Status == Status.Normal).ToList();
            return shoppingCarts.Select(t => t.PropertyValueIds).ToList();
        }

        #region 自提明细
        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderDetails"></param>
        /// <param name="shopBaseConfigs"></param>
        /// <param name="productPickUpConfigs"></param>
        private void AddOrderPickUpDetail(Order order, DeliveryCoupon deliveryCoupon, List<OrderDetail> orderDetails, List<ShopBaseConfig> shopBaseConfigs, List<ProductPickUpConfig> productPickUpConfigs, List<OrderProductSModel> productModelList, DeliveryMode deliveryInfo)
        {
            //如果拼团订单暂不生成自提明细 或是需要备货的自提订单
            if (order.DeliverType != DeliverType.StorePickup || order.OrderType == OrderType.Group || (order.DeliverType == DeliverType.StorePickup && order.IsOpenStockUp))
            {
                return;
            }
            if (order.OrderType == OrderType.TakeOut)
            {
                AddOrderPickUpDetailForRepast(order, deliveryCoupon, orderDetails, shopBaseConfigs, deliveryInfo);
                return;
            }
            var ids = productPickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(ids);
            var list = new List<OrderDetailPickUp>();
            foreach (var item in orderDetails)
            {

                ShopBaseConfig shopBaseConfig = null;
                if (item.SourceMallID > 0)
                {
                    shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.MallID == item.SourceMallID && o.ShopID == item.SourceShopID);
                }
                //else if (item.ShopID > RepositoryConfig.VirtulShopID)
                //{
                //    shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.MallID == 0 && o.ShopID == item.SourceShopID);
                //}
                else
                {
                    shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.MallID == item.MallID && o.ShopID == item.ShopID);
                }

                //无数据或者自提备货开启了 需要备货的时候再生成
                if (shopBaseConfig != null && shopBaseConfig.IsOpenStockUp)
                {
                    continue;
                }
                DateTime? TimeExp = null;
                var config = productPickUpConfigs.FirstOrDefault(o => o.ProductID == item.ProductID) ?? new ProductPickUpConfig();
                if (config.Time != 0 && config.StorePickUpConfigID != 0 && config.TimeType != PickUpTimeType.FixedInterval)
                {
                    TimeExp = config.TimeType == PickUpTimeType.Day ? DateTime.Now.AddDays(config.Time) : DateTime.Now.AddHours(config.Time);
                }
                var pickUpStartDate = config.TimeType != PickUpTimeType.FixedInterval ? DateTime.Now : config.BeginTime.Value;
                var pickUpExpire = config.TimeType != PickUpTimeType.FixedInterval ? TimeExp : config.EndTime.Value;
                TimeSpan? preStartTime = null;
                TimeSpan? preEndTime = null;
                DateTime? prePickUpDate = null;
                long storePickUpConfigID = config.StorePickUpConfigID;
                if (config.TimeType == PickUpTimeType.PreBookHour || config.TimeType == PickUpTimeType.PreBookDay)
                {
                    var productModel = productModelList.FirstOrDefault(x => x.ProductID == item.ProductID);
                    //preStartTime = TimeSpan.Parse(productModel.PickUpStartTime);
                    //preEndTime = TimeSpan.Parse(productModel.PickUpEndTime); 
                    //prePickUpDate = DateTime.Now.AddDays(productModel.PickUpDay);
                    pickUpStartDate = DateTime.Now;
                    //pickUpExpire = prePickUpDate.Value.Date + preEndTime.Value;
                    //pickUpExpire = config.TimeType == PickUpTimeType.PreBookHour ? pickUpExpire.Value.AddHours(config.Time) : pickUpExpire.Value.AddDays(config.Time);
                    storePickUpConfigID = productModel.PickUpAddrID;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == storePickUpConfigID) ?? new StorePickUpConfigBModel();
                list.Add(new OrderDetailPickUp
                {
                    ProductID = item.ProductID,
                    CreateTime = DateTime.Now,
                    Creator = item.Updator,
                    CreatorID = item.UpdatorID,
                    MallID = item.MallID,
                    OrderDetailID = item.ID,
                    OrderID = item.OrderID,
                    OverDueType = config.OverDueType,
                    PickUpStartDate = pickUpStartDate,
                    PickUpStatus = PickUpStatusEnum.UnUse,
                    PropertyValueIds = item.PropertyValueIds,
                    Quantity = item.Quantity - item.BackQuantity,
                    ShopID = item.ShopID,
                    StorePickUpConfigID = storePickUpConfigID,
                    Time = config.Time,
                    TimeType = config.TimeType,
                    UpdateTime = DateTime.Now,
                    Updator = item.Updator,
                    UpdatorID = item.UpdatorID,
                    DeliveryCouponID = deliveryCoupon.ID,
                    PickUpExpire = pickUpExpire,
                    PrePickUpDate = prePickUpDate,
                    PrePickUpStart = preStartTime,
                    PrePickUpEnd = preEndTime,
                    ProvinceID = shopPickUp.PID,
                    ProvinceName = shopPickUp.PText,
                    CityID = shopPickUp.CID,
                    CityName = shopPickUp.CText,
                    DistrictID = shopPickUp.AID,
                    DistrictName = shopPickUp.AText,
                    Address = shopPickUp.Address
                });
            }
            if (list.Count > 0)
            {
                orderDetailPickUpRep.InsertBatch(list);
                //判断是否设置了自提有效期时间
                if (list.Where(o => o.Time > 0 || o.TimeType == PickUpTimeType.FixedInterval).Count() > 0)
                {
                    //添加自提提醒任务
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.AddTask(order);

                }
            }
        }
        /// <summary>
        /// 餐饮订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <param name="shopBaseConfigs"></param>
        /// <param name="deliveryInfo"></param>
        private void AddOrderPickUpDetailForRepast(Order order, DeliveryCoupon deliveryCoupon, List<OrderDetail> orderDetails, List<ShopBaseConfig> shopBaseConfigs, DeliveryMode deliveryInfo)
        {
            if (order.OrderType != OrderType.TakeOut)
            {
                return;
            }
            var shopBaseConfig = shopBaseConfigs.FirstOrDefault();
            ShopPickUpConfig config = new ShopPickUpConfig();
            long storePickUpConfigID = 0;
            if (deliveryInfo.TransportForm == TransportFormType.JustInTime)
            {
                config = shopBaseConfig.ShopPickUpConfigs.FirstOrDefault(x => x.TimeType == PickUpTimeType.PreBookDay || x.TimeType == PickUpTimeType.PreBookHour);
                storePickUpConfigID = deliveryInfo.PickUpAddrID;
            }
            else if (deliveryInfo.TransportForm == TransportFormType.DineIn)
            {
                config = shopBaseConfig.ShopPickUpConfigs.FirstOrDefault(x => x.TimeType == PickUpTimeType.DineIn);
                storePickUpConfigID = config.PickUpConfigIDList.FirstOrDefault();
            }
            else if (deliveryInfo.TransportForm == 0)
            {
                config = shopBaseConfig.ShopPickUpConfigs.FirstOrDefault(x => x.TimeType == PickUpTimeType.PreBookHourToShop || x.TimeType == PickUpTimeType.PreBookDayToShop);
                storePickUpConfigID = config.PickUpConfigIDList.FirstOrDefault();
            }
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(new List<long>() { storePickUpConfigID });
            var list = new List<OrderDetailPickUp>();
            foreach (var item in orderDetails)
            {
                //无数据或者自提备货开启了 需要备货的时候再生成
                if (shopBaseConfig != null && shopBaseConfig.IsOpenStockUp)
                {
                    continue;
                }
                DateTime? TimeExp = null;

                if (config.Time != 0 && config.TimeType != PickUpTimeType.FixedInterval)
                {
                    TimeExp = (config.TimeType == PickUpTimeType.PreBookDay || config.TimeType == PickUpTimeType.PreBookDayToShop) ? DateTime.Now.AddDays(config.Time) : DateTime.Now.AddHours(config.Time);
                }
                var pickUpStartDate = DateTime.Now;
                var pickUpExpire = TimeExp;
                TimeSpan? preStartTime = null;
                TimeSpan? preEndTime = null;
                DateTime? prePickUpDate = null;

                preStartTime = TimeSpan.Parse(deliveryInfo.PickUpStartTime);
                preEndTime = TimeSpan.Parse(deliveryInfo.PickUpEndTime);
                prePickUpDate = DateTime.Now.AddDays(deliveryInfo.PickUpDay);
                pickUpStartDate = DateTime.Now;
                pickUpExpire = prePickUpDate.Value.Date + preEndTime.Value;
                pickUpExpire = (config.TimeType == PickUpTimeType.PreBookHour || config.TimeType == PickUpTimeType.PreBookHourToShop) ? pickUpExpire.Value.AddHours(config.Time) : pickUpExpire.Value.AddDays(config.Time);
                if (deliveryInfo.TransportForm == TransportFormType.DineIn)
                {
                    pickUpExpire = null;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == storePickUpConfigID) ?? new StorePickUpConfigBModel();
                list.Add(new OrderDetailPickUp
                {
                    ProductID = item.ProductID,
                    CreateTime = DateTime.Now,
                    Creator = item.Updator,
                    CreatorID = item.UpdatorID,
                    MallID = item.MallID,
                    OrderDetailID = item.ID,
                    OrderID = item.OrderID,
                    OverDueType = config.OverDueType,
                    PickUpStartDate = pickUpStartDate,
                    PickUpStatus = PickUpStatusEnum.UnUse,
                    PropertyValueIds = item.PropertyValueIds,
                    Quantity = item.Quantity - item.BackQuantity,
                    ShopID = item.ShopID,
                    StorePickUpConfigID = storePickUpConfigID,
                    Time = config.Time,
                    TimeType = config.TimeType,
                    UpdateTime = DateTime.Now,
                    Updator = item.Updator,
                    UpdatorID = item.UpdatorID,
                    DeliveryCouponID = deliveryCoupon.ID,
                    PickUpExpire = pickUpExpire,
                    PrePickUpDate = prePickUpDate,
                    PrePickUpStart = preStartTime,
                    PrePickUpEnd = preEndTime,
                    ProvinceID = shopPickUp.PID,
                    ProvinceName = shopPickUp.PText,
                    CityID = shopPickUp.CID,
                    CityName = shopPickUp.CText,
                    DistrictID = shopPickUp.AID,
                    DistrictName = shopPickUp.AText,
                    Address = shopPickUp.Address
                });
            }
            if (list.Count > 0)
            {
                orderDetailPickUpRep.InsertBatch(list);
                //判断是否设置了自提有效期时间
                if (list.Where(o => o.Time > 0 || o.TimeType == PickUpTimeType.FixedInterval).Count() > 0)
                {
                    //添加自提提醒任务
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.AddTask(order);

                }
            }
        }
        #endregion

        #region 电子券 - 兑换点

        /// <summary>
        /// 电子券兑换点
        /// </summary>
        private void AddCouponPickUpDetail(Order order, List<OrderDetail> orderDetails, List<ProductPickUpConfig> productPickUpConfigs)
        {
            //该方法仅用于电子券兑换点生成
            if (order.DeliverType != DeliverType.Coupon)
            {
                return;
            }
            var list = new List<OrderDetailPickUp>();
            var ids = productPickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(ids);
            foreach (var item in orderDetails)
            {
                var config = productPickUpConfigs.FirstOrDefault(o => o.ProductID == item.ProductID);
                if (config == null)
                {
                    continue;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == config.StorePickUpConfigID) ?? new StorePickUpConfigBModel();

                list.Add(new OrderDetailPickUp
                {
                    MallID = item.MallID,
                    ShopID = item.ShopID,
                    OrderID = item.OrderID,
                    OrderDetailID = item.ID,
                    ProductID = item.ProductID,
                    PropertyValueIds = item.PropertyValueIds,
                    Quantity = 0,

                    OverDueType = config.OverDueType,
                    PickUpStartDate = DateTime.Now,
                    PickUpStatus = PickUpStatusEnum.UnUse,
                    StorePickUpConfigID = config.StorePickUpConfigID,
                    Time = config.Time,
                    TimeType = config.TimeType,
                    DeliveryCouponID = 0,
                    PickUpExpire = null,

                    CreateTime = DateTime.Now,
                    Creator = item.Updator,
                    CreatorID = item.UpdatorID,
                    UpdateTime = DateTime.Now,
                    Updator = item.Updator,
                    UpdatorID = item.UpdatorID,
                    ProvinceID = shopPickUp.PID,
                    ProvinceName = shopPickUp.PText,
                    CityID = shopPickUp.CID,
                    CityName = shopPickUp.CText,
                    DistrictID = shopPickUp.AID,
                    DistrictName = shopPickUp.AText,
                    Address = shopPickUp.Address
                });

            }
            if (list.Count > 0)
            {
                orderDetailPickUpRep.InsertBatch(list);
            }
        }

        #endregion


        public void SaveOrderSnpshoot(string orderTradeNo, List<Product> products, List<CustomActivity> customActivity = null, List<CustomConfig> customConfigs = null, DepositConfig depositConfig = null)
        {
            string jsonStr = JsonConvert.SerializeObject(products);
            string customActivityStr = customActivity == null ? "" : JsonConvert.SerializeObject(customActivity);
            string customConfigsStr = customConfigs == null ? "" : JsonConvert.SerializeObject(customConfigs);
            string depositConfigStr = depositConfig == null ? "" : JsonConvert.SerializeObject(depositConfig);
            snapshootRep.Insert(new OrderProductSnapshoot
            {
                OrderTradeNo = orderTradeNo,
                ProductJsonStr = jsonStr,
                CustomActivity = customActivityStr,
                CustomCofigs = customConfigsStr,
                DepositConfig = depositConfigStr
            });
        }

        #region 重新计算订单价格
        /// <summary>
        /// 积分抵扣需要重新计算订单价格
        /// </summary>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailist"></param>
        public void GetOrderRecount(Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailist)
        {
            if (orderDetailist == null || orderDetailist.Count <= 0)
            {
                return;
            }
            foreach (var item in orderDictForShopAndTransportFormType)
            {
                Order order = item.Value;
                var orderDetailList = orderDetailist.Where(o => o.OrderNo == order.OrderNo).ToList();


                decimal orderAmount = 0;
                decimal OrderPoints = 0;
                orderDetailList.ForEach(x =>
                {
                    orderAmount += x.SubTotalPrice;
                    OrderPoints += x.SubTotalPoints;
                });
                order.TotalPrice = orderAmount;
                order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                order.TotalPoints = OrderPoints;
                order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
            }
        }
        #endregion


        /// <summary>
        /// 计算所有商品使用优惠券
        /// </summary>
        /// <param name="discountCoupons"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        /// <returns></returns>
        public Dictionary<string, List<PromotionItem>> CalculateProductCouponDiscount(List<DiscountCoupon> discountCoupons, List<OrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, List<SeckillPricesSModel> seckillPrices, List<MoneyOffDetailBModel> moneyOffDeatils)
        {
            seckillPrices = seckillPrices ?? new List<SeckillPricesSModel>();
            //去除秒杀商品
            var seckillSkuIds = seckillPrices.Select(x => x.PropertyValueIds).Distinct().ToList();
            orderDetailList = orderDetailList.Where(x => x.SubTotalPrice > 0 && !seckillSkuIds.Contains(x.PropertyValueIds)).ToList();
            Dictionary<string, List<PromotionItem>> dictPromotion = new Dictionary<string, List<PromotionItem>>();
            //优先使用商户券 再优先使用折扣券
            var itemList = new List<PromotionDetailBModel>();
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.ShopVerification && x.CouponType == (long)CouponType.DiscountCoupon));
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.ShopVerification && x.CouponType == (long)CouponType.Vouchers));
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.MallVerification && x.CouponType == (long)CouponType.DiscountCoupon));
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.MallVerification && x.CouponType == (long)CouponType.Vouchers));
            CalculatePromotion(discountCoupons, orderDetailList, itemList, dictPromotion, moneyOffDeatils);
            return dictPromotion;
        }

        /// <summary>
        /// 计算每个商品的使用优惠券的优惠金额
        /// </summary>
        /// <param name="discountCoupons"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        /// <param name="dictPromotion"></param>
        [Obsolete("老的计算逻辑，废弃")]
        private void CalculateProductCoupon(List<DiscountCoupon> discountCoupons, List<OrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion)
        {
            foreach (var item in productDiscountList)
            {
                List<string> skuList = new List<string>();
                List<long> shopIds = new List<long>();
                if (item.SkuIdList == null || item.SkuIdList.Count == 0)
                {
                    continue;
                }
                item.SkuIdList.ForEach(x =>
                {
                    OrderDetail orderDetail = orderDetailList.FirstOrDefault(t => t.PropertyValueIds == x);
                    if (dictPromotion.ContainsKey(x))
                    {
                        if (orderDetail.SubTotalPrice > dictPromotion[x].Sum(s => s.PromotionPrice))
                        {
                            shopIds.Add(orderDetail.ShopID);
                            skuList.Add(x);
                        }
                    }
                    else
                    {
                        skuList.Add(x);
                        shopIds.Add(orderDetail.ShopID);
                    }
                });

                int index = 0;
                decimal amount = 0;
                decimal productAmount = orderDetailList.Where(o => skuList.Contains(o.PropertyValueIds)).Sum(s => s.SubTotalPrice);

                skuList.ForEach(t =>
                {
                    OrderDetail orderDetail = orderDetailList.FirstOrDefault(o => o.PropertyValueIds == t);
                    decimal price = 0;
                    if (index + 1 == skuList.Count)
                    {
                        price = item.DiscountPrice - amount;
                    }
                    else
                    {

                        price = Math.Ceiling(orderDetail.SubTotalPrice * item.DiscountPrice * 100 / productAmount) / 100;
                    }
                    amount += price;

                    index++;

                    if (dictPromotion.ContainsKey(t))
                    {
                        dictPromotion[t].Add(new PromotionItem
                        {
                            CouponID = item.CouponID,
                            CouponCode = item.CouponCode,
                            PromotionPrice = price,
                            SubPromotionPrice = price,
                            VCode = item.VCode,
                            Type = GetPromotionType(item.CouponType),
                            ShopIds = shopIds,
                            RefId = discountCoupons.FirstOrDefault(o => o.CouponCode == item.CouponCode).ID
                        });
                    }
                    else
                    {
                        dictPromotion.Add(t, new List<PromotionItem> {
                        new PromotionItem{
                            CouponID = item.CouponID,
                            CouponCode = item.CouponCode,
                            PromotionPrice = price,
                            SubPromotionPrice=price,
                            VCode = item.VCode,
                            Type = GetPromotionType(item.CouponType),
                            ShopIds = shopIds,
                            //JsonStr  记一下券使用的规则
                            RefId = discountCoupons.FirstOrDefault(o => o.CouponCode == item.CouponCode).ID
                        }
                        });
                    }
                });

            }
        }

        /// <summary>
        /// 获取退款单明细
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="returnOrderDetailID"></param>
        /// <returns></returns>
        public OrderDetail GetReturnOrderDetail(long orderId, long returnOrderDetailID)
        {
            OrderDetail orderDetail = new OrderDetail();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetail = work.OrderDetailRep.Get(x => x.OrderID == orderId && x.ID == returnOrderDetailID && x.OrderMode == OrderMode.ReplenishOrder);
            }
            return orderDetail;
        }

        /// <summary>
        /// 添加订单未支付 自动取消任务
        /// </summary>
        /// <param name="order"></param>
        public void AddUnPayOrderCancelTask(List<Order> orders, int pay_ExpireMintues = 15)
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
        /// 订单取消后需要删除任务
        /// </summary>
        /// <param name="orderIds"></param>
        public void DelUnPayOrderCancelTask(List<long> orderIds)
        {
            if (orderIds == null || orderIds.Count == 0)
            {
                return;
            }
            unPayOrderCancelTaskRep.DeleteMany(x => orderIds.Contains(x.OrderId));
        }

        /// <summary>
        /// 按照商户下的所有商品的顺序，依次获取的优惠金额 并过滤不需要抵扣的优惠券
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        public void CalculatePromotion(List<DiscountCoupon> discountCoupons, List<OrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion, List<MoneyOffDetailBModel> moneyOffDeatils)
        {
            //计算逻辑：先按照商户分组 按照占比去分配每个商户的优惠金额 

            Dictionary<long, List<Tuple<long, decimal>>> shopPromotion = new Dictionary<long, List<Tuple<long, decimal>>>();

            Dictionary<long, decimal> dicShopForPrice = (from a in orderDetailList
                                                         group a by a.ShopID into gp
                                                         select new Tuple<long, decimal>(gp.Key, gp.Sum(x => x.SubTotalPrice))
                                     ).ToDictionary(x => x.Item1, x => x.Item2);
            //1、计算每张券的优惠金额
            //CalculateCouponPrice(orderDetailList, productDiscountList);

            //2、按照商品级 分配优惠金额 
            CalculateProductDiscount(discountCoupons, orderDetailList, productDiscountList, dictPromotion, moneyOffDeatils);

            //3、优惠金额抹平以及向前补额
            CalculateError(orderDetailList, productDiscountList, dictPromotion);

        }

        /// <summary>
        /// 抹平超过的优惠部分 按照优惠的占比计算
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        /// <param name="dictPromotion"></param>
        private void CalculateError(List<OrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion)
        {
            foreach (var item in dictPromotion)
            {
                var orderDetail = orderDetailList.FirstOrDefault(x => x.PropertyValueIds + x.OrderDetailNbr == item.Key);
                var promotionItems = item.Value;
                decimal totalPrmotion = promotionItems.Sum(x => x.PromotionPrice);
                if (totalPrmotion <= orderDetail.SubTotalPrice) continue;

                decimal remindPromotion = totalPrmotion;
                int count = promotionItems.Count;
                for (int i = 0; i < count; i++)
                {
                    var pItem = promotionItems[i];
                    if (i == count - 1)
                    {
                        decimal _discount = remindPromotion;
                        decimal balance = _discount - pItem.PromotionPrice;
                        pItem.PromotionPrice = _discount;
                        if (balance > 0)
                        {
                            pItem.PromotionPrice = pItem.SubPromotionPrice;
                            for (int j = 0; j < i; j++)
                            {
                                var _pItem = promotionItems[i];
                                if (_pItem.PromotionPrice < _pItem.SubPromotionPrice)
                                {
                                    decimal minPrince = Math.Min(balance, _pItem.SubPromotionPrice - _pItem.PromotionPrice);
                                    _pItem.PromotionPrice += minPrince;
                                    balance -= minPrince;
                                    if (balance == 0)
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        decimal _discount = Math.Floor(orderDetail.SubTotalPrice * 100 * pItem.PromotionPrice / totalPrmotion) / 100;
                        pItem.PromotionPrice = _discount;
                        remindPromotion -= _discount;
                    }
                }

                promotionItems.ForEach(t =>
                {
                    t.SubPromotionPrice = t.PromotionPrice;
                });
            }

        }

        /// <summary>
        /// 计算每张券的优惠金额（主要是折扣卡券 按照商户级总金额计算）以及每张券实际试用的商户
        /// </summary>
        /// <param name="dicShopForPrice"></param>
        /// <param name="productDiscountList"></param>
        private void CalculateCouponPrice(List<OrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList)
        {

            Dictionary<long, decimal> dicShopForPrice = (from a in orderDetailList
                                                         group a by a.ShopID into gp
                                                         select new Tuple<long, decimal>(gp.Key, gp.Sum(x => x.SubTotalPrice))
                                     ).ToDictionary(x => x.Item1, x => x.Item2);
            var allShopIds = dicShopForPrice.Select(x => x.Key).ToList();
            foreach (var discount in productDiscountList)
            {
                var shopIds = new List<long>();
                //如果是商场核销则所有商户都可以使用
                if (discount.VerificationType == CouponVerificationType.MallVerification)
                {
                    discount.ShopIds = allShopIds;
                }
                shopIds = allShopIds.Intersect(discount.ShopIds).ToList();
                discount.ShopIds = shopIds;

                //获取符合该优惠券的所有商户商品价格总和
                decimal totalShopPromotion = dicShopForPrice.Where(x => shopIds.Contains(x.Key)).Sum(x => x.Value);
                if (discount.SkuIdList?.Count > 0)
                {
                    totalShopPromotion = orderDetailList.Where(x => discount.SkuIdList.Contains(x.PropertyValueIds)).Sum(x => x.SubTotalPrice);
                }
                //如果是折扣券 需要计算一下总的优惠金额
                if (discount.CouponType == (int)CouponType.DiscountCoupon)
                {
                    //discount.DiscountPrice = (decimal)Math.Round(totalShopPromotion * discount.Discount, 2);
                    discount.DiscountPrice = discount.DiscountPrice;
                }
            }
        }

        /// <summary>
        /// 计算每个商品的分的到优惠金额
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        /// <param name="dictPromotion">key为PropertyValueIds</param>
        private void CalculateProductDiscount(List<DiscountCoupon> discountCoupons, List<OrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion, List<MoneyOffDetailBModel> moneyOffDeatils)
        {
            Dictionary<string, decimal> moneyDict = CalculateSkuPromotion(orderDetailList, moneyOffDeatils);
            foreach (var item in productDiscountList)
            {
                var _orderDetailList = orderDetailList.Where(x => item.ShopIds.Contains(x.ShopID)).ToList();
                if (item.SkuIdList.Count > 0)
                {
                    _orderDetailList = orderDetailList.Where(x => item.SkuIdList.Contains(x.PropertyValueIds)).ToList();
                }
                if (_orderDetailList.Count == 0) continue;

                //计算每个sku 每张券的优惠金额
                CalculateProductPromotionItem(discountCoupons, item, _orderDetailList, productDiscountList, dictPromotion, moneyDict);
            }
        }

        /// <summary>
        /// 判断当前券是否与别的券共同优惠于一个商户
        /// </summary>
        /// <param name="coupon"></param>
        /// <param name="productDiscountList"></param>
        /// <returns></returns>
        public bool CheckCouponUseTogether(PromotionDetailBModel coupon, List<PromotionDetailBModel> productDiscountList)
        {
            if (productDiscountList.Count == 1)
            {
                return false;
            }
            foreach (var item in productDiscountList)
            {
                if (item.CouponID == coupon.CouponID) continue;
                var shopIds = coupon.ShopIds.Intersect(item.ShopIds).ToList();
                if (shopIds.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取商品的优惠明细
        /// </summary>
        /// <param name="discountCoupons"></param>
        /// <param name="item"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="isTogether"></param>
        /// <returns></returns>
        private void CalculateProductPromotionItem(List<DiscountCoupon> discountCoupons, PromotionDetailBModel item, List<OrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion, Dictionary<string, decimal> moneyOffDict)
        {
            var _discountCoupon = discountCoupons.FirstOrDefault(o => (o.CouponCode == item.CouponCode && o.CouponCategory == CouponCategoryEnum.Mall)
                     || (o.CouponCode == item.GroupCouponCode && o.CouponCategory == CouponCategoryEnum.Group));

            var keyList = orderDetailList.Select(x => x.PropertyValueIds + x.OrderDetailNbr).ToList();
            var moneyOffPromotion = moneyOffDict.Where(x => keyList.Contains(x.Key)).Sum(x => x.Value);
            decimal amount = orderDetailList.Sum(x => x.SubTotalPrice) - moneyOffPromotion;
            decimal promotion = 0;


            foreach (var orderDetail in orderDetailList)
            {
                string key = orderDetail.PropertyValueIds + orderDetail.OrderDetailNbr;
                if (!dictPromotion.ContainsKey(key))
                {
                    dictPromotion.Add(key, new List<PromotionItem>());
                }
                decimal skuDiscountPrice = 0;
                decimal totalPrice = orderDetail.SubTotalPrice;
                if (moneyOffDict.ContainsKey(key))
                {
                    totalPrice -= moneyOffDict[key];
                }
                int index = orderDetailList.IndexOf(orderDetail);
                if (index == orderDetailList.Count - 1)
                {
                    skuDiscountPrice = item.DiscountPrice - promotion;
                    if (skuDiscountPrice > totalPrice)
                    {
                        bool isTogether = CheckCouponUseTogether(item, productDiscountList);
                        if (!isTogether)
                        {
                            decimal remindPrice = skuDiscountPrice - totalPrice;
                            for (int i = 0; i < index; i++)
                            {
                                if (remindPrice == 0) break;
                                var detail = orderDetailList[i];
                                string _key = detail.PropertyValueIds + orderDetail.OrderDetailNbr;
                                if (!dictPromotion.ContainsKey(_key))
                                {
                                    continue;
                                }
                                decimal _totalPrice = detail.SubTotalPrice;
                                if (moneyOffDict.ContainsKey(_key))
                                {
                                    _totalPrice -= moneyOffDict[_key];
                                }
                                var _promotionItem = dictPromotion[_key].FirstOrDefault();

                                if (_promotionItem.PromotionPrice < _totalPrice)
                                {
                                    decimal minPrice = Math.Min(remindPrice, _totalPrice - _promotionItem.PromotionPrice);
                                    _promotionItem.PromotionPrice += minPrice;
                                    _promotionItem.SubPromotionPrice += minPrice;
                                    remindPrice -= minPrice;
                                }
                            }
                            skuDiscountPrice = totalPrice;
                        }
                    }
                }
                else
                {
                    skuDiscountPrice = Math.Floor(item.DiscountPrice * totalPrice * 100 / amount) / 100;
                    promotion += skuDiscountPrice;
                }

                var promotionItem = new PromotionItem
                {
                    CouponID = item.CouponID,
                    CouponCode = item.CouponCode,
                    PromotionPrice = skuDiscountPrice,
                    SubPromotionPrice = skuDiscountPrice,
                    VCode = item.VCode,
                    Type = GetPromotionType(item.CouponType),
                    ShopIds = item.ShopIds,
                    RefId = _discountCoupon.ID,
                    GroupCouponCode = item.GroupCouponCode,
                };

                dictPromotion[key].Add(promotionItem);
            }


        }

        /// <summary>
        ///叠加优惠时计算满减优惠
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="moneyOffDeatils"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Dictionary<string, decimal> CalculateSkuPromotion(List<OrderDetail> orderDetailList, List<MoneyOffDetailBModel> moneyOffDeatils)
        {
            var dict = new Dictionary<string, decimal>();
            if (moneyOffDeatils == null || moneyOffDeatils.Count == 0)
            {
                return dict;
            }
            foreach (var moenyOffItem in moneyOffDeatils)
            {
                var skuList = orderDetailList.Where(x => moenyOffItem.PropertyValueIdList.Contains(x.PropertyValueIds)).ToList();
                decimal total = skuList.Sum(x => x.SubTotalPrice);
                var _amount = moenyOffItem.DiscountPrice;
                var amount = moenyOffItem.DiscountPrice;
                int count = skuList.Count;
                int index = 1;
                foreach (var item in skuList)
                {
                    string key = item.PropertyValueIds + item.OrderDetailNbr;
                    if (!dict.ContainsKey(key))
                    {
                        dict.Add(key, 0);
                    }
                    if (index == count)
                    {
                        if (item.SubTotalPrice < _amount) { dict[key] += item.SubTotalPrice; }
                        else { dict[key] += _amount; }
                        break;
                    }
                    decimal discount = Math.Floor(item.SubTotalPrice * amount * 100 / total) / 100;
                    if (item.SubTotalPrice < discount) { discount = item.SubTotalPrice; }
                    dict[key] += discount;
                    _amount -= discount;
                    index++;
                }
            }
            return dict;
        }

        /// <summary>
        /// 计算OrderPromotionDetail
        /// </summary>
        /// <param name="discountCoupons"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="dictPromotion"></param>
        /// <param name="dicShopForDicount"></param>
        public void CalculateProductPromotion(List<DiscountCoupon> discountCoupons, List<PromotionDetailBModel> productDiscountList, List<OrderDetail> orderDetailList, Dictionary<long, List<Tuple<long, decimal>>> dicShopForDicount, Dictionary<string, List<PromotionItem>> dictPromotion)
        {
            //记录优惠券实际抵扣总金额
            var allConponDiscont = new Dictionary<long, decimal>();
            //记录优惠券与商品对应关系
            var allConponTuple = new List<Tuple<long, string>>();
            foreach (var item in dicShopForDicount)
            {
                var orderDetail_Sku = orderDetailList.Where(t => t.ShopID == item.Key).ToList();
                decimal productTotalPrice = orderDetail_Sku.Sum(x => x.SubTotalPrice);
                foreach (var coupon in item.Value)
                {
                    if (!allConponDiscont.ContainsKey(coupon.Item1))
                    {
                        allConponDiscont.Add(coupon.Item1, coupon.Item2);
                    }
                    else
                    {
                        allConponDiscont[coupon.Item1] += coupon.Item2;
                    }
                    decimal coupDiscount = coupon.Item2;
                    decimal remindDiscount = coupDiscount;
                    var _coupon = productDiscountList.FirstOrDefault(x => x.CouponID == coupon.Item1);
                    foreach (var orderDetail in orderDetail_Sku)
                    {
                        if (!dictPromotion.ContainsKey(orderDetail.PropertyValueIds))
                        {
                            dictPromotion.Add(orderDetail.PropertyValueIds, new List<PromotionItem>());
                        }
                        //按照商品价格占比，向下取整保留两位小数
                        var skuDiscountPrice = Math.Floor((orderDetail.SubTotalPrice / productTotalPrice) * coupDiscount * 100) / 100;
                        //最后一个商品取剩余优惠金额
                        if (orderDetail_Sku.IndexOf(orderDetail) == orderDetail_Sku.Count - 1)
                        {
                            skuDiscountPrice = remindDiscount;
                        }
                        remindDiscount -= skuDiscountPrice;
                        var _discountCoupon = discountCoupons.FirstOrDefault(o => (o.CouponCode == _coupon.CouponCode && o.CouponCategory == CouponCategoryEnum.Mall)
                        || (o.CouponCode == _coupon.GroupCouponCode && o.CouponCategory == CouponCategoryEnum.Group));
                        var promotionItem = new PromotionItem
                        {
                            CouponID = _coupon.CouponID,
                            CouponCode = _coupon.CouponCode,
                            PromotionPrice = skuDiscountPrice,
                            SubPromotionPrice = skuDiscountPrice,
                            VCode = _coupon.VCode,
                            Type = GetPromotionType(_coupon.CouponType),
                            ShopIds = _coupon.ShopIds,
                            RefId = _discountCoupon.ID,
                            GroupCouponCode = _coupon.GroupCouponCode
                        };
                        dictPromotion[orderDetail.PropertyValueIds].Add(promotionItem);
                        allConponTuple.Add(new Tuple<long, string>(_coupon.CouponID, orderDetail.PropertyValueIds));
                    }
                }
            }
            //商品优惠金额 误差调整 计算的误差0.01问题
            CalculatePromotionError(orderDetailList, dictPromotion, allConponDiscont, allConponTuple);
        }

        /// <summary>
        /// 优惠误差计算
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="dictPromotion"></param>
        /// <param name="allConponDiscont"></param>
        /// <param name="allConponTuple"></param>
        public void CalculatePromotionError(List<OrderDetail> orderDetailList, Dictionary<string, List<PromotionItem>> dictPromotion, Dictionary<long, decimal> allConponDiscont, List<Tuple<long, string>> allConponTuple)
        {

            //示例：
            //商品A 1元 商品B 1.01元； 券a(1元代金券)，券b(1元代金券)
            //按照商户顺序扣减 券a—1元，券b—1元
            //再按照商品占比计算每张券的优惠金额
            //商品A 券a—0.49  券b—0.49
            //商品B 券a—0.51  券b—0.51
            //此时商品B的优惠金额大于商品金额 需要把多余的优惠金额转移到商品A上（同张券转移）

            //记录商品优惠金额大于商品金额的商品以及多余的优惠金额
            var productDiscountOver = new Dictionary<string, decimal>();
            //查找优惠金额大于商品金额
            foreach (var item in orderDetailList)
            {
                if (!dictPromotion.ContainsKey(item.PropertyValueIds))
                {
                    continue;
                }
                var skuPromotionItems = dictPromotion[item.PropertyValueIds];
                var dicountPrice = skuPromotionItems.Sum(x => x.PromotionPrice);
                if (dicountPrice > item.SubTotalPrice)
                {
                    productDiscountOver.Add(item.PropertyValueIds, dicountPrice - item.SubTotalPrice);
                }
            }
            if (productDiscountOver.Count == 0)
            {
                return;
            }
            //1、找到优惠金额大于商品金额的商品
            foreach (var item in productDiscountOver)
            {
                var remindPrice = item.Value;
                var promotionItems = dictPromotion[item.Key];
                //2、遍历该商品的所有券,把多余的金额转移
                foreach (var pItem in promotionItems)
                {
                    if (remindPrice == 0)
                    {
                        break;
                    }
                    //2.1 查找使用该券的其他商品（必须多个商品共用同一张券）
                    var productSkus = allConponTuple.Where(x => x.Item1 == pItem.CouponID && x.Item2 != item.Key).ToList();
                    //2.2 获取其他商品的优惠券 并且需要满足两个条件
                    //(1)商品总优惠金额不能超过商品金额
                    //(2)券总金额不能超出
                    foreach (var sku in productSkus)
                    {
                        if (remindPrice == 0)
                        {
                            break;
                        }
                        //sku的优惠明细
                        var _promotionItems = dictPromotion[sku.Item2];
                        //sku总优惠金额
                        var _pTotalPromotion = _promotionItems.Sum(x => x.PromotionPrice);
                        //sku总金额
                        var _pTotalPrice = orderDetailList.Where(x => x.PropertyValueIds == sku.Item2).Sum(x => x.SubTotalPrice);

                        if (_pTotalPromotion >= _pTotalPrice)
                        {
                            continue;
                        }
                        // 查找同张券的优惠明细
                        var it = _promotionItems.FirstOrDefault(x => x.CouponID == pItem.CouponID);
                        if (it == null)
                        {
                            continue;
                        }
                        if (remindPrice == 0)
                        {
                            break;
                        }
                        //2.3 计算可以添加的最大优惠金额
                        //商品还有优惠金额与券还可以优惠金额 取最小值
                        decimal _remindPrice = Math.Min(_pTotalPrice - _pTotalPromotion, remindPrice);
                        if (_remindPrice == 0)
                        {
                            continue;
                        }
                        //2.4 商品总优惠金额不能超过商品金额（同一张券，优惠金额在不同商品间转移，券总金额不变）
                        if (_pTotalPromotion + _remindPrice > _pTotalPrice)
                        {
                            continue;
                        }
                        //2.5 添加优惠金额
                        it.PromotionPrice += _remindPrice;
                        it.SubPromotionPrice += _remindPrice;

                        //2.6 减少优惠金额
                        var reducePromotionItem = promotionItems.FirstOrDefault(x => x.CouponID == pItem.CouponID);
                        reducePromotionItem.PromotionPrice -= _remindPrice;
                        reducePromotionItem.SubPromotionPrice -= _remindPrice;

                        remindPrice -= _remindPrice;
                    }
                }
            }
        }


        /// <summary>
        /// 保存订单拓展信息--保存发票
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="invoice"></param>
        public OrderTradeInvoice SaveOrderExpand(OrderTrade orderTrade, OrderSubmitSModel orderSubmitSModel, List<Order> orders, ShoppingMall.Entity.MallConfig mallconfig, List<ProductExpand> productExpands, List<ShopBaseConfig> shopBaseConfigs, List<OrderDetail> orderDetailList)
        {
            long userInvoiceId = orderSubmitSModel.UserInvoiceId;
            //先生成拓展信息
            List<OrderExpand> orderExpands = SaveOrderExpand(orders);
            SaveRecharge(orders, orderExpands, orderSubmitSModel.RechargeList, productExpands, orderSubmitSModel.RechargeMobile);
            if (userInvoiceId == 0) return new OrderTradeInvoice();
            var invoice = userInvoiceRep.Get(x => x.UID == orderTrade.UID && x.MallID == orderTrade.MallID);
            if (invoice == null) return new OrderTradeInvoice();
            var m = UserInfoBusiness.GetInstance.GetByUidAndId(orderTrade.UID, invoice.AddrId);
            var InvoiceList = new List<OrderTradeInvoice>();
            foreach (var order in orders)
            {
                long shopId = order.SourceShopID > 0 ? order.SourceShopID : order.ShopID;
                var shopConfig = shopBaseConfigs.FirstOrDefault(x => x.ShopID == shopId) ?? new ShopBaseConfig();
                if (shopConfig == null && order.ShopID == RepositoryConfig.VirtulShopID)
                {
                    shopConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(0, RepositoryConfig.VirtulShopID) ?? new ShopBaseConfig();
                }
                if (!shopConfig.SupportInvoice || order.ProductSource3TP == ProductSource3TP.XKCUN)
                {
                    continue;
                }
                if (order.DeliverType == DeliverType.Coupon && !shopConfig.SupportCouponInvoice)
                {
                    continue;
                }
                SaveInvoice(orderTrade, invoice, m, InvoiceList, order);
                var orderExpand = orderExpands.FirstOrDefault(x => x.OrderID == order.ID);
                orderExpandRep.UpdateInvoice(order.MallID, order.ShopID, order.ID, InvoiceStatusEnum.Apply, orderExpand);
                OrderInvoiceDetailBusiness.GetInstance.SaveOrderInvoice(order, orderExpand, mallconfig, productExpands, shopBaseConfigs.FirstOrDefault(x => x.ShopID == order.ShopID), orderDetailList.Where(x => x.OrderID == order.ID).ToList());
            }

            return InvoiceList.FirstOrDefault() ?? new OrderTradeInvoice();
        }

        private void SaveInvoice(OrderTrade orderTrade, UserInvoice invoice, UserAddress? m, List<OrderTradeInvoice> InvoiceList, Order order)
        {
            var entity = new OrderTradeInvoice();
            entity.MallID = orderTrade.MallID;
            entity.OrderTradeID = orderTrade.ID;
            entity.Title = invoice.Title;
            entity.TaxNO = invoice.TaxNO;
            entity.Email = invoice.Email;
            entity.TitleType = invoice.TitleType;
            entity.InvoiceType = invoice.InvoiceType;
            entity.CompanyAddress = invoice.CompanyAddress;
            entity.CompanyBank = invoice.CompanyBank;
            entity.CompanyMobile = invoice.CompanyMobile;
            entity.BackAccount = invoice.BackAccount;
            entity.AddrID = invoice.AddrId;
            entity.UpdateTime = DateTime.Now;
            entity.Updator = orderTrade.Updator;
            entity.UpdatorID = orderTrade.UpdatorID;
            entity.OrderID = order.ID;
            if (invoice.AddrId > 0 && m != null)
            {
                entity.ProvinceID = m.ProvinceID;
                entity.Province = m.Province;
                entity.CityID = m.CityID;
                entity.City = m.City;
                entity.DistrictID = m.DistrictID;
                entity.District = m.District;
                entity.TownID = m.TownID;
                entity.Town = m.Town;
                entity.Address = m.Address;
                entity.Receiver = m.UserName;
                entity.ReceiverTel = m.Mobile;
            }
            entity.OrderID = order.ID;
            invoiceRep.Insert(entity);
            InvoiceList.Add(entity);
        }

        /// <summary>
        /// 保存订单拓展信息
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        private List<OrderExpand> SaveOrderExpand(List<Order> orders)
        {
            var orderIds = orders.Select(x => x.ID).ToList();
            var orderExpands = orderExpandRep.GetList(x => orderIds.Contains(x.OrderID), readPreference: ReadPreference.PrimaryPreferred);
            if (orderExpands.Count > 0) { return orderExpands; }
            var shopIds = orders.Where(x => x.ShopID != RepositoryConfig.VirtulShopID).Select(x => x.ShopID).Distinct().ToList();
            var shopShowConfigs = ShopShowConfigRep.GetList(x => shopIds.Contains(x.ShopID));
            foreach (var order in orders)
            {
                var shopShowConfig = shopShowConfigs.FirstOrDefault(x => x.ShopID == order.ShopID) ?? new ShopShowConfig();
                var orderExpand = new OrderExpand();
                orderExpand.OrderID = order.ID;
                orderExpand.IsMallShop = shopShowConfig.IsMallShop;
                orderExpand.MallID = order.MallID;
                orderExpand.ShopID = order.ShopID;
                orderExpands.Add(orderExpand);
            }
            orderExpandRep.InsertBatch(orderExpands);
            return orderExpands;
        }

        /// <summary>
        ///  保存充值信息
        /// </summary>
        /// <param name="orderExpands"></param>
        /// <param name="recharge"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private void SaveRecharge(List<Order> orders, List<OrderExpand> orderExpands, List<RechargeItem> rechargeList, List<ProductExpand> productExpands, string rechargeMobile)
        {
            var productRecharge = new ProductRecharge();
            var orderIDs = orderExpands.Select(x => x.OrderID).ToList();
            if (orders.All(x => x.ProductSource3TP == ProductSource3TP.ChengQuan || x.ProductSource3TP == ProductSource3TP.JDJingXuan))
            {
                productRecharge.RechargeNumger = rechargeMobile;
                orderExpandRep.UpdateMany(x => orderIDs.Contains(x.OrderID), x => x.Set(t => t.Recharge, productRecharge));
            }
            if (orders.All(x => x.ProductSource3TP != ProductSource3TP.Fulu))
            {
                return;
            }
            rechargeList = rechargeList ?? new List<RechargeItem>();
            productRecharge.RechargeList = ModelConverter.ConvertObject<List<RechargeItem>, List<ProductRechargeItem>>(rechargeList);
            productRecharge.OrderType = productExpands.FirstOrDefault()?.ThirdProductType == "卡密" ? 1 : 2;
            orderExpandRep.UpdateMany(x => orderIDs.Contains(x.OrderID), x => x.Set(t => t.Recharge, productRecharge));
        }

        /// <summary>
        /// 获取订单发票信息
        /// </summary>
        /// <param name="orderTradeIds"></param>
        /// <returns></returns>
        public List<OrderTradeInvoice> GetInvoices(List<long> orderTradeIds, List<long> orderIdList)
        {

            return invoiceRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID) || orderIdList.Contains(x.OrderID));
        }


        /// <summary>
        /// 获取享库存订单券码
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetXKCUNOrderVercodeDto>>> GetXKCUNOrderVercode(GetXKCUNOrderVercodeRequest request)
        {
            var result = new ResponseModel<List<GetXKCUNOrderVercodeDto>>();
            //不能走购物车 仅会有一条数据
            var orderSkuMap = orderSkuMappingRep.Get(x => x.OrderID == request.OrderId && x.ProductSource3TP == ProductSource3TP.XKCUN);
            if (orderSkuMap == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "没找到第三方订单号";
                return result;
            }
            string photo = "";
            string orderNo = "";
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.ID == request.OrderId && x.MallID == request.MallId);
                if (order == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "参数有误";
                    return result;
                }
                List<long> productIds = work.OrderDetailRep.GetList(x => x.OrderID == request.OrderId && x.OrderMode == OrderMode.Order).Select(x => x.ProductID).Distinct().ToList();
                //获取商品封面图片
                var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
                photo = photoList.FirstOrDefault(x => x.IsDefault).Url;
                orderNo = order.OrderNo;
            }
            var res = await GetOrderCodeService.GetInstance.Execute(new ThirdParty.Service.Impl.XKCUN.Request.GetOrderCodeRequest
            {
                order_no = orderSkuMap.ThirdPartyOrderNo
            }, request.MallId, orderNo);

            if (res.code != 1)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "查询券码出错";
                return result;
            }
            result.Data = new List<GetXKCUNOrderVercodeDto>();

            foreach (var item in res.data)
            {
                result.Data.Add(new GetXKCUNOrderVercodeDto
                {
                    Code = item.code,
                    CodeUrl = item.code_url,
                    Status = item.check_status,
                    StartTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(item.start_time)).ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(item.end_time)).ToString("yyyy-MM-dd HH:mm:ss"),
                    Photo = photo
                });
            }

            return result;
        }


        /// <summary>
        /// 获取订单拓展信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public OrderExpand GetOrderExpand(long orderID)
        {
            return orderExpandRep.GetOrderExpand(orderID);
        }

        /// <summary>
        /// 获取订单拓展信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public OrderExpand GetByOrderID(long orderID)
        {
            return orderExpandRep.GetByOrderID(orderID);
        }

        /// <summary>
        /// 获取订单拓展信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public List<OrderExpand> GetOrderExpandList(List<long> orderIDList)
        {
            return orderExpandRep.GetList(x => orderIDList.Contains(x.OrderID));
        }


        /// <summary>
        /// 开发票
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="entity"></param>
        public Result SaveOrderInvoice(long orderId, UserInvoice invoice, UserAddress m)
        {
            var result = new Result();
            bool lockedForce = OrderRep_Redis.LockeTake(orderId, "INVOICE_" + invoice.UID, 10);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "正在处理中，请勿重复操作";
                return result;
            }
            Order order = null;
            List<OrderDetail> orderDetails = new List<OrderDetail>();

            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == orderId);
                orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == orderId).ToList();
            }
            if (order == null)
            {
                result.Message = "订单信息有误";
                result.Code = CodeEnum.Error;
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            //卓悦汇小程序钱包支付 不支持开票
            if (order.PayType == PayType.Injoyminwallet || order.PayType == PayType.XinHeValueCard)
            {
                result.Message = "该订单不支持开票";
                result.Code = CodeEnum.Error;
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            result = CheckOrderTimeForRMIS(order);
            if (result.Code != CodeEnum.Success)
            {
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            long mallID = 0;
            long shopID = RepositoryConfig.VirtulShopID;
            if (order.ShopID != RepositoryConfig.VirtulShopID)
            {
                mallID = order.MallID;
                shopID = order.ShopID;
            }
            if (order.SourceMallID > 0)
            {
                mallID = order.SourceMallID;
                shopID = order.SourceShopID;
            }
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mallID, shopID) ?? new ShopBaseConfig();
            if (!shopBaseConfig.SupportInvoice)
            {
                result.Message = "不支持开票";
                result.Code = CodeEnum.Error;
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            if (order.ProductSource3TP == ProductSource3TP.XKCUN)
            {
                result.Message = "虚拟商品不支持开票";
                result.Code = CodeEnum.Error;
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            if (order.DeliverType == DeliverType.Coupon && !shopBaseConfig.SupportCouponInvoice)
            {
                result.Message = "虚拟商品不支持开票";
                result.Code = CodeEnum.Error;
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }

            var entity = invoiceRep.Get(x => x.OrderID == order.ID) ?? new OrderTradeInvoice();

            entity.MallID = order.MallID;
            entity.OrderTradeID = order.OrderTradeID;
            entity.OrderID = order.ID;
            entity.Title = invoice.Title;
            entity.TaxNO = invoice.TaxNO;
            entity.Email = invoice.Email;
            entity.TitleType = invoice.TitleType;
            entity.CompanyAddress = invoice.CompanyAddress;
            entity.CompanyBank = invoice.CompanyBank;
            entity.CompanyMobile = invoice.CompanyMobile;
            entity.BackAccount = invoice.BackAccount;

            entity.AddrID = invoice.AddrId;
            entity.UpdateTime = DateTime.Now;
            entity.Updator = order.UserName;
            entity.UpdatorID = order.UID;
            entity.InvoiceType = invoice.InvoiceType;
            if (m != null)
            {
                entity.ProvinceID = m.ProvinceID;
                entity.Province = m.Province;
                entity.CityID = m.CityID;
                entity.City = m.City;
                entity.DistrictID = m.DistrictID;
                entity.District = m.District;
                entity.TownID = m.TownID;
                entity.Town = m.Town;
                entity.Address = m.Address;
                entity.Receiver = m.UserName;
                entity.ReceiverTel = m.Mobile;
            }
            bool isUpdate = entity.ID > 0;

            var orderExpand = orderExpandRep.GetByOrderID(order.ID);
            if (entity.ID > 0)
            {
                if (orderExpand != null && orderExpand.InvoiceStatus == InvoiceStatusEnum.Fail)
                {
                    invoiceRep.UpdateOne(x => x.ID == entity.ID, entity);
                }
                else
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前不可修改开票信息";
                    OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                    return result;
                }
            }
            else
            {
                invoiceRep.Insert(entity);
            }
            if (invoice.TitleType == 0)
            {
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            orderExpand = orderExpandRep.UpdateInvoice(order.MallID, order.ShopID, order.ID, InvoiceStatusEnum.Apply);
            if (isUpdate)
            {
                //var invoiceTask = new InvoiceTask();
                //invoiceTask.BusinessNo = order.OrderNo;
                //invoiceTask.ExecuteTime = DateTime.Now.AddMinutes(1);
                //invoiceTask.InvoiceNo = "";
                //invoiceTask.MallID = order.MallID;
                //invoiceTask.OrderID = order.ID;
                //invoiceTask.ShopID = order.ShopID;
                //invoiceTaskRep.Insert(invoiceTask);
                invoiceTaskRep.UpdateOne(x => x.OrderID == order.ID, x => x.Set(t => t.InvoiceNo, "").Set(x => x.ExecuteTime, DateTime.Now.AddMinutes(1)).Set(x => x.ExecuteCount, 0));
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            var mallconfig = MallConfigBusiness.GetInstance.GetByMallID(order.MallID);
            OrderInvoiceDetailBusiness.GetInstance.SaveOrderInvoice(order, orderExpand, mallconfig, new List<ProductExpand>(), shopBaseConfig, orderDetails);
            if (order.OrderStatus == OrderStatus.Accomplished && order.ReceiptTime.HasValue)
            {
                InvoiceService.GetInstance.AddInvoiceTask(order, order.DeliverType != DeliverType.Coupon ? order.ReceiptTime.Value.AddDays(15) : DateTime.Now.AddMinutes(1), entity);
            }
            else if (order.DeliverType == DeliverType.Coupon)
            {
                InvoiceService.GetInstance.AddInvoiceTaskRightNow(order, DateTime.Now.AddMinutes(1), entity);
            }
            var customOrder = CustomOrderRep.Get(x => x.OrderID == order.ID);
            if (customOrder == null)
            {
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            if (customOrder.ActType == ActTypeEnum.TastWineBoxDeposit || customOrder.ActType == ActTypeEnum.TasteWine)
            {
                OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
                return result;
            }
            CustomOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x.Set(t => t.InvoiceType, invoice.InvoiceType));
            if (customOrder.OrderDepositStatus != OrderDepositStatusEnum.MakeTag || customOrder.OrderPostStatus != OrderPostStatusEnum.MakeTag)
            {
                //经销商 相关发票状态变更
                UpdateDrpOrderInvoice(order.ID, order.OrderTradeID);
                InvoiceService.GetInstance.AddInvoiceTask(order, order.ReceiptTime.HasValue ? order.ReceiptTime.Value : order.UpdateTime, entity);
            }
            OrderRep_Redis.LockRelease(orderId, "INVOICE_" + invoice.UID);
            return result;
        }

        /// <summary>
        /// 特殊商场开票拦截
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private Result CheckOrderTimeForRMIS(Order order)
        {
            var result = new Result();
            //卓越
            if (order.MallID == 11958 && order.CreateTime < Convert.ToDateTime("2023-07-01 00:00:00"))
            {
                result.Code = CodeEnum.Error;
                result.Message = "尊敬的顾客，7月1日之前的订单请到卓悦汇B1层客服台进行线下开票";
            }
            //测试环境
            else if (order.MallID == 10365 && order.CreateTime < Convert.ToDateTime("2023-08-02 00:00:00"))
            {
                result.Code = CodeEnum.Error;
                result.Message = "尊敬的顾客，7月1日之前的订单请到卓悦汇B1层客服台进行线下开票";
            }
            //10008
            else if (order.MallID == 10008 && order.CreateTime < Convert.ToDateTime("2023-08-23 22:00:00"))
            {
                result.Code = CodeEnum.Error;
                result.Message = "尊敬的顾客，7月1日之前的订单请到卓悦汇B1层客服台进行线下开票";
            }


            return result;

        }

        /// <summary>
        /// 拣货后更新 分销订单的开发票状态
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderID"></param>
        /// <param name="tradeID"></param>
        private void UpdateDrpOrderInvoice(long orderID, long tradeID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpShopOrderList = work.DrpShopOrderRep.GetList(x => x.RefOrderID == orderID).ToList();
                var drpOrderItemList = work.DrpOrderItemRep.GetList(x => x.RefOrderID == orderID).ToList();
                foreach (var item in drpShopOrderList)
                {
                    var orderItem = drpOrderItemList.FirstOrDefault(x => x.StockItemID > 0);
                    if (orderItem == null) { continue; }
                    item.InvoiceStatus = 1;
                    item.InvoiceShopID = orderItem.ShopID;
                    work.DrpShopOrderRep.UpdateInvoice(work, orderID, item.InvoiceStatus, item.InvoiceShopID);
                }
            }
        }
        /// <summary>
        /// 开发票
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="entity"></param>
        public Result SaveInvoiceByOrderTradeID(long orderTradeId, UserInvoice invoice, UserAddress m)
        {
            var result = new Result();
            BatchCustomOrder order = null;

            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.BatchCustomOrderRep.Get(x => x.OrderTradeID == orderTradeId);
            }
            if (order == null)
            {
                result.Message = "订单信息有误";
                result.Code = CodeEnum.Error;
                return result;
            }
            long mallID = 0;
            long shopID = RepositoryConfig.VirtulShopID;
            if (order.ShopID != RepositoryConfig.VirtulShopID)
            {
                mallID = order.MallID;
                shopID = order.ShopID;
            }
            var supportInvoice = ShopBaseConfigBusiness.GetInstance.GetByShopId(mallID, shopID)?.SupportInvoice ?? false;
            if (!supportInvoice)
            {
                result.Message = "不支持开票";
                result.Code = CodeEnum.Error;
                return result;
            }

            var entity = invoiceRep.Get(x => x.OrderID == order.ID) ?? new OrderTradeInvoice();
            entity.MallID = order.MallID;
            entity.OrderTradeID = order.OrderTradeID;
            entity.OrderID = 0;
            entity.Title = invoice.Title;
            entity.TaxNO = invoice.TaxNO;
            entity.Email = invoice.Email;
            entity.TitleType = invoice.TitleType;
            entity.CompanyAddress = invoice.CompanyAddress;
            entity.CompanyBank = invoice.CompanyBank;
            entity.CompanyMobile = invoice.CompanyMobile;
            entity.BackAccount = invoice.BackAccount;

            entity.AddrID = invoice.AddrId;
            entity.UpdateTime = DateTime.Now;
            entity.Updator = order.UserName;
            entity.UpdatorID = order.UID;
            entity.InvoiceType = invoice.InvoiceType;
            if (m != null)
            {
                entity.ProvinceID = m.ProvinceID;
                entity.Province = m.Province;
                entity.CityID = m.CityID;
                entity.City = m.City;
                entity.DistrictID = m.DistrictID;
                entity.District = m.District;
                entity.TownID = m.TownID;
                entity.Town = m.Town;
                entity.Address = m.Address;
                entity.Receiver = m.UserName;
                entity.ReceiverTel = m.Mobile;
            }

            if (entity.ID > 0)
            {
                invoiceRep.UpdateOne(x => x.ID == entity.ID, entity);
            }
            else
            {
                invoiceRep.Insert(entity);
            }
            BatchCustomOrderBusiness.GetInstance.SaveBCInvoice(entity.MallID, order.ShopID, order.OrderTradeID);
            bCOrderInvoiceTaskRep.SaveTask(new BCOrderInvoiceTask(entity.MallID, order.ShopID, order.OrderTradeID));
            return result;
        }



        /// <summary>
        /// 获取订单发票信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetOrderInvoiceModel>> GetOrderInvoice(long orderId, long mallId, long uid)
        {
            var result = new ResponseModel<GetOrderInvoiceModel>();
            OrderRepModel order = null;
            List<OrderDetailRepModel> orderDetails = null;
            OrderExpand orderExpand = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = await work.OrderRep.GetOrderAsync(x => x.ID == orderId && x.MallID == mallId && x.UID == uid && x.Status == Status.Normal);
                if (order == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "订单不存在";
                    return result;
                }

                //if (order.ShopID != RepositoryConfig.VirtulShopID && !(shopConfig?.IsMallShop ?? false))
                //{
                //    result.Code = CodeEnum.Error;
                //    result.Message = "该订单不支持开发票";
                //    return result;
                //}


                if (order.IsRefunding)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该订单正在售后中，请稍后查看";
                    return result;
                }

                orderExpand = orderExpandRep.Get(x => x.OrderID == orderId);
                if (orderExpand == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该订单无发票申请";
                    return result;
                }
                orderDetails = await work.OrderDetailRep.GetOrderDetailAsync(x => x.OrderID == orderId && !x.IsAllRefund && x.OrderMode == OrderMode.Order, EntityFramework.Repository.ReadPreference.Secondary);
            }
            if (orderDetails.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单已全部退款，无法开票";
                return result;
            }

            var invoice = invoiceRep.Get(x => x.OrderTradeID == order.OrderTradeID || x.OrderID == order.ID, sortExp: x => x.ID, sortType: SortType.Descending);
            result.Data = new GetOrderInvoiceModel();
            result.Data.InvoiceTitle = invoice.Title;
            result.Data.InvoiceConent = invoice.InvoiceContent.GetDescription();
            result.Data.InvoiceType = invoice.InvoiceType.GetDescription();
            result.Data.OrderNo = order.OrderNo;
            result.Data.OrderStatus = order.OrderStatus.GetDescription();
            result.Data.OrderTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
            result.Data.ApplyTime = orderExpand.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
            result.Data.TaxNo = invoice.TaxNO;
            result.Data.CompanyAddress = invoice.CompanyAddress;
            result.Data.CompanyMobile = invoice.CompanyMobile;

            result.Data.Products = GetInvoiceProduct(orderDetails, orderExpand);
            var productIds = result.Data.Products.Select(x => x.ProductId).ToList();
            var _orderDetails = orderDetails.Where(x => productIds.Contains(x.ProductID)).ToList();
            result.Data.Amount = _orderDetails.Any() ? _orderDetails.Sum(x => Convert.ToDecimal(x.SubTotalPrice2)) : 0;
            long mid = 0;
            if (order.ShopID != RepositoryConfig.VirtulShopID) { mid = order.MallID; }
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mid, order.ShopID);
            result.Data.ContactNum = shopBaseConfig?.Mobile ?? "";
            result.Data.ShopID = order.ShopID;
            result.Data.ShopName = "会员商城";
            result.Data.InvoiceStatus = orderExpand.InvoiceStatus;
            result.Data.InvoiceFailMsg = orderExpand.InvoiceFailMsg;
            if (order.ShopID != RepositoryConfig.VirtulShopID)
            {
                var shopConfig = ShopShowConfigRep.Get(x => x.MallID == order.MallID && x.ShopID == order.ShopID);
                result.Data.ShopName = shopConfig?.ShopName ?? "";
            }
            var tup = ShopBaseConfigBusiness.GetInstance.SupportInvoice(new List<long> { order.MallID }, new List<long> { order.ShopID });
            result.Data.SupportVATInvoice = tup.Item2;
            result.Data.VATInvoiceTips = DataDict.VATInvoiceTips;
            return result;
        }

        /// <summary>
        /// 获取发票商品明细
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <returns></returns>
        private List<ProductDto> GetInvoiceProduct(List<OrderDetailRepModel> orderDetails, OrderExpand orderExpand)
        {
            var productIds = orderDetails.Select(x => x.ProductID).Distinct().ToList();
            var productExpands = ProductBusiness.GetInstance.ExistOpenTax(productIds);
            List<OrderDetailExpand> orderDetailsExpand = null;
            if (orderExpand.InvoiceStatus == InvoiceStatusEnum.Success)
            {
                orderDetailsExpand = orderDetailExpandRep.GetList(x => x.OrderID == orderExpand.OrderID);
            }
            var dtos = new List<ProductDto>();
            //获取商品对应的所有图片
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetails.Select(x => x.ProductID).ToList(), ShoppingMall.Enum.PhotoType.ProductPhoto);
            foreach (var item in orderDetails)
            {
                var orderDetailExpand = orderDetailsExpand?.FirstOrDefault(x => x.OrderDetailID == item.ID) ?? new OrderDetailExpand();
                if (orderExpand.InvoiceStatus == InvoiceStatusEnum.Success && !orderDetailExpand.IsTax)
                {
                    continue;
                }
                if (!productExpands.Exists(x => x.ProductId == item.ProductID))
                {
                    continue;
                }
                var pList = photoList.Where(x => x.RID == item.ProductID).ToList();
                string photo = string.Empty;
                if (pList.Count > 0) { photo = ImageUtility.GetPhotoUrl((pList[0] as ShoppingMall.Entity.Photo).Url); }
                dtos.Add(new ProductDto
                {
                    ProductId = item.ProductID,
                    Name = item.ProductName,
                    PropertyValueNames = item.PropertyValueNames,
                    Quantity = item.Quantity,
                    UnitPrice = item.SalePrice.ToString(),
                    Photo = photo
                });
            }

            return dtos;
        }

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<Order> GetOrderListByIds(List<long> ids)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetList(x => ids.Contains(x.ID)).ToList();
            }
        }

        /// <summary>
        /// 卡券类商品 保存资金解冻配置
        /// 这里不需要考虑 保存发票得时候会创建OrderExpand，发票只针对实物商品
        /// </summary>
        /// <param name="orders"></param>
        private void SaveThawConfig(List<Order> orders)
        {
            if (orders.All(x => x.DeliverType != DeliverType.Coupon)) { return; }
            var shopIds = orders.Where(x => x.DeliverType == DeliverType.Coupon).Select(x => x.ShopID).ToList();
            var configs = shopBaseConfigRep.GetList(x => shopIds.Contains(x.ShopID));
            var list = orders.Where(x => x.DeliverType == DeliverType.Coupon).ToList();
            foreach (var order in list)
            {
                var config = configs.FirstOrDefault(x => x.ShopID == order.ShopID);
                //默认 券核销后解冻
                if (config == null)
                {
                    config = new ShopBaseConfig
                    {
                        ThawType = ThawTypeEnum.CouponVerify
                    };
                }
                orderExpandRep.UpdateThaw(order.MallID, order.ShopID, order.ID, config.ThawType, config.ThawDelayDays);
            }
        }


        /// <summary>
        /// 获取未支付取消任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public UnPayOrderCancelTask GetUnPayTask(long orderId)
        {
            return unPayOrderCancelTaskRep.Get(x => x.OrderId == orderId);
        }

        /// <summary>
        /// 获取未支付取消任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<UnPayOrderCancelTask> GetUnPayTask(List<long> orderIds)
        {
            if (orderIds == null || orderIds.Count == 0)
            {
                return new List<UnPayOrderCancelTask>();
            }
            return unPayOrderCancelTaskRep.GetList(x => orderIds.Contains(x.OrderId));
        }

        /// <summary>
        /// 获取未支付取消任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<UnPayOrderCancelTask> GetUnPayTasks(List<long> orderIds)
        {
            return unPayOrderCancelTaskRep.GetList(x => orderIds.Contains(x.OrderId));
        }


        /// <summary>
        /// 更新订单取消任务时间
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="cancelTime"></param>
        public void UpdateUnPayOrderCancelTask(List<long> ids, DateTime cancelTime)
        {
            unPayOrderCancelTaskRep.UpdateMany(x => ids.Contains(x.ID), x => x.Set(t => t.CancelTime, cancelTime));
        }


        /// <summary>
        /// 变更订单收货地址信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="receiver"></param>
        /// <param name="receiverPhone"></param>
        /// <param name="provinceID"></param>
        /// <param name="province"></param>
        /// <param name="cityID"></param>
        /// <param name="city"></param>
        /// <param name="districtID"></param>
        /// <param name="district"></param>
        /// <param name="townID"></param>
        /// <param name="town"></param>
        /// <param name="receiveAddress"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateAddress(long orderID, string receiver, string receiverPhone, int provinceID, string province, int cityID, string city
            , int districtID, string district, int townID, string town, string receiveAddress, long updateID, string updateName)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateAddress(orderID, receiver, receiverPhone, provinceID, province, cityID, city, districtID, district, townID, town, receiveAddress, updateID, RepositoryConfig.GetEnCodeParam(updateName));
            }

            AddOneOrderHistory(orderID, updateID, updateName, "变更订单收货地址信息", OrderOperateType.UpdateAddress);
        }


        /// <summary>
        /// 自动计算满减最优惠
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="extendIn"></param>
        /// <param name="orderRecords"></param>
        /// <param name="orlExtendIn">是否保持extendIn返回不变，true 表示返回原数值，false表示返回更新后数值</param>
        public ExtendOutModel GetMoneyOffByAuto(long mallId, long userId, List<string> vcodes, string extendIn, List<int> orderRecords, bool orlExtendIn = false)
        {
            var model = new ExtendOutModel();
            List<ExtendOut> outList = new List<ExtendOut>();

            model.ExtendIn = extendIn;
            if (vcodes?.Count > 0)
            {
                GetMyCouponListParam request = new GetMyCouponListParam();
                request.MallID = mallId;
                request.UserID = userId;
                request.CouponTypeList = new List<Mc.CouponCenter.Enum.CardVoucherType>() { Mc.CouponCenter.Enum.CardVoucherType.Vouchers, Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon };
                request.VCodeList = vcodes;
                var myCouponListRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponList(request);
                var ruleNoList = myCouponListRes.Data?.Select(x => x.RuleNo).ToList() ?? new List<string>();
                //如果存在券与满减叠加的券则不计算
                if (ruleNoList.Count == 0 || discountCouponRep.Exists(x => x.MallID == mallId && x.DiscountCouponStatus == DiscountCouponStatus.Online
                && ruleNoList.Contains(x.CouponCode) && !x.CouponAndMoneyOff))
                {
                    model.ExtendOuts = outList;
                    return model;
                }
            }

            //不能与积分动态抵扣 与 勋章优惠同享
            if (orderRecords.Exists(x => x == DataDict.BonusToMoney || x == DataDict.Medal))
            {
                model.ExtendOuts = outList;
                return model;
            }
            List<ExtendOut_MoneyOff> moneyOffPromotionList = PromotionBusiness.Instance.GetMoneyOffExtendOutAuto(mallId, extendIn);
            if (moneyOffPromotionList.Count > 0)
            {

                var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extendIn);
                List<ExtendIn_Items> extendIn_Items = extendInData.ExtendIn_Items;
                foreach (var item in moneyOffPromotionList)
                {
                    var skuList = extendIn_Items.Where(x => item.PropertyValueIdList.Contains(x.PropertyValueIds)).OrderBy(x => x.Amount).ToList();
                    PromotionBusiness.Instance.CalculateSkuPromotion(item.Amount, skuList);
                }
                if (!orlExtendIn)
                {
                    extendIn = JsonConvert.SerializeObject(extendInData);
                }
                outList.Add(new ExtendOut
                {
                    ExtendOut_MoneyOffItems = moneyOffPromotionList
                });
            }
            model.ExtendOuts = outList;
            model.ExtendIn = extendIn;
            return model;
        }
    }
}
