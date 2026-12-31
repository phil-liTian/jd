//using CMS.Auth.ServiceModel;
using Mc.Mall.Enum;
using MallCoo.Framework.MongoDB;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.OP.Service;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Impl.TXGIS;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Service;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.ThirdParty.Service.Model.JD.JDSendCancel;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.CMS.Business.Utils;
using System.Configuration;
using Newtonsoft.Json;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 订单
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


        #region 仓储初始化

        DeliveryCouponRepository deliveryCouponRep
        {
            get { return RepositoryContainer.Resolve<DeliveryCouponRepository>(); }
        }

        /// <summary>
        /// 物流
        /// </summary>
        ExpressRepository expressRep
        {
            get { return RepositoryContainer.Resolve<ExpressRepository>(); }
        }

        /// <summary>
        /// 物流公司
        /// </summary>
        ExpressCompanyRepository expressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        /// <summary>
        /// 物流信息
        /// </summary>
        ExpressFollowRepository expressFollowRep
        {
            get { return RepositoryContainer.Resolve<ExpressFollowRepository>(); }
        }

        /// <summary>
        /// 第三方订单匹配关系
        /// </summary>
        OrderSkuMappingRepository orderSkuMappingRep
        {
            get { return RepositoryContainer.Resolve<OrderSkuMappingRepository>(); }
        }


        ///// <summary>
        ///// MP下载中心 导出任务表
        ///// </summary>
        //private static ExportExcelRepositoryAsync ExportExcelRep
        //{
        //    get { return RepositoryContainer.Resolve<ExportExcelRepositoryAsync>(); }
        //}

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>(); }
        }

        /// <summary>
        /// 第三方自主下单任务表
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();
            }
        }

        /// <summary>
        /// 京东速配配置信息
        /// </summary>
        JDSendConfigRepository JDSendConfigRep
        {
            get { return RepositoryContainer.Resolve<JDSendConfigRepository>(); }
        }

        /// <summary>
        /// 京东下单表
        /// </summary>
        private static JDSendCreateHistoryRepository JDSendCreateHistoryRepo
        {
            get { return RepositoryContainer.Resolve<JDSendCreateHistoryRepository>(); }
        }
        PhotoRepository photoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();
        TradeRebateRepository TradeRebateRep
        {
            get { return RepositoryContainer.Resolve<TradeRebateRepository>(); }
        }

        PromotionCouponRepository promotionCouponRepository => RepositoryContainer.Resolve<PromotionCouponRepository>();

        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();



        /// <summary>
        /// 订单redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 拼团参与 仓储
        /// </summary>
        GroupJoinRepository gJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();

        /// <summary>
        /// 拼团订单
        /// </summary>
        GroupOrderRepository gOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        /// <summary>
        /// 分销订单
        /// </summary>
        DistributionOrderRepository disOrderRep => RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 发券任务
        /// </summary>
        SendCouponTaskRepository sendCouponTaskRep => RepositoryContainer.Resolve<SendCouponTaskRepository>();

        /// <summary>
        /// 券订单明细
        /// </summary>
        CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceRepository orderTradeInvoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceRepository>();

        OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        RMISInOutStoreTaskRepository rmisInOutStoreTaskRep => RepositoryContainer.Resolve<RMISInOutStoreTaskRepository>();

        /// <summary>
        /// 订单历史记录
        /// </summary>
        OrderHistoryRepository orderHistoryRep => RepositoryContainer.Resolve<OrderHistoryRepository>();


        /// <summary>
        /// 订单受理任务
        /// </summary>
        OrderAcceptTaskRepository orderAcceptTaskRep => RepositoryContainer.Resolve<OrderAcceptTaskRepository>();

        ExpressSubscribeTaskRepository expressSubscribeTaskRep => RepositoryContainer.Resolve<ExpressSubscribeTaskRepository>();

        /// <summary>
        /// 平台佣金配置 仓储
        /// </summary>
        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        /// <summary>
        /// 交易单拓展表仓储
        /// </summary>
        private OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        private General.Respository.OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<General.Respository.OrderExpandRepository>();

        /// <summary>
        /// 订单用户选择 预约相关数据记录
        /// </summary>
        private OrderPrePickUpRecordRepository orderPrePickUpRecordRep => RepositoryContainer.Resolve<OrderPrePickUpRecordRepository>();

        private ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();


        private OrderOnlineDeliveryRepository orderOnlineDeliveryRepo => RepositoryContainer.Resolve<OrderOnlineDeliveryRepository>();

        private OrderLogisticsTaskRepository orderLogisticsTaskRepo => RepositoryContainer.Resolve<OrderLogisticsTaskRepository>();

        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private UnPayOrderCancelTaskRepository unPayOrderCancelTaskRep => RepositoryContainer.Resolve<UnPayOrderCancelTaskRepository>();

        #endregion

        private OrderBusiness()
        { }

        #region 订单列表查询
        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="search"></param>
        /// <param name="isExport">是否是导出数据</param>
        /// <returns></returns>
        public Result<OrderDomain> Search(OrderSearch search, bool isExport, CMSUserSModel currentCMSUser)
        {
            search.ShopIDList = null;
            Result<OrderDomain> result = new Result<OrderDomain>()
            {
                Data = new OrderDomain()
            };
            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(currentCMSUser, search.MallID, Enum.Config.BusinessModule.OrderModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return result;
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return result;
            }
            search.ShopIDList = authRes.Data;
            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 基础数据获取
                    //var predicate = GetSearchWhere(search, work);
                    //var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                    //var predicate1 = GetSearchWhere(search, work,true);
                    //var query1 = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate1);
                    //query = query.Concat(query1);
                    //if (search.PromotionType.HasValue)
                    //{
                    //    query = from a in query
                    //            join b in work.OrderPromotionTypeRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                    //            on a.ID equals b.OrderID
                    //            where b.PromotionType == search.PromotionType.Value
                    //            select a;
                    //}
                    var query = GetOrders(search, work);

                    //if (search.Platform == 2)//若是猫管家 则按照更新时间倒叙
                    //{
                    //    query = SortBuilder.OrderBy<Order>(query, "UpdateTime", "desc");
                    //}
                    //else
                    //{
                    //    query = SortBuilder.OrderBy<Order>(query, "CreateTime", "");
                    //}
                    var totalCount = query.Count();
                    if (totalCount == 0)
                    {
                        result.Data.OrderCount = totalCount;
                        return result;
                    }
                    query = query.OrderByDescending(x => x.CreateTime);
                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Skip(skip).Take(search.PageSize).ToList();

                    var orders = entitys;
                    var orderIds = orders.Select(r => r.ID).ToList();
                    var orderTradeIds = orders.Select(r => r.OrderTradeID).ToList();
                    var orderTrades = work.OrderTradeRep.GetList(r => orderTradeIds.Contains(r.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToDictionary(x => x.ID);
                    var orderDetailsList = work.OrderDetailRep.GetList(r => orderIds.Contains(r.OrderID) && r.OrderMode == OrderMode.Order, readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                    var orderDetails = orderDetailsList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                    var orderDetailIds = orderDetailsList.Select(o => o.ID).ToList();
                    var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order).ToList();
                    var orderPromotionDetails = orderPromotionDetailList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                    var orderReturns = work.ReturnOrderRep.GetReadOnlyDbSet().Where(r => orderIds.Contains(r.OrderID)).OrderByDescending(r => r.CreateTime).ToList().GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                    var deliveryCouponDic = deliveryCouponRep.GetList(x => orderIds.Contains(x.OrderID)).ToDictionary(x => x.OrderID);
                    ///获取商场基础配置
                    var mallIds = orders.Select(x => x.MallID).ToList();
                    var orderDetailExpandList = new List<OrderDetailExpand>();
                    var orderDetailPickUps = orderDetailPickUpRep.GetList(o => orderIds.Contains(o.OrderID)) ?? new List<OrderDetailPickUp>();
                    List<OrderSkuMapping> orderMaps = orderSkuMappingRep.GetListByOrderIds(orderIds);
                    if (isExport)
                    {
                        orderDetailExpandList = orderDetailExpandRep.GetList(x => orderIds.Contains(x.OrderID));
                        var productIds = orderDetailsList.Select(x => x.ProductID).ToList();
                        result.Data.ProductExpands = productExpandRep.GetListTax(productIds);
                    }
                    result.Data.MallConfigs = MallConfigBusiness.GetInstance.GetList(mallIds).Data ?? new List<MallConfig>();
                    var invoices = orderTradeInvoiceRep.GetList(x => ((orderTradeIds.Contains(x.OrderTradeID) && x.OrderID == 0) || (orderIds.Contains(x.OrderID))) && x.Status == Status.Normal);
                    var orderCouponDetails = couponOrderDetailRep.GetList(x => orderIds.Contains(x.OrderID));
                    var orderOnlineDeliveryList = orderOnlineDeliveryRepo.GetList(x => orderIds.Contains(x.OrderID) && x.Status == Status.Normal);
                    result.Data.Invoices = new List<OrderInvoiceDomain>();
                    foreach (var item in invoices)
                    {
                        var invoiceDto = new OrderInvoiceDomain
                        {
                            OrderTradeID = item.OrderTradeID,
                            Email = item.Email,
                            InvoiceContent = item.InvoiceContent.GetDescription(),
                            TaxNO = item.TaxNO,
                            Title = item.Title,
                            Address = item.Province + item.City + item.District + item.Town + item.Address,
                            Receiver = item.Receiver,
                            ReceiverTel = item.ReceiverTel,
                            TitleType = item.TitleType,
                            BackAccount = item.BackAccount,
                            CompanyAddress = item.CompanyAddress,
                            CompanyBank = item.CompanyBank,
                            CompanyMobile = item.CompanyMobile
                        };
                        result.Data.Invoices.Add(invoiceDto.DesensitizeFilter(currentCMSUser, isExport, isMc: search.Platform == 2));
                    }
                    #endregion

                    Dictionary<string, TradeRebate> tradeRebateDic = new Dictionary<string, TradeRebate>();
                    Dictionary<string, GroupJoin> gJoinDic = new Dictionary<string, GroupJoin>();
                    Dictionary<string, GroupOrder> gOrderDic = new Dictionary<string, GroupOrder>();
                    Dictionary<long, IGrouping<long, SendCouponTask>> sendCouponTaskDic = new Dictionary<long, IGrouping<long, SendCouponTask>>();
                    if (orders.Count > 0)
                    {
                        #region 商场商户
                        List<GetBatchShopsReqModel> orderGroupByMalls = GetOrderShops(orders);
                        result.Data.Shops.AddRange(MallShopBusiness.GetInstance.GetShopByDb(orderGroupByMalls));
                        #endregion

                        #region 渠道名称
                        var productIDs = orderDetailsList.Select(x => x.ProductID).Distinct().ToList();
                        var productsDic = work.ProductRep.GetList(x => productIDs.Contains(x.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToDictionary(x => x.ID);

                        var channelIDs = productsDic.Select(x => x.Value.ChannelID).Distinct().ToList();
                        var channelsDic = work.ProductChannelRep.GetList(x => channelIDs.Contains(x.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToDictionary(x => x.ID);
                        //公共商品库订单列表和导出 添加订单明细对应商品的对应所属渠道信息
                        foreach (var orderdetail in orderDetailsList)
                        {
                            var channelName = "";
                            if (productsDic.ContainsKey(orderdetail.ProductID))
                            {
                                var product = productsDic[orderdetail.ProductID];
                                if (product != null && product.ChannelID > 0 && channelsDic.ContainsKey(product.ChannelID))
                                {
                                    channelName = channelsDic[product.ChannelID].Name;
                                }
                            }

                            result.Data.OrderDetailChannel.Add(orderdetail.ID, channelName);
                        }
                        #endregion
                        #region 合单交易单信息
                        var tradeRebateNos = orders.Select(x => x.TradeRebateNo).Distinct().ToList();

                        if (tradeRebateNos.Count > 0)
                        {
                            tradeRebateDic = TradeRebateRep.GetList(x => tradeRebateNos.Contains(x.TradeRebateNo)).ToDictionary(x => x.TradeRebateNo);
                        }

                        #endregion
                        #region 获取商家预约提货时间

                        var JDSendOrders = orders.Where(x => x.TransportFormType == TransportFormType.JDSend && x.JDSendStatus != JDSendStatus.Canceled).ToList();

                        if (JDSendOrders.Count > 0)
                        {
                            var ids = JDSendOrders.Select(x => x.ID).ToList();
                            var jdsendCreateList = JDSendCreateHistoryRepo.GetList(x => ids.Contains(x.OrderID));

                            var jdsendCreateDic = jdsendCreateList.OrderByDescending(x => x.CreateTime).GroupBy(x => x.OrderID).Select(g => new { FirstOrDefault = g.FirstOrDefault() });

                            foreach (var jdsendCreateH in jdsendCreateDic)
                            {
                                if (result.Data.OrderPickUpTimes.ContainsKey(jdsendCreateH.FirstOrDefault.OrderID) == false && jdsendCreateH.FirstOrDefault.PickUpStartTime.HasValue)
                                {
                                    result.Data.OrderPickUpTimes.Add(jdsendCreateH.FirstOrDefault.OrderID, jdsendCreateH.FirstOrDefault.PickUpStartTime.Value.AddHours(8));
                                }
                            }
                        }


                        #endregion
                        #region 拼团订单
                        var orderNos_group = orders.Where(x => x.OrderType == OrderType.Group).Select(x => x.OrderNo).ToList();
                        if (orderNos_group.Count > 0)
                        {
                            gJoinDic = gJoinRep.GetList(x => (x.JoinStatus == JoinStatus.Success || x.JoinStatus == JoinStatus.UnPay) && orderNos_group.Contains(x.OrderNo)).ToDictionary(x => x.OrderNo);

                            var gorderNos = gJoinDic.Values.Select(x => x.GroupOrderNo).ToList();
                            gOrderDic = gOrderRep.GetList(x => gorderNos.Contains(x.GroupOrderNo)).ToDictionary(x => x.GroupOrderNo);
                        }

                        #endregion
                        #region 电子券发券任务，OrderID唯一

                        var sendCouponTask = sendCouponTaskRep.GetList(x => orderIds.Contains(x.OrderID)).ToList();
                        sendCouponTaskDic = sendCouponTask.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);

                        #endregion
                    }
                    #region 拼接结果集数据
                    var pickUpAddrList = StorePickUpConfigBusiness.GetInstance.GetListByIds(orderDetailPickUps.Select(x => x.StorePickUpConfigID).Distinct().ToList());
                    var orderExpands = orderExpandRep.GetList(x => orderIds.Contains(x.OrderID));
                    foreach (var order in orders)
                    {
                        var orderRoot = new OrderRoot();
                        orderRoot.Order = order.DesensitizeFilter(currentCMSUser, isExport, isMc: search.Platform == 2);
                        orderRoot.OrderTrade = orderTrades[order.OrderTradeID];
                        orderRoot.OrderDetails = orderDetails[order.ID].ToList();
                        var thirdPartyOrderNos = orderMaps.Where(x => x.OrderID == order.ID).Select(x => x.ThirdPartyOrderNo).Distinct().ToList();
                        orderRoot.ThirdPartyOrderNo = string.Join("；", thirdPartyOrderNos);
                        orderRoot.IsCouponOrder = orderRoot.OrderDetails.Any(x => x.ProductPrepaidType == ProductPrepaidType.Coupon);//是否为电子券订单
                        if (isExport)
                        {
                            orderRoot.OrderSkuMappings = orderMaps.Where(x => x.OrderID == order.ID).ToList();
                        }
                        if (orderPromotionDetails != null && orderPromotionDetails.Count > 0)
                            orderRoot.OrderPromotionDetails = orderPromotionDetails.ContainsKey(order.ID) ? orderPromotionDetails[order.ID].ToList() : new List<OrderPromotionDetail>();
                        if (orderReturns.ContainsKey(order.ID))
                        {
                            orderRoot.ReturnOrders = orderReturns[order.ID].ToList();
                        }
                        if (deliveryCouponDic.ContainsKey(order.ID))
                        {
                            orderRoot.DeliveryCoupon = deliveryCouponDic[order.ID];
                        }
                        if (gJoinDic.ContainsKey(order.OrderNo))
                        {
                            var _currentGjoin = gJoinDic[order.OrderNo];

                            if (gOrderDic.ContainsKey(_currentGjoin.GroupOrderNo))
                            {
                                orderRoot.GroupOrder = gOrderDic[_currentGjoin.GroupOrderNo];
                            }
                        }
                        if (string.IsNullOrEmpty(order.TradeRebateNo) == false && tradeRebateDic.ContainsKey(order.TradeRebateNo))
                        {
                            orderRoot.TradeRebate = tradeRebateDic[order.TradeRebateNo];
                        }
                        if (sendCouponTaskDic.ContainsKey(order.ID))
                        {
                            orderRoot.SendCouponTask = sendCouponTaskDic[order.ID].FirstOrDefault();
                        }
                        orderRoot.IsShowStockup = order.IsOpenStockUp;
                        orderRoot.CouponOrderDetails = new List<CouponOrderDetailModel>();
                        var _couponDetails = orderCouponDetails.Where(x => x.OrderID == order.ID).ToList();
                        if (_couponDetails.Count > 0)
                        {
                            orderRoot.CouponOrderDetails = ModelConverter.ConvertObject<List<CouponOrderDetail>, List<CouponOrderDetailModel>>(_couponDetails);
                        }
                        orderRoot.OrderDetailExpands = orderDetailExpandList.Where(x => x.OrderID == order.ID).ToList();
                        orderRoot.orderDetailPickUps = orderDetailPickUps.Where(x => x.OrderID == order.ID).ToList();
                        orderRoot.ShowPrePickUpBtn = orderRoot.orderDetailPickUps.Exists(x => x.TimeType == PickUpTimeType.PreBookHour || x.TimeType == PickUpTimeType.PreBookDay);
                        if (orderRoot.Order.OrderType == OrderType.TakeOut)
                        {
                            orderRoot.ShowPrePickUpBtn = true;
                        }
                        orderRoot.orderPickUpDict = new Dictionary<long, string>();
                        if (orderRoot.orderDetailPickUps.Count > 0 && pickUpAddrList.Count > 0)
                        {
                            orderRoot.orderDetailPickUps = orderRoot.orderDetailPickUps.Distinct(x => x.OrderDetailID).ToList();
                            orderRoot.orderPickUpDict = (from a in orderRoot.OrderDetails
                                                         join b in orderRoot.orderDetailPickUps on a.ID equals b.OrderDetailID
                                                         join c in pickUpAddrList on b.StorePickUpConfigID equals c.ID
                                                         select new
                                                         {
                                                             orderDetailId = a.ID,
                                                             Address = c.PText + c.CText + c.AText + c.Address
                                                         }).ToList().ToDictionary(x => x.orderDetailId, x => x.Address);
                        }
                        if (order.DeliveryMethod == DeliveryMethodEnum.Online_WxMini)
                        {
                            var orderOnlineDelivery = orderOnlineDeliveryList.FirstOrDefault(x => x.OrderID == order.ID);
                            if (orderOnlineDelivery != null)
                            {
                                orderRoot.OrderOnlineDelivery = ModelConverter.ConvertObject<OrderOnlineDelivery, OrderOnlineDeliveryInfo>(orderOnlineDelivery);
                                orderRoot.OrderOnlineDelivery.CanDelivery = orderRoot.OrderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.Cancel
                                                                             || orderRoot.OrderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.HandCancel
                                                                             || orderRoot.OrderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.PickUpFail;
                                if (orderRoot.OrderOnlineDelivery.CanDelivery && order.OrderStatus != OrderStatus.Accepted)
                                {
                                    orderRoot.OrderOnlineDelivery.CanDelivery = false;
                                }
                                orderRoot.DeliveryMethod = order.DeliveryMethod;
                            }
                        }
                        orderRoot.CanOrderAcceptReset = HandleOrderCanResetAccept(order, orderRoot.OrderOnlineDelivery);
                        orderRoot.IsMallShop = orderExpands.FirstOrDefault(x => x.OrderID == order.ID)?.IsMallShop ?? false;
                        result.Data.OrderRoots.Add(orderRoot);
                    }

                    #endregion


                    #region 获取订单购买商品对应的默认图片
                    if (orderDetailsList != null && orderDetailsList.Count > 0)
                    {
                        var ids = orderDetailsList.Select(x => x.ProductID);
                        result.Data.PhotoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                    }
                    #endregion
                    result.Data.OrderCount = totalCount;
                }
                catch (Exception ex)
                {
                    result.SetException(ex);
                }
            }
            return result;
        }

        /// <summary>
        /// 判断是否可以重置受理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderOnlineDelivery"></param>
        /// <returns></returns>
        private bool HandleOrderCanResetAccept(Order order, OrderOnlineDeliveryInfo orderOnlineDelivery)
        {
            if (order.OrderStatus != OrderStatus.Accepted)
            {
                return false;
            }
            if (order.ProductSource3TP == ProductSource3TP.ChengQuan)
            {
                return false;
            }
            //不等于 0表示已经使用微信物流助手了，失败只能点击重试
            if (orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.None && orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.Cancel
                && orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.HandCancel
                 && orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.PickUpFail)
            {
                return false;
            }

            return true;
        }


        /// <summary>
        /// 获取订单商户
        /// </summary>
        /// <param name="orders">订单集合</param>
        /// <returns></returns>
        private List<GetBatchShopsReqModel> GetOrderShops(List<Order> orders)
        {
            var orderGroupByMalls = orders.GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
            {
                MallID = A.Key,
                shopIds = A.Select(s => s.ShopID).Distinct().ToList()
            }).Distinct().ToList();

            List<Order> jdInternaList = orders.Where(x => x.ProductSource3TP == ProductSource3TP.JDInternational || x.ProductSource3TP == ProductSource3TP.JDWorldwide).ToList();
            if (jdInternaList.Count > 0)
            {
                List<OrderTradeExpand> jdTradeExpand = orderTradeExpandRep.GetListByTradeIDs(jdInternaList.Select(x => x.OrderTradeID));
                foreach (OrderTradeExpand tradeExpand in jdTradeExpand)
                {
                    if (tradeExpand.JDInternationalShopID <= 0) { continue; }

                    GetBatchShopsReqModel gbsrModel = orderGroupByMalls.FirstOrDefault(x => x.MallID == tradeExpand.MallID);
                    if (gbsrModel != null) { continue; }
                    //不存在直接添加
                    if (gbsrModel.shopIds.Count == 0)
                    {
                        gbsrModel.shopIds.Add(tradeExpand.JDInternationalShopID);
                        continue;
                    }

                    //存在则防重
                    if (gbsrModel.shopIds.Exists(x => x == tradeExpand.JDInternationalShopID)) { continue; }
                    gbsrModel.shopIds.Add(tradeExpand.JDInternationalShopID);
                }
            }

            return orderGroupByMalls;
        }




        /// <summary>
        /// 导出对账单的查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<OrderStatementDomain> ExportStatementSearch(OrderSearch search, List<long> ignoreOrderIds, CMSUserSModel user)
        {
            Result<OrderStatementDomain> result = new Result<OrderStatementDomain>()
            {
                Data = new OrderStatementDomain()
            };
            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 基础数据获取

                    //var predicate = GetSearchWhere(search, work);
                    //var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                    //if (search.PromotionType.HasValue)
                    //{
                    //    query = from a in query
                    //            join b in work.OrderPromotionTypeRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                    //            on a.ID equals b.OrderID
                    //            where b.PromotionType == search.PromotionType.Value
                    //            select a;
                    //}
                    var query = GetOrders(search, work);

                    query = query.OrderBy(x => x.CreateTime);
                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Where(x => !ignoreOrderIds.Contains(x.ID)).Skip(skip).Take(search.PageSize).ToList();

                    var orders = entitys;

                    #region 如果最后一笔订单所有商户合单下，还有未查询出来的订单，需要自动补全进来

                    var lastOrder = orders.Last();
                    List<long> dupOrderIds = new List<long>();//用于存储offSet的OrderID,传入下次查询，自动过滤掉
                    if (string.IsNullOrEmpty(lastOrder.TradeRebateNo) == false)
                    {
                        var existOrderIds = orders.Where(x => x.TradeRebateNo == lastOrder.TradeRebateNo).Select(x => x.ID).ToList();

                        search.TradeRebateNo = lastOrder.TradeRebateNo;

                        var predicate_offset = GetSearchWhere(search, work);
                        var query_offset = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate_offset);
                        query_offset = SortBuilder.OrderBy<Order>(query_offset, "CreateTime", "");

                        var Orders_offset = query_offset.Where(x => !existOrderIds.Contains(x.ID)).ToList();//已经查出的order，不继续查询

                        if (Orders_offset.Count > 0)
                        {
                            orders.AddRange(Orders_offset);//自动补全查询下的订单，同时将它加入到下次查询的ignore中
                            dupOrderIds.AddRange(Orders_offset.Select(x => x.ID).ToList());
                        }
                        search.TradeRebateNo = "";//查询完之后，需要把TradeRebateNo清空，否则会影响下一次判断
                    }
                    result.Data.DupOrderIds = dupOrderIds;
                    #endregion

                    var orderIds = orders.Select(r => r.ID).ToList();
                    var orderTradeIds = orders.Select(r => r.OrderTradeID).ToList();
                    var orderTrades = work.OrderTradeRep.GetList(r => orderTradeIds.Contains(r.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToDictionary(x => x.ID);
                    var orderDetailsList = work.OrderDetailRep.GetList(r => orderIds.Contains(r.OrderID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                    var orderDetails = orderDetailsList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                    var orderReturns = work.ReturnOrderRep.GetReadOnlyDbSet().Where(r => orderIds.Contains(r.OrderID)).OrderByDescending(r => r.CreateTime).ToList().GroupBy(x => x.OrderID).ToDictionary(x => x.Key);

                    #endregion
                    List<ShopInfoModel> shops = new List<ShopInfoModel>();
                    List<TradeRebate> tradeRebateList = new List<TradeRebate>();
                    if (orders.Count > 0)
                    {
                        #region 商场商户
                        var orderGroupByMalls = orders.GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
                        {
                            MallID = A.Key,
                            shopIds = A.Select(s => s.ShopID).Distinct().ToList()
                        }).Distinct().ToList();

                        shops = MallShopBusiness.GetInstance.GetShopByDb(orderGroupByMalls);
                        #endregion

                        #region 合单交易单信息
                        var tradeRebateNos = orders.Select(x => x.TradeRebateNo).Distinct().ToList();

                        if (tradeRebateNos.Count > 0)
                        {
                            tradeRebateList = TradeRebateRep.GetList(x => tradeRebateNos.Contains(x.TradeRebateNo));
                        }


                        #endregion
                    }
                    #region 拼接结果集数据

                    Dictionary<string, ShopOrderRoot> shopOrderRootDic = new Dictionary<string, ShopOrderRoot>();

                    foreach (var order in orders)
                    {
                        var orderTrade = orderTrades[order.OrderTradeID];
                        order.DesensitizeFilter(user, true);
                        var statementRoot = new StatementRoot()
                        {
                            Order = order,
                            OrderDetails = orderDetails[order.ID].ToList(),
                            ReturnOrders = orderReturns.ContainsKey(order.ID) ? orderReturns[order.ID].ToList() : new List<ReturnOrder>()
                        };
                        var shop = shops.FirstOrDefault(A => A.ShopID == statementRoot.OrderDetails.FirstOrDefault().ShopID && A.MallID == statementRoot.Order.MallID);

                        ShopOrderRoot shopOrderRoot = new ShopOrderRoot()
                        {
                            PayDateTime = orderTrade.PayDateTime?.ToString("yyyy-MM-dd HH:mm:ss"),
                            PayOrderID = orderTrade.PayOrderID,
                            TransactionID = orderTrade.PaymentTradeNo
                        };

                        if (string.IsNullOrEmpty(order.TradeRebateNo) == false)
                        {
                            if (shopOrderRootDic.ContainsKey(order.TradeRebateNo))
                            {
                                shopOrderRoot = shopOrderRootDic[order.TradeRebateNo];
                                shopOrderRoot.StatementRoots.Add(statementRoot);
                            }
                            else
                            {
                                shopOrderRoot.TradeRebateNo = order.TradeRebateNo;
                                shopOrderRoot.MallName = shop?.MallName;
                                shopOrderRoot.ShopName = shop?.ShopName;
                                shopOrderRoot.ShopCode = shop?.ShopCode;
                                var tradeRebate = tradeRebateList.FirstOrDefault(x => x.TradeRebateNo == order.TradeRebateNo);
                                if (tradeRebate != null)
                                {
                                    shopOrderRoot.PayOrderID = tradeRebate.PayOrderId;
                                    shopOrderRoot.TransactionID = tradeRebate.TransactionId;
                                }

                                shopOrderRoot.StatementRoots.Add(statementRoot);

                                shopOrderRootDic.Add(order.TradeRebateNo, shopOrderRoot);
                            }

                        }
                        else
                        {
                            shopOrderRoot.TradeRebateNo = "";
                            shopOrderRoot.MallName = shop?.MallName;
                            shopOrderRoot.ShopName = shop?.ShopName;
                            shopOrderRoot.ShopCode = shop?.ShopCode;
                            shopOrderRoot.StatementRoots.Add(statementRoot);
                            shopOrderRootDic.Add(order.OrderNo, shopOrderRoot);
                        }
                    }
                    result.Data.ShopOrderRoots.AddRange(shopOrderRootDic.Values);

                    #endregion

                    result.Data.OrderCount = query.Count();

                }
                catch (Exception ex)
                {
                    result.SetException(ex);
                }
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 订单列表数量查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<int> SearchCount(OrderSearch search, CMSUserSModel user)
        {
            Result<int> result = new Result<int>();
            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(user, search.MallID, Enum.Config.BusinessModule.OrderModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return Result<int>.Success(0);
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return Result<int>.Success(0);
            }
            search.ShopIDList = authRes.Data;
            using (var work = new OrderUnitOfWork())
            {
                //var predicate = GetSearchWhere(search, work);
                //var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable();
                //if (search.PromotionType.HasValue)
                //{
                //    query = from a in query
                //            join b in work.OrderPromotionTypeRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                //            on a.ID equals b.OrderID
                //            where b.PromotionType == search.PromotionType.Value
                //            select a;
                //}
                var query = GetOrders(search, work);
                result.Data = query.Count();
            }
            return result;
        }

        #region 对账单导出
        /// <summary>
        /// 对账单导出 - 添加异步导出任务
        /// </summary>
        /// <param name="search">查询条件DTO</param>
        /// <param name="user">操作用户信息</param>
        /// <param name="exportMaxCount">最大导出数量</param>
        /// <param name="uploadUrl">导出url</param>
        /// <param name="uploadBaseKey">导出Key</param>
        /// <returns></returns>
        public async Task<Result> AccountStatementExportTask(OrderSearch search, CMSUserSModel user, int search_Minute)
        {
            Result result = new Result();

            //只需要已支付过的订单数据
            search.OrderPayStatus = OrderPayStatus.Payed;

            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(user, search.MallID, Enum.Config.BusinessModule.OrderModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return Result.Error(CodeEnum.PermissionDenied, "无权限");
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return Result.Error(CodeEnum.Error, "暂无数据，无法导出");
            }
            search.ShopIDList = authRes.Data;

            #region 刚刚是否已经导出过
            bool exportFlag = await DownLoadBusiness.GetInstance.GetByTimeSlot(user.ID, DownLoadBusiness.GetInstance.GetDownLoadTaskFilterExp(search), search_Minute, DownLoadType.AccountStatement);
            if (exportFlag)
            {
                result.SetError(search_Minute + "分钟内已导出过");
                return result;
            }
            #endregion

            //添加一条排队中的导出任务
            await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, search.ShopID, user.ID, user.Name, DownLoadType.AccountStatement, DownLoadStatus.Queue, search, search.GroupID);

            return new Result() { Code = CodeEnum.Success, Message = "请等待一段时间后去下载页面下载" };
        }


        /// <summary>
        /// 对账单导出 - 导出到excel
        /// </summary>
        /// <param name="search">查询条件DTO</param>
        /// <param name="user">操作用户信息</param>
        /// <param name="exportMaxCount">最大导出数量</param>
        /// <param name="uploadUrl">导出url</param>
        /// <param name="uploadBaseKey">导出Key</param>
        /// <returns></returns>
        public async Task<Result> AccountStatementExportExcel(DownLoadTask exportExcel)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;

            OrderSearch search = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderSearch>(exportExcel.FilterExp);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/accountstatement/" + exportExcel.UID + "/" + Guid.NewGuid().ToString("N") + "/";
            try
            {
                CMSUserSModel user = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(exportExcel.UID);
                using (var work = new OrderUnitOfWork())
                {

                    #region 获取需要导出的数据总数量

                    //var predicate = GetSearchWhere(search, work);
                    //var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                    var query = GetOrders(search, work);

                    int totalCount = query.Count();

                    if (totalCount <= 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "暂无数据，无法导出Excel";
                        await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, DownLoadType.AccountStatement);
                        return result;
                    }

                    #endregion

                    //临时目录，导出完成后会删除
                    //文件名动态生成，
                    string fileName = string.Empty;

                    #region 按批次循环导出
                    int batchCount = (totalCount - 1) / BusinessConfig.Export_MaxCount + 1;

                    List<long> DupOrderIds = new List<long>();//用于记录因合单自动补全的订单ID，不再继续查询
                    for (int i = 0; i < batchCount; i++)
                    {
                        fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                        search.PageIndex = i + 1;
                        search.PageSize = BusinessConfig.Export_MaxCount;

                        var searchResult = this.ExportStatementSearch(search, DupOrderIds, user);

                        if (searchResult.Code != CodeEnum.Success)
                        {
                            throw new Exception("获取订单数据异常");
                        }

                        if (searchResult == null || searchResult.Data.OrderCount == 0)
                        {
                            continue;
                        }

                        DupOrderIds.Clear();
                        if (searchResult.Data.DupOrderIds.Count > 0)
                        {
                            DupOrderIds.AddRange(searchResult.Data.DupOrderIds);
                        }

                        AccountStatementToExcel(searchResult, tempFilePath, fileName, isPcl: (search.IsPCL == 1 ? true : false));
                    }
                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(BusinessConfig.UploadUrl, exportExcel.UID, tempFilePath, BusinessConfig.UploadBaseKey, nowTime, "accountstatement");

                    //将导出任务置为成功
                    await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, exportExcel.DownLoadType);

                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), exportExcel.DownLoadType);
                result.SetException(ex);
                //删除临时目录
                Core.FileUtil.Delete(tempFilePath);
                return result;
            }

            #endregion

            return result;
        }

        #region 商场层，商户层，公共商品库对账单导出Excel内容拼接
        /// <summary>
        ///  商场层，商户层，公共商品库对账单导出Excel内容拼接
        /// </summary>
        /// <param name="result"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void AccountStatementToExcel(Result<OrderStatementDomain> result, string path, string fileName, string tableName = "Sheet1", bool isPcl = false)
        {
            //var userIDs = result.Data.ShopOrderRoots..Select(r => r.Order.UID).Distinct().ToList();
            //var mallIds = result.Data.StatementRoots.Select(r => r.Order.MallID).Distinct().ToList();

            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            ICellStyle rowStyle = workbook.CreateCellStyle();//设置一个共用的CellStyle,必须放在循环外面，否则会出现错误：The maximum number of cell styles was exceeded. You can define up to 4000 styles in a .xls workbook

            #region 设置Excel表格标题
            IRow headerRow = worksheet.CreateRow(0);
            var promotionCategoryList = GetPromotionCatetoryList();
            int headerRowIndex = 0;
            headerRow.CreateCell(headerRowIndex++).SetCellValue("商场名称");//0
            headerRow.CreateCell(headerRowIndex++).SetCellValue("商户名称");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("商户自定义编号");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("商户订单编号");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("支付单编号");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("第三方单号");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("支付时间");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("订单编号");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("确认收货时间");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("订单状态");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("退单状态");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("支付方式");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("储值卡支付金额（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("成本总价(元)");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("用户实付运费（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("京东速配/第三方运费（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("订单实付金额（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("订单实付积分");
            foreach (var item in promotionCategoryList)
            {
                if (item != PromotionCatetory.Member)
                {
                    headerRow.CreateCell(headerRowIndex++).SetCellValue(item.GetDescription() + "优惠");
                }
                if (item == PromotionCatetory.PointsCash)
                {
                    headerRow.CreateCell(headerRowIndex++).SetCellValue("积分抵现使用积分数");
                }
            }
            headerRow.CreateCell(headerRowIndex++).SetCellValue("会员折扣金额");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("会员折扣积分");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("优惠总额");
            foreach (var item in promotionCategoryList)
            {
                //目前仅支持优惠券补差、秒杀补差、拼团补差、满减补差，以后如果支持其它类型的补差，需要释放出对应类型
                if (isSupportSC(item))
                {
                    headerRow.CreateCell(headerRowIndex++).SetCellValue(item.GetDescription() + "商场补差");
                }
            }
            headerRow.CreateCell(headerRowIndex++).SetCellValue("补差总额");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("已退款金额（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("已退款积分");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("已退运费（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("订单总额（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("订单总积分");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("满减预算控制");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("满减预算退还（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("积分抵现预算控制");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("积分抵现预算退还（元）");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("商户实收");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("平台运费实收");//20

            headerRow.CreateCell(headerRowIndex++).SetCellValue("优惠券类型");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("券码");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("券名称");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("券抵扣金额");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("使用数量");
            #endregion

            var index = 1;
            var orderDetails = result.Data.ShopOrderRoots.SelectMany(o => o.StatementRoots).SelectMany(o => o.OrderDetails);
            var orderDetailIdList = orderDetails.Select(o => o.ID).ToList();
            var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => orderDetailIdList.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order) ?? new List<OrderPromotionDetail>();
            var RefIds = orderPromotionDetailList.SelectMany(o => o.PromotionItems).Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Select(o => o.RefId);
            var CouponList = promotionCouponRepository.GetList(o => RefIds.Contains(o.ID));
            for (int j = 0; j < result.Data.ShopOrderRoots.Count; j++)
            {
                var shopOrderRoot = result.Data.ShopOrderRoots[j];

                var dataRow = worksheet.CreateRow(index);
                int mergeStart = index;

                try
                {
                    dataRow.CreateCell(0).SetCellValue(shopOrderRoot.MallName);
                    dataRow.CreateCell(1).SetCellValue(shopOrderRoot.ShopName);
                    dataRow.CreateCell(2).SetCellValue(shopOrderRoot.ShopCode);
                    dataRow.CreateCell(3).SetCellValue(shopOrderRoot.TradeRebateNo);
                    dataRow.CreateCell(4).SetCellValue(shopOrderRoot.PayOrderID);//支付单编号
                    dataRow.CreateCell(5).SetCellValue(shopOrderRoot.TransactionID);//第三方支付单号
                    dataRow.CreateCell(6).SetCellValue(shopOrderRoot.PayDateTime);//支付时间
                    int cellIndex = 7;
                    for (int i = 0; i < shopOrderRoot.StatementRoots.Count; i++)
                    {
                        if (i >= 1)
                        {
                            index += 1;
                            dataRow = worksheet.CreateRow(index);
                        }
                        var orderRoot = shopOrderRoot.StatementRoots[i];

                        #region 订单相关金额计算
                        //订单实付金额
                        decimal orderActualTotalPrice = orderRoot.Order.TotalPrice + orderRoot.Order.PostFee;
                        //订单实付积分
                        decimal orderActualTotalPoints = orderRoot.Order.TotalPoints + (orderRoot.Order.PostFeeToBonus.HasValue ? orderRoot.Order.PostFeeToBonus.Value : 0);

                        #region 订单已退款金额、订单已退积分（仅限退款成功的）
                        decimal returnActualTotalPrice = 0; //订单已退款金额
                        decimal returnActualTotalPoints = 0;//订单已退积分
                        var costPriceList = orderRoot.OrderDetails.Where(o => o.OrderMode == OrderMode.Order && o.CostPrice.HasValue);
                        decimal? costPrice = null;

                        ////商户、商场层导出时， 京东商品成本价不展示
                        //if ((isPcl == false && orderRoot.Order.ShopID == BusinessConfig.VirtulShopID) == false)
                        //{
                        //需要在商户、商场层导出时，展示公共商品的订单
                        if ((isPcl == false && orderRoot.Order.ShopID == BusinessConfig.VirtulShopID) == false)
                        {
                            if (costPriceList != null && costPriceList.Count() > 0)
                            {
                                costPrice = costPriceList.Sum(o => o.CostPrice.Value * o.Quantity);
                            }
                            var returnOrderList = orderRoot.ReturnOrders?.Where(x => x.OrderID == orderRoot.Order.ID && x.ReturnOrderStatus == ReturnOrderStatus.Returned);
                            if (returnOrderList != null && returnOrderList.Count() > 0)
                            {
                                returnActualTotalPrice = returnOrderList.Sum(x => x.ReturnAmount);
                                returnActualTotalPoints = returnOrderList.Sum(x => x.ReturnBonus);
                                #region 计算退款成功的成本价
                                var returnList = from a in returnOrderList
                                                 join b in orderRoot.OrderDetails on a.ReturnOrderDetailID equals b.ID
                                                 where b.OrderMode == OrderMode.ReplenishOrder
                                                 group new { a, b } by a.OrderDetailID into gp
                                                 select new
                                                 {
                                                     DetailId = gp.Key,
                                                     BackQuantity = gp.Sum(o => o.b.BackQuantity)
                                                 };

                                var returnCostPrice = (from a in returnList.AsEnumerable()
                                                       join c in orderRoot.OrderDetails on a.DetailId equals c.ID
                                                       where c.OrderMode == OrderMode.Order && c.CostPrice.HasValue
                                                       select new
                                                       {
                                                           price = c.CostPrice.Value * a.BackQuantity
                                                       }).FirstOrDefault();
                                if (returnCostPrice != null)
                                {
                                    costPrice -= returnCostPrice.price;
                                }
                                #endregion
                            }
                        }
                        #endregion

                        #region 优惠金额
                        var orderDetailIds = orderRoot.OrderDetails.Select(o => o.ID);
                        var orderPromotionDetails = orderPromotionDetailList.Where(o => orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order) ?? new List<OrderPromotionDetail>();
                        var promotionItems = orderPromotionDetails.SelectMany(o => o.PromotionItems).ToList() ?? new List<PromotionItem>();

                        var queryPromotions = (from a in promotionItems
                                               group a by a.Type into gp
                                               select new
                                               {
                                                   promotionCagetory = ProductHelper.GetPromotionType(gp.Key),
                                                   price = gp.Sum(o => o.SubPromotionPrice),
                                                   scAmount = gp.Sum(o => o.SubSCAmount),//订单维度- 商场补差总金额
                                                   points = gp.Sum(o => o.SubPromotionPoints)
                                               }).ToList();

                        var promotionList = (from a in promotionItems
                                             join c in CouponList on a.RefId equals c.ID
                                             where a.Type == PromotionType.DiscountCoupon || a.Type == PromotionType.Vouchers
                                             group new { a, c } by a.CouponCode into gp
                                             select new
                                             {
                                                 CouponCode = gp.Key,
                                                 Type = gp.Select(o => o.a.Type).FirstOrDefault(),
                                                 Price = gp.Sum(o => o.a.PromotionPrice),
                                                 Count = gp.Select(o => o.a.VCode).Distinct().Count(),
                                                 CouponName = gp.Select(o => o.c.CouponName).FirstOrDefault()
                                             }).ToList();

                        #endregion

                        #region 已退运费
                        //已退运费 = 已退款金额 - 订单实付金额
                        decimal returnPostFeePrice = returnActualTotalPrice - orderActualTotalPrice;
                        //1. 如果小于0，则表示订单未退运费
                        if (returnPostFeePrice < 0)
                        {
                            returnPostFeePrice = 0;
                        }
                        //2. 如果等于0，则表示可能退了运费
                        else if (returnPostFeePrice == 0)
                        {
                            returnPostFeePrice = orderRoot.Order.PostFee;
                        }
                        #endregion

                        //订单总额 = 订单实付金额 - 订单已退款金额
                        decimal orderTotalPrice = orderActualTotalPrice - returnActualTotalPrice;
                        //订单总积分 = 订单实付积分 - 订单已退积分
                        decimal orderTotalPoint = orderActualTotalPoints - returnActualTotalPoints;
                        //平台运费实收 = 京东速配/京东自营商品时（实付运费 - 退还运费）(实际用户支付的，非预估运费接口返回的)
                        decimal platformPostFee = (orderRoot.Order.TransportFormType == TransportFormType.JDSend || orderRoot.Order.ProductSource3TP == ProductSource3TP.JD) ? orderRoot.Order.PostFee - returnPostFeePrice : 0;
                        //商户实收 = 订单总额 - 平台运费实收 + 补差金额(后面计算)
                        decimal shopActualGet = orderTotalPrice - platformPostFee;
                        #endregion

                        cellIndex = 7;

                        #region 写入对账明细

                        dataRow.CreateCell(cellIndex++).SetCellValue(orderRoot.Order.OrderNo);
                        dataRow.CreateCell(cellIndex++).SetCellValue(orderRoot.Order.ReceiptTime?.ToString("yyyy-MM-dd HH:mm:ss"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(orderRoot.Order.OrderStatus.GetDescription());

                        dataRow.CreateCell(cellIndex++).SetCellValue(GetOrderReturnStatus(orderRoot.ReturnOrders, orderRoot.OrderDetails));

                        dataRow.CreateCell(cellIndex++).SetCellValue(GetPayTypeDesc(orderRoot.Order.OrderPayStatus, orderRoot.Order.PayType, orderTotalPrice, orderTotalPoint, returnActualTotalPrice, returnActualTotalPoints));
                        if (orderRoot.Order.PayType == PayType.XinHeValueCard)
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue(orderActualTotalPrice.ToString("F2"));
                        }
                        else
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue("");
                        }
                        dataRow.CreateCell(cellIndex++).SetCellValue(costPrice.HasValue ? costPrice.Value.ToString("F2") : "");
                        dataRow.CreateCell(cellIndex++).SetCellValue(orderRoot.Order.PostFee.ToString("F2"));//10
                        dataRow.CreateCell(cellIndex++).SetCellValue(orderRoot.Order.JDSendPostFee.ToString("F2"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(orderActualTotalPrice.ToString("F2"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(decimal.Floor(orderActualTotalPoints).ToString());
                        decimal totalPromotion = 0;
                        foreach (var item in promotionCategoryList)
                        {
                            //秒杀与拼团逻辑一致
                            //拼团订单，需要将积分价值计算进拼团优惠
                            if ((item == PromotionCatetory.Group && orderRoot.Order.OrderType == OrderType.Group) || item == PromotionCatetory.Seckill)
                            {
                                var _promotionDetail = orderPromotionDetails.FirstOrDefault() ?? new OrderPromotionDetail();//拼团订单肯定只有一个订单优惠明细

                                var _promotionItems = queryPromotions.Where(o => o.promotionCagetory == item);
                                var _promotionPoints = _promotionItems.Sum(o => o.points);
                                var promotionProintValue = ProductHelper.GetPriceByPoint(_promotionDetail.ProductMoney, _promotionDetail.ProductBonus, _promotionPoints);

                                var promotionPrice = _promotionItems.Sum(x => x.price) + promotionProintValue;
                                totalPromotion += promotionPrice;
                                dataRow.CreateCell(cellIndex++).SetCellValue(promotionPrice.ToString("F2"));
                            }
                            else
                            {
                                if (item != PromotionCatetory.Member)
                                {
                                    dataRow.CreateCell(cellIndex++).SetCellValue(queryPromotions.Where(o => o.promotionCagetory == item).Sum(o => o.price).ToString("F2"));
                                    totalPromotion += queryPromotions.Where(o => o.promotionCagetory == item).Sum(o => o.price);
                                    if (item == PromotionCatetory.PointsCash)
                                    {
                                        dataRow.CreateCell(cellIndex++).SetCellValue(Math.Abs(queryPromotions.Where(o => o.promotionCagetory == item).Sum(o => o.points)).ToString("F2"));
                                    }
                                }
                            }

                        }
                        if (queryPromotions.Count == 0)
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue(orderRoot.OrderDetails.Sum(o => o.DiscountPrice * (o.Quantity - o.BackQuantity)).ToString("F2"));
                            dataRow.CreateCell(cellIndex++).SetCellValue(orderRoot.OrderDetails.Sum(o => o.DiscountPoints * (o.Quantity - o.BackQuantity)).ToString("F2"));
                        }
                        else
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue(queryPromotions.Where(o => o.promotionCagetory == PromotionCatetory.Member || o.promotionCagetory == PromotionCatetory.MemberPromoton).Sum(o => o.price).ToString("F2"));
                            dataRow.CreateCell(cellIndex++).SetCellValue(queryPromotions.Where(o => o.promotionCagetory == PromotionCatetory.Member).Sum(o => o.points).ToString("F2"));
                            totalPromotion += queryPromotions.Where(o => o.promotionCagetory == PromotionCatetory.Member).Sum(o => o.price);
                        }
                        dataRow.CreateCell(cellIndex++).SetCellValue(totalPromotion.ToString("F2"));

                        decimal totalSCAmount = 0;
                        foreach (var item in promotionCategoryList)
                        {
                            if (isSupportSC(item))
                            {
                                decimal scAmount = queryPromotions.Where(o => o.promotionCagetory == item).Sum(o => o.scAmount);
                                if (item == PromotionCatetory.Member)
                                {
                                    scAmount = queryPromotions.Where(o => o.promotionCagetory == PromotionCatetory.MemberPromoton).Sum(o => o.scAmount);
                                }
                                dataRow.CreateCell(cellIndex++).SetCellValue(scAmount.ToString("F2"));
                                totalSCAmount += scAmount;
                            }
                        }

                        dataRow.CreateCell(cellIndex++).SetCellValue(totalSCAmount.ToString("F2"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(returnActualTotalPrice.ToString("F2"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(decimal.Floor(returnActualTotalPoints).ToString());
                        dataRow.CreateCell(cellIndex++).SetCellValue(returnPostFeePrice.ToString("F2"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(orderTotalPrice.ToString("F2"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(decimal.Floor(orderTotalPoint).ToString());

                        var moneyOffPromotions = orderPromotionDetails?.Where(o => o.PromotionItems != null)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.ToList();
                        if (moneyOffPromotions == null || moneyOffPromotions.Count == 0 || moneyOffPromotions.All(x => !x.OpenBudget))
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue("否");
                            dataRow.CreateCell(cellIndex++).SetCellValue(0);
                        }
                        else
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue("是");
                            if (orderRoot.Order.OrderStatus == OrderStatus.AuditClose || orderRoot.Order.OrderStatus == OrderStatus.SystemClose)
                            {
                                dataRow.CreateCell(cellIndex++).SetCellValue(GetCellValue(moneyOffPromotions.Sum(x => x.SubPromotionPrice)));
                            }
                            else
                            {
                                dataRow.CreateCell(cellIndex++).SetCellValue(GetCellValue(moneyOffPromotions.Sum(x => x.BackPromotionPrice)));
                            }
                        }

                        var pointsCashPromotions = orderPromotionDetails?.Where(o => o.PromotionItems != null)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.PointsCash)?.ToList();
                        if (pointsCashPromotions == null || pointsCashPromotions.Count == 0 || pointsCashPromotions.All(x => !x.OpenBudget))
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue("否");
                            dataRow.CreateCell(cellIndex++).SetCellValue(0);
                        }
                        else
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue("是");
                            if (orderRoot.Order.OrderStatus == OrderStatus.AuditClose || orderRoot.Order.OrderStatus == OrderStatus.SystemClose)
                            {
                                dataRow.CreateCell(cellIndex++).SetCellValue(GetCellValue(pointsCashPromotions.Sum(x => x.SubPromotionPrice)));
                            }
                            else
                            {
                                dataRow.CreateCell(cellIndex++).SetCellValue(GetCellValue(pointsCashPromotions.Sum(x => x.BackPromotionPrice)));
                            }
                        }

                        //商户实收 需要加上补差金额
                        dataRow.CreateCell(cellIndex++).SetCellValue((shopActualGet + totalSCAmount).ToString("F2"));
                        dataRow.CreateCell(cellIndex++).SetCellValue(platformPostFee.ToString("F2"));//平台运费实收（京东速配）

                        #endregion

                        #region 写入优惠明细

                        for (int t = 0; t < promotionList.Count(); t++)
                        {
                            if (t >= 1)
                            {
                                index += 1;
                                dataRow = worksheet.CreateRow(index);
                            }

                            dataRow.CreateCell(headerRowIndex - 5).SetCellValue(promotionList[t].Type.GetDescription());
                            dataRow.CreateCell(headerRowIndex - 4).SetCellValue(promotionList[t].CouponCode);
                            dataRow.CreateCell(headerRowIndex - 3).SetCellValue(promotionList[t].CouponName);
                            dataRow.CreateCell(headerRowIndex - 2).SetCellValue(promotionList[t].Price.ToString("F2"));
                            dataRow.CreateCell(headerRowIndex - 1).SetCellValue(promotionList[t].Count + "");
                        }

                        #endregion

                        if (promotionList.Count() > 1)
                        {
                            for (int g = 6; g < headerRowIndex - 5; g++)
                            {
                                rowStyle.VerticalAlignment = VerticalAlignment.Center; //垂直居中
                                worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, mergeStart + promotionList.Count() - 1, g, g));
                                worksheet.GetRow(mergeStart).Cells[g].CellStyle = rowStyle;
                            }
                        }
                    }
                    dataRow = worksheet.GetRow(mergeStart);//重新回到第一行

                    #region 当商户订单下存在多个订单时，需要合并单元格
                    if (index - mergeStart >= 1)
                    {
                        rowStyle.VerticalAlignment = VerticalAlignment.Center; //垂直居中

                        for (int i = 0; i < 6; i++)
                        {
                            worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, index, i, i));
                            worksheet.GetRow(mergeStart).Cells[i].CellStyle = rowStyle;
                        }
                    }
                    //if (!string.IsNullOrEmpty(shopOrderRoot.TradeRebateNo) && shopOrderRoot.StatementRoots.Count > 1)
                    //{
                    //    rowStyle.VerticalAlignment = VerticalAlignment.Center; //垂直居中

                    //    for (int i = 0; i < 6; i++)
                    //    {
                    //        worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, index, i, i));
                    //        worksheet.GetRow(mergeStart).Cells[i].CellStyle = rowStyle;
                    //    }
                    //}

                    #endregion

                    index = index + 1;
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }

        /// <summary>
        /// 获取订单的退单状态
        /// </summary>
        /// <param name="returnOrders"></param>
        /// <returns></returns>
        private string GetOrderReturnStatus(List<ReturnOrder> returnOrders, List<OrderDetail> orderDetails)
        {
            string returnStatus = "未退款";
            if (returnOrders.Count() == 0 || returnOrders.Count(x => x.ReturnOrderStatus == ReturnOrderStatus.Returned) == 0) { return returnStatus; }
            if (returnOrders.Count(x => x.ReturnOrderStatus == ReturnOrderStatus.Returned) > 0)
            {
                returnStatus = "部分退款";
            }
            var orderDetailIds = returnOrders.Where(x => x.ReturnOrderStatus == ReturnOrderStatus.Returned).Select(x => x.ReturnOrderDetailID).ToList();
            var quantity = orderDetails.Where(x => x.OrderMode == OrderMode.Order).Sum(x => x.Quantity);
            var backQuantity = orderDetails.Where(x => x.OrderMode == OrderMode.ReplenishOrder && orderDetailIds.Contains(x.ID)).Sum(x => x.BackQuantity);
            if (quantity == backQuantity) { returnStatus = "已退款"; }

            return returnStatus;
        }

        /// <summary>
        ///   目前仅支持优惠券补差、秒杀补差、拼团补差、满减补差、勋章补差，以后如果支持其它类型的补差，需要释放出对应类型
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private bool isSupportSC(PromotionCatetory item)
        {
            return item == PromotionCatetory.Medal || item == PromotionCatetory.Promotion || item == PromotionCatetory.Seckill || item == PromotionCatetory.Group || item == PromotionCatetory.MoneyOff || item == PromotionCatetory.PointsCash || item == PromotionCatetory.Member;
        }

        /// <summary>
        /// 获取支付方式描述
        /// </summary>
        /// <returns></returns>
        private string GetPayTypeDesc(OrderPayStatus orderPayStatus, PayType payType, decimal orderTotalPrice, decimal orderTotalPoints, decimal returnActualTotalPrice, decimal returnActualTotalPoints)
        {
            StringBuilder str = new StringBuilder();
            if (orderPayStatus == OrderPayStatus.Unpay)
            {
                str.Append("");
            }
            else if (payType == PayType.NoSelect)
            {
                if (orderTotalPrice == 0 && returnActualTotalPrice == 0 && (orderTotalPoints != 0 || returnActualTotalPoints != 0))
                {
                    str.Append("会员积分");
                }
                else
                {
                    str.Append("");
                }
            }
            else
            {
                str.Append(payType.GetDescription());
            }
            return str.ToString();
        }


        /// <summary>
        /// 设置单元格样式
        /// </summary>
        private void SetCellsStyle(IRow dataRow, int startIndex, int endCellIndex, ICellStyle rowStyle)
        {
            for (int i = startIndex; i < endCellIndex; i++)
            {
                dataRow.GetCell(i).CellStyle = rowStyle;
            }
        }

        #endregion

        #endregion

        #region 订单导出逻辑

        /// <summary>
        /// 订单导出逻辑 - 添加导出任务
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> OrderExportTask(OrderSearch search, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey, int search_Minute)
        {
            Result result = new Result();

            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(user, search.MallID, Enum.Config.BusinessModule.OrderModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return Result.Error(CodeEnum.PermissionDenied, "无权限");
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return Result.Error(CodeEnum.Error, "暂无数据，无法导出");
            }
            search.ShopIDList = authRes.Data;

            //创建一条导出任务
            var downloadType = DownLoadrHelper.GetDownLoadType(search.IsGroup, 1);

            #region 刚刚是否已经导出过
            bool exportFlag = await DownLoadBusiness.GetInstance.GetByTimeSlot(user.ID, DownLoadBusiness.GetInstance.GetDownLoadTaskFilterExp(search), search_Minute, downloadType);
            if (exportFlag)
            {
                result.SetError(search_Minute + "分钟内已导出过");
                return result;
            }
            #endregion

            //添加一条排队中的导出任务
            await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, search.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.Queue, search, search.GroupID);

            return new Result() { Code = CodeEnum.Success, Message = "请等待一段时间后去下载页面下载" };
        }



        /// <summary>
        /// 订单导出逻辑 - 导出到excel
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> OrderExportExcel(DownLoadTask exportExcel)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;

            OrderSearch search = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderSearch>(exportExcel.FilterExp);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/order/" + exportExcel.UID + "/" + Guid.NewGuid().ToString("N") + "/";
            try
            {
                CMSUserSModel user = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(exportExcel.UID);
                using (var work = new OrderUnitOfWork())
                {

                    #region 获取需要导出的数据总数量

                    //var predicate = GetSearchWhere(search, work);

                    //var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                    //if (search.PromotionType.HasValue)
                    //{
                    //    query = from a in query
                    //            join b in work.OrderPromotionTypeRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                    //            on a.ID equals b.OrderID
                    //            where b.PromotionType == search.PromotionType.Value
                    //            select a;
                    //}
                    var query = GetOrders(search, work);
                    int totalCount = query.Count();

                    if (totalCount <= 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "暂无数据，无法导出Excel";
                        await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, exportExcel.DownLoadType);
                        return result;
                    }

                    #endregion


                    //临时目录，导出完成后会删除
                    string fileName = string.Empty;

                    #region 按批次循环导出
                    int batchCount = (int)totalCount / BusinessConfig.Export_MaxCount + 1;

                    for (int i = 0; i < batchCount; i++)
                    {
                        fileName = string.Format("{0}-[{1}].xlsx", nowTime.ToString("yyyyMMddHHmmss"), i);

                        search.PageIndex = i + 1;
                        search.PageSize = BusinessConfig.Export_MaxCount;

                        var searchResult = this.Search(search, true, user);

                        if (searchResult.Code != CodeEnum.Success)
                        {
                            throw new Exception("获取订单数据异常");
                        }

                        if (searchResult == null || searchResult.Data.OrderCount == 0)
                        {
                            continue;
                        }

                        OrderToExcel(searchResult, tempFilePath, fileName, isPcl: (search.IsPCL == 1 ? true : false), isGroup: search.GroupID > 0);
                    }
                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(BusinessConfig.UploadUrl, exportExcel.UID, tempFilePath, BusinessConfig.UploadBaseKey, nowTime, "order");
                    //var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, uploadUrl, uploadBaseKey, nowTime, "order");

                    //将导出任务置为成功
                    await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, exportExcel.DownLoadType);

                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), exportExcel.DownLoadType);
                result.SetException(ex);
                //删除临时目录
                Core.FileUtil.Delete(tempFilePath);
                return result;
            }

            #endregion

            return result;
        }

        /// <summary>
        ///  商场层，商户层，公共商品库订单导出
        /// </summary>
        /// <param name="result"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        /// <param name="isPcl">是否为公共库导出</param>
        /// <param name="isGroup">是否为集团公共库导出</param>
        private void OrderToExcel(Result<OrderDomain> result, string path, string fileName, string tableName = "Sheet1", bool isPcl = false, bool isGroup = false)
        {
            var userIDs = result.Data.OrderRoots.Select(r => r.Order.UID).Distinct().ToList();
            var mallIds = result.Data.OrderRoots.Select(r => r.Order.MallID).Distinct().ToList();
            var promotionCategoryList = GetPromotionCatetoryList();
            var workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            int headrow = 0;
            IRow headerRow = worksheet.CreateRow(0);
            //修改表头时，注意考虑合并情况
            headerRow.CreateCell(headrow).SetCellValue("编号");
            headerRow.CreateCell(++headrow).SetCellValue("订单编号");
            headerRow.CreateCell(++headrow).SetCellValue("支付订单编号");
            headerRow.CreateCell(++headrow).SetCellValue("第三方支付单号");
            headerRow.CreateCell(++headrow).SetCellValue("下单时间");
            headerRow.CreateCell(++headrow).SetCellValue("确认收货时间");
            headerRow.CreateCell(++headrow).SetCellValue("用户期望配送时段");
            headerRow.CreateCell(++headrow).SetCellValue("商家预约提货时间");
            headerRow.CreateCell(++headrow).SetCellValue("商场id");
            headerRow.CreateCell(++headrow).SetCellValue("商场名称");
            headerRow.CreateCell(++headrow).SetCellValue("商户id");
            headerRow.CreateCell(++headrow).SetCellValue("商户名称");
            headerRow.CreateCell(++headrow).SetCellValue("商户自定义编号");
            headerRow.CreateCell(++headrow).SetCellValue("所属渠道");
            headerRow.CreateCell(++headrow).SetCellValue("商品名称");//15
            headerRow.CreateCell(++headrow).SetCellValue("商品编码");//
            headerRow.CreateCell(++headrow).SetCellValue("规格名称");//
            headerRow.CreateCell(++headrow).SetCellValue("规格编码");//
            headerRow.CreateCell(++headrow).SetCellValue("第三方SKU名称");
            headerRow.CreateCell(++headrow).SetCellValue("第三方SKU编码");

            headerRow.CreateCell(++headrow).SetCellValue("商品原价(划线价)");
            headerRow.CreateCell(++headrow).SetCellValue("成本价(元)");
            headerRow.CreateCell(++headrow).SetCellValue("销售价(元)");
            headerRow.CreateCell(++headrow).SetCellValue("销售金额");
            headerRow.CreateCell(++headrow).SetCellValue("销售积分");
            headerRow.CreateCell(++headrow).SetCellValue("下单数量");
            headerRow.CreateCell(++headrow).SetCellValue("用户预约提货时间");
            headerRow.CreateCell(++headrow).SetCellValue("提货地点");//28

            headerRow.CreateCell(++headrow).SetCellValue("小计金额");
            headerRow.CreateCell(++headrow).SetCellValue("小计积分");


            headerRow.CreateCell(++headrow).SetCellValue("会员折扣(金额)");
            headerRow.CreateCell(++headrow).SetCellValue("会员折扣(积分)");
            foreach (var item in promotionCategoryList)
            {
                if (item != PromotionCatetory.Member)
                {
                    headerRow.CreateCell(++headrow).SetCellValue(item.GetDescription() + "优惠");
                }
                if (item == PromotionCatetory.PointsCash)
                {
                    headerRow.CreateCell(++headrow).SetCellValue("积分抵现使用积分数");
                }
            }

            foreach (var item in promotionCategoryList)
            {
                if (isSupportSC(item))
                {
                    headerRow.CreateCell(++headrow).SetCellValue(item.GetDescription() + "商场补差");
                }
            }
            headerRow.CreateCell(++headrow).SetCellValue("优惠总计");
            headerRow.CreateCell(++headrow).SetCellValue("满减预算控制");
            headerRow.CreateCell(++headrow).SetCellValue("满减预算退还（元）");
            headerRow.CreateCell(++headrow).SetCellValue("积分抵现预算控制");
            headerRow.CreateCell(++headrow).SetCellValue("积分抵现预算退还（元）");

            #region 抽佣
            headerRow.CreateCell(++headrow).SetCellValue("商场抽佣比例（%）");
            headerRow.CreateCell(++headrow).SetCellValue("商场抽佣（元）");
            headerRow.CreateCell(++headrow).SetCellValue("平台抽佣比例（%）");
            headerRow.CreateCell(++headrow).SetCellValue("平台抽佣（元）");
            #endregion

            headerRow.CreateCell(++headrow).SetCellValue("退款数量");
            headerRow.CreateCell(++headrow).SetCellValue("退款金额");
            headerRow.CreateCell(++headrow).SetCellValue("退款积分");
            headerRow.CreateCell(++headrow).SetCellValue("退款状态");

            headerRow.CreateCell(++headrow).SetCellValue("运费");
            headerRow.CreateCell(++headrow).SetCellValue("包装费");
            headerRow.CreateCell(++headrow).SetCellValue("京东速配/第三方运费");
            headerRow.CreateCell(++headrow).SetCellValue("订单实付金额（元）");
            headerRow.CreateCell(++headrow).SetCellValue("订单实付积分");
            headerRow.CreateCell(++headrow).SetCellValue("商户实收");
            headerRow.CreateCell(++headrow).SetCellValue("平台运费实收");

            headerRow.CreateCell(++headrow).SetCellValue("订单状态");

            headerRow.CreateCell(++headrow).SetCellValue("发货状态");
            headerRow.CreateCell(++headrow).SetCellValue("核销状态");
            headerRow.CreateCell(++headrow).SetCellValue("拼单状态");
            headerRow.CreateCell(++headrow).SetCellValue("拼团单号");

            headerRow.CreateCell(++headrow).SetCellValue("勋章专享");
            headerRow.CreateCell(++headrow).SetCellValue("活动参与勋章");

            headerRow.CreateCell(++headrow).SetCellValue("支付方式");
            headerRow.CreateCell(++headrow).SetCellValue("储值卡支付金额(元)");
            headerRow.CreateCell(++headrow).SetCellValue("下单人");
            headerRow.CreateCell(++headrow).SetCellValue("下单人手机");
            headerRow.CreateCell(++headrow).SetCellValue("收货人");
            headerRow.CreateCell(++headrow).SetCellValue("收货人手机");
            headerRow.CreateCell(++headrow).SetCellValue("收货地址");
            headerRow.CreateCell(++headrow).SetCellValue("配送方式");
            headerRow.CreateCell(++headrow).SetCellValue("快递公司");
            headerRow.CreateCell(++headrow).SetCellValue("物流单号");

            headerRow.CreateCell(++headrow).SetCellValue("是否需要发票");
            headerRow.CreateCell(++headrow).SetCellValue("发票抬头");
            headerRow.CreateCell(++headrow).SetCellValue("发票税号");
            headerRow.CreateCell(++headrow).SetCellValue("发票邮寄地址(Email)");
            headerRow.CreateCell(++headrow).SetCellValue("发票邮寄地址(线下)");

            headerRow.CreateCell(++headrow).SetCellValue("用户留言");
            headerRow.CreateCell(++headrow).SetCellValue("姓名（清关信息）");
            headerRow.CreateCell(++headrow).SetCellValue("身份证号（清关信息）");
            headerRow.CreateCell(++headrow).SetCellValue("渠道类型");
            headerRow.CreateCell(++headrow).SetCellValue("渠道ID");
            headerRow.CreateCell(++headrow).SetCellValue("备注1");
            headerRow.CreateCell(++headrow).SetCellValue("备注2");
            headerRow.CreateCell(++headrow).SetCellValue("Note");
            headerRow.CreateCell(++headrow).SetCellValue("充值手机号");
            headerRow.CreateCell(++headrow).SetCellValue("充值金额");
            headerRow.CreateCell(++headrow).SetCellValue("第三方单号");
            headerRow.CreateCell(++headrow).SetCellValue("税收分类编码");
            headerRow.CreateCell(++headrow).SetCellValue("税率");
            headerRow.CreateCell(++headrow).SetCellValue("是否线上发货");
            headerRow.CreateCell(++headrow).SetCellValue("物流渠道");
            headerRow.CreateCell(++headrow).SetCellValue("快递客户编码");
            headerRow.CreateCell(++headrow).SetCellValue("运单状态");
            headerRow.CreateCell(++headrow).SetCellValue("商场自营店铺(是/否）");
            if (isGroup)
            {
                headerRow.CreateCell(++headrow).SetCellValue("商品来源");
            }
            #endregion

            var index = 1;
            foreach (var orderRoot in result.Data.OrderRoots)
            {
                var dataRow = worksheet.CreateRow(index);
                int mergeStart = index;

                try
                {


                    #region 订单描述拼接
                    //订单的支付方式描述
                    string payDesc = OrderHelper.GetPayDesc(orderRoot.Order.OrderPayStatus, orderRoot.Order.PayType, orderRoot.Order.MemberPay);
                    //订单总支付金额（注：不能直接用orderDomain.Order.TotalPrice3，因为在退款时，里面的运费没有去掉）
                    //string orderTotalPrice = ((orderRoot.Order.TotalPrice + orderRoot.Order.PostFee) - orderRoot.Order.BackTotalPrice).ToString("F2");
                    //订单总支付积分描述
                    string orderTotalPoint = (orderRoot.Order.OrderStatus == OrderStatus.SystemClose) ? "0" : (orderRoot.Order.TotalPoints3.HasValue ? orderRoot.Order.TotalPoints3.Value : 0).ToString("F0");
                    ////订单总价格描述
                    //string orderPriceDesc = ProductHelper.GetPriceDesc(orderRoot.Order.TotalPrice3, orderRoot.Order.TotalPoints3.Value);
                    //订单运费描述
                    //string postFeeDesc = OrderHelper.GetPostFeeDesc(orderRoot.Order.PostFee);

                    #region 计算商户实收+平台实收

                    //订单实付金额
                    decimal orderActualTotalPrice = orderRoot.Order.TotalPrice + orderRoot.Order.PostFee;
                    //订单已退款金额
                    decimal returnActualTotalPrice = 0;
                    var returnOrderList = orderRoot.ReturnOrders?.Where(x => x.OrderID == orderRoot.Order.ID && x.ReturnOrderStatus == ReturnOrderStatus.Returned);
                    if (returnOrderList != null && returnOrderList.Count() > 0)
                    {
                        returnActualTotalPrice = returnOrderList.Sum(x => x.ReturnAmount);
                    }
                    #region 已退运费
                    //已退运费 = 已退款金额 - 订单实付金额
                    decimal returnPostFeePrice = returnActualTotalPrice - orderActualTotalPrice;
                    //1. 如果小于0，则表示订单未退运费
                    if (returnPostFeePrice < 0)
                    {
                        returnPostFeePrice = 0;
                    }
                    //2. 如果等于0，则表示可能退了运费
                    else if (returnPostFeePrice == 0)
                    {
                        returnPostFeePrice = orderRoot.Order.PostFee;
                    }
                    #endregion
                    //订单总额 = 订单实付金额 - 订单已退款金额
                    decimal orderTotalPrice = (orderRoot.Order.OrderStatus == OrderStatus.SystemClose || orderRoot.Order.OrderStatus == OrderStatus.Unpay) ? 0 : orderActualTotalPrice - returnActualTotalPrice;
                    //平台运费实收 = 京东速配/京东自营商品时（实付运费 - 退还运费）(实际用户支付的，非预估运费接口返回的)
                    decimal platformPostFee = (orderRoot.Order.OrderStatus == OrderStatus.SystemClose || orderRoot.Order.OrderStatus == OrderStatus.Unpay) ? 0 : (orderRoot.Order.TransportFormType == TransportFormType.JDSend || orderRoot.Order.ProductSource3TP == ProductSource3TP.JD) ? orderRoot.Order.PostFee - returnPostFeePrice : 0;
                    //商户实收 = 订单总额 - 平台运费实收 + 补差金额(补差金额后面会计算上去)
                    decimal shopActualGet = (orderRoot.Order.OrderStatus == OrderStatus.SystemClose || orderRoot.Order.OrderStatus == OrderStatus.Unpay) ? 0 : (orderTotalPrice - platformPostFee);

                    #endregion

                    #endregion

                    int cellColumn = 0;
                    decimal totalSCAmount = 0;//总补差金额
                    decimal totalBrokeShareAmount = 0;//总抽佣金额
                    for (int i = 0; i < orderRoot.OrderDetails.Count; i++)
                    {
                        if (i >= 1)
                        {
                            index = index + 1;
                            dataRow = worksheet.CreateRow(index);
                        }

                        dataRow.CreateCell(0).SetCellValue(index + "");
                        dataRow.CreateCell(1).SetCellValue(orderRoot.Order.OrderNo);

                        #region 订单交易编号 和 第三方交易号

                        if (orderRoot.OrderTrade != null)
                        {
                            if (orderRoot.TradeRebate != null)
                            {
                                dataRow.CreateCell(2).SetCellValue(orderRoot.TradeRebate.PayOrderId);
                                dataRow.CreateCell(3).SetCellValue(orderRoot.TradeRebate.TransactionId);
                            }
                            else
                            {

                                dataRow.CreateCell(2).SetCellValue(orderRoot.OrderTrade.PayOrderID);
                                dataRow.CreateCell(3).SetCellValue(orderRoot.OrderTrade.PaymentTradeNo);
                            }
                        }
                        else
                        {
                            dataRow.CreateCell(2).SetCellValue("");
                            dataRow.CreateCell(3).SetCellValue("");
                        }

                        #endregion

                        dataRow.CreateCell(4).SetCellValue(orderRoot.Order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                        dataRow.CreateCell(5).SetCellValue(orderRoot.Order.ReceiptTime.HasValue ? orderRoot.Order.ReceiptTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                        dataRow.CreateCell(6).SetCellValue(OrderHelper.GetSBDTimeDesc(orderRoot.Order.SBDTimeStart, orderRoot.Order.SBDTimeEnd));

                        var pickUpTime = result.Data.OrderPickUpTimes.ContainsKey(orderRoot.Order.ID) ? result.Data.OrderPickUpTimes[orderRoot.Order.ID].ToString("yyyy-MM-dd HH:mm:ss") : "";
                        dataRow.CreateCell(7).SetCellValue(pickUpTime);

                        #region 商户及商场基本信息
                        var shop = result.Data.Shops.FirstOrDefault(A => A.ShopID == orderRoot.OrderDetails.FirstOrDefault().ShopID && A.MallID == orderRoot.Order.MallID);
                        dataRow.CreateCell(8).SetCellValue(shop?.MallID.ToString());
                        dataRow.CreateCell(9).SetCellValue(shop?.MallName);
                        dataRow.CreateCell(10).SetCellValue(shop?.ShopID.ToString());
                        dataRow.CreateCell(11).SetCellValue(shop?.ShopName);
                        dataRow.CreateCell(12).SetCellValue(shop?.ShopCode);//商户自定义编码\
                        #endregion


                        var orderDetail = orderRoot.OrderDetails[i];
                        if (orderRoot.OrderPromotionDetails != null && orderRoot.OrderPromotionDetails.Count > 0)
                        {
                            var orderPromotionDetail = orderRoot.OrderPromotionDetails.FirstOrDefault(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID);
                            if (orderPromotionDetail != null && orderPromotionDetail.PromotionItems != null && orderPromotionDetail.PromotionItems.Count > 0)
                            {
                                orderDetail.OrlSalePrice = orderDetail.OrlSalePrice.HasValue ? orderDetail.OrlSalePrice.Value : orderDetail.SalePrice;
                                orderDetail.SalePrice = Math.Floor(orderDetail.SubTotalPrice * 100 / orderDetail.Quantity) / 100;
                                orderDetail.Points = Math.Floor(orderDetail.SubTotalPoints * 100 / orderDetail.Quantity) / 100;
                            }
                        }
                        //所属渠道名称
                        var channelName = string.IsNullOrEmpty(result.Data.OrderDetailChannel[orderDetail.ID]) ? "自建" : result.Data.OrderDetailChannel[orderDetail.ID];
                        //订单详情的价格描述
                        //string orderDetailPriceDesc = ProductHelper.GetPriceDesc(orderDetail.SalePrice, orderDetail.Points, orderDetail.ExpensesType);
                        string orderDetailMarketPrice = ProductHelper.GetPriceCash(orderDetail.MarketPrice, orderDetail.ExpensesType);//商品原价(划线价)
                                                                                                                                      //商户、商场层导出时， 成本价不展示
                                                                                                                                      //string orderDetailCostPrice = orderDetail.CostPrice.HasValue && (isPcl == false && orderRoot.Order.ShopID == BusinessConfig.VirtulShopID) == false ? ProductHelper.GetPriceCash(orderDetail.CostPrice.Value, orderDetail.ExpensesType) : "0";
                                                                                                                                      //商户、商场层导出时，来自公共商品订单的成本价要展示，其他的不展示
                        string orderDetailCostPrice = "0";
                        if (orderDetail.CostPrice.HasValue)
                        {
                            if (isPcl || orderRoot.Order.ShopID == BusinessConfig.VirtulShopID)
                            {
                                orderDetailCostPrice = ProductHelper.GetPriceCash(orderDetail.CostPrice.Value, orderDetail.ExpensesType);
                            }
                        }
                        string orderDetailSumPrice = ProductHelper.GetPriceCash(orderDetail.Price, orderDetail.ExpensesType);//商品销售价

                        string orderDetailPriceCash = ProductHelper.GetPriceCash(orderDetail.OrlSalePrice.HasValue ? orderDetail.OrlSalePrice.Value : orderDetail.SalePrice, orderDetail.ExpensesType);//需支付金额
                        string orderDetailPricePoints = ProductHelper.GetPricePoint(orderDetail.OrlSalePoint.HasValue ? orderDetail.OrlSalePoint.Value : orderDetail.Points, orderDetail.ExpensesType);//需支付积分
                        OrderDetailExpand detailExpand = orderRoot.OrderDetailExpands.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                        cellColumn = 12;
                        dataRow.CreateCell(++cellColumn).SetCellValue(channelName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetail.ProductName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetail.ProductCode);
                        dataRow.CreateCell(++cellColumn).SetCellValue((string.IsNullOrWhiteSpace(orderDetail.PropertyValueNames) ? "" : orderDetail.PropertyValueNames));
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetail.ProductSpecCode);
                        dataRow.CreateCell(++cellColumn).SetCellValue(string.Join(",", detailExpand?.ThirdSkuList?.Select(x => x.SkuName).ToList() ?? new List<string>()));
                        dataRow.CreateCell(++cellColumn).SetCellValue(string.Join(",", detailExpand?.ThirdSkuList?.Select(x => x.SkuCode).ToList() ?? new List<string>()));
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetailMarketPrice);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetailCostPrice);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetailSumPrice);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetailPriceCash);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetailPricePoints);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetail.Quantity.ToString());

                        var orderPickUp = orderRoot.orderDetailPickUps.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                        string pickUpAddr = "";
                        string periodDesc = "";
                        if (orderPickUp != null && (orderPickUp.TimeType == ShoppingMall.Enum.PickUpTimeType.PreBookHourToShop || orderPickUp.TimeType == ShoppingMall.Enum.PickUpTimeType.PreBookDayToShop || orderPickUp.TimeType == ShoppingMall.Enum.PickUpTimeType.PreBookDay || orderPickUp.TimeType == ShoppingMall.Enum.PickUpTimeType.PreBookHour))
                        {
                            pickUpAddr = orderRoot.orderPickUpDict.ContainsKey(orderDetail.ID) ? orderRoot.orderPickUpDict[orderDetail.ID] : "";
                            periodDesc = orderPickUp.PrePickUpDate.Value.ToString("MM月dd日") + ShoppingMall.Web.Util.TimeHelper.GetWeek(orderPickUp.PrePickUpDate.Value);
                            periodDesc += ShoppingMall.Web.Util.TimeHelper.GetTimeSpan2Str(orderPickUp.PrePickUpStart.Value) + "-" + ShoppingMall.Web.Util.TimeHelper.GetTimeSpan2Str(orderPickUp.PrePickUpEnd.Value);
                        }
                        dataRow.CreateCell(++cellColumn).SetCellValue(periodDesc);
                        dataRow.CreateCell(++cellColumn).SetCellValue(pickUpAddr);
                        var promotionList = new List<Tuple<ShoppingMall.Enum.PromotionCatetory, decimal, decimal, decimal>>();

                        if (orderRoot.OrderPromotionDetails != null && orderRoot.OrderPromotionDetails.Count > 0)
                        {
                            var orderPromotionDetail = orderRoot.OrderPromotionDetails.FirstOrDefault(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID);
                            if (orderPromotionDetail != null && orderPromotionDetail.PromotionItems != null && orderPromotionDetail.PromotionItems.Count > 0)
                            {
                                promotionList = ProductHelper.GetPromotion(orderPromotionDetail.PromotionItems, orderDetail);
                            }
                        }

                        //小计金额描述
                        string subTotalPriceAndDPDesc = ((decimal)orderDetail.SubTotalPrice2 + promotionList.Sum(o => o.Item2)).ToString("F2");
                        //小计积分描述
                        string subTotalPointsAndDPDesc = ((decimal)orderDetail.SubTotalPoints2 + promotionList.Sum(o => o.Item3)).ToString("F2");

                        //拼团订单，积分不计入小计
                        if (orderRoot.Order.OrderType == OrderType.Group)
                        {
                            subTotalPointsAndDPDesc = "0";
                        }

                        dataRow.CreateCell(++cellColumn).SetCellValue(subTotalPriceAndDPDesc);
                        dataRow.CreateCell(++cellColumn).SetCellValue(subTotalPointsAndDPDesc);
                        #region 优惠明细
                        //优惠总计
                        decimal promotionTotal = 0;
                        dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(promotionList.Where(o => o.Item1 == PromotionCatetory.Member || o.Item1 == PromotionCatetory.MemberPromoton).Sum(o => o.Item2)));
                        promotionTotal += promotionList.Where(o => o.Item1 == PromotionCatetory.Member).Sum(o => o.Item2);
                        dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(promotionList.Where(o => o.Item1 == PromotionCatetory.Member).Sum(o => o.Item3)));

                        foreach (var item in promotionCategoryList)
                        {
                            if (item == PromotionCatetory.Member)
                            {
                                continue;//会员卡优惠需要单独展示
                            }

                            //秒杀与拼团同逻辑
                            //拼团订单，需要将积分价值计算进拼团优惠 
                            if ((item == PromotionCatetory.Group && orderRoot.Order.OrderType == OrderType.Group) || item == PromotionCatetory.Seckill)
                            {
                                var _promotionDetail = orderRoot.OrderPromotionDetails?.FirstOrDefault();//拼团订单肯定只有一个订单优惠明细
                                if (_promotionDetail == null)
                                {
                                    dataRow.CreateCell(++cellColumn).SetCellValue(0);
                                }
                                else
                                {
                                    var _promotionItems = promotionList.Where(o => o.Item1 == item);
                                    var _promotionPoints = _promotionItems.Sum(o => o.Item3);
                                    var promotionProintValue = ProductHelper.GetPriceByPoint(_promotionDetail.ProductMoney, _promotionDetail.ProductBonus, _promotionPoints);
                                    var promotionPrice = _promotionItems.Sum(x => x.Item2) + promotionProintValue;
                                    dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(promotionPrice));
                                    promotionTotal += promotionPrice;
                                }
                            }
                            else
                            {
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(promotionList.Where(o => o.Item1 == item).Sum(o => o.Item2)));

                                promotionTotal += promotionList.Where(o => o.Item1 == item).Sum(o => o.Item2);
                            }
                            if (item == PromotionCatetory.PointsCash)
                            {
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(Math.Abs(promotionList.Where(o => o.Item1 == item).Sum(o => o.Item3))));
                            }

                        }
                        #endregion

                        #region 补差明细

                        foreach (var item in promotionCategoryList)
                        {
                            decimal scAmount = 0;
                            //目前仅支持优惠券补差、秒杀补差、拼团补差、满减补差，以后如果支持其它类型的补差，需要释放出对应类型
                            if (item == PromotionCatetory.Promotion)
                            {
                                scAmount = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.DiscountCoupon || x.Type == PromotionType.Vouchers)?.Sum(o => o.SubSCAmount) ?? 0;
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(scAmount));
                            }
                            else if (item == PromotionCatetory.Seckill)
                            {
                                scAmount = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.Seckill)?.Sum(o => o.SubSCAmount) ?? 0;
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(scAmount));
                            }
                            else if (item == PromotionCatetory.Group)
                            {
                                scAmount = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.Group)?.Sum(o => o.SubSCAmount) ?? 0;
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(scAmount));
                            }
                            else if (item == PromotionCatetory.MoneyOff)
                            {
                                scAmount = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.Sum(o => o.SubSCAmount) ?? 0;
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(scAmount));
                            }
                            else if (item == PromotionCatetory.Medal)
                            {
                                scAmount = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.Medal)?.Sum(o => o.SubSCAmount) ?? 0;
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(scAmount));
                            }
                            else if (item == PromotionCatetory.PointsCash)
                            {
                                scAmount = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.PointsCash)?.Sum(o => o.SubSCAmount) ?? 0;
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(scAmount));
                            }
                            else if (item == PromotionCatetory.Member)
                            {
                                scAmount = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.MemberPromotion)?.Sum(o => o.SubSCAmount) ?? 0;
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(scAmount));
                            }
                            totalSCAmount += scAmount;
                        }
                        #endregion

                        //优惠总计
                        dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(promotionTotal));
                        var moneyOffPromotions = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity)?.ToList();
                        if (moneyOffPromotions == null || moneyOffPromotions.Count == 0 || moneyOffPromotions.All(x => !x.OpenBudget))
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("否");
                            dataRow.CreateCell(++cellColumn).SetCellValue(0);
                        }
                        else
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("是");
                            if (orderRoot.Order.OrderStatus == OrderStatus.AuditClose || orderRoot.Order.OrderStatus == OrderStatus.SystemClose)
                            {
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(moneyOffPromotions.Sum(x => x.SubPromotionPrice)));
                            }
                            else
                            {
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(moneyOffPromotions.Sum(x => x.BackPromotionPrice)));
                            }
                        }
                        var pointsCashPromotions = orderRoot.OrderPromotionDetails?.Where(o => o.PromotionItems != null && o.OrderDetailId == orderDetail.ID)?.SelectMany(o => o.PromotionItems).Where(x => x.Type == PromotionType.PointsCash)?.ToList();
                        if (pointsCashPromotions == null || pointsCashPromotions.Count == 0 || pointsCashPromotions.All(x => !x.OpenBudget))
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("否");
                            dataRow.CreateCell(++cellColumn).SetCellValue(0);
                        }
                        else
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("是");
                            if (orderRoot.Order.OrderStatus == OrderStatus.AuditClose || orderRoot.Order.OrderStatus == OrderStatus.SystemClose)
                            {
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(pointsCashPromotions.Sum(x => x.SubPromotionPrice)));
                            }
                            else
                            {
                                dataRow.CreateCell(++cellColumn).SetCellValue(GetCellValue(pointsCashPromotions.Sum(x => x.BackPromotionPrice)));
                            }
                        }

                        #region 兼容老数据，降级过滤,如果存在orderID可以匹配上，OrderDetailID为0的returnOrder
                        Tuple<bool, ShoppingMall.Entity.ReturnOrder> IsOldReturnDataTup = OrderHelper.IsOldReturnData(orderDetail.OrderID, orderDetail.ID, orderRoot.ReturnOrders);
                        var isOldData = IsOldReturnDataTup.Item1;
                        var returnOrder = IsOldReturnDataTup.Item2;
                        #endregion


                        #region 抽佣
                        Tuple<int, decimal> exportShareTup = HandleExportShare(dataRow, cellColumn, orderDetail, detailExpand);
                        totalBrokeShareAmount += exportShareTup.Item2;
                        cellColumn = exportShareTup.Item1;
                        #endregion

                        if (returnOrder != null && returnOrder.ReturnOrderStatus != ShoppingMall.Enum.ReturnOrderStatus.Reject && returnOrder.ReturnOrderStatus != ShoppingMall.Enum.ReturnOrderStatus.Canceled)
                        {
                            var returnOrderStatusDesc = DataDict.ReturnOrderStatusSumDict.GetValue(returnOrder.ReturnOrderStatus);
                            var backQuantity = isOldData ? orderDetail.Quantity : orderDetail.BackQuantity;
                            var backPrice = isOldData ? orderDetail.SubTotalPrice : returnOrder.ReturnAmount;
                            var backPoints = isOldData ? orderDetail.SubTotalPoints : returnOrder.ReturnBonus;

                            dataRow.CreateCell(++cellColumn).SetCellValue(backQuantity);
                            dataRow.CreateCell(++cellColumn).SetCellValue(backPrice.ToString());
                            dataRow.CreateCell(++cellColumn).SetCellValue(backPoints.ToString());
                            dataRow.CreateCell(++cellColumn).SetCellValue(returnOrderStatusDesc);
                        }
                        else
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("0");
                            dataRow.CreateCell(++cellColumn).SetCellValue("0");
                            dataRow.CreateCell(++cellColumn).SetCellValue("0");
                            dataRow.CreateCell(++cellColumn).SetCellValue("");
                        }
                    }


                    dataRow = worksheet.GetRow(mergeStart);//重新回到第一行
                    dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.PostFee.ToString());
                    dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.ParkingFee.ToString());
                    dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.JDSendPostFee.ToString());
                    dataRow.CreateCell(++cellColumn).SetCellValue(orderTotalPrice.ToString("F2"));
                    dataRow.CreateCell(++cellColumn).SetCellValue(orderTotalPoint);
                    //商户实收需要加上补差金额，并减去被抽佣的金额
                    dataRow.CreateCell(++cellColumn).SetCellValue((shopActualGet + totalSCAmount - totalBrokeShareAmount).ToString("F2"));
                    dataRow.CreateCell(++cellColumn).SetCellValue(platformPostFee.ToString("F2"));

                    if (orderRoot.Order.ProductSource3TP == ProductSource3TP.AllinPay)
                    {
                        dataRow.CreateCell(++cellColumn).SetCellValue(DataDict.OrderStatusDictForAllinPay.GetValue(orderRoot.Order.OrderStatus));
                    }
                    else
                    {
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.OrderStatus.GetDescription());
                    }

                    int tempCellColumn = cellColumn;
                    dataRow = worksheet.GetRow(mergeStart);//重新回到第一行
                                                           //订单发票信息
                    var orderInvoice = result.Data.Invoices.FirstOrDefault(x => x.OrderTradeID == orderRoot.Order.OrderTradeID);
                    for (int i = 0; i < orderRoot.OrderDetails.Count; i++)
                    {
                        if (i >= 1)
                        {
                            dataRow = worksheet.GetRow(mergeStart + i);
                        }
                        cellColumn = tempCellColumn;
                        var orderDetail = orderRoot.OrderDetails[i];
                        if (orderRoot.Order.DeliverType == DeliverType.Logistics)
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.LogisticsStatus.GetDescription());
                            dataRow.CreateCell(++cellColumn).SetCellValue("--");
                        }
                        else if (orderRoot.Order.DeliverType == DeliverType.StorePickup)
                        {

                            dataRow.CreateCell(++cellColumn).SetCellValue("--");

                            dataRow.CreateCell(++cellColumn).SetCellValue(GetPickUpStatus(orderRoot.orderDetailPickUps?.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID), orderRoot.DeliveryCoupon));
                        }
                        else if (orderRoot.Order.DeliverType == DeliverType.Coupon)
                        {
                            var couponOrderDetails = orderRoot.CouponOrderDetails.Where(x => x.OrderDetailID == orderDetail.ID).ToList();
                            int couponOrderDetailCount = couponOrderDetails.Count;
                            string couponStr = "";
                            if (couponOrderDetailCount > 0)
                            {
                                if (couponOrderDetailCount == couponOrderDetails.Count(x => x.CODetailStatus == ShoppingMall.Enum.CODetailStatus.Used))
                                {
                                    couponStr = "已核销";
                                }
                                else if (couponOrderDetailCount == couponOrderDetails.Count(x => x.CODetailStatus != ShoppingMall.Enum.CODetailStatus.Used))
                                {
                                    couponStr = "未核销";
                                }
                                else
                                {
                                    couponStr = "部分核销";
                                }
                            }
                            else
                            {
                                couponStr = "未核销";
                            }
                            dataRow.CreateCell(++cellColumn).SetCellValue("--");
                            dataRow.CreateCell(++cellColumn).SetCellValue(couponStr);
                        }
                        else
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("--");
                            dataRow.CreateCell(++cellColumn).SetCellValue("--");
                        }


                        #region 拼单信息
                        var groupOrderStatusDec = "";
                        var groupOrderNo = "";
                        if (orderRoot.GroupOrder != null)
                        {
                            groupOrderStatusDec = orderRoot.GroupOrder.GroupOrderStatus.GetDescription();
                            groupOrderNo = orderRoot.GroupOrder.GroupOrderNo;
                        }
                        dataRow.CreateCell(++cellColumn).SetCellValue(groupOrderStatusDec);
                        dataRow.CreateCell(++cellColumn).SetCellValue(groupOrderNo);
                        #endregion

                        #region 勋章
                        var orderPromotionDetails = orderRoot.OrderPromotionDetails?.FirstOrDefault(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID) ?? new OrderPromotionDetail();
                        var promotionItem = orderPromotionDetails?.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.Medal) ?? new PromotionItem();
                        var ruleType = promotionItem?.MedalEntity?.RuleType ?? 0;
                        dataRow.CreateCell(++cellColumn).SetCellValue((ruleType == MedalRuleType.OnlyForVip || ruleType == MedalRuleType.VipPromotion) ? "是" : "否");
                        dataRow.CreateCell(++cellColumn).SetCellValue(string.Join("+", promotionItem?.MedalEntity?.Medals?.Select(x => x.MedalName).ToList() ?? new List<string>()));
                        #endregion

                        dataRow.CreateCell(++cellColumn).SetCellValue(payDesc);
                        if (orderRoot.Order.PayType == PayType.XinHeValueCard)
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue(orderActualTotalPrice.ToString("F2"));
                        }
                        else
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("");
                        }


                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.UserName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.Mobile);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.Receiver);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.ReceiverPhone);
                        if (orderRoot.Order.DeliverType == DeliverType.Logistics)
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.Address());
                            dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.DeliverType.GetDescription());
                            //dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.LogisticsStatus.GetDescription());
                            dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.ExpressComName);
                            dataRow.CreateCell(++cellColumn).SetCellValue(string.IsNullOrWhiteSpace(orderRoot.Order.ExpressNumber) ? "--" : orderRoot.Order.ExpressNumber);

                        }
                        else
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("--");
                            dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.DeliverType.GetDescription());
                            //dataRow.CreateCell(++cellColumn).SetCellValue("--");
                            dataRow.CreateCell(++cellColumn).SetCellValue("--");
                            dataRow.CreateCell(++cellColumn).SetCellValue("--");

                        }

                        //用户发票信息
                        dataRow.CreateCell(++cellColumn).SetCellValue((orderInvoice == null ? "否" : "是"));
                        dataRow.CreateCell(++cellColumn).SetCellValue((orderInvoice?.Title ?? ""));
                        dataRow.CreateCell(++cellColumn).SetCellValue((orderInvoice?.TaxNO ?? ""));
                        dataRow.CreateCell(++cellColumn).SetCellValue((orderInvoice?.Email ?? ""));
                        dataRow.CreateCell(++cellColumn).SetCellValue((orderInvoice?.Address ?? "") + " " + (orderInvoice?.Receiver ?? "") + " " + (orderInvoice?.ReceiverTel ?? ""));

                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.ClientRemark);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.IdentityName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.IdentityNo);
                        ChannelTypeEnum? channelType = null;
                        string channelID = "";
                        var orderDetailExpand = orderRoot.OrderDetailExpands.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                        if (!string.IsNullOrWhiteSpace(orderDetail.DistributionID))
                        {
                            channelType = ChannelTypeEnum.ShopAssistant;
                            channelID = orderDetail.DistributionID;
                        }
                        else if (!string.IsNullOrWhiteSpace(orderDetail.DistributionRoomID))
                        {
                            channelType = ChannelTypeEnum.LiveRoom;
                            channelID = orderDetail.DistributionRoomID;
                        }
                        else
                        {
                            channelType = orderDetailExpand?.ChannelType ?? null;
                            channelID = orderDetailExpand?.ChannelCode ?? "";

                        }
                        dataRow.CreateCell(++cellColumn).SetCellValue(channelType?.GetDescription() ?? "");
                        dataRow.CreateCell(++cellColumn).SetCellValue(channelID);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetail.ProductRemark1);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderDetail.ProductRemark2);

                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.Note);
                        if (orderRoot.Order.ProductSource3TP == ProductSource3TP.AllinPay)
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue(orderDetailExpand?.RechargeMobile ?? "");
                            dataRow.CreateCell(++cellColumn).SetCellValue((orderDetail.Price * (orderDetail.Quantity - orderDetail.BackQuantity)).ToString("F2"));
                        }
                        else
                        {
                            dataRow.CreateCell(++cellColumn).SetCellValue("");
                            dataRow.CreateCell(++cellColumn).SetCellValue("");
                        }
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.OrderSkuMappings.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID)?.ThirdPartyOrderNo ?? "");
                        var productExpand = result.Data.ProductExpands?.FirstOrDefault(x => x.ProductId == orderDetail.ProductID) ?? new ProductExpand();
                        dataRow.CreateCell(++cellColumn).SetCellValue(productExpand.TaxCategoryCode);
                        dataRow.CreateCell(++cellColumn).SetCellValue(productExpand.Tax == 0 ? "" : productExpand.Tax.ToString("F2"));
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.DeliveryMethod == DeliveryMethodEnum.Online_WxMini ? "是" : "否");
                        int accountType = orderRoot.OrderOnlineDelivery?.AccountType ?? 0;
                        string accountTypeStr = accountType == 1 ? "（商场签约）" : (accountType == 2 ? "（商户签约）" : "");
                        dataRow.CreateCell(++cellColumn).SetCellValue((orderRoot.OrderOnlineDelivery?.DeliveryCompany ?? "") + accountTypeStr);
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.OrderOnlineDelivery?.BizID ?? "");
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.OrderOnlineDelivery?.DeliveryStatus.GetDescription() ?? "");
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.IsMallShop ? "是" : "否");
                        dataRow.CreateCell(++cellColumn).SetCellValue(orderRoot.Order.SourceMallID.ToString());
                    }

                    #region 当订单有多个商品时，需要merge
                    if (orderRoot.OrderDetails.Count > 1)
                    {
                        XSSFCellStyle cellStyle = (XSSFCellStyle)workbook.CreateCellStyle();
                        cellStyle.VerticalAlignment = VerticalAlignment.Center; //垂直居中

                        //第一列 合并
                        worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, index, 0, 0));
                        worksheet.GetRow(mergeStart).Cells[0].CellStyle = cellStyle;

                        //[订单实付金额]开始
                        for (int i = 61; i <= 68; i++)
                        {
                            RowMearge(worksheet, index, mergeStart, cellStyle, i);
                        }
                        RowMearge(worksheet, index, mergeStart, cellStyle, 75);
                        RowMearge(worksheet, index, mergeStart, cellStyle, 76);
                    }
                    index = index + 1;
                    #endregion
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            using (FileStream fileStream = new FileStream(path + fileName, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fileStream);
            }
            //FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            //workbook.Write(fileStream);
            //fileStream.Flush();
            //fileStream.Close();
        }

        private static void RowMearge(ISheet worksheet, int index, int mergeStart, XSSFCellStyle cellStyle, int i)
        {
            worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, index, i, i));
            worksheet.GetRow(mergeStart).Cells[i].CellStyle = cellStyle;
        }

        /// <summary>
        /// 处理抽佣信息导出
        /// </summary>
        /// <param name="dataRow"></param>
        /// <param name="cellColumn"></param>
        /// <param name="orderDetail"></param>
        /// <param name="detailExpand"></param>
        /// <returns>item1：当前列索引，item2：总抽佣金额</returns>
        private Tuple<int, decimal> HandleExportShare(IRow dataRow, int cellColumn, OrderDetail orderDetail, OrderDetailExpand detailExpand)
        {
            //总抽佣金额
            decimal sumAmount = 0;

            if (detailExpand != null)
            {
                //计算分佣金额，并记录
                decimal mbAmount = detailExpand.MBAmount > 0 ? (decimal)detailExpand.MBAmount : OrderCalculateHelper.GetShareAmount(orderDetail.SubTotalPrice2, detailExpand.MBScale);
                decimal pbAmount = detailExpand.PBAmount > 0 ? (decimal)detailExpand.PBAmount : OrderCalculateHelper.GetShareAmount(orderDetail.SubTotalPrice2, detailExpand.PBScale);

                dataRow.CreateCell(++cellColumn).SetCellValue(detailExpand.MBScale);
                dataRow.CreateCell(++cellColumn).SetCellValue((double)mbAmount);
                dataRow.CreateCell(++cellColumn).SetCellValue(detailExpand.PBScale);
                dataRow.CreateCell(++cellColumn).SetCellValue((double)pbAmount);

                sumAmount = pbAmount + mbAmount;
            }
            else
            {
                dataRow.CreateCell(++cellColumn).SetCellValue("");
                dataRow.CreateCell(++cellColumn).SetCellValue("");
                dataRow.CreateCell(++cellColumn).SetCellValue("");
                dataRow.CreateCell(++cellColumn).SetCellValue("");
            }

            return new Tuple<int, decimal>(cellColumn, sumAmount);
        }

        /// <summary>
        /// 获取自提订单 自提状态
        /// </summary>
        /// <param name="item"></param>
        /// <param name="deliveryCoupon"></param>
        /// <returns></returns>
        private string GetPickUpStatus(OrderDetailPickUp item, DeliveryCoupon deliveryCoupon)
        {
            var strPickUpStatus = "";
            if (item == null && deliveryCoupon == null)
                return strPickUpStatus;
            if (item == null)
            {
                if (deliveryCoupon.UseStatus == ShoppingMall.Enum.DeliveryCouponUseStatus.Used)
                {
                    strPickUpStatus = "已验证";
                }
                else
                {
                    strPickUpStatus = deliveryCoupon.UseStatus.GetDescription();
                }
                return strPickUpStatus;
            }
            switch (item.PickUpStatus)
            {
                case ShoppingMall.Enum.PickUpStatusEnum.UnUse:
                    strPickUpStatus = "待验证";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.ExpireCompleting:
                    strPickUpStatus = "已过期";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.ExpireRefounding:
                    strPickUpStatus = "已过期";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.ExpireComplete:
                    strPickUpStatus = "已过期(交易完成)";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.ExpireRefound:
                    strPickUpStatus = "已过期(已退款)";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.Used:
                    strPickUpStatus = "已验证";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.NoUse:
                    strPickUpStatus = "不可用";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.PartUsed:
                    strPickUpStatus = "部分验证";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.ExpirePartRefound:
                    strPickUpStatus = "部分验证(部分自动退款)";
                    break;
                case ShoppingMall.Enum.PickUpStatusEnum.ExpirePartComplete:
                    strPickUpStatus = "部分验证(部分已过期)";
                    break;
                default:
                    if (deliveryCoupon.UseStatus == ShoppingMall.Enum.DeliveryCouponUseStatus.Used)
                    {
                        strPickUpStatus = "已验证";
                    }
                    else
                    {
                        strPickUpStatus = deliveryCoupon.UseStatus.GetDescription();
                    }
                    break;
            };
            return strPickUpStatus;
        }

        /// <summary>
        /// 金额为零 不显示
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private string GetCellValue(decimal val)
        {
            if (val == 0)
            {
                return "0";
            }
            else
            {
                return val.ToString("F2");
            }
        }
        /// <summary>
        /// 获取优惠分类
        /// </summary>
        /// <returns></returns>
        private static List<PromotionCatetory> GetPromotionCatetoryList()
        {
            var list = new List<PromotionCatetory>();
            foreach (int v in System.Enum.GetValues(typeof(PromotionCatetory)))
            {
                if (v == (int)PromotionCatetory.AgentNone || v == (int)PromotionCatetory.StaffNone || v == (int)PromotionCatetory.PointsCashForPoints || v == (int)PromotionCatetory.MemberPromoton)
                {
                    continue;
                }
                if (v != (int)PromotionCatetory.None)
                {
                    list.Add((PromotionCatetory)v);
                }
            }
            return list;
        }
        /// <summary>
        /// 根据订单详情获取优惠信息
        /// </summary>
        /// <param name="promotionItems"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        private static List<Tuple<PromotionCatetory, decimal, decimal>> GetPromotion(List<PromotionItem> promotionItems, OrderDetail orderDetail)
        {
            if (promotionItems == null && promotionItems.Count == 0)
            {
                return new List<Tuple<PromotionCatetory, decimal, decimal>> {
                    new Tuple<PromotionCatetory, decimal, decimal>(PromotionCatetory.Member,orderDetail.DiscountPrice*(orderDetail.Quantity-orderDetail.BackQuantity),orderDetail.DiscountPoints*(orderDetail.Quantity-orderDetail.BackQuantity))
                };
            }
            var list = new List<Tuple<PromotionCatetory, decimal, decimal>>();
            var query = from a in promotionItems
                        select new
                        {
                            type = ProductHelper.GetPromotionType(a.Type),
                            price = a.SubPromotionPrice,
                            points = a.SubPromotionPoints
                        };
            var query1 = (from a in query
                          group a by a.type into gp
                          select new
                          {
                              type = gp.Key,
                              price = gp.Sum(o => o.price),
                              points = gp.Sum(o => o.points)
                          }).OrderBy(o => o.type).ToList();
            foreach (var item in query1)
            {
                list.Add(new Tuple<PromotionCatetory, decimal, decimal>(item.type, item.price, item.points));
            }
            return list;
        }
        #endregion



        private List<OrderType> OrderTypes = new List<OrderType>
        {
            OrderType.Custom,
            OrderType.CustomTastWineBox,
            OrderType.CustomTasteWine,
            OrderType.CustomTastWineBoxDeposit,
            OrderType.CustomCreation
        };

        private IQueryable<Order> GetOrders(OrderSearch search, OrderUnitOfWork work)
        {
            var predicate = GetSearchWhere(search, work);
            var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
            if (search.MallID > 0)
            {
                var predicate1 = GetSearchWhere(search, work, true);
                var query1 = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate1);
                query = query.Concat(query1);
            }
            if (search.PromotionType.HasValue)
            {
                query = from a in query
                        join b in work.OrderPromotionTypeRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                        on a.ID equals b.OrderID
                        where b.PromotionType == search.PromotionType.Value
                        select a;
            }
            return query;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private Expression<Func<Order, bool>> GetSearchWhere(OrderSearch search, OrderUnitOfWork work, bool isSource = false)
        {
            var predicate = PredicateBuilder.True<Order>().And(r => r.Status == Mc.Mall.Enum.Status.Normal && r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && !OrderTypes.Contains(r.OrderType));
            var pre_OrderDetail = PredicateBuilder.True<OrderDetail>();
            var pre_groupOrder = new List<FilterDefinition<GroupOrder>>();
            pre_groupOrder.Add(GroupOrderRepository.Filter.Where(x => x.Status == Status.Normal));

            var pre_disOrder = new List<FilterDefinition<DistributionOrder>>();
            pre_disOrder.Add(DistributionOrderRepository.Filter.Where(x => x.Status == Status.Normal));

            #region 核销状态过滤
            if (search.GroupID > 0)
            {
                predicate = predicate.And(r => r.GroupID == search.GroupID);
                //pre_groupOrder.Add(GroupOrderRepository.Filter.Where(r => r.GroupID == search.GroupID));
                predicate = UseStatusPredicate(predicate, search, null);
            }
            else if (search.ShopID > 0)
            {
                #region 商户订单

                //predicate = predicate.And(r => r.ShopID == search.ShopID || r.SourceShopID == search.ShopID).And(x => x.MallID == search.MallID || x.SourceMallID == search.MallID);
                if (isSource)
                {
                    predicate = predicate.And(r => r.SourceShopID == search.ShopID).And(x => x.SourceMallID == search.MallID);
                }
                else
                {
                    predicate = predicate.And(r => r.ShopID == search.ShopID).And(x => x.MallID == search.MallID);
                }

                //pre_OrderDetail = pre_OrderDetail.And(r => r.ShopID == search.ShopID || r.SourceShopID == search.ShopID);
                pre_OrderDetail = pre_OrderDetail.And(r => r.ShopID == search.ShopID);
                pre_groupOrder.Add(GroupOrderRepository.Filter.Where(r => r.MallID == search.MallID));
                predicate = UseStatusPredicate(predicate, search, null);

                #endregion
            }
            else if (search.MallID > 0)
            {
                #region 商场订单
                List<long> mallids = new List<long> { search.MallID };
                if (search.IsGroup)
                {
                    var malls = Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new GetGroupMallRequest { MallID = search.MallID }).GetAwaiter().GetResult();
                    if (malls.Code == 1)
                    {
                        mallids = malls.Data.List.Select(o => o.MallID).ToList();
                    }
                    else
                    {
                        throw new Exception("获取集团下的商场出错");
                    }
                }
                //predicate = predicate.And(r => mallids.Contains(r.MallID) || r.SourceMallID == search.MallID);
                if (isSource)
                {
                    predicate = predicate.And(r => r.SourceMallID == search.MallID);
                }
                else
                {
                    predicate = predicate.And(r => mallids.Contains(r.MallID));
                }
                //pre_OrderDetail = pre_OrderDetail.And(r => mallids.Contains(r.MallID) || r.SourceMallID == search.MallID);
                pre_OrderDetail = pre_OrderDetail.And(r => mallids.Contains(r.MallID));
                pre_groupOrder.Add(GroupOrderRepository.Filter.Where(r => mallids.Contains(r.MallID)));
                predicate = UseStatusPredicate(predicate, search, mallids);

                #endregion
            }
            else
            {
                #region 公共商品库逻辑块
                predicate = UseStatusPredicate(predicate, search, null);
                #endregion
            }
            #endregion

            ///主要解决猫管家查询时无时间范围，导致慢查询问题
            if (string.IsNullOrWhiteSpace(search.OrderNo) && string.IsNullOrWhiteSpace(search.ProductName) && !search.StartTime.HasValue)
            {
                search.StartTime = DateTime.Now.AddMonths(-6);
                search.EndTime = DateTime.Today.AddDays(1).AddSeconds(-1);
            }

            if (search.ChannelID > 0)
            {
                predicate = predicate.And(r => r.ChannelID == search.ChannelID);
            }

            if (!string.IsNullOrWhiteSpace(search.OrderNo))
            {
                search.OrderNo = search.OrderNo.Trim();
                predicate = predicate.And(r => r.OrderNo == search.OrderNo);
            }

            #region 查询合单分账订单

            if (!string.IsNullOrWhiteSpace(search.TradeRebateNo))
            {
                search.TradeRebateNo = search.TradeRebateNo.Trim();
                predicate = predicate.And(r => r.TradeRebateNo == search.TradeRebateNo);//此处不能使用contains，会影响对账表时自动补全的功能
            }
            #endregion


            #region 商品名称
            if (!string.IsNullOrWhiteSpace(search.ProductName))
            {
                pre_OrderDetail = pre_OrderDetail.And(r => r.ProductName == search.ProductName);
                pre_groupOrder.Add(GroupOrderRepository.Filter.Where(r => r.ProductName.Contains(search.ProductName)));

                //var orderIDs = work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(pre_OrderDetail).Select(r => r.OrderID).ToList();
                var orderIDs = work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(pre_OrderDetail).Select(r => r.OrderID);

                predicate = predicate.And(r => orderIDs.Contains(r.ID));
            }
            #endregion

            #region 拼团订单相关过滤项

            if (!string.IsNullOrEmpty(search.GroupOrderNo) || (search.GroupOrderStatus.HasValue && search.GroupOrderStatus.Value > 0))
            {
                if (!string.IsNullOrEmpty(search.GroupOrderNo))
                {
                    pre_groupOrder.Add(GroupOrderRepository.Filter.Where(r => r.GroupOrderNo == search.GroupOrderNo));
                }
                if (search.GroupOrderStatus.HasValue && search.GroupOrderStatus.Value > 0)
                {
                    pre_groupOrder.Add(GroupOrderRepository.Filter.Where(r => r.GroupOrderStatus == search.GroupOrderStatus));
                }

                var gOrders = gOrderRep.GetList(GroupOrderRepository.Filter.And(pre_groupOrder));
                var gOrderNos = gOrders.Select(x => x.GroupOrderNo).ToList();

                var gJoins = gJoinRep.GetList(x => gOrderNos.Contains(x.GroupOrderNo));

                if (gJoins.Count > 0)
                {
                    var orderNos = gJoins.Select(x => x.OrderNo).ToList();
                    predicate = predicate.And(r => orderNos.Contains(r.OrderNo));
                }
                else
                {
                    predicate = predicate.And(r => r.OrderNo == "");
                    return predicate;//如果通过拼团状态的拼团订单号没有过滤到数据，则直接返回空数据；如果有，则继续向下过滤
                }
            }
            #endregion

            #region 分销订单相关过滤项
            if (string.IsNullOrEmpty(search.DisOrderNo) == false)
            {
                pre_disOrder.Add(DistributionOrderRepository.Filter.Where(r => r.DOrderNo.Contains(search.DisOrderNo.Trim())));

                var disOrders = disOrderRep.GetList(DistributionOrderRepository.Filter.And(pre_disOrder));

                if (disOrders.Count > 0)
                {
                    var orderIds = disOrders.Select(x => x.OrderID).ToList();
                    predicate = predicate.And(r => orderIds.Contains(r.ID));
                }
                else
                {
                    predicate = predicate.And(r => r.OrderNo == "");
                    return predicate;
                }
            }
            #endregion

            if (search.ProductHPrice > 0)
            {
                predicate = predicate.And(r => r.TotalPrice < search.ProductHPrice);
            }
            if (search.ProductLPrice > 0)
            {
                predicate = predicate.And(r => r.TotalPrice > search.ProductLPrice);
            }

            #region 下单时间
            if (search.StartTime.HasValue)
            {
                predicate = predicate.And(r => r.CreateTime >= search.StartTime.Value);
            }
            if (search.EndTime.HasValue)
            {
                var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.CreateTime <= time);
            }
            #endregion

            #region 支付时间
            if (search.PayStartTime.HasValue)
            {
                predicate = predicate.And(r => r.PayTime >= search.PayStartTime.Value);
            }
            if (search.PayEndTime.HasValue)
            {
                var time = search.PayEndTime.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.PayTime <= time);
            }
            #endregion

            #region 用户配送预设时间
            if (search.SBDTimeStart.HasValue)
            {
                predicate = predicate.And(r => r.SBDTimeEnd >= search.SBDTimeStart.Value);
            }
            if (search.SBDTimeEnd.HasValue)
            {
                predicate = predicate.And(r => r.SBDTimeStart <= search.SBDTimeEnd.Value);
            }
            #endregion

            #region 用户确认收货时间
            if (search.ReceiptTimeStart.HasValue)
            {
                predicate = predicate.And(r => r.ReceiptTime >= search.ReceiptTimeStart.Value);
            }
            if (search.ReceiptTimeEnd.HasValue)
            {
                var time = search.ReceiptTimeEnd.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.ReceiptTime <= time);
            }
            #endregion

            #region 订单层级类别
            if (search.OrderLevel > 0 && search.GroupID == 0)
            {
                switch (search.OrderLevel)
                {
                    case 1: //公共库商品订单
                        predicate = predicate.And(r => r.ShopID == BusinessConfig.VirtulShopID);
                        break;
                    case 2: //商场自建商品订单
                        predicate = predicate.And(r => r.ShopID != BusinessConfig.VirtulShopID);
                        break;
                }
            }
            else if (search.OrderLevel > 0 && search.GroupID > 0)
            {
                switch (search.OrderLevel)
                {
                    case 1: //集团自建商品订单
                        predicate = predicate.And(r => r.SourceMallID == 0);
                        break;
                    case 2: //商场同步商品订单
                        predicate = predicate.And(r => r.SourceMallID > 0 && r.SourceShopID > 0);
                        break;
                }
            }

            #endregion

            #region 订单状态过滤
            if (search.Status > 0)
            {
                if (search.Status == 1)
                {
                    predicate = predicate.And(r => r.OrderPayStatus == OrderPayStatus.Unpay && r.OrderStatus == OrderStatus.Unpay);
                }
                else if (search.Status == 2)
                {
                    predicate = predicate.And(r => r.OrderPayStatus == OrderPayStatus.Payed && r.OrderStatus == OrderStatus.Payed);
                }
                else if (search.Status == 3)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.Accepted);
                }
                else if (search.Status == 4)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.Send);
                }
                else if (search.Status == 8)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.Accomplished);
                }
                else if (search.Status == 10)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.AuditClose || r.OrderStatus == OrderStatus.SystemClose);
                }
                #region 待发货订单查询
                //包含物流已受理 和 自提已支付的订单
                else if (search.Status == 96)
                {
                    //predicate = predicate.And(r => (r.OrderStatus == OrderStatus.Accepted && r.DeliverType == DeliverType.Logistics)
                    //|| (r.OrderStatus == OrderStatus.Payed && r.DeliverType == DeliverType.StorePickup));

                    //自提自动完成的订单也需要在待发货列表上显示
                    //var orderIds = search.ShopID > 0 ? orderDetailPickUpRep.GetList(o => o.ShopID == search.ShopID && (o.PickUpStatus == PickUpStatusEnum.ExpireComplete || o.PickUpStatus == PickUpStatusEnum.ExpireCompleting)).Select(o => o.OrderID).ToList() : new List<long>();

                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.Accepted || (r.OrderStatus == OrderStatus.Payed && r.DeliverType == DeliverType.StorePickup));

                }
                #endregion

                #region 待处理订单查询
                /*
                 * 待处理订单查询（待受理或待发货订单）
                 * 1. 待受理：OrderStatus == 2 && DeliverType == 2
                 *      描述：已支付的物流订单
                 * 2. 待发货：(OrderStatus == 2 && DeliverType == 1) || (OrderStatus == 3 && DeliverType == 2)
                 *      描述：已支付的自提订单 或 已受理的物流订单
                 * 组合：已支付的订单 或 已受理的物流订单
                 */
                else if (search.Status == 97)
                {
                    //predicate = predicate.And(r => (r.OrderStatus == OrderStatus.Payed) || (r.OrderStatus == OrderStatus.Accepted && r.DeliverType == DeliverType.Logistics));
                    var orderIds = search.ShopID > 0 ? orderDetailPickUpRep.GetList(o => o.ShopID == search.ShopID && (o.PickUpStatus == PickUpStatusEnum.ExpireComplete || o.PickUpStatus == PickUpStatusEnum.ExpireCompleting)).Select(o => o.OrderID).ToList() : new List<long>();
                    predicate = predicate.And(r => (r.OrderStatus == OrderStatus.Payed) || r.OrderStatus == OrderStatus.Accepted || (r.OrderStatus == OrderStatus.Accomplished && orderIds.Contains(r.ID)));
                }
                #endregion
            }
            #endregion

            #region 配送方式
            if (search.DeliverType.HasValue)
            {
                predicate = predicate.And(r => r.DeliverType == search.DeliverType);
            }
            #endregion

            #region 订单退货状态
            if (search.ReturnStatus.HasValue && search.ReturnStatus > 0)
            {
                //当前正常退款中
                if (search.ReturnStatus == 1)
                {
                    predicate = predicate.And(r => r.IsRefunding == true && r.IsAllRefund == false);
                }
                //已退款(部分和全部)
                if (search.ReturnStatus == 2)
                {
                    predicate = predicate.And(r => r.IsRefund == true || r.IsAllRefund == true);
                }
                //非退款，指从未退款过
                if (search.ReturnStatus == 3)
                {
                    predicate = predicate.And(r => r.IsRefund == false && r.IsRefunding == false);
                }
                //包含从未退款过、曾经退款过(退款已经完成)
                if (search.ReturnStatus == 4)
                {
                    predicate = predicate.And(r => !r.IsRefunding && !r.IsAllRefund);
                }
                //已退款（部分）
                if (search.ReturnStatus == 5)
                {
                    predicate = predicate.And(r => r.IsRefund == true && r.IsAllRefund == false);
                }
            }
            #endregion

            #region 订单支付状态
            if (search.OrderPayStatus.HasValue && search.OrderPayStatus > 0)
            {
                predicate = predicate.And(r => r.OrderPayStatus == search.OrderPayStatus);
            }
            #endregion

            #region 支付方式查询条件处理
            var payTypePredicate = UpdatePayTypePredicate(predicate, search.OwnPayType);
            if (payTypePredicate != null && payTypePredicate.Item1)
            {
                predicate = payTypePredicate.Item2;
            }
            #endregion

            #region 关键字
            if (!string.IsNullOrWhiteSpace(search.Keyword))
            {
                double uid = 0;

                double.TryParse(search.Keyword.Trim(), out uid);

                predicate = predicate.And(r => r.Receiver.Contains(search.Keyword.Trim()) || r.ReceiverPhone.Contains(search.Keyword.Trim()) //收货人昵称、手机号
                                        || r.UID == uid || r.Mobile.Contains(search.Keyword.Trim()));//发货人ID、手机号
            }
            #endregion
            if (!string.IsNullOrWhiteSpace(search.Floor))
            {
                var shopShowConfigList = ShopShowConfigBusiness.GetInstance.GetShopListByFloor(search.MallID, search.Floor);
                var shopIds = shopShowConfigList.Select(x => x.ShopID).ToList();
                predicate = predicate.And(r => shopIds.Contains(r.ShopID));
            }

            if (!string.IsNullOrWhiteSpace(search.OrderTradeNo))
            {
                predicate = predicate.And(r => (r.OrderTradeNo == search.OrderTradeNo && r.OrderTradeNo != null) || (r.TradeRebateNo == search.OrderTradeNo && r.TradeRebateNo != null));
            }

            if (search.ShopIDList != null && search.ShopIDList.Count > 0)
            {
                predicate = predicate.And(x => search.ShopIDList.Contains(x.ShopID));
            }
            return predicate;
        }

        /// <summary>
        /// 获取核销状态查询条件
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="search"></param>
        private Expression<Func<Order, bool>> UseStatusPredicate(Expression<Func<Order, bool>> predicate, OrderSearch search, List<long> mallIds = null)
        {
            if (search.UseStatus == 0)
            {
                return predicate;
            }
            //核销状态只针对 自提与电子券订单
            predicate = predicate.And(x => x.DeliverType != DeliverType.Logistics);
            //按照时间
            var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
            var dFilter = DeliveryCouponRepository.Filter.Where(x => x.CreateTime >= search.StartTime.Value && x.CreateTime <= time);
            if (mallIds != null)
            {
                dFilter = DeliveryCouponRepository.Filter.And(DeliveryCouponRepository.Filter.Where(x => mallIds.Contains(x.MallID)), dFilter);
            }
            if (search.ShopID > 0)
            {
                dFilter = DeliveryCouponRepository.Filter.And(DeliveryCouponRepository.Filter.Where(x => x.ShopID == search.ShopID), dFilter);
            }
            var cFilter = CouponOrderDetailRepository.Filter.Where(x => x.CreateTIme >= search.StartTime.Value && x.CreateTIme <= time);
            if (search.MallID > 0)
            {
                cFilter = CouponOrderDetailRepository.Filter.And(CouponOrderDetailRepository.Filter.Where(x => x.MallID == search.MallID), cFilter);
            }
            if (search.ShopID > 0)
            {
                cFilter = CouponOrderDetailRepository.Filter.And(CouponOrderDetailRepository.Filter.Where(x => x.ShopID == search.ShopID), cFilter);

            }
            if (search.UseStatus == 1)
            {
                dFilter = DeliveryCouponRepository.Filter.And(DeliveryCouponRepository.Filter.Where(x => (int)x.UseStatus <= search.UseStatus), dFilter);
                var orderNos = deliveryCouponRep.GetList(dFilter).Select(x => x.OrderNo).ToList();
                cFilter = CouponOrderDetailRepository.Filter.And(CouponOrderDetailRepository.Filter.Where(x => x.CODetailStatus != CODetailStatus.Used && x.CODetailStatus != CODetailStatus.Returned), cFilter);
                var orderIDs = couponOrderDetailRep.GetListByFilter(cFilter).Select(x => x.OrderID).Distinct().ToList();
                predicate = predicate.And(x => orderNos.Contains(x.OrderNo) || orderIDs.Contains(x.ID));
            }
            else if (search.UseStatus == 2)
            {
                dFilter = DeliveryCouponRepository.Filter.And(DeliveryCouponRepository.Filter.Where(x => (int)x.UseStatus == search.UseStatus), dFilter);
                var orderNos = deliveryCouponRep.GetList(dFilter).Select(x => x.OrderNo).ToList();
                cFilter = CouponOrderDetailRepository.Filter.And(CouponOrderDetailRepository.Filter.Where(x => x.CODetailStatus == CODetailStatus.Used), cFilter);
                var orderIDs = couponOrderDetailRep.GetListByFilter(cFilter).Select(x => x.OrderID).Distinct().ToList() ?? new List<long>();
                predicate = predicate.And(x => orderNos.Contains(x.OrderNo) || orderIDs.Contains(x.ID));
            }
            return predicate;
        }

        /// <summary>
        /// 将PayType拼接到数据库查询条件中
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="ownPayType"></param>
        public Tuple<bool, System.Linq.Expressions.Expression<Func<Order, bool>>> UpdatePayTypePredicate(System.Linq.Expressions.Expression<Func<Order, bool>> predicate, int ownPayType)
        {
            if (ownPayType <= 0)
            {
                return null;
            }
            bool needPredicate = false;
            OwnPayType opt = (OwnPayType)ownPayType;
            List<PayType> payTypeList = PayTypeHelper.GetListByOwnPayType(opt);
            if (payTypeList != null && payTypeList.Count > 0)
            {
                if (opt == OwnPayType.MoneyAndPoint)
                {
                    predicate = predicate.And(r => r.PayType > 0 && r.MemberPay);
                }
                else if (opt == OwnPayType.MemberPoint)
                {
                    predicate = predicate.And(r => r.PayType == PayType.NoSelect && r.MemberPay);
                }
                else
                {
                    predicate = predicate.And(r => payTypeList.Contains(r.PayType));
                }
                needPredicate = true;
            }
            return new Tuple<bool, System.Linq.Expressions.Expression<Func<Order, bool>>>(needPredicate, predicate);
        }

        /// <summary>
        /// 订单获取
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public Result<OrderRoot> Get(long orderID, long mallId, long shopId, CMSUserSModel currentCMSUser, bool isPcl = false, CallerSource source = CallerSource.Shopping, long groupID = 0)
        {
            Result<OrderRoot> result = new Result<OrderRoot>();
            try
            {
                var orderRoot = new OrderRoot();
                using (var work = new OrderUnitOfWork())
                {
                    if (groupID > 0)
                    {
                        orderRoot.Order = work.OrderRep.Get(x => x.ID == orderID && x.GroupID == groupID);
                    }
                    else
                    {
                        orderRoot.Order = work.OrderRep.Get(x => x.ID == orderID && x.MallID == mallId);
                    }

                    if (orderRoot.Order == null)
                    {
                        return Result<OrderRoot>.Error(CodeEnum.ParamError, "参数有错误");
                    }
                    orderRoot.Order.DesensitizeFilter(currentCMSUser, isExport: false, isMc: source == CallerSource.MG);
                    //if (isPcl)
                    //{
                    //    orderRoot.Order = work.OrderRep.Get(x => x.ID == orderID);
                    //}
                    //else if (shopId > 0)
                    //{
                    //    orderRoot.Order = work.OrderRep.Get(x => x.ID == orderID && x.MallID == mallId && x.ShopID == shopId);
                    //}
                    //else
                    //{
                    //    orderRoot.Order = work.OrderRep.Get(x => x.ID == orderID && x.MallID == mallId);
                    //}
                    orderRoot.OrderDetails = work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList();
                    orderRoot.OrderPromotionDetails = new List<OrderPromotionDetail>();
                    var orderDetailIds = orderRoot.OrderDetails.Select(o => o.ID).ToList();
                    orderRoot.OrderPromotionDetails = orderPromotionDetailRep.GetList(o => o.OrderID == orderID && orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order).ToList();

                    if (orderRoot.Order != null)
                    {
                        orderRoot.OrderTrade = work.OrderTradeRep.Get(r => r.ID == orderRoot.Order.OrderTradeID);
                        orderRoot.ReturnOrders = work.Set<ReturnOrder>().Where(r => r.OrderID == orderRoot.Order.ID).ToList();
                        var returnOrderIds = orderRoot.ReturnOrders.Select(o => o.ID).ToList();
                        var returnOrderPromotionDetail = orderPromotionDetailRep.GetList(o => returnOrderIds.Contains(o.ReturnOrderID) && o.Type == OrderPromotionDetailType.OrderBack).ToList();
                        if (orderRoot.OrderPromotionDetails == null || orderRoot.OrderPromotionDetails.Count == 0)
                        {
                            orderRoot.OrderPromotionDetails = new List<OrderPromotionDetail>();
                        }
                        orderRoot.OrderPromotionDetails.AddRange(returnOrderPromotionDetail);
                    }
                    if (source == CallerSource.MG)
                    {
                        FilterPeomotionItem(orderRoot);
                    }
                    orderRoot.IsShowStockup = orderRoot.Order.IsOpenStockUp;


                    #region 获取自提相关信息
                    orderRoot.orderDetailPickUps = orderDetailPickUpRep.GetList(x => x.OrderID == orderID);
                    if (orderRoot.orderDetailPickUps.Count == 0)
                    {
                        orderRoot.orderDetailPickUps = GetOrderDetailPrePickUp(orderRoot.Order, orderRoot.OrderDetails);
                    }
                    orderRoot.LastPickUpTime = orderRoot.orderDetailPickUps?.Where(x => x.PickUpRecords != null).SelectMany(x => x.PickUpRecords)?.OrderByDescending(t => t.CreateTime)?.FirstOrDefault()?.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") ?? null;
                    #endregion

                    if (orderRoot.Order.DeliveryMethod == DeliveryMethodEnum.Online_WxMini)
                    {
                        var orderOnlineDelivery = orderOnlineDeliveryRepo.Get(x => x.OrderID == orderRoot.Order.ID && x.Status == Status.Normal);
                        if (orderOnlineDelivery != null)
                        {
                            orderRoot.OrderOnlineDelivery = ModelConverter.ConvertObject<OrderOnlineDelivery, OrderOnlineDeliveryInfo>(orderOnlineDelivery);
                            orderRoot.OrderOnlineDelivery.CanDelivery = orderRoot.OrderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.Cancel
                                                                         || orderRoot.OrderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.HandCancel
                                                                         || orderRoot.OrderOnlineDelivery.DeliveryStatus == OnlineDeliveryStatus.PickUpFail;
                            if (orderRoot.OrderOnlineDelivery.CanDelivery && orderRoot.Order.OrderStatus != OrderStatus.Accepted)
                            {
                                orderRoot.OrderOnlineDelivery.CanDelivery = false;
                            }
                            orderRoot.DeliveryMethod = orderRoot.Order.DeliveryMethod;
                        }
                    }
                    result.Data = orderRoot;
                }

                #region 获取订单购买商品对应的默认图片
                if (orderRoot.OrderDetails != null && orderRoot.OrderDetails.Count > 0)
                {
                    var ids = orderRoot.OrderDetails.Select(x => x.ProductID);
                    result.Data.PhotoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                }
                #endregion

                //orderRoot.IsMallShop = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(mallId, orderRoot.Order.ShopID)?.Data?.IsMallShop ?? false;
                orderRoot.IsMallShop = orderExpandRep.Get(x => x.OrderID == orderRoot.Order.ID)?.IsMallShop ?? false;

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
        /// <summary>
        /// 优惠明细转换 供第三方使用，目前只有猫管家
        /// </summary>
        /// <param name="orderRoot"></param>
        private void FilterPeomotionItem(OrderRoot orderRoot)
        {
            orderRoot.PromotionItems = new List<PromotionItemModel>();
            orderRoot.ReturnPromotionItems = new List<PromotionItemModel>();
            foreach (var item in orderRoot.OrderPromotionDetails)
            {
                var promotionItems = item.PromotionItems.ToList();

                if (promotionItems.Count > 0)
                {
                    var query = new List<PromotionItemModel>();
                    promotionItems.ForEach(x =>
                    {
                        var PromotionCatetory = GetPromotionCatetory(x.Type);
                        query.Add(new PromotionItemModel
                        {

                            OrderDetailId = item.OrderDetailId,
                            OrderId = item.OrderID,
                            ReturnOrderId = item.ReturnOrderID,
                            PromotionPrice = item.Type == OrderPromotionDetailType.Order ? x.SubPromotionPrice : x.BackPromotionPrice,
                            PromotionType = PromotionCatetory,
                            PromotionName = PromotionCatetory.GetDescription() + "优惠",
                            PromotionPoints = item.Type == OrderPromotionDetailType.Order ? x.SubPromotionPoints : x.BackPromotionPoints,
                        });
                        if (x.Type == PromotionType.PointsCash)
                        {
                            query.Add(new PromotionItemModel
                            {

                                OrderDetailId = item.OrderDetailId,
                                OrderId = item.OrderID,
                                ReturnOrderId = item.ReturnOrderID,
                                PromotionPrice = 0,
                                PromotionType = PromotionCatetory.PointsCashForPoints,
                                PromotionName = PromotionCatetory.PointsCashForPoints.GetDescription(),
                                PromotionPoints = Math.Abs(item.Type == OrderPromotionDetailType.Order ? x.SubPromotionPoints : x.BackPromotionPoints),
                            });
                        }
                    });
                    query = (from a in query
                             group a by a.PromotionType into gp
                             select new PromotionItemModel
                             {
                                 OrderId = gp.Select(o => o.OrderId).FirstOrDefault(),
                                 ReturnOrderId = gp.Select(o => o.ReturnOrderId).FirstOrDefault(),
                                 OrderDetailId = gp.Select(o => o.OrderDetailId).FirstOrDefault(),
                                 PromotionType = gp.Key,
                                 PromotionPrice = gp.Sum(o => o.PromotionPrice),
                                 PromotionName = gp.Select(o => o.PromotionName).FirstOrDefault(),
                                 PromotionPoints = gp.Sum(o => o.PromotionPoints)
                             }).ToList();
                    if (item.Type == OrderPromotionDetailType.Order)
                    { orderRoot.PromotionItems.AddRange(query); }
                    else
                    {
                        orderRoot.ReturnPromotionItems.AddRange(query);
                    }
                }
                else
                {
                    var orderDetail = orderRoot.OrderDetails.FirstOrDefault(o => o.OrderID == item.OrderID && o.ID == item.OrderDetailId);
                    if (orderDetail?.DiscountPoints > 0 || orderDetail?.DiscountPrice > 0)
                    {
                        orderRoot.PromotionItems.Add(new PromotionItemModel
                        {

                            OrderDetailId = item.OrderDetailId,
                            OrderId = item.OrderID,
                            PromotionPrice = orderDetail.DiscountPrice * (orderDetail.Quantity - orderDetail.BackQuantity),
                            PromotionType = PromotionCatetory.Member,
                            PromotionName = PromotionCatetory.Member.GetDescription() + "优惠",
                            PromotionPoints = orderDetail.DiscountPoints * (orderDetail.Quantity - orderDetail.BackQuantity)
                        });

                        if (orderDetail.BackQuantity > 0)
                        {
                            orderRoot.ReturnPromotionItems.Add(new PromotionItemModel
                            {

                                OrderDetailId = item.OrderDetailId,
                                OrderId = item.OrderID,
                                PromotionPrice = orderDetail.DiscountPrice * (orderDetail.Quantity - orderDetail.BackQuantity),
                                PromotionType = PromotionCatetory.Member,
                                PromotionName = PromotionCatetory.Member.GetDescription() + "优惠",
                                PromotionPoints = orderDetail.DiscountPoints * (orderDetail.Quantity - orderDetail.BackQuantity)
                            });
                        }
                    }
                }
            }

        }
        /// <summary>
        /// 枚举PromotionType 转成 PromotionCatetory
        /// </summary>
        /// <param name="promotionType"></param>
        /// <returns></returns>
        public PromotionCatetory GetPromotionCatetory(PromotionType promotionType)
        {

            switch (promotionType)
            {
                case PromotionType.Member:
                    return PromotionCatetory.Member;
                case PromotionType.Vouchers:
                case PromotionType.DiscountCoupon:
                    return PromotionCatetory.Promotion;
                case PromotionType.Seckill:
                    return PromotionCatetory.Seckill;
                case PromotionType.FullMoney:
                case PromotionType.FullQuantity:
                    return PromotionCatetory.MoneyOff;
                case PromotionType.Medal:
                    return PromotionCatetory.Medal;
                case PromotionType.TiktokAcitvityDiscount:
                    return PromotionCatetory.TiktokAcitvity;
                case PromotionType.PointsCash:
                    return PromotionCatetory.PointsCash;
                default:
                    return PromotionCatetory.None;
            }
        }
        /// <summary>
        ///获取所有开通积分商城的商城
        /// </summary>
        /// <param name="groupId">集团ID</param>
        /// <returns></returns>
        public async Task<Result<List<MallInfoModel>>> GetOpenedMalls(long groupId = 0)
        {
            Result<List<MallInfoModel>> result = new Result<List<MallInfoModel>>();
            List<MallInfoModel> malls = new List<MallInfoModel>();
            try
            {
                //if (groupId > 0) {
                //    return await GetGroupMallList(groupId);
                //}
                var MallConfigRep = RepositoryContainer.Resolve<MallConfigRepository>();
                var Configs = MallConfigRep.GetAllPointMall(groupId);

                if (Configs.Count == 0)
                {
                    return Result<List<MallInfoModel>>.Success(malls);
                }
                //var resultMall = MallCardHelper.MallCardOutSideHelper.Any(1, "GetMalls",new List<string>(){});
                var mallRequest = new GetMallListRequest()
                {
                    MallIDList = Configs.Select(r => r.MallID).Distinct().ToList()
                };
                var mallResponse = Mc.Mall.Client.APIClient.GetInstance.GetMallList(mallRequest);
                if (mallResponse.Code == (int)CodeEnum.Success && mallResponse.Data != null)
                {
                    malls.AddRange(mallResponse.Data);
                }


            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }

            result.Data = malls;
            return result;
        }

        /// <summary>
        /// 获取集团下的商场列表
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private async Task<Result<List<MallInfoModel>>> GetGroupMallList(long groupId)
        {
            Result<List<MallInfoModel>> result = new Result<List<MallInfoModel>>();
            List<MallInfoModel> malls = new List<MallInfoModel>();
            var request = new GetGroupMallRequest();
            request.GroupID = groupId;

            try
            {
                var res = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(request);
                if (res.Code != 1)
                {
                    return Result<List<MallInfoModel>>.Success(malls);
                }
                malls = ModelConverter.ConvertObject<List<MallInfoSimpleModel>, List<MallInfoModel>>(res.Data?.List ?? new List<MallInfoSimpleModel>());
            }
            catch (Exception ex)
            {

            }

            return Result<List<MallInfoModel>>.Success(malls);
        }

        //    }

        //    return Result<List<MallInfoModel>>.Success(malls);
        //}

        /// <summary>
        /// 订单快递信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public Result<OrderExpress> OrderExpress(long mallID, long orderID, long returnOrderID, long groupID = 0)
        {
            Result<OrderExpress> result = new Result<OrderExpress>() { Data = new OrderExpress() };
            try
            {
                Order order = null;
                using (UnitOfWork work = new UnitOfWork())
                {
                    if (groupID > 0)
                    {
                        order = work.OrderRep.Get(x => x.ID == orderID && x.GroupID == groupID);
                    }
                    else
                    {
                        order = work.OrderRep.Get(x => x.ID == orderID && x.MallID == mallID);
                    }
                }
                if (order == null)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "未获取到指定订单信息";
                    return result;
                }
                ///京东订单物流，通过接口获取. 京东售后物流，还是通过我们本地去获取
                if (order.ProductSource3TP == Enum.ProductSource3TP.JD && returnOrderID == 0)
                {
                    result = OrderExpressLJDOrder(orderID, order.OrderNo, order.UID);
                    result.Data.IsThirdPartyOrder = true;//标记为第三方订单
                }
                else if (order.ProductSource3TP == Enum.ProductSource3TP.JDCPT && returnOrderID == 0)
                {
                    result = OrderExpressJDCPTOrder(orderID, order.OrderNo, order.MallID, ProductSource3TP.JDCPT);
                    result.Data.IsThirdPartyOrder = true;//标记为第三方订单
                }
                else if (order.ProductSource3TP == Enum.ProductSource3TP.JDWorldwide && returnOrderID == 0)
                {
                    result = OrderExpressJDCPTOrder(orderID, order.OrderNo, order.MallID, ProductSource3TP.JDWorldwide);
                    result.Data.IsThirdPartyOrder = true;//标记为第三方订单
                }
                else if (order.ProductSource3TP == Enum.ProductSource3TP.JDVOP && returnOrderID == 0)
                {
                    result = OrderExpressJDVOPOrder(order.MallID, orderID, order.OrderNo);
                    result.Data.IsThirdPartyOrder = true;//标记为第三方订单
                }
                ///普通订单的物流，需要查询本地数据库
                else
                {
                    result = OrderExpressLocal(orderID, returnOrderID);
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 订单快递信息  - 京东订单
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="expressNumber"></param>
        /// <returns></returns>
        private Result<OrderExpress> OrderExpressLJDOrder(long orderID, string orderNo, long uid)
        {
            Result<OrderExpress> result = new Result<OrderExpress>() { Data = new OrderExpress() };

            var monitorExpressList = orderSkuMappingRep.GetMonitorExpresstByOrderId(orderID, orderNo);

            foreach (var express in monitorExpressList)
            {
                var expressFollows = GetJDLogistics(express.ID, uid);
                result.Data.OrderExpressModelList.Add(new OrderExpressModel()
                {
                    Express = express,
                    ExpressFollows = expressFollows,
                });
            }

            return result;
        }

        /// <summary>
        /// 订单快递信息 - 开普勒订单
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderNo"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private Result<OrderExpress> OrderExpressJDCPTOrder(long orderID, string orderNo, long mallID, ProductSource3TP jdWorldwide)
        {
            Result<OrderExpress> result = new Result<OrderExpress>() { Data = new OrderExpress() };

            var orderSkuMappingList = orderSkuMappingRep.GetList(x => x.OrderID == orderID);
            var cptOrderIds = orderSkuMappingList.Select(x => x.ThirdPartyOrderNo).ToList().Distinct().ToList();

            List<Tuple<string, string, List<ExpressFollow>>> list = new List<Tuple<string, string, List<ExpressFollow>>>();
            foreach (var cptOrderId in cptOrderIds)
            {
                var _list = ExpressBusiness.GetInstance.GetJDCPTExpress(Convert.ToInt64(cptOrderId), mallID, jdWorldwide);
                if (_list.Count > 0)
                {
                    list.AddRange(_list);
                }
            }

            for (int i = 0; i < list.Count; i++)
            {

                result.Data.OrderExpressModelList.Add(new OrderExpressModel()
                {
                    Express = new Express()
                    {
                        ID = i,
                        OrderID = orderID,
                        OrderNo = orderNo,
                        CompanyName = string.IsNullOrEmpty(list[i].Item2) ? "京东快递" + i : list[i].Item2,
                        CompanyCode = "jdzy",
                        ExpressNumber = list[i].Item1
                    },
                    ExpressFollows = list[i].Item3,
                });
            }

            return result;
        }

        /// <summary>
        /// 订单快递信息 - VOP订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderID"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        private Result<OrderExpress> OrderExpressJDVOPOrder(long mallId, long orderID, string orderNo)
        {
            Result<OrderExpress> result = new Result<OrderExpress>() { Data = new OrderExpress() };

            var orderSkuMappingList = orderSkuMappingRep.GetList(x => x.OrderID == orderID);
            var cptOrderIds = orderSkuMappingList.Select(x => x.ThirdPartyOrderNo).ToList().Distinct().ToList();

            List<Tuple<string, string, List<ExpressFollow>>> list = new List<Tuple<string, string, List<ExpressFollow>>>();
            foreach (var cptOrderId in cptOrderIds)
            {
                var _list = ExpressBusiness.GetInstance.GetJDVOPExpress(mallId, Convert.ToInt64(cptOrderId));
                if (_list.Count > 0)
                {
                    list.AddRange(_list);
                }
            }

            for (int i = 0; i < list.Count; i++)
            {

                result.Data.OrderExpressModelList.Add(new OrderExpressModel()
                {
                    Express = new Express()
                    {
                        ID = i,
                        OrderID = orderID,
                        OrderNo = orderNo,
                        CompanyName = string.IsNullOrEmpty(list[i].Item2) ? "京东快递" + i : list[i].Item2,
                        CompanyCode = "jdzy",
                        ExpressNumber = list[i].Item1
                    },
                    ExpressFollows = list[i].Item3,
                });
            }

            return result;
        }

        /// <summary>
        /// 获取京东订单的物流跟踪信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private List<ExpressFollow> GetJDLogistics(long jdOrderNo, long uid)
        {
            List<ExpressFollow> jdexpreessFollows = new List<ExpressFollow>();

            LogisticsQueryRequest request = new LogisticsQueryRequest(uid)
            {
                orderNo = jdOrderNo.ToString(),
            };

            var response = JDOrderService.GetInstance.InvokeJDAPI<LogisticsQueryResponse>(request, JDUrlConfig.LogisticsQuery);

            if (response.success)
            {
                var waybiilCode = response.value.waybillCode[0];//默认取第一条


                foreach (var orderTrack in response.value.orderTrack)
                {
                    ExpressFollow expreeFollow = new ExpressFollow()
                    {
                        ExpressID = jdOrderNo,
                        CompanyCode = "jdzy",
                        CompanyName = waybiilCode.carrier,
                        ExpressNumber = waybiilCode.deliveryOrderId,
                        FollowTime = Convert.ToDateTime(orderTrack.msgTime),
                        ExpressContext = orderTrack.content,
                        CreateTime = DateTime.Now,
                    };

                    jdexpreessFollows.Add(expreeFollow);
                }
            }

            return jdexpreessFollows.OrderByDescending(x => x.FollowTime).ToList();
        }

        /// <summary>
        /// 订单快递信息  - 本地
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="expressNumber"></param>
        /// <returns></returns>
        private Result<OrderExpress> OrderExpressLocal(long orderID, long returnOrderID)
        {
            Result<OrderExpress> result = new Result<OrderExpress>() { Data = new OrderExpress() };

            var ExpressList = expressRep.GetList(r => r.OrderID == orderID && r.SourceType == Enum.Express.SourceType.Shopping);

            ExpressList = ExpressList.Where(x => x.ReturnOrderID == returnOrderID).ToList();

            foreach (var express in ExpressList)
            {
                var expressFollows = expressFollowRep.GetList(r => r.ExpressID == express.ID).OrderByDescending(r => r.FollowTime).ToList();
                result.Data.OrderExpressModelList.Add(new OrderExpressModel()
                {
                    Express = express,
                    ExpressFollows = expressFollows,
                });
            }

            return result;
        }

        /// <summary>
        /// 订单快递信息 CMSV2
        /// </summary>
        /// <param name="code"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public Result OrderExpressOld(string code, string number)
        {
            Result<OrderExpress> result = new Result<OrderExpress>() { Data = new OrderExpress() };
            try
            {
                var rep1 = RepositoryContainer.Resolve<ExpressFollowRepository>();
                //result.Data.ExpressFollows = rep1.GetList(r => r.ExpressNumber == number && r.CompanyCode == code).OrderByDescending(r => r.FollowTime).ToList();
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 订单评价
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public Result<OrderComment> OrderComment(long mallID, long orderID, CMSUserSModel currentCMSUser)
        {
            Result<OrderComment> result = new Result<OrderComment>();
            try
            {
                var orderComment = new OrderComment();
                using (var work = new OrderUnitOfWork())
                {
                    orderComment.Order = work.OrderRep.Get(x => x.ID == orderID && x.MallID == mallID);
                    if (orderComment.Order == null)
                    {
                        return Result<OrderComment>.Error(CodeEnum.ParamError, "未查询到指定订单数据");
                    }
                    if (orderComment.Order != null && orderComment.Order.IsComment)
                    {
                        var details = work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList();
                        var comments = new CommentRepository().GetList(r => r.OrderID == orderID).ToList();
                        orderComment.OrderDetails = details;
                        orderComment.Comments = comments;
                        foreach (var comnmont in comments)
                        {
                            comnmont.DesensitizeFilter(currentCMSUser, false);
                        }
                    }
                    result.Data = orderComment;
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }


        /// <summary>
        ///  公共商品库层，订单列表页，添加订单备注
        /// </summary>
        /// <param name="order"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result AddOrUpdateOrderNote(Order order, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(order.ID, user);
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    var orderEntity = work.OrderRep.Get(order.ID);

                    #region 基础数据校验

                    if (orderEntity == null)
                    {
                        throw new Exception("订单不存在");
                    }

                    #endregion

                    orderEntity.Note = order.Note;

                    orderEntity.UpdateTime = DateTime.Now;
                    orderEntity.Updator = user.Name;
                    orderEntity.UpdatorID = user.ID;

                    work.OrderRep.Update(orderEntity);
                    work.Save();
                }
                historyBusiness.AddNew();
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        ///  发货（订单状态为已受理Accepted）
        ///  发货后，添加物流(订单状态为已经发货Send)
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result Send(OrderUpdate orderUpdate, CMSUserSModel user)
        {
            var result = new Result();

            List<long> joinedExpressIDs = new List<long>();
            var service = new ExpressService();
            try
            {
                orderUpdate.Vaild();
                var CompanyIDs = orderUpdate.OrderSend.Select(x => x.ExpressCompanyID).Distinct().ToList();
                var ExpressCompanyList = expressCompanyRep.GetList(x => CompanyIDs.Contains(x.ID)).ToList();
                foreach (var item in orderUpdate.OrderSend)
                {
                    if (string.IsNullOrWhiteSpace(item.ExpressNo))
                    {
                        result.Code = CodeEnum.Error;
                        result.SetException(new Exception("快递单号不能为空"));
                        return result;
                    }
                    if (ExpressCompanyList.FirstOrDefault(x => item.ExpressCompanyID == x.ID)?.CompanyCode == "SendByShop")
                    {
                        continue;
                    }
                    var res = RegexHelper.CheckExpressNbr(item.ExpressNo);
                    if (!res.Item1)
                    {
                        result.Code = CodeEnum.Error;
                        result.SetException(new Exception("快递单号填写不正确，请检查！"));
                        return result;
                    }
                    item.ExpressNo = res.Item2;
                }
                bool locked = rep_Redis.LockeTake(orderUpdate.OrderID + "", "OrderSend");
                if (!locked)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("订单正在处理，请稍后"));
                    return result;
                }
                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(orderUpdate.OrderID, user);
                var needPushToIms = false;//是否需要推送到IMS
                Order order = null;
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    order = work.OrderRep.Get(x => x.ID == orderUpdate.OrderID && x.MallID == orderUpdate.MallID); ;
                }
                #region 基础数据校验

                if (order == null)
                {
                    throw new Exception("订单不存在");
                }
                if (orderUpdate.GroupID > 0 && order.GroupID != orderUpdate.GroupID)
                {
                    result.SetErrorMsg("当前无操作权限");
                    return result;
                }
                if (order.OrderStatus != OrderStatus.Accepted && order.OrderStatus != OrderStatus.Send)
                {
                    throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                }
                if (order.OrderStatus == OrderStatus.Accepted)
                {
                    needPushToIms = true;//只有订单状态为已受理，即第一次发货时，才会推送IMS消息
                }
                if (order.IsRefunding)
                {
                    throw new Exception("订单存在未完成中的退款单");
                }
                if (order.IsAllRefund)
                {
                    throw new Exception("该笔订单已经全部退款完成");
                }
                if (order.ProductSource3TP == ProductSource3TP.JD || order.ProductSource3TP == ProductSource3TP.JDCPT || order.ProductSource3TP == ProductSource3TP.JDVOP)
                {
                    throw new Exception("京东订单不支持自主发货");
                }

                #endregion

                #region 物流公司+物流单号 重复性判断

                var ExpressList = expressRep.GetList(x => x.OrderID == orderUpdate.OrderID && x.SourceType == Enum.Express.SourceType.Shopping);

                foreach (var OrderSend in orderUpdate.OrderSend)
                {
                    var company = ExpressCompanyList.Where(ec => ec.ID == OrderSend.ExpressCompanyID).FirstOrDefault();

                    var exsitExpress = ExpressList.Where(x => x.ExpressNumber == OrderSend.ExpressNo && x.CompanyCode == company.CompanyCode).FirstOrDefault();

                    if (exsitExpress != null)
                    {
                        throw new Exception("存在相当物流公司的相同物流单号");
                    }

                    var sameOrderSend = orderUpdate.OrderSend.Where(x => x.ExpressCompanyID == OrderSend.ExpressCompanyID && x.ExpressNo == OrderSend.ExpressNo).ToList();

                    if (sameOrderSend.Count > 1)
                    {
                        throw new Exception("存在相当物流公司的相同物流单号");
                    }
                }

                #endregion

                #region 昂捷出库确认
                if (order.ProductSource3TP == ProductSource3TP.RMIS)
                {
                    var orderOutRes = RMIS_SalesOrderOut(order);
                    if (orderOutRes.Code != CodeEnum.Success)
                    {
                        throw new Exception("昂捷订单出库失败： " + orderOutRes.Message);
                    }
                }
                #endregion

                var orderDelivery = orderOnlineDeliveryRepo.GetOne(order.ID);
                //由线上单转成普通定制
                if (order.DeliveryMethod != DeliveryMethodEnum.Normal &&
                    (orderDelivery == null || orderDelivery.DeliveryStatus == OnlineDeliveryStatus.Cancel
                    || orderDelivery.DeliveryStatus == OnlineDeliveryStatus.HandCancel || orderDelivery.DeliveryStatus == OnlineDeliveryStatus.PickUpFail))
                {
                    order.DeliveryMethod = DeliveryMethodEnum.Normal;
                    //失败后，把刚加入进去的express删除
                    service.DeleteSpecfiedExpress(orderUpdate.OrderID);
                }

                #region 访问快递接口
                Express express = new Express();
                foreach (var OrderSend in orderUpdate.OrderSend)
                {
                    var company = ExpressCompanyList.Where(ec => ec.ID == OrderSend.ExpressCompanyID).FirstOrDefault();

                    express = service.AddExpress(order, company, OrderSend.ExpressNo, user.ID, user.Name);
                    express.Updator = user.Name;
                    express.UpdatorID = user.ID;
                    joinedExpressIDs.Add(express.ID);
                    expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(order.MallID, express.ID, order.ReceiverPhone));
                    //ShoppingMall.General.Helper.SubscribeKuaidi100(express);
                    service.Success(express);
                    #endregion

                }

                order.OrderStatus = OrderStatus.Send;
                order.LogisticsStatus = LogisticsStatus.Sent;
                order.ShipTime = DateTime.Now;
                order.UpdateTime = DateTime.Now;
                order.Updator = user.Name;
                order.UpdatorID = user.ID;

                //默认将最后一条记录记录到订单中,当且仅当订单未记录过物流信息
                if (express != null && order.ExpressNumber != express.ExpressNumber)
                {
                    order.ExpressComCode = express.CompanyCode;
                    order.ExpressComName = express.CompanyName;
                    order.ExpressNumber = express.ExpressNumber;
                }
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.Update(order);
                    work.Save();
                }

                #region 非自提订单发货推送消息
                ClientMessageTaskBusiness.GetInstance.AddTaskForOrderDelivery(order);
                #endregion

                #region 发货成功后，推送IMS消息

                if (needPushToIms)
                {
                    IMSMessageTaskBusiness.GetInstance.OrderSendToIMS(order);
                }

                #endregion

                historyBusiness.AddOneOrderHistory(order.ID, order.UID, order.UserName, "猫酷订单后台发货", OrderOperateType.Order_Send);

                historyBusiness.AddNew();
                rep_Redis.LockRelease(orderUpdate.OrderID + "", "OrderSend");
            }
            catch (Exception ex)
            {
                rep_Redis.LockRelease(orderUpdate.OrderID + "", "OrderSend");
                //失败后，把刚加入进去的express删除
                service.DeleteSpecfiedExpress(orderUpdate.OrderID, joinedExpressIDs);
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 昂捷订单出库确认
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <returns></returns>
        private Result RMIS_SalesOrderOut(Order order)
        {
            Result result = new Result() { };
            //如果已经发货 昂捷订单不再出库确认，防止昂捷侧手动发货
            if (order.LogisticsStatus == LogisticsStatus.Sent)
            {
                return result;
            }
            // 检验 昂捷那边是否已经发货
            var res = RMIS_OrderService.GetInstance.RMIS_GetSalesOrderStatus<List<RMIS_GetOrderStatusModel>>(order.MallID, new List<string>
            {
                RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo)
            });
            if (!res.IsSuccess)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
            }
            //判断昂捷侧是否已经发货
            var statusList = new List<string>() { "2", "3", "5", "7" };
            if (statusList.Contains(res.ObjectData.FirstOrDefault().cStatus))
            {
                return result;
            }

            RMIS_INOUT_STORERequest request = new RMIS_INOUT_STORERequest()
            {
                sid = RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo)
            };

            var response = RMIS_OrderService.GetInstance.InvokeRMISAPI<object>(order.MallID, request, RMISApiUrl.PRODUCT_STORE_ENTRY_OR_OUT);

            if (!response.IsSuccess)
            {
                result.Code = CodeEnum.Error;
                result.Message = response.Message;
            }

            return result;
        }


        /// <summary>
        /// 用于开普勒订单MQ接受失败后的异常处理，一键将订单置已发货状态
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result JDCPTManulSend(OrderUpdate orderUpdate, CMSUserSModel user)
        {
            var result = new Result();

            try
            {
                var historyBusiness = new OrderHistoryBusiness();
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderUpdate.OrderID);

                    #region 基础数据校验

                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }
                    if (order.OrderStatus != OrderStatus.Accepted || order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.UnPayed || order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Payed)
                    {
                        //开普勒订单只有已受理状态才能手动发货状态
                        throw new Exception("订单状态异常,仅已受理且第三方订单未支付、已支付下才能使用该功能");
                    }
                    if (order.IsRefunding)
                    {
                        throw new Exception("订单存在未完成中的退款单");
                    }
                    if (order.IsAllRefund)
                    {
                        throw new Exception("该笔订单已经全部退款完成");
                    }
                    if (order.ProductSource3TP != ProductSource3TP.JDCPT && order.ProductSource3TP != ProductSource3TP.JDVOP)
                    {
                        throw new Exception("该功能目前仅用于修复开普勒订单或者VOP订单");
                    }
                    #endregion

                    var skuMapplingList = orderSkuMappingRep.GetList(x => x.OrderID == orderUpdate.OrderID);
                    orderSkuMappingRep.UpdateMany(x => x.OrderID == orderUpdate.OrderID, u => u.Set(x => x.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Send));

                    order.OrderStatus = OrderStatus.Send;
                    order.LogisticsStatus = LogisticsStatus.Sent;
                    order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Send;//更新第三方订单状态
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = user.Name;
                    order.UpdatorID = user.ID;

                    //默认将最后一条记录记录到订单中,当且仅当订单未记录过物流信息
                    order.ExpressComCode = "jdcpt";
                    order.ExpressComName = "京东自营";
                    order.ExpressNumber = "京东自营";

                    work.OrderRep.Update(order);
                    work.Save();

                    string logCommment = GetLogComment(order.ProductSource3TP);
                    historyBusiness.AddOneOrderHistory(order.ID, order.UID, order.UserName, logCommment, OrderOperateType.Order_Send);
                }
            }
            catch (Exception ex)
            {

                result.SetException(ex);
            }
            return result;
        }

        private string GetLogComment(ProductSource3TP productSource3TP)
        {
            switch (productSource3TP)
            {
                case ProductSource3TP.JDCPT:
                    return "开普勒订单后台手动发货";
                case ProductSource3TP.JDWorldwide:
                    return "京东全球购订单后台手动发货";
                case ProductSource3TP.JDVOP:
                    return "VOP订单后台手动发货";
                default:
                    return "手动发货";
            }
        }

        /// <summary>
        /// 京东速配物流
        /// </summary>
        /// <param name="orderJDSend"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result JDSend(OrderJDSend orderJDSend, CMSUserSModel user)
        {
            var result = new Result();

            var service = new ExpressService();
            try
            {
                orderJDSend.Vaild();
                bool locked = rep_Redis.LockeTake(orderJDSend.OrderID + "", "OrderSend");
                if (!locked)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("订单正在处理，请稍后"));
                    return result;
                }

                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(orderJDSend.OrderID, user);
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderJDSend.OrderID);

                    #region 基础数据校验

                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }
                    if (order.TransportFormType != TransportFormType.JDSend)
                    {
                        throw new Exception("该笔订单不支持京东速配");
                    }
                    if (order.OrderStatus != OrderStatus.Accepted)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                    }
                    if (order.IsRefunding)
                    {
                        throw new Exception("订单存在未完成中的退款单");
                    }
                    if (order.IsAllRefund)
                    {
                        throw new Exception("该笔订单已经全部退款完成");
                    }
                    //只有未下单、取货失败，创建失败，超时,取消订单时，才能下单
                    if (order.JDSendStatus != JDSendStatus.PickUpFailed && order.JDSendStatus != JDSendStatus.TimeOut && order.JDSendStatus != JDSendStatus.CreateFail && order.JDSendStatus != JDSendStatus.None && order.JDSendStatus != JDSendStatus.Canceled)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.JDSendStatus.GetDescription());
                    }
                    #endregion

                    #region 整合商品明细

                    var OrderDetails = work.OrderDetailRep.GetList(r => r.OrderID == order.ID && r.IsAllRefund == false).ToList();
                    var productNameSum = string.Join(",", OrderDetails.Select(x => x.ProductName).ToList());
                    productNameSum = productNameSum.Length > 80 ? productNameSum.Substring(0, 80) : productNameSum; //京东支持100

                    List<ProductDetailDTO> ProductDetailDTOList = new List<ProductDetailDTO>();

                    OrderDetails.ForEach(x =>
                    {
                        ProductDetailDTOList.Add(new ProductDetailDTO()
                        {
                            ProductName = x.ProductName,
                            ProductCount = x.Quantity - x.BackQuantity,
                        });
                    });

                    #endregion

                    #region 获取商户的京东速配配置信息
                    var jdsendConfig = JDSendConfigRep.GetByMallIDShopID(order.MallID, order.ShopID);

                    if (jdsendConfig == null)
                    {
                        throw new Exception("请先到运费管理菜单配置京东速配相关信息");
                    }

                    #endregion

                    #region 获取用户收获地址的经纬度坐标
                    GeoCodeResponse userAddressInfo = GISService.GetInstance.InvokeGeoCoder(order.Address());

                    if (userAddressInfo.status != 0)
                    {
                        throw new Exception("地址无法解析，请联系猫酷，修改用户地址。错误代码：" + userAddressInfo.message);
                    }

                    #endregion

                    //order.JDSendRetryCount = 0;//重新下单时，重试次数不能重置为0，否则无法下单
                    order.OrderStatus = OrderStatus.Send;
                    order.LogisticsStatus = LogisticsStatus.Sent;
                    order.JDSendStatus = JDSendStatus.None;//未创建状态
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = user.Name;
                    order.UpdatorID = user.ID;

                    work.OrderRep.Update(order);
                    work.Save();

                    #region 记录京东速配下单数据，用于后台下单任务或者超时重新下单
                    JDSendCreateHistory JDSendCreateHistory = new JDSendCreateHistory()
                    {
                        MallID = order.MallID,
                        ShopID = order.ShopID,
                        UserID = user.ID,
                        UserName = user.Name,
                        OrderID = order.ID,
                        WaybillCount = orderJDSend.WaybillCount,
                        Weight = orderJDSend.Weight,
                        Volume = orderJDSend.Volume,
                        PickUpStartTime = orderJDSend.PickUpStartTime,
                        PickUpEndTime = orderJDSend.PickUpStartTime.Value.AddHours(6),//由预约提货时间开始+6小时作为预约提货时间结束
                        ExpectFinishTime = orderJDSend.ExpectFinishTime,
                        GoodsType = orderJDSend.GoodsType,
                        UserLongitude = userAddressInfo.result.location.lng.ToString(),
                        UserLatitude = userAddressInfo.result.location.lat.ToString(),
                        ShopAddress = jdsendConfig.ShopAddress,
                        ContactName = jdsendConfig.ContactName,
                        ContactPhone = jdsendConfig.ContactPhone,
                        ShopLongitude = jdsendConfig.Longitude,
                        ShopLatitude = jdsendConfig.Latitude,
                        CoordinateType = jdsendConfig.CoordinateType,
                        productNameSum = productNameSum
                    };
                    JDSendCreateHistoryRepo.Insert(JDSendCreateHistory);

                    #endregion

                    historyBusiness.AddNew();
                }
                rep_Redis.LockRelease(orderJDSend.OrderID + "", "OrderSend");
            }
            catch (Exception ex)
            {
                rep_Redis.LockRelease(orderJDSend.OrderID + "", "OrderSend");
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 京东速配物流
        /// </summary>
        /// <param name="orderJDSend"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result JDSendCancel(OrderJDSendCancel orderJDSendCancel, CMSUserSModel user)
        {
            var result = new Result();

            var service = new ExpressService();
            try
            {
                orderJDSendCancel.Vaild();

                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(orderJDSendCancel.OrderID, user);
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderJDSendCancel.OrderID);

                    #region 基础数据校验

                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }
                    if (order.OrderStatus != OrderStatus.Send)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                    }
                    if (order.TransportFormType != TransportFormType.JDSend)
                    {
                        throw new Exception("仅支持京东速配订单取消订单");
                    }
                    if (order.IsRefunding)
                    {
                        throw new Exception("订单存在未完成中的退款单");
                    }
                    if (order.IsAllRefund)
                    {
                        throw new Exception("该笔订单已经全部退款完成");
                    }

                    if (order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.None
                       && order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.Created
                       && order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.Graped
                       && !(order.JDSendStatus == ShoppingMall.Enum.JDSendStatus.TimeOut && order.JDSendRetryCount >= 3)
                       && order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.OnShop
                       && order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.PickUpFailed)
                    {
                        throw new Exception("京东订单状态状态异常,现状态:" + order.JDSendStatus.GetDescription());
                    }

                    #endregion

                    #region 取消下单任务
                    var jdSendHistory = JDSendCreateHistoryRepo.Get(x => x.OrderID == orderJDSendCancel.OrderID,
                            sortExp: x => x.CreateTime, sortType: SortType.Descending);
                    if (jdSendHistory != null)
                    {
                        JDSendCreateHistoryRepo.FindOneAndUpdate(x => x.ID == jdSendHistory.ID, u => u.Set(x => x.JDSendStatus, JDSendStatus.Canceled)
                                    .Set(x => x.JDSendMark, "京东速配已取消"));
                    }

                    #endregion

                    #region 取消京东速配单
                    if (!string.IsNullOrEmpty(order.ExpressComCode) && order.JDSendStatus != JDSendStatus.None && order.JDSendRetryCount > 0)
                    {
                        var shopCompact = MallShopBusiness.GetInstance.GetShopCompact(order.MallID, order.ShopID);

                        JDSendCancelRequest request = new JDSendCancelRequest()
                        {
                            waybillCode = order.ExpressNumber,
                            vendorOrderCode = order.ID.ToString() + (order.JDSendRetryCount - 1).ToString(),
                            operatorName = shopCompact.Data.MallName,
                            vendorCode = BusinessConfig.VendorCode,
                            cancelReasonId = 1,
                            cancelReasonTxt = "用户取消下单",
                            pin = "111"
                        };

                        var cancelResponse = JDSendService.GetInstance.InvokeJDSendAPI<JDSendCanceResponse>(request, JDUrlConfig.JDSendCancel, false);

                        if (cancelResponse.response.content.statusCode != 0)
                        {
                            throw new Exception(cancelResponse.response.content.statusMessage.ToString());
                        }
                    }
                    #endregion

                    order.OrderStatus = OrderStatus.Accepted;
                    order.LogisticsStatus = LogisticsStatus.UnSend;
                    order.JDSendStatus = JDSendStatus.Canceled;//取消状态
                    order.JDSendMark = "京东速配已取消";
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = user.Name;
                    order.UpdatorID = user.ID;

                    work.OrderRep.Update(order);
                    work.Save();

                    historyBusiness.AddNew();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 更新物流单号
        /// </summary>
        /// <param name="orderUpdateExpress"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdateExpress(OrderUpdateExpress orderUpdateExpress, CMSUserSModel user)
        {
            var result = new Result();
            List<long> joinedExpressIDs = new List<long>();
            var service = new ExpressService();
            try
            {
                orderUpdateExpress.Vaild();
                var NewExpressCompany = expressCompanyRep.Get(x => x.ID == orderUpdateExpress.NewOrderSend.ExpressCompanyID);
                if (NewExpressCompany?.CompanyCode != "SendByShop")
                {
                    var res = RegexHelper.CheckExpressNbr(orderUpdateExpress.NewOrderSend.ExpressNo);
                    if (!res.Item1)
                    {
                        result.SetError("快递单号有误");
                        return result;
                    }
                    orderUpdateExpress.NewOrderSend.ExpressNo = res.Item2;
                }
                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(orderUpdateExpress.OrderID, user);
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    Order order = null;
                    order = work.OrderRep.Get(x => x.MallID == orderUpdateExpress.MallID && x.ID == orderUpdateExpress.OrderID);

                    #region 基础数据校验

                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }
                    if (orderUpdateExpress.GroupID > 0 && order.GroupID != orderUpdateExpress.GroupID)
                    {
                        result.SetErrorMsg("当前无操作权限");
                        return result;
                    }

                    if (order.OrderStatus != OrderStatus.Accepted && order.OrderStatus != OrderStatus.Send)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                    }
                    if (order.IsRefunding)
                    {
                        throw new Exception("订单存在未完成中的退款单");
                    }
                    if (order.IsAllRefund)
                    {
                        throw new Exception("该笔订单已经全部退款完成");
                    }

                    #endregion

                    #region 物流公司+物流单号 重复性判断

                    var ExpressList = expressRep.GetList(x => x.OrderID == orderUpdateExpress.OrderID);

                    var exsitExpress = ExpressList.Where(x => x.ExpressNumber == orderUpdateExpress.NewOrderSend.ExpressNo && x.CompanyCode == NewExpressCompany.CompanyCode).FirstOrDefault();

                    if (exsitExpress != null)
                    {
                        throw new Exception("存在相当物流公司的相同物流单号");
                    }

                    #endregion

                    #region 访问快递接口
                    Express express = new Express();
                    express = service.AddExpress(order, NewExpressCompany, orderUpdateExpress.NewOrderSend.ExpressNo, user.ID, user.Name);

                    express.Updator = user.Name;
                    express.UpdatorID = user.ID;
                    joinedExpressIDs.Add(express.ID);
                    expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(order.MallID, express.ID, order.ReceiverPhone));
                    //ShoppingMall.General.Helper.SubscribeKuaidi100(express);
                    service.Success(express);
                    #endregion

                    #region 如果变更的是C端默认展示物流信息，则更新Order表
                    var oldexpress = ExpressList.Where(x => x.ID == orderUpdateExpress.OldExpressID).FirstOrDefault();
                    if (oldexpress != null && order.ExpressNumber == oldexpress.ExpressNumber)
                    {
                        order.ExpressComCode = express.CompanyCode;
                        order.ExpressComName = express.CompanyName;
                        order.ExpressNumber = express.ExpressNumber;
                    }
                    order.UpdateTime = DateTime.Now;
                    order.Updator = user.Name;
                    order.UpdatorID = user.ID;

                    work.OrderRep.Update(order);

                    #endregion

                    #region 删除原物流信息

                    service.DeleteOldExpress(orderUpdateExpress.OrderID, orderUpdateExpress.OldExpressID);

                    #endregion

                    work.Save();
                }
                historyBusiness.AddNew();
            }
            catch (Exception ex)
            {
                //失败后，把刚加入进去的express删除
                service.DeleteSpecfiedExpress(orderUpdateExpress.OrderID, joinedExpressIDs);
                result.SetException(ex);
            }

            return result;
        }

        /// <summary>
        ///  确认订单
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        public Result Accept(OrderUpdate orderUpdate, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    result = OrderAccept(work, orderUpdate.OrderID, orderUpdate.MallID, orderUpdate.GroupID, user);
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 订单受理
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result OrderAccept(OrderUnitOfWork work, long orderID, long mallId, long groupID, CMSUserSModel user)
        {
            var result = new Result();
            var historyBusiness = new OrderHistoryBusiness();
            historyBusiness.AddOld(orderID, user);
            //var order = work.OrderRep.Get(x => x.ID == orderID && x.MallID == mallId);//公共层有问题
            var order = work.OrderRep.Get(x => x.ID == orderID);
            if (order == null)
            {
                result.SetErrorMsg("订单不存在");
                return result;
            }
            if (groupID > 0 && order.GroupID != groupID)
            {
                result.SetErrorMsg("当前无操作权限");
                return result;
            }
            if (groupID > 0 && order.SourceMallID > 0)
            {
                result.SetErrorMsg("当前无操作权限");
                return result;
            }
            if (order.OrderStatus == OrderStatus.Accepted)
            {
                result.SetErrorMsg("订单已受理");
                return result;
            }
            if (order.OrderStatus != OrderStatus.Payed)
            {
                result.SetErrorMsg("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                return result;
            }
            if (order.IsRefunding)
            {
                result.SetErrorMsg("订单存在未完成中的退款单");
                return result;
            }
            if (order.IsAllRefund)
            {
                result.SetErrorMsg("该笔订单已经全部退款完成");
                return result;
            }
            #region 拼团
            var res = DeliveryCouponBusiness.GetInstance.CheckGroupOrder(order);
            if (res.Code != CodeEnum.Success)
            {
                throw res.Exception;
            }
            #endregion

            order.OrderStatus = OrderStatus.Accepted;

            order.UpdateTime = DateTime.Now;
            order.UpdatorID = user.ID;
            order.Updator = user.Name;
            work.OrderRep.Update(order);


            //如果是自提 保存自提订单的自提信息
            if (order.DeliverType == DeliverType.StorePickup)
            {
                var orderDetails = work.OrderDetailRep.GetList(o => o.OrderID == order.ID && o.Quantity - o.BackQuantity != 0 && o.OrderMode == OrderMode.Order);
                SaveOrderDetailPickUp(order, orderDetails.ToList(), user);
            }
            work.Save();
            historyBusiness.AddNew();
            historyBusiness.AddOneOrderHistory(order.ID, user.ID, user.Name, "猫酷订单受理", OrderOperateType.Order_Accept);

            #region 自提订单 开启备货后 需要给C端用户推送消息
            if (order.DeliverType == DeliverType.StorePickup && order.IsOpenStockUp)
            {
                ClientMessageTaskBusiness.GetInstance.AddTask(order);
            }
            #endregion

            #region 昂捷自提订单 受理后 确认出库
            RMISOrderBusiness.GetInstance.AddRMISInOutStoreTask(order);
            #endregion

            #region 非自提订单受理推送消息
            if (order.DeliverType != DeliverType.StorePickup)
            {
                ClientMessageTaskBusiness.GetInstance.AddTaskForOrderAccept(order);
            }
            #endregion
            return result;
        }

        private void SaveOrderDetailPickUp(Order order, IEnumerable<OrderDetail> orderDetails, CMSUserSModel user)
        {
            //去除退款明细
            var productIds = orderDetails.Select(o => o.ProductID);
            var pickUpConfigs = ProductPickUpConfigBussiness.GetInstance.GetList(productIds);
            //如果没有自提配置也需要保存自提明细 只是永远不会过期
            //if (pickUpConfigs == null || pickUpConfigs.Count == 0)
            //{
            //    return;
            //}
            var orderIDs = orderDetails.Select(o => o.OrderID).Distinct().ToList();
            var orderDetailIDs = orderDetails.Select(o => o.ID).Distinct().ToList();
            List<OrderDetailPickUp> orderDetailPickUps = orderDetailPickUpRep.GetList(o => orderDetailIDs.Contains(o.OrderDetailID) && orderIDs.Contains(o.OrderID));
            var list = new List<OrderDetailPickUp>();
            var coupon = deliveryCouponRep.Get(o => o.OrderID == orderDetails.FirstOrDefault().OrderID) ?? new DeliveryCoupon();

            var prePickUpRecords = orderPrePickUpRecordRep.GetRecords(order.MallID, order.OrderTradeID);
            if (order.OrderType == OrderType.TakeOut)
            {
                AddOrderPickUpDetailForRepast(order, coupon, orderDetails, prePickUpRecords, orderDetailPickUps, user);
                return;
            }

            DateTime? TimeExp = null;
            var ids = pickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            if (prePickUpRecords.Count > 0)
            {
                ids.AddRange(prePickUpRecords.Select(x => x.PickUpAddrID).ToList());
            }
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(ids);
            foreach (var item in orderDetails)
            {
                #region 如果已经存在自提明细 不在保存（主要是备货按钮开启关闭切换 导致）
                OrderDetailPickUp orderDetailPickUp = orderDetailPickUps.FirstOrDefault(o => o.OrderID == item.OrderID && o.OrderDetailID == item.ID);
                //虽然有明细但是不一定 设置了自提过期时间等信息
                if (orderDetailPickUp != null && orderDetailPickUp.Time > 0)
                {
                    continue;
                }
                #endregion

                //备货之前已经全部退款后 不生成 自提明细
                if (item.Quantity == item.BackQuantity)
                {
                    continue;
                }
                TimeExp = null;
                var config = pickUpConfigs.FirstOrDefault(o => o.ProductID == item.ProductID) ?? new ProductPickUpConfig();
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
                    var prePickUpModel = prePickUpRecords.FirstOrDefault(x => x.ProductID == item.ProductID);
                    if (prePickUpModel == null) { continue; }
                    //preStartTime = TimeSpan.Parse(prePickUpModel.PickUpStartTime);
                    //preEndTime = TimeSpan.Parse(prePickUpModel.PickUpEndTime);
                    //prePickUpDate = DateTime.Now.AddDays(prePickUpModel.PickUpDay);
                    pickUpStartDate = DateTime.Now;
                    //pickUpExpire = prePickUpDate.Value.Date + preEndTime.Value;
                    //pickUpExpire = config.TimeType == PickUpTimeType.PreBookHour ? pickUpExpire.Value.AddHours(config.Time) : pickUpExpire.Value.AddDays(config.Time);
                    storePickUpConfigID = prePickUpModel.PickUpAddrID;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == storePickUpConfigID) ?? new StorePickUpConfigResponse();
                if (orderDetailPickUp != null)
                {
                    orderDetailPickUpRep.UpdateOne(x => x.ID == orderDetailPickUp.ID, x => x
                     .Set(t => t.Time, config.Time)
                     .Set(t => t.TimeType, config.TimeType)
                     .Set(t => t.StorePickUpConfigID, storePickUpConfigID)
                     .Set(t => t.OverDueType, config.OverDueType)
                     .Set(t => t.PickUpExpire, pickUpExpire)
                     .Set(t => t.PickUpStartDate, pickUpStartDate)
                     .Set(t => t.PrePickUpDate, prePickUpDate)
                     .Set(t => t.PrePickUpStart, preStartTime)
                     .Set(t => t.PrePickUpEnd, preEndTime)
                     .Set(t => t.UpdateTime, DateTime.Now)
                     .Set(t => t.Updator, user.Name)
                     .Set(t => t.UpdatorID, user.ID));
                }
                else
                {
                    list.Add(new OrderDetailPickUp
                    {
                        ProductID = item.ProductID,
                        CreateTime = DateTime.Now,
                        Creator = user.Name,
                        CreatorID = user.ID,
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
                        Updator = user.Name,
                        UpdatorID = user.ID,
                        DeliveryCouponID = coupon.ID,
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
                        Address = shopPickUp.Address,
                    });
                }
            }
            if (list.Count > 0)
            {
                orderDetailPickUpRep.InsertBatch(list);
                //若是自提一定有过期时间
                //添加自提提醒任务
                ClientPickUpRemindMsgTaskBusiness.GetInstance.AddTask(order);

            }
        }

        /// <summary>
        /// 餐饮订单添加自提信息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="deliveryCoupon"></param>
        /// <param name="orderDetails"></param>
        /// <param name="prePickUpRecords"></param>
        /// <param name="orderDetailPickUps"></param>
        /// <param name="user"></param>
        private void AddOrderPickUpDetailForRepast(Order order, DeliveryCoupon deliveryCoupon, IEnumerable<OrderDetail> orderDetails, List<OrderPrePickUpRecord> prePickUpRecords, List<OrderDetailPickUp> orderDetailPickUps, CMSUserSModel user)
        {
            if (order.OrderType != OrderType.TakeOut)
            {
                return;
            }
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(order.MallID, order.ShopID);
            ShopPickUpConfig config = new ShopPickUpConfig();
            long storePickUpConfigID = 0;
            var deliveryInfo = prePickUpRecords.FirstOrDefault();//餐饮订单都一样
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
                OrderDetailPickUp orderDetailPickUp = orderDetailPickUps.FirstOrDefault(o => o.OrderID == item.OrderID && o.OrderDetailID == item.ID);
                //虽然有明细但是不一定 设置了自提过期时间等信息
                if (orderDetailPickUp != null && orderDetailPickUp.Time > 0)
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
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == storePickUpConfigID) ?? new StorePickUpConfigResponse();
                if (orderDetailPickUp != null)
                {
                    orderDetailPickUpRep.UpdateOne(x => x.ID == orderDetailPickUp.ID, x => x
                     .Set(t => t.Time, config.Time)
                     .Set(t => t.TimeType, config.TimeType)
                     .Set(t => t.StorePickUpConfigID, storePickUpConfigID)
                     .Set(t => t.OverDueType, config.OverDueType)
                     .Set(t => t.PickUpExpire, pickUpExpire)
                     .Set(t => t.PickUpStartDate, pickUpStartDate)
                     .Set(t => t.PrePickUpDate, prePickUpDate)
                     .Set(t => t.PrePickUpStart, preStartTime)
                     .Set(t => t.PrePickUpEnd, preEndTime)
                     .Set(t => t.UpdateTime, DateTime.Now)
                     .Set(t => t.Updator, user.Name)
                     .Set(t => t.UpdatorID, user.ID));
                    continue;
                }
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
                //添加自提提醒任务
                ClientPickUpRemindMsgTaskBusiness.GetInstance.AddTask(order);
            }
        }

        /// <summary>
        ///  确认订单
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        public Result OrderRetry3TPPay(OrderUpdate orderUpdate, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderUpdate.OrderID);
                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }
                    if (order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Payed)
                    {
                        throw new Exception("订单已支付成功");
                    }
                    if (order.OrderStatus != OrderStatus.Payed && order.OrderStatus != OrderStatus.Accepted)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                    }

                    var task = ThirdPartyOrderBuyTaskRep.Get(x => x.OrderID == order.ID && (x.OrderBuyTaskStatus != OrderBuyTaskStatus.Failed || (x.OrderBuyTaskStatus == OrderBuyTaskStatus.Failed && x.ExcuteCount < 3)));

                    if (task != null)
                    {
                        throw new Exception("存在正在处理中的重试任务");
                    }

                    ThirdPartyOrderBuyTask tpobTask = new ThirdPartyOrderBuyTask()
                    {
                        MallID = order.MallID,
                        ShopID = order.ShopID,
                        OrderID = order.ID,
                        OrderNo = order.OrderNo,
                        ProductSource3TPP = order.ProductSource3TP,
                        OrderMode = OrderMode.Order,
                        Creator = order.Updator,
                        Updator = order.Updator,
                        CreatorID = order.UpdatorID,
                        UpdatorID = order.UpdatorID,
                        UpdateTime = order.UpdateTime
                    };

                    ThirdPartyOrderBuyTaskRep.Insert(tpobTask);

                    order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnPayed;
                    order.UpdateTime = DateTime.Now;
                    order.UpdatorID = user.ID;
                    order.Updator = user.Name;
                    work.OrderRep.Update(order);
                    work.Save();
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        ///  发券失败后的重试
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        public Result RetrySendCoupon(OrderUpdate orderUpdate, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderUpdate.OrderID);
                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }

                    if (order.OrderStatus != OrderStatus.Accepted)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                    }

                    var task = sendCouponTaskRep.Get(x => x.OrderID == order.ID);

                    if (task == null)
                    {
                        throw new Exception("不存在对应的发券任务");
                    }
                    if (task.IsSuccess)
                    {
                        throw new Exception("发券成功，请刷新页面");
                    }

                    if (task.IsSuccess == false && task.ExcuteCount < 2)
                    {
                        throw new Exception("正在发券，请售后重试");
                    }

                    ///重置发券任务
                    sendCouponTaskRep.UpdateOne(x => x.ID == task.ID, u => u.Set(x => x.IsSuccess, false).Set(x => x.ExcuteCount, 0).Set(x => x.FailMessage, ""));
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        ///  通知用户C端退款
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        public Result InformUserToReturn(OrderUpdate orderUpdate, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(orderUpdate.OrderID, user);

                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderUpdate.OrderID);
                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }
                    if (orderUpdate.GroupID > 0 && order.GroupID != orderUpdate.GroupID)
                    {
                        throw new Exception("当前无操作权限");
                    }
                    if (order.OrderStatus == OrderStatus.Accomplished)
                    {
                        throw new Exception("订单已成功交易");
                    }
                    if (order.OrderStatus == OrderStatus.Send && order.TransportFormType == TransportFormType.JDSend && (order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.CreateFail
                        && !(order.JDSendStatus == ShoppingMall.Enum.JDSendStatus.TimeOut && order.JDSendRetryCount >= 3)
                        && order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.PickUpFailed))
                    {
                        throw new Exception("京东订单状态状态异常,现状态:" + order.JDSendStatus.GetDescription() + "已重试次数：" + order.JDSendRetryCount);
                    }
                    if (order.OrderStatus != OrderStatus.Send && order.OrderStatus != OrderStatus.Accepted)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                    }
                    if (order.IsRefunding)
                    {
                        throw new Exception("订单存在未完成中的退款单");
                    }
                    if (order.IsAllRefund)
                    {
                        throw new Exception("该笔订单已经全部退款完成");
                    }

                    if (order.DeliveryMethod == DeliveryMethodEnum.Online_WxMini)
                    {
                        var orderOnlineDelivery = orderOnlineDeliveryRepo.GetOne(order.ID);
                        if (orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.None && orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.Cancel
                                && orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.HandCancel
                                && orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.PickUpFail)
                        {
                            throw new Exception("请先取消线上发货");
                        }
                    }
                    order.OrderStatus = OrderStatus.Payed;//重置该订单状态为已支付，用户C端可以发起全额退款
                    order.UpdateTime = DateTime.Now;
                    order.UpdatorID = user.ID;
                    order.Updator = user.Name;
                    work.OrderRep.Update(order);
                    work.Save();
                    historyBusiness.AddNew();

                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }


        /// <summary>
        /// 商家确认收获-用户京东速配拒收情况
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result InboundOrder(OrderUpdate orderUpdate, CMSUserSModel user)
        {
            var result = new Result();

            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    #region Order数据获取和校验
                    var order = work.OrderRep.Get(orderUpdate.OrderID);
                    if (order == null)
                    {
                        throw new Exception("订单不存在");
                    }
                    if (order.OrderStatus == OrderStatus.Accomplished)
                    {
                        throw new Exception("订单已成功交易");
                    }
                    if (order.JDSendStatus != ShoppingMall.Enum.JDSendStatus.Refused)
                    {
                        throw new Exception("京东订单状态状态异常,现状态:" + order.JDSendStatus.GetDescription());
                    }
                    if (order.OrderStatus != OrderStatus.Send)
                    {
                        throw new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription());
                    }
                    if (order.IsRefunding)
                    {
                        throw new Exception("订单存在未完成中的退款单");
                    }
                    if (order.IsAllRefund)
                    {
                        throw new Exception("该笔订单已经全部退款完成");
                    }
                    #endregion

                    InboundOrderRequest request = new InboundOrderRequest()
                    {
                        waybillCode = order.ExpressNumber,
                        operatorId = -1,
                        operatorName = user.Name,
                        operateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        remark = "用户拒收"
                    };

                    var inboundOrderResponse = JDSendService.GetInstance.InvokeJDSendAPI2<InboundOrderResponse>(request, JDUrlConfig.InboundOrder);

                    if (inboundOrderResponse.response.content.resultCode != 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = inboundOrderResponse.response.content.resultMsg;
                    }
                    else
                    {
                        order.OrderStatus = OrderStatus.Payed;//重置该订单状态为已支付，用户C端可以发起退款
                        order.LogisticsStatus = LogisticsStatus.Refused;
                        order.UpdateTime = DateTime.Now;
                        order.UpdatorID = user.ID;
                        order.Updator = user.Name;
                        work.OrderRep.Update(order);
                        work.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }

            return result;

        }

        /// <summary>
        /// 订单支付
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public Result OrderPayed(long orderID, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(orderID, user);
                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderID);
                    if (order != null)
                    {
                        order.OrderStatus = OrderStatus.Payed;
                        order.OrderPayStatus = OrderPayStatus.Payed;
                        order.PayTime = DateTime.Now;
                        work.OrderRep.Update(order);
                        work.Save();
                        historyBusiness.AddNew();
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        #region 秒杀付款统计
        /// <summary>
        /// 统计订单实付秒杀金额
        /// </summary>
        public Dictionary<long, Tuple<long, decimal>> GetTotalSeckillPrices(long mid, List<long> seckillIds)
        {
            using (var work = new UnitOfWork())
            {
                // 从订单优惠明细表中，取得秒杀相关的orderid和orderdetailid
                var orderPromotionDetails = orderPromotionDetailRep.GetListBySeckillIds(mid, seckillIds);
                var orderDetailIds = orderPromotionDetails.Select(t => t.OrderDetailId).Distinct();
                var seckillOrderDetailIds = orderPromotionDetails.Select(t => new
                {
                    t.OrderDetailId,
                    SeckillID = t.PromotionItems.FirstOrDefault(s => s.Type == PromotionType.Seckill).RefId
                }).Distinct().ToList();

                // 订单与订单明细关联
                var query = from orderDetail in work.Set<OrderDetail>()
                            join order in work.Set<Order>()
                            on orderDetail.OrderID equals order.ID
                            where order.Status == Status.Normal && order.OrderPayStatus == OrderPayStatus.Payed
                            && orderDetail.MallID == mid && orderDetailIds.Contains(orderDetail.ID) && orderDetail.OrderMode == OrderMode.Order && orderDetail.SalePrice > 0
                            select new { OrderDetailID = orderDetail.ID, orderDetail.SubTotalPrice2 };
                var orderDetaills = query.ToList();

                var total = from ls in orderDetaills
                            join sd in seckillOrderDetailIds
                            on ls.OrderDetailID equals sd.OrderDetailId
                            group new { ls, sd } by sd.SeckillID into gp
                            select new
                            {
                                SeckillID = gp.Key,
                                TotalSalePrice = gp.Sum(t => Convert.ToDecimal(t.ls.SubTotalPrice2))
                            };

                var dict = total.Select(t => new Tuple<long, decimal>(t.SeckillID, t.TotalSalePrice)).ToDictionary(k => k.Item1);
                return dict;
            }
        }

        /// <summary>
        /// 统计付款订单数
        /// </summary>
        public Dictionary<long, Tuple<long, int>> GetTotalSeckillOrderCount(long mid, List<long> seckillIds)
        {
            using (var work = new UnitOfWork())
            {
                // 从订单优惠明细表中，取得秒杀相关的orderid
                var orderPromotionDetails = orderPromotionDetailRep.GetListBySeckillIds(mid, seckillIds);
                var orderIds = orderPromotionDetails.Select(t => t.OrderID).Distinct();
                var seckillOrderIds = orderPromotionDetails.Select(t => new
                {
                    t.OrderID,
                    SeckillID = t.PromotionItems.FirstOrDefault(s => s.Type == PromotionType.Seckill).RefId
                }).Distinct().ToList();

                // 订单与订单明细关联
                var query = from order in work.Set<Order>()
                            where order.MallID == mid && order.Status == Status.Normal && order.OrderPayStatus == OrderPayStatus.Payed && orderIds.Contains(order.ID)
                            select new { OrderID = order.ID };

                var orders = query.ToList();

                var total = from ls in orders
                            join sd in seckillOrderIds
                            on ls.OrderID equals sd.OrderID
                            group new { ls, sd } by sd.SeckillID into gp
                            select new
                            {
                                SeckillID = gp.Key,
                                TotalCount = gp.Count()
                            };

                var dict = total.Select(t => new Tuple<long, int>(t.SeckillID, t.TotalCount)).ToDictionary(k => k.Item1);
                return dict;
            }
        }
        #endregion

        #region 订单优惠明细手动修改时间

        public bool SetOrderDetailPickUpEndTime(long id)
        {
            return orderDetailPickUpRep.FindOneAndUpdate(o => o.ID == id, x => x.Set(o => o.PickUpExpire, DateTime.Now.AddMinutes(5))) != null;
        }

        #endregion

        #region 获取发券明细
        /// <summary>
        /// 获取发券明细
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<Result<CouponOrderDetailDomain>> GetCouponDetailList(long orderID)
        {
            Result<CouponOrderDetailDomain> result = new Result<CouponOrderDetailDomain>() { Data = new CouponOrderDetailDomain() };
            Order order = null;
            List<OrderDetail> orderDetails = null;
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    order = work.OrderRep.Get(x => x.ID == orderID);
                    if (order == null)
                    {
                        return result;
                    }
                    orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == orderID && x.OrderMode == OrderMode.Order).ToList();
                }
                if (order.ProductSource3TP == ProductSource3TP.XKCUN)
                {
                    return await GetXKCUNCouponDetail(order, orderDetails);
                }
                orderDetails = orderDetails.Where(x => x.ProductPrepaidType == ProductPrepaidType.Coupon).ToList();

                if (orderDetails.Count <= 0)
                {
                    return result;
                }

                var couponOrderDetailList = couponOrderDetailRep.GetList(x => x.OrderID == orderID);
                if (couponOrderDetailList.Count <= 0)
                {
                    return result;
                }
                var cvrIDs = couponOrderDetailList.Select(x => x.CVRID).Distinct().ToList();
                Result<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListModel> GetCVRResult = null;
                if (order.OrderType != OrderType.TiktokCode)
                {
                    GetCVRResult = ProductCouponBusiness.GetInstance.GetCVRByIds(cvrIDs);
                    if (GetCVRResult.Code != CodeEnum.Success || GetCVRResult.Data == null || GetCVRResult.Data.GetCouponRuleOutList == null || GetCVRResult.Data.GetCouponRuleOutList.Count <= 0)
                    {
                        return result;
                    }
                }

                foreach (var couponOrderDetail in couponOrderDetailList)
                {
                    Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_Out cvr = null;
                    var orderDetail = orderDetails.FirstOrDefault(x => x.ID == couponOrderDetail.OrderDetailID);
                    if (order.OrderType != OrderType.TiktokCode)
                    {
                        cvr = GetCVRResult.Data.GetCouponRuleOutList.FirstOrDefault(x => x.ID == couponOrderDetail.CVRID);
                        if (cvr == null)
                        {
                            continue;
                        }
                    }

                    CouponOrderDetailModel itemModel = new CouponOrderDetailModel()
                    {
                        OrderID = orderDetail.OrderID,
                        OrderDetailID = orderDetail.ID,
                        ProductName = orderDetail.ProductName,
                        SpecName = orderDetail.PropertyValueNames,
                        CVRName = cvr?.Name,
                        CVRNo = cvr?.RuleNo,
                        VCode = couponOrderDetail.VCode,
                        CODetailStatus = couponOrderDetail.CODetailStatus,
                        CODetailStatusName = couponOrderDetail.CODetailStatus.GetDescription(),
                        SendFailMsg = couponOrderDetail.SendFailMsg

                    };
                    result.Data.OrderType = order.OrderType;
                    result.Data.CouponOrderDetails.Add(itemModel);
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 获取享库存 券状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <returns></returns>
        private async Task<Result<CouponOrderDetailDomain>> GetXKCUNCouponDetail(Order order, List<OrderDetail> orderDetails)
        {
            var result = new Result<CouponOrderDetailDomain>();
            result.Data = new CouponOrderDetailDomain();
            var skuMaping = orderSkuMappingRep.Get(x => x.OrderID == order.ID);
            var res = await GetOrderCodeService.GetInstance.Execute(new ThirdParty.Service.Impl.XKCUN.Request.GetOrderCodeRequest
            {
                order_no = skuMaping.ThirdPartyOrderNo
            }, order.MallID);
            if (res.code != 1)
            {
                return result;
            }
            foreach (var item in res.data)
            {
                var orderDetail = orderDetails.FirstOrDefault();
                var couponStatus = item.check_status == 0 ? CODetailStatus.Sent : item.check_status == 1 ? CODetailStatus.Used : item.check_status == 2 ? CODetailStatus.Returned : CODetailStatus.None;
                CouponOrderDetailModel itemModel = new CouponOrderDetailModel()
                {
                    OrderID = orderDetail.OrderID,
                    OrderDetailID = orderDetail.ID,
                    ProductName = orderDetail.ProductName,
                    SpecName = orderDetail.PropertyValueNames,
                    CVRName = "--",
                    CVRNo = "--",
                    VCode = item.code,
                    CODetailStatus = couponStatus,
                    CODetailStatusName = couponStatus.GetDescription(),
                    SendFailMsg = ""
                };
                result.Data.CouponOrderDetails.Add(itemModel);
            }
            return result;
        }

        #endregion


        /// <summary>
        /// 京东速配单 转成普通物流订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result JDSendToOrdinary(JDSendToOrdinaryRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.OrderId <= 0 || string.IsNullOrWhiteSpace(request.ExpressNumber) || request.ExpressCompanyId <= 0)
            {
                result.SetError("参数有误");
                return result;
            }
            var service = new ExpressService();
            try
            {

                bool locked = rep_Redis.LockeTake(request.OrderId + "", "JDSendToOrdinary");
                if (!locked)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("订单正在处理，请稍后"));
                    return result;
                }
                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(request.OrderId, user);
                //判断是否存在未取消的京东速配 记录
                var jdsendCount = JDSendCreateHistoryRepo.Count(x => x.OrderID == request.OrderId && x.JDSendStatus != JDSendStatus.Canceled);
                if (jdsendCount > 0) { throw new Exception("正在重试中，请稍后"); }
                Order order = null;
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    order = work.OrderRep.Get(x => x.ID == request.OrderId && x.TransportFormType == TransportFormType.JDSend);

                    if (order == null) { throw new Exception("订单不存在"); }
                    if (order.JDSendStatus != JDSendStatus.CreateFail) { throw new Exception("京东速配状态为:" + order.JDSendStatus.GetDescription() + "，不可转换"); }
                    if (order.IsRefunding) { throw new Exception("订单存在未完成中的退款单"); }
                    if (order.IsAllRefund) { throw new Exception("该笔订单已经全部退款完成"); }

                    var company = expressCompanyRep.Get(x => x.ID == request.ExpressCompanyId);
                    var exsitExpress = expressRep.Get(x => x.OrderID == request.OrderId && x.SourceType == Enum.Express.SourceType.Shopping && x.ExpressNumber == request.ExpressNumber && x.CompanyCode == company.CompanyCode);
                    //物流公司+物流单号 重复性判断
                    if (exsitExpress != null) { throw new Exception("存在相当物流公司的相同物流单号"); }

                    #region 订阅快递100
                    Express express = new Express();
                    express = service.AddExpress(order, company, request.ExpressNumber, user.ID, user.Name);
                    express.Updator = user.Name;
                    express.UpdatorID = user.ID;
                    expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(order.MallID, express.ID, order.ReceiverPhone));
                    //ShoppingMall.General.Helper.SubscribeKuaidi100(express);
                    service.Success(express);
                    #endregion

                    order.TransportFormType = TransportFormType.Express;
                    order.OrderStatus = OrderStatus.Send;
                    order.LogisticsStatus = LogisticsStatus.Sent;
                    order.ShipTime = DateTime.Now;
                    order.ExpressComCode = express.CompanyCode;
                    order.ExpressComName = express.CompanyName;
                    order.ExpressNumber = express.ExpressNumber;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = user.Name;
                    order.UpdatorID = user.ID;
                    work.OrderRep.JDSendToOrdinary(order);
                    work.Save();

                }
                #region 发货成功后，推送IMS消息
                IMSMessageTaskBusiness.GetInstance.OrderSendToIMS(order);
                #endregion

                historyBusiness.AddOneOrderHistory(order.ID, user.ID, user.Name, "京东速配转成普通物流订单并发货", OrderOperateType.Order_Send);
                historyBusiness.AddNew();
                rep_Redis.LockRelease(request.OrderId + "", "JDSendToOrdinary");
            }
            catch (Exception ex)
            {
                rep_Redis.LockRelease(request.OrderId + "", "JDSendToOrdinary");
                result.SetException(ex);
            }
            return result;
        }

        public void AddOneOrderHistory(long orderID, long uid, string uName, string logContent, OrderOperateType orderOperateType)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.Creator = uName;
            orderHistory.CreatorID = uid;
            orderHistory.OrderID = orderID;
            orderHistory.OrderLogContent = logContent;
            orderHistory.OrderOperateType = orderOperateType;

            orderHistoryRep.Insert(orderHistory);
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
            using (var work = new OrderUnitOfWork())
            {
                work.OrderRep.UpdateAddress(orderID, receiver, receiverPhone, provinceID, province, cityID, city, districtID, district, townID, town, receiveAddress, updateID, updateName);
            }

            AddOneOrderHistory(orderID, updateID, updateName, "变更订单收货地址信息", OrderOperateType.UpdateAddress);
        }

        /// <summary>
        /// 订单批量受理
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result OrderAcceptBatch(OrderAcceptBatchRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result();
            if (request.GroupID == 0 && (request.MallID < 1000 || request.ShopID < 0 || request.OrderIDs == null || request.OrderIDs.Count == 0))
            {
                result.SetErrorMsg("参数错误");
                return result;
            }
            using (OrderUnitOfWork work = new OrderUnitOfWork())
            {
                long count = 0;
                if (request.GroupID > 0)
                {
                    count = work.OrderRep.Count(x => x.GroupID == request.GroupID && x.SourceMallID == 0 && request.OrderIDs.Contains(x.ID));
                }
                else
                {
                    //count = work.OrderRep.Count(x => (x.MallID == request.MallID || x.SourceMallID == request.MallID) && (x.ShopID == request.ShopID || x.SourceShopID == request.ShopID) && request.OrderIDs.Contains(x.ID));
                    count = work.OrderRep.Count(x => (x.MallID == request.MallID) && (x.ShopID == request.ShopID) && request.OrderIDs.Contains(x.ID));
                }

                request.OrderIDs = request.OrderIDs.Distinct().ToList();
                if (count != request.OrderIDs.Count)
                {
                    result.SetErrorMsg("参数错误");
                    return result;
                }
                int successCount = 0;
                foreach (var orderId in request.OrderIDs)
                {
                    var res = OrderAccept(work, orderId, request.MallID, request.GroupID, currentCMSUser);
                    if (res.Code == CodeEnum.Success)
                    {
                        successCount++;
                    }
                }
                result.Message = $"已成功{successCount}笔订单，共{count}笔；";
                return result;
            }
        }

        /// <summary>
        /// 订单一键受理
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result OrderAcceptAll(OrderSearch request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.ShopID <= 0 || request.MallID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            using (OrderUnitOfWork work = new OrderUnitOfWork())
            {
                var predicate = GetSearchWhere(request, work);
                predicate = predicate.And(x => x.DeliverType == DeliverType.Logistics && !x.IsAllRefund && !x.IsRefunding && x.OrderType != OrderType.Custom && x.OrderType != OrderType.CustomCreation && x.OrderType != OrderType.CustomTasteWine && x.OrderType != OrderType.CustomTastWineBox && x.OrderType != OrderType.CustomTastWineBoxDeposit);

                var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                if (query.Count() == 0)
                {
                    result.SetError("未查询到可受理订单，请检查");
                    return result;
                }
                if (request.PromotionType.HasValue)
                {
                    query = from a in query
                            join b in work.OrderPromotionTypeRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                            on a.ID equals b.OrderID
                            where b.PromotionType == request.PromotionType.Value
                            select a;
                }
                var orderDtoList = query.Select(x => new { x.ID, x.OrderNo, x.ShopID, x.MallID }).ToList();
                List<OrderAcceptTask> tasks = new List<OrderAcceptTask>();
                string batchNbr = Guid.NewGuid().ToString("n");
                foreach (var item in orderDtoList)
                {
                    tasks.Add(new OrderAcceptTask(item.MallID, item.ShopID, item.ID, item.OrderNo, batchNbr, user.ID, user.NickName));
                }
                orderAcceptTaskRep.InsertBatch(tasks);
            }
            result.Message = "正在后台处理中，请稍后查看";
            return result;
        }

        #region 刷数据
        public void DeleteExpressSubscribeTask(List<long> ids)
        {
            expressSubscribeTaskRep.DeleteMany(x => ids.Contains(x.ID));
        }


        public void UdpateExpressTask(long statrId, long endId)
        {
            expressSubscribeTaskRep.UpdateMany(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ID >= statrId && x.ID <= endId, x => x.Set(t => t.ExecuteCount, 0).Set(t => t.ExecuteTime, DateTime.Now));
        }

        public void UdpateExpressTask(long taskId)
        {
            expressSubscribeTaskRep.UpdateOne(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ID == taskId, x => x.Set(t => t.ExecuteCount, 0).Set(t => t.ExecuteTime, DateTime.Now));
        }

        public void UpdateOrderInvoiceStatus(long id)
        {
            orderExpandRep.UpdateOne(x => x.ID == id && x.InvoiceStatus == InvoiceStatusEnum.Apply, x => x.Set(t => t.InvoiceStatus, InvoiceStatusEnum.None));
        }

        /// <summary>
        /// 保存订单优惠类型
        /// </summary>
        public void SaveOrderPromotionType()
        {
            int page = 1;
            int size = 500;
            int count = 0;
            int index = 1;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            do
            {
                var list = orderPromotionDetailRep.GetList(x => x.Type == OrderPromotionDetailType.Order && x.OrderID != 0, limit: size, skip: (page - 1) * size, sortExp: x => x.ID, sortType: SortType.Ascending);
                count = list.Count;
                page++;
                var orderIds = list.Select(x => x.OrderID).Distinct().ToList();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var orderPromotionTypeList = work.OrderPromotionTypeRep.GetList(x => orderIds.Contains(x.OrderID)).ToList(); ;
                    foreach (var orderId in orderIds)
                    {
                        Console.WriteLine($"正在处理第{index}笔数据");
                        index++;
                        var promotionItems = list.Where(x => x.OrderID == orderId).SelectMany(x => x.PromotionItems).ToList();
                        if (promotionItems.Count == 0)
                        {
                            continue;
                        }
                        var promotionItemList = promotionItems.Select(x => x.Type).Distinct().ToList();
                        foreach (var type in promotionItemList)
                        {
                            var promotionCatetory = ProductHelper.GetPromotionType(type);
                            if (promotionCatetory == Enum.PromotionCatetory.None) { continue; }
                            if (orderPromotionTypeList.Exists(x => x.PromotionType == promotionCatetory
                            && x.OrderID == orderId))
                            {
                                continue;
                            }
                            var entity = new OrderPromotionType();
                            entity.OrderID = orderId;
                            entity.PromotionType = promotionCatetory;
                            entity.CreateTime = DateTime.Now;
                            work.OrderPromotionTypeRep.Insert(entity);
                        }
                    }
                    work.Save();
                }
            } while (size == count);
            sw.Stop();
            Console.WriteLine($"全部处理完成，共处理{index}笔订单，共耗时{sw.ElapsedMilliseconds}ms");
        }
        #endregion


        /// <summary>
        /// 获取订单预约提货商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result<List<OrderPrePickUpDetailModel>> GetOrderPrePickUpDetail(GetOrderPrePickUpDetailRequest request)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                Order order = work.OrderRep.Get(x => x.MallID == request.MallID && x.ID == request.OrderID);
                if (order == null)
                {
                    return Result<List<OrderPrePickUpDetailModel>>.Error(CodeEnum.ParamError, "参数错误，未查询到指定订单信息");
                }
                if (order.DeliverType != DeliverType.StorePickup)
                {
                    return Result<List<OrderPrePickUpDetailModel>>.Error(CodeEnum.Error, "该订单不是自提订单");
                }
                List<OrderDetail> orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderMode == OrderMode.Order).ToList();
                var orderDetailPickUps = orderDetailPickUpRep.GetList(o => order.ID == o.OrderID && (o.TimeType == PickUpTimeType.PreBookHour || o.TimeType == PickUpTimeType.PreBookDay
                 || o.TimeType == PickUpTimeType.PreBookDayToShop || o.TimeType == PickUpTimeType.PreBookHourToShop || o.TimeType == PickUpTimeType.DineIn)) ?? new List<OrderDetailPickUp>();

                if (orderDetailPickUps.Count == 0)
                {
                    orderDetailPickUps = GetOrderDetailPrePickUp(order, orderDetails);
                    if (orderDetailPickUps.Count == 0)
                    {
                        return Result<List<OrderPrePickUpDetailModel>>.Error(CodeEnum.Error, "该订单无预约商品");
                    }
                }
                var list = new List<OrderPrePickUpDetailModel>();
                var ids = orderDetails.Select(x => x.ProductID).ToList();
                var photoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                var pickUpConfigIds = orderDetailPickUps.Select(x => x.StorePickUpConfigID).Distinct().ToList();
                var pickUpConfigs = StorePickUpConfigBusiness.GetInstance.GetListByIds(pickUpConfigIds);
                foreach (var item in orderDetailPickUps)
                {
                    var model = new OrderPrePickUpDetailModel();
                    var orderDetail = orderDetails.FirstOrDefault(x => x.ID == item.OrderDetailID);
                    model.Photo = photoUrls.FirstOrDefault(x => x.RID == orderDetail.ProductID)?.Url ?? "";
                    model.ProductName = orderDetail.ProductName;
                    model.PropertyValueNames = orderDetail.PropertyValueNames;
                    model.Quantity = orderDetail.Quantity - orderDetail.BackQuantity;
                    model.PrePickUpDate = $"{item.PrePickUpDate.Value.ToString("MM月dd日")}({TimeHelper.GetWeek(item.PrePickUpDate.Value)})";
                    model.PrePickUpPeriod = $"{TimeHelper.GetTimeSpan2Str(item.PrePickUpStart.Value)}-{TimeHelper.GetTimeSpan2Str(item.PrePickUpEnd.Value)}";
                    model.PrePickUpAddress = item.ProvinceName + item.CityName + item.DistrictName + item.Address;
                    if (item.StorePickUpConfigID == 0)
                    {
                        var pickUpConfig = pickUpConfigs.FirstOrDefault(x => x.ID == item.StorePickUpConfigID) ?? new StorePickUpConfigResponse();
                        model.PrePickUpAddress = pickUpConfig.PText + pickUpConfig.CText + pickUpConfig.AText + pickUpConfig.Address;
                    }
                    if (item.TimeType == PickUpTimeType.DineIn)
                    {
                        model.TransportForm = TransportFormType.DineIn;
                    }
                    else if (item.TimeType == PickUpTimeType.PreBookDay || item.TimeType == PickUpTimeType.PreBookHour)
                    {
                        model.TransportForm = TransportFormType.JustInTime;
                    }
                    list.Add(model);
                }
                return Result<List<OrderPrePickUpDetailModel>>.Success(list);
            }

        }


        /// <summary>
        ///餐饮 备货之前获取预约信息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <returns></returns>
        private List<OrderDetailPickUp> GetOrderDetailPrePickUp(Order order, List<OrderDetail> orderDetails)
        {
            var list = new List<OrderDetailPickUp>();
            if (order.OrderType != OrderType.TakeOut)
            {
                return list;
            }
            var prePickUpRecords = orderPrePickUpRecordRep.GetRecords(order.MallID, order.OrderTradeID);
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(order.MallID, order.ShopID);
            ShopPickUpConfig config = new ShopPickUpConfig();
            long storePickUpConfigID = 0;
            var deliveryInfo = prePickUpRecords.FirstOrDefault();//餐饮订单都一样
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

            foreach (var item in orderDetails)
            {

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
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == storePickUpConfigID) ?? new StorePickUpConfigResponse();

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
            return list;
        }

        /// <summary>
        /// 流水单导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <param name="export_MaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result> OrderDaybookExport(OrderDaybookExportRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;
            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(user, request.MallID, Enum.Config.BusinessModule.OrderModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return Result.Error(CodeEnum.PermissionDenied, "无权限");
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return Result.Error(CodeEnum.Error, "暂无数据，无法导出");
            }
            request.ShopIDList = authRes.Data;


            //创建一条导出任务
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, DownLoadType.Daybook, DownLoadStatus.ExportIn, request);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/order/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 获取需要导出的数据总数量

                    var predicate = GetSearchWhereForExport(request, work);
                    var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);

                    int totalCount = query.Count();

                    if (totalCount <= 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "暂无数据，无法导出Excel";
                        await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, DownLoadType.Daybook);
                        return result;
                    }

                    #endregion

                    //临时目录，导出完成后会删除
                    //文件名动态生成，
                    string fileName = string.Empty;

                    #region 按批次循环导出
                    int batchCount = (totalCount - 1) / exportMaxCount + 1;


                    for (int i = 0; i < batchCount; i++)
                    {
                        fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                        request.PageIndex = i + 1;
                        request.PageSize = exportMaxCount;

                        var searchResult = this.ExportDaybookSearch(request, user);
                        if (searchResult.Code != CodeEnum.Success)
                        {
                            throw new Exception("获取订单数据异常");
                        }
                        if (searchResult == null || searchResult.Data.OrderCount == 0)
                        {
                            continue;
                        }
                        DaybookOrderToExcel(searchResult, tempFilePath, fileName);
                    }
                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order_daybook");

                    //将导出任务置为成功
                    await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, DownLoadType.Daybook);

                    //删除临时目录
                    System.IO.Directory.Delete(tempFilePath, true);
                    #endregion
                }
                catch (Exception ex)
                {
                    //将导出任务置为失败
                    await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), DownLoadType.Daybook);
                    result.SetException(ex);
                    //删除临时目录
                    System.IO.Directory.Delete(tempFilePath, true);
                    return result;
                }
            }

            #endregion

            return result;
        }


        /// <summary>
        /// 导出流水单的查询 按照支付时间以及退款完成时间
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<OrderStatementDomain> ExportDaybookSearch(OrderDaybookExportRequest search, CMSUserSModel user)
        {
            Result<OrderStatementDomain> result = new Result<OrderStatementDomain>()
            {
                Data = new OrderStatementDomain()
            };
            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 基础数据获取

                    var predicate = GetSearchWhereForExport(search, work);
                    var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);

                    query = SortBuilder.OrderBy<Order>(query, "CreateTime", "");
                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Skip(skip).Take(search.PageSize).ToList();
                    var orders = entitys;
                    var orderIds = orders.Select(r => r.ID).ToList();
                    var orderTradeIds = orders.Select(r => r.OrderTradeID).ToList();
                    var orderTrades = work.OrderTradeRep.GetList(r => orderTradeIds.Contains(r.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToDictionary(x => x.ID);
                    var orderDetailsList = work.OrderDetailRep.GetList(r => orderIds.Contains(r.OrderID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                    var orderDetails = orderDetailsList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                    var tup = TimeHelper.GetTimeByMouth(search.OrderMonth);
                    var orderReturns = work.ReturnOrderRep.GetReadOnlyDbSet()
                        .Where(r => orderIds.Contains(r.OrderID) && r.ReturnOrderStatus == ReturnOrderStatus.Returned
                        && r.ReturnedTime >= tup.Item1 && r.ReturnedTime <= tup.Item2)
                        .OrderByDescending(r => r.CreateTime).ToList().GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                    #endregion
                    List<ShopInfoModel> shops = new List<ShopInfoModel>();
                    List<TradeRebate> tradeRebateList = new List<TradeRebate>();
                    if (orders.Count > 0)
                    {
                        #region 商场商户
                        var orderGroupByMalls = orders.GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
                        {
                            MallID = A.Key,
                            shopIds = A.Select(s => s.ShopID).Distinct().ToList()
                        }).Distinct().ToList();

                        shops = MallShopBusiness.GetInstance.GetShopByDb(orderGroupByMalls);
                        #endregion

                        #region 合单交易单信息
                        var tradeRebateNos = orders.Select(x => x.TradeRebateNo).Distinct().ToList();

                        if (tradeRebateNos.Count > 0)
                        {
                            tradeRebateList = TradeRebateRep.GetList(x => tradeRebateNos.Contains(x.TradeRebateNo));
                        }


                        #endregion
                    }
                    #region 拼接结果集数据

                    Dictionary<string, ShopOrderRoot> shopOrderRootDic = new Dictionary<string, ShopOrderRoot>();

                    foreach (var order in orders)
                    {
                        order.DesensitizeFilter(user, true);
                        var orderTrade = orderTrades[order.OrderTradeID];
                        var statementRoot = new StatementRoot()
                        {
                            Order = order,
                            OrderDetails = orderDetails[order.ID].ToList(),
                            ReturnOrders = orderReturns.ContainsKey(order.ID) ? orderReturns[order.ID].ToList() : new List<ReturnOrder>(),
                        };
                        var shop = shops.FirstOrDefault(A => A.ShopID == statementRoot.OrderDetails.FirstOrDefault().ShopID && A.MallID == statementRoot.Order.MallID);

                        ShopOrderRoot shopOrderRoot = new ShopOrderRoot()
                        {
                            PayDateTime = orderTrade.PayDateTime?.ToString("yyyy-MM-dd HH:mm:ss"),
                            PayOrderID = orderTrade.PayOrderID,
                            TransactionID = orderTrade.PaymentTradeNo
                        };

                        if (string.IsNullOrEmpty(order.TradeRebateNo) == false)
                        {
                            if (shopOrderRootDic.ContainsKey(order.TradeRebateNo))
                            {
                                shopOrderRoot = shopOrderRootDic[order.TradeRebateNo];
                                shopOrderRoot.StatementRoots.Add(statementRoot);
                            }
                            else
                            {
                                shopOrderRoot.TradeRebateNo = order.TradeRebateNo;
                                shopOrderRoot.MallName = shop?.MallName;
                                shopOrderRoot.ShopName = shop?.ShopName;
                                shopOrderRoot.ShopCode = shop?.ShopCode;
                                var tradeRebate = tradeRebateList.FirstOrDefault(x => x.TradeRebateNo == order.TradeRebateNo);
                                if (tradeRebate != null)
                                {
                                    shopOrderRoot.PayOrderID = tradeRebate.PayOrderId;
                                    shopOrderRoot.TransactionID = tradeRebate.TransactionId;
                                }

                                shopOrderRoot.StatementRoots.Add(statementRoot);

                                shopOrderRootDic.Add(order.TradeRebateNo, shopOrderRoot);
                            }

                        }
                        else
                        {
                            shopOrderRoot.TradeRebateNo = "";
                            shopOrderRoot.MallName = shop?.MallName;
                            shopOrderRoot.ShopName = shop?.ShopName;
                            shopOrderRoot.ShopCode = shop?.ShopCode;
                            shopOrderRoot.StatementRoots.Add(statementRoot);
                            shopOrderRootDic.Add(order.OrderNo, shopOrderRoot);
                        }
                    }
                    result.Data.ShopOrderRoots.AddRange(shopOrderRootDic.Values);

                    #endregion

                    result.Data.OrderCount = query.Count();

                }
                catch (Exception ex)
                {
                    result.SetException(ex);
                }
            }
            return result;
        }

        /// <summary>
        /// 导出 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private Expression<Func<Order, bool>> GetSearchWhereForExport(OrderDaybookExportRequest search, OrderUnitOfWork work)
        {
            var predicate = PredicateBuilder.True<Order>().And(r => r.Status == Mc.Mall.Enum.Status.Normal && r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && !OrderTypes.Contains(r.OrderType));
            var pre_OrderDetail = PredicateBuilder.True<OrderDetail>();
            predicate = predicate.And(r => r.MallID == search.MallID);
            predicate = predicate.And(r => r.OrderPayStatus == OrderPayStatus.Payed && r.OrderStatus != OrderStatus.Unpay && r.OrderStatus != OrderStatus.SystemClose && r.OrderStatus != OrderStatus.AuditClose);
            if (search.ShopIDList != null && search.ShopIDList.Count > 0)
            {
                predicate = predicate.And(r => search.ShopIDList.Contains(r.ShopID));
            }
            var tup = TimeHelper.GetTimeByMouth(search.OrderMonth);
            predicate = predicate.And(r => r.PayTime >= tup.Item1);
            predicate = predicate.And(r => r.PayTime <= tup.Item2);
            return predicate;
        }

        /// <summary>
        /// 流水单导出调整
        /// </summary>
        /// <param name="searchResult"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void DaybookOrderToExcel(Result<OrderStatementDomain> result, string tempFilePath, string fileName)
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            ICellStyle rowStyle = workbook.CreateCellStyle();//设置一个共用的CellStyle,必须放在循环外面，否则会出现错误：The maximum number of cell styles was exceeded. You can define up to 4000 styles in a .xls workbook
            var excelUtils = new ExcelUtils<OrderDaybookExcelModel>();
            excelUtils.SetHeaderForAuto();
            var promotionCategoryList = GetPromotionCatetoryList();
            var index = 1;
            var orderDetails = result.Data.ShopOrderRoots.SelectMany(o => o.StatementRoots).SelectMany(o => o.OrderDetails);
            var orderDetailIdList = orderDetails.Select(o => o.ID).ToList();
            var orderPromotionList = orderPromotionDetailRep.GetList(o => orderDetailIdList.Contains(o.OrderDetailId)) ?? new List<OrderPromotionDetail>();
            var orderPromotionDetailList = orderPromotionList.Where(o => o.Type == OrderPromotionDetailType.Order).ToList() ?? new List<OrderPromotionDetail>();
            var RefIds = orderPromotionDetailList.SelectMany(o => o.PromotionItems).Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Select(o => o.RefId);
            var CouponList = promotionCouponRepository.GetList(o => RefIds.Contains(o.ID));
            for (int j = 0; j < result.Data.ShopOrderRoots.Count; j++)
            {
                var shopOrderRoot = result.Data.ShopOrderRoots[j];
                for (int i = 0; i < shopOrderRoot.StatementRoots.Count; i++)
                {
                    var m = new OrderDaybookExcelModel();
                    m.MallName = shopOrderRoot.MallName;
                    m.ShopName = shopOrderRoot.ShopName;
                    m.ShopCode = shopOrderRoot.ShopCode;
                    m.TradeRebateNo = shopOrderRoot.TradeRebateNo;
                    m.PayOrderNo = shopOrderRoot.PayOrderID;
                    m.TransactionID = shopOrderRoot.TransactionID;
                    m.PayDateTime = shopOrderRoot.PayDateTime;
                    var orderRoot = shopOrderRoot.StatementRoots[i];
                    var orderDetailList = orderRoot.OrderDetails.Where(o => o.OrderMode == OrderMode.Order).ToList();
                    m.OrderNo = orderRoot.Order.OrderNo;
                    m.ReceiptTime = orderRoot.Order.ReceiptTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    m.OrderStatus = orderRoot.Order.OrderStatus.GetDescription();
                    m.PayType = GetPayTypeDesc(orderRoot.Order.OrderPayStatus, orderRoot.Order.PayType, orderRoot.Order.TotalPrice + orderRoot.Order.PostFee, orderRoot.Order.TotalPoints, 0, 0);
                    var costPriceList = orderRoot.OrderDetails.Where(o => o.OrderMode == OrderMode.Order && o.CostPrice.HasValue);
                    var costPrice = costPriceList.Sum(o => o.CostPrice.Value * o.Quantity);
                    m.TotalCostAmount = costPrice.ToString("F2");
                    m.PostFee = orderRoot.Order.PostFee.ToString("F2");
                    m.ThirdPostFee = orderRoot.Order.JDSendPostFee.ToString("F2");
                    m.OrderAmount = (orderRoot.Order.TotalPrice + orderRoot.Order.PostFee).ToString("F2");
                    m.OrderPoints = orderRoot.Order.TotalPoints.ToString("F2");
                    m.Charge = Math.Round((orderRoot.Order.TotalPrice + orderRoot.Order.PostFee) * Convert.ToDecimal(0.006), 2).ToString("F2");
                    m.ChargeRate = "0.6";
                    var orderDetailIds = orderDetailList.Select(o => o.ID);
                    var orderPromotionDetails = orderPromotionDetailList.Where(o => orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order) ?? new List<OrderPromotionDetail>();
                    var promotionItems = orderPromotionDetails.SelectMany(o => o.PromotionItems).ToList() ?? new List<PromotionItem>();
                    decimal totalSCAmount = 0;
                    m.MoneyOff = GetPromotionStr(promotionItems, new List<PromotionType> { PromotionType.FullMoney, PromotionType.FullQuantity });
                    m.PointsCash = GetPromotionStr(promotionItems, new List<PromotionType> { PromotionType.PointsCash });
                    m.PointsCashForPoints = Math.Abs(promotionItems.Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.PromotionPoints)).ToString("F2");
                    m.TiktokActivity = GetPromotionStr(promotionItems, new List<PromotionType> { PromotionType.TiktokAcitvityDiscount });
                    m.IsMoneyOffBudget = promotionItems.Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity).Any(x => x.OpenBudget) ? "是" : "否";
                    m.IsPointsCashBudget = promotionItems.Where(x => x.Type == PromotionType.PointsCash).Any(x => x.OpenBudget) ? "是" : "否";
                    m.Coupon = GetPromotionStr(promotionItems, new List<PromotionType> { PromotionType.DiscountCoupon, PromotionType.Vouchers });
                    m.Medal = GetPromotionStr(promotionItems, new List<PromotionType> { PromotionType.Medal });
                    m.Seckill = GetPromotionStr(promotionItems, new List<PromotionType> { PromotionType.Seckill }, orderPromotionDetails, true);
                    m.Group = GetPromotionStr(promotionItems, new List<PromotionType> { PromotionType.Group }, orderPromotionDetails, true);
                    m.Member = promotionItems.Where(x => x.Type == PromotionType.Member || x.Type == PromotionType.MemberPromotion).Sum(x => x.PromotionPrice).ToString();
                    m.MemberPoints = promotionItems.Where(x => x.Type == PromotionType.Member).Sum(x => x.PromotionPoints).ToString();
                    decimal moneyOffSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.FullMoney, PromotionType.FullQuantity });
                    m.MoneyOffSC = moneyOffSC.ToString("F2");
                    totalSCAmount += moneyOffSC;
                    decimal couponSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.DiscountCoupon, PromotionType.Vouchers });
                    m.CouponSC = couponSC.ToString("F2");
                    totalSCAmount += couponSC;
                    decimal seckillSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.Seckill });
                    m.SeckillSC = seckillSC.ToString("F2");
                    totalSCAmount += seckillSC;
                    decimal groupSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.Group });
                    m.GroupSC = groupSC.ToString("F2");
                    totalSCAmount += groupSC;
                    decimal medalSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.Medal });
                    m.MedalSC = medalSC.ToString("F2");
                    totalSCAmount += medalSC;
                    decimal pointsCashSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.PointsCash });
                    m.PointsCashSC = pointsCashSC.ToString("F2");
                    totalSCAmount += pointsCashSC;
                    decimal memberPromotionSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.MemberPromotion });
                    m.MemberPromotionSC = memberPromotionSC.ToString("F2");
                    totalSCAmount += memberPromotionSC;
                    m.BackAmount = "";
                    m.BackPoints = "";
                    m.BackPostFee = "";
                    var totalOrderPrice = orderDetailList.Sum(x => x.OrlSalePrice * x.Quantity) ?? 0;
                    var totalOrderPoints = orderDetailList.Sum(x => x.OrlSalePoint * x.Quantity) ?? 0;
                    m.TotalOrderAmount = totalOrderPrice.ToString("F2");
                    m.TotalOrderPoints = totalOrderPoints.ToString("F2");
                    m.PlatActualAmount = ((orderRoot.Order.OrderStatus == OrderStatus.SystemClose || orderRoot.Order.OrderStatus == OrderStatus.Unpay) ? 0 : (orderRoot.Order.TransportFormType == TransportFormType.JDSend || orderRoot.Order.ProductSource3TP == ProductSource3TP.JD) ? orderRoot.Order.PostFee : 0).ToString("F2");
                    //平台运费实收 = 京东速配/京东自营商品时（实付运费 - 退还运费）(实际用户支付的，非预估运费接口返回的)
                    decimal platformPostFee = (orderRoot.Order.TransportFormType == TransportFormType.JDSend || orderRoot.Order.ProductSource3TP == ProductSource3TP.JD) ? orderRoot.Order.PostFee : 0;
                    var shopActualAmount = (orderRoot.Order.TotalPrice + orderRoot.Order.PostFee) + totalSCAmount - platformPostFee;

                    m.ShopActualAmount = shopActualAmount.ToString("F2");
                    var promotionList = (from a in promotionItems
                                         join c in CouponList on a.RefId equals c.ID
                                         where a.Type == PromotionType.DiscountCoupon || a.Type == PromotionType.Vouchers
                                         group new { a, c } by a.CouponCode into gp
                                         select new
                                         {
                                             CouponCode = gp.Key,
                                             Type = gp.Select(o => o.a.Type).FirstOrDefault(),
                                             Price = gp.Sum(o => o.a.PromotionPrice),
                                             Count = gp.Select(o => o.a.VCode).Distinct().Count(),
                                             CouponName = gp.Select(o => o.c.CouponName).FirstOrDefault()
                                         }).ToList();
                    var mergeStart = index;
                    for (int e = 0; e < promotionList.Count(); e++)
                    {
                        index += e;
                        var promotion = promotionList[e];
                        m.CouponType = promotion.Type.GetDescription();
                        m.VCode = promotion.CouponCode;
                        m.CouponName = promotion.CouponName;
                        m.CouponAmount = promotion.Price.ToString("F2");
                        m.CouponQty = promotion.Count.ToString();
                        excelUtils.SetRowForAuto(index, m);
                    }
                    if (promotionList.Count > 1)
                    {
                        for (int e = 0; e < 47; e++)
                        {
                            excelUtils.Merge(mergeStart, index, e, e);
                        }
                    }
                    else
                    {
                        excelUtils.SetRowForAuto(index, m);
                    }
                    ++index;
                    var returnOrderList = orderRoot.ReturnOrders?.Where(x => x.OrderID == orderRoot.Order.ID && x.ReturnOrderStatus == ReturnOrderStatus.Returned).ToList() ?? new List<ReturnOrder>();
                    for (int f = 0; f < returnOrderList.Count; f++)
                    {
                        var returnOrder = returnOrderList[f];
                        index = ExportOrderReturn(index, excelUtils, shopOrderRoot, orderRoot, returnOrder, orderPromotionList, CouponList);
                        ++index;
                    }

                }
            }
            excelUtils.WriteToFile(tempFilePath, fileName);
        }

        /// <summary>
        /// 退单导出
        /// </summary>
        /// <param name="index"></param>
        /// <param name="excelUtils"></param>
        /// <param name="shopOrderRoot"></param>
        /// <param name="orderRoot"></param>
        /// <param name="returnOrder"></param>
        /// <param name="orderPromotionDetailList"></param>
        /// <param name="CouponList"></param>
        /// <returns></returns>
        private int ExportOrderReturn(int index, ExcelUtils<OrderDaybookExcelModel> excelUtils, ShopOrderRoot shopOrderRoot, StatementRoot orderRoot, ReturnOrder returnOrder, List<OrderPromotionDetail> orderPromotionDetailList, List<DiscountCoupon> CouponList)
        {
            var returnOrderDetails = orderRoot.OrderDetails.Where(x => x.OrderMode == OrderMode.ReplenishOrder && x.ID == returnOrder.ReturnOrderDetailID).ToList();
            var orderDetails = orderRoot.OrderDetails.Where(x => x.OrderMode == OrderMode.Order && x.ID == returnOrder.OrderDetailID).ToList();

            var m = new OrderDaybookExcelModel();
            m.MallName = shopOrderRoot.MallName;
            m.ShopName = shopOrderRoot.ShopName;
            m.ShopCode = shopOrderRoot.ShopCode;
            m.TradeRebateNo = shopOrderRoot.TradeRebateNo;
            m.PayOrderNo = shopOrderRoot.PayOrderID;
            m.TransactionID = shopOrderRoot.TransactionID;
            m.PayDateTime = returnOrder.ReturnedTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
            m.OrderNo = orderRoot.Order.OrderNo;
            m.ReceiptTime = returnOrder.ReturnedTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
            m.OrderStatus = "已退款";
            m.PayType = GetPayTypeDesc(orderRoot.Order.OrderPayStatus, orderRoot.Order.PayType, returnOrder.ReturnAmount, returnOrder.ReturnBonus, 0, 0);
            var costPrice = (from a in returnOrderDetails
                             join b in orderDetails on a.SourceOrderDetailID equals b.ID
                             select new
                             {
                                 a.BackQuantity,
                                 b.CostPrice
                             }).Sum(o => o.CostPrice * o.BackQuantity) ?? 0;
            m.TotalCostAmount = costPrice.ToString("F2");
            decimal returnPostFee = returnOrder.ReturnAmount - returnOrderDetails.Sum(x => Convert.ToDecimal(x.BackPrice));
            if (returnPostFee > 0)
            {
                m.PostFee = (-returnPostFee).ToString("F2");
                m.ThirdPostFee = (-orderRoot.Order.JDSendPostFee).ToString("F2");
            }
            m.OrderAmount = (-returnOrder.ReturnAmount).ToString("F2");
            m.OrderPoints = (-returnOrder.ReturnBonus).ToString("F2");
            m.Charge = (-Math.Round(returnOrder.ReturnAmount * Convert.ToDecimal(0.006), 2)).ToString("F2");
            m.ChargeRate = "0.6";
            var orderDetailIds = returnOrderDetails.Select(o => o.ID);
            var _orderDetailIds = returnOrderDetails.Select(o => o.SourceOrderDetailID);
            var orderPromotionDetails = orderPromotionDetailList.Where(o => orderDetailIds.Contains(o.OrderDetailId) && o.ReturnOrderID == returnOrder.ID && o.Type == OrderPromotionDetailType.OrderBack).ToList() ?? new List<OrderPromotionDetail>();
            var _orderPromotionDetails = orderPromotionDetailList.Where(o => _orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order).ToList() ?? new List<OrderPromotionDetail>();
            var promotionItems = orderPromotionDetails.SelectMany(o => o.PromotionItems).ToList() ?? new List<PromotionItem>();
            var _promotionItems = _orderPromotionDetails.SelectMany(o => o.PromotionItems).ToList() ?? new List<PromotionItem>();
            _promotionItems = _promotionItems.Where(x => x.OpenBudget).ToList();
            var promtionTypes = _promotionItems.Select(x => x.Type).ToList();
            decimal totalSCAmount = 0;
            var _orderDetailsIds = orderDetails.Select(x => x.ID).ToList();
            var orderPromotion = orderPromotionDetailList.FirstOrDefault(o => _orderDetailsIds.Contains(o.OrderDetailId));
            m.MoneyOff = "-" + GetPromotionStrForReturn(promotionItems, orderPromotion, new List<PromotionType> { PromotionType.FullMoney, PromotionType.FullQuantity });
            m.IsMoneyOffBudget = _promotionItems.Where(x => x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity).Any(x => x.OpenBudget) ? "是" : "否";
            m.IsPointsCashBudget = _promotionItems.Where(x => x.Type == PromotionType.PointsCash).Any(x => x.OpenBudget) ? "是" : "否";
            m.MoneyOffBudgetBack = promotionItems.Where(x => promtionTypes.Contains(x.Type) && (x.Type == PromotionType.FullQuantity || x.Type == PromotionType.FullMoney)).Sum(x => x.BackPromotionPrice).ToString("F2");
            m.PointsCashBudgetBack = promotionItems.Where(x => promtionTypes.Contains(x.Type) && (x.Type == PromotionType.PointsCash)).Sum(x => x.BackPromotionPrice).ToString("F2");
            m.Coupon = "-" + GetPromotionStrForReturn(promotionItems, orderPromotion, new List<PromotionType> { PromotionType.DiscountCoupon, PromotionType.Vouchers });
            m.Medal = "-" + GetPromotionStrForReturn(promotionItems, orderPromotion, new List<PromotionType> { PromotionType.Medal });
            m.PointsCash = "-" + GetPromotionStrForReturn(promotionItems, orderPromotion, new List<PromotionType> { PromotionType.PointsCash });
            m.PointsCashForPoints = "-" + Math.Abs(promotionItems.Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.BackPromotionPoints)).ToString("F2");
            m.Seckill = "-" + GetPromotionStrForReturn(promotionItems, orderPromotion, new List<PromotionType> { PromotionType.Seckill }, orderPromotionDetails, true);
            m.Group = "-" + GetPromotionStrForReturn(promotionItems, orderPromotion, new List<PromotionType> { PromotionType.Group }, orderPromotionDetails, true);
            m.Member = "-" + promotionItems.Where(x => x.Type == PromotionType.Member).Sum(x => x.BackPromotionPrice).ToString("F2");
            m.MemberPoints = "-" + promotionItems.Where(x => x.Type == PromotionType.Member).Sum(x => x.BackPromotionPoints).ToString("F2");
            m.TiktokActivity = "-" + GetPromotionStrForReturn(promotionItems, orderPromotion, new List<PromotionType> { PromotionType.TiktokAcitvityDiscount });
            decimal moneyOffSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.FullMoney, PromotionType.FullQuantity }, true);
            m.MoneyOffSC = (-moneyOffSC).ToString("F2");
            totalSCAmount += moneyOffSC;
            decimal couponSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.DiscountCoupon, PromotionType.Vouchers }, true);
            m.CouponSC = (-couponSC).ToString("F2");
            totalSCAmount += couponSC;
            decimal seckillSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.Seckill }, true);
            m.SeckillSC = (-seckillSC).ToString("F2");
            totalSCAmount += seckillSC;
            decimal groupSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.Group }, true);
            m.GroupSC = (-groupSC).ToString("F2");
            totalSCAmount += groupSC;
            decimal medalSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.Medal }, true);
            m.MedalSC = (-medalSC).ToString("F2");
            totalSCAmount += medalSC;
            decimal pointsCashSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.PointsCash });
            m.PointsCashSC = (-pointsCashSC).ToString("F2");
            totalSCAmount += pointsCashSC;
            decimal memberPromotionSC = GetPromotionSCStr(promotionItems, new List<PromotionType> { PromotionType.MemberPromotion });
            m.MemberPromotionSC = (-memberPromotionSC).ToString("F2");
            totalSCAmount += memberPromotionSC;
            m.BackAmount = returnOrder.ReturnAmount.ToString("F2");
            m.BackPoints = returnOrder.ReturnBonus.ToString("F2");
            m.BackPostFee = returnPostFee.ToString("F2");
            var totalOrderPrice = returnOrderDetails.Sum(x => x.OrlSalePrice * x.Quantity) ?? 0;
            var totalOrderPoints = returnOrderDetails.Sum(x => x.OrlSalePoint * x.Quantity) ?? 0;
            m.TotalOrderAmount = (-totalOrderPrice).ToString("F2");
            m.TotalOrderPoints = (-totalOrderPoints).ToString("F2");
            //平台运费实收 = 京东速配/京东自营商品时（实付运费 - 退还运费）(实际用户支付的，非预估运费接口返回的)
            decimal platformPostFee = (orderRoot.Order.TransportFormType == TransportFormType.JDSend || orderRoot.Order.ProductSource3TP == ProductSource3TP.JD) ? orderRoot.Order.PostFee - returnPostFee : 0;
            var shopActualAmount = (orderRoot.Order.TotalPrice + orderRoot.Order.PostFee) + totalSCAmount - platformPostFee;
            m.ShopActualAmount = (-returnOrder.ReturnAmount).ToString("F2");

            //订单已退款金额
            decimal returnActualTotalPrice = returnOrder.ReturnAmount;

            //已退运费 = 已退款金额 - 订单实付金额
            decimal returnPostFeePrice = returnActualTotalPrice - returnOrderDetails.Sum(x => Convert.ToDecimal(x.BackPrice));
            //1. 如果小于0，则表示订单未退运费
            if (returnPostFeePrice < 0)
            {
                returnPostFeePrice = 0;
            }
            m.PlatActualAmount = "-" + returnPostFeePrice.ToString("F2");
            var promotionList = (from a in promotionItems
                                 join c in CouponList on a.RefId equals c.ID
                                 where a.Type == PromotionType.DiscountCoupon || a.Type == PromotionType.Vouchers
                                 group new { a, c } by a.CouponCode into gp
                                 select new
                                 {
                                     CouponCode = gp.Key,
                                     Type = gp.Select(o => o.a.Type).FirstOrDefault(),
                                     Price = gp.Sum(o => o.a.PromotionPrice),
                                     Count = gp.Select(o => o.a.VCode).Distinct().Count(),
                                     CouponName = gp.Select(o => o.c.CouponName).FirstOrDefault()
                                 }).ToList();
            var mergeStart = index;
            for (int e = 0; e < promotionList.Count(); e++)
            {
                index += e;
                var promotion = promotionList[e];
                m.CouponType = promotion.Type.GetDescription();
                m.VCode = promotion.CouponCode;
                m.CouponName = promotion.CouponName;
                m.CouponAmount = promotion.Price.ToString("F2");
                m.CouponQty = promotion.Count.ToString();
                excelUtils.SetRowForAuto(index, m);
            }
            if (promotionList.Count > 1)
            {
                for (int e = 0; e < 47; e++)
                {
                    excelUtils.Merge(mergeStart, index, e, e);
                }
            }
            else
            {
                excelUtils.SetRowForAuto(index, m);
            }
            return index;
        }

        /// <summary>
        /// 获取补差
        /// </summary>
        /// <param name="promotionItems"></param>
        /// <param name="promotionTypes"></param>
        /// <returns></returns>
        private decimal GetPromotionSCStr(List<PromotionItem> promotionItems, List<PromotionType> promotionTypes, bool isReturn = false)
        {
            if (promotionItems.Count == 0) { return 0; }
            if (isReturn)
            {
                return promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(x => x.BackSCAmount);
            }
            return promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(x => x.SCAmount);
        }

        /// <summary>
        /// 获取退优惠金额
        /// </summary>
        /// <param name="promotionItems"></param>
        /// <param name="_promotionDetail"></param>
        /// <param name="promotionTypes"></param>
        /// <param name="orderPromotionDetails">优惠明细</param>
        /// <param name="needConvert">是否需要转换</param>
        /// <returns></returns>
        private string GetPromotionStrForReturn(List<PromotionItem> promotionItems, OrderPromotionDetail _promotionDetail, List<PromotionType> promotionTypes, IEnumerable<OrderPromotionDetail> orderPromotionDetails = null, bool needConvert = false)
        {
            if (promotionItems.Count == 0)
            {
                return 0.ToString("F2");
            }
            if (needConvert)
            {
                _promotionDetail = _promotionDetail ?? new OrderPromotionDetail();
                var _promotionPoints = promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(o => o.BackPromotionPoints);
                var promotionProintValue = ProductHelper.GetPriceByPoint(_promotionDetail.ProductMoney, _promotionDetail.ProductBonus, _promotionPoints);
                var promotionPrice = promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(x => x.BackPromotionPrice) + promotionProintValue;
                return promotionPrice.ToString("F2");
            }
            return promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(x => x.BackPromotionPrice).ToString("F2");
        }
        /// <summary>
        /// 获取优惠金额
        /// </summary>
        /// <param name="promotionItems"></param>
        /// <param name="promotionTypes"></param>
        /// <param name="orderPromotionDetails">优惠明细</param>
        /// <param name="needConvert">是否需要转换</param>
        /// <returns></returns>
        private string GetPromotionStr(List<PromotionItem> promotionItems, List<PromotionType> promotionTypes, IEnumerable<OrderPromotionDetail> orderPromotionDetails = null, bool needConvert = false)
        {
            if (promotionItems.Count == 0)
            {
                return 0.ToString("F2");
            }
            if (needConvert)
            {
                var _promotionDetail = orderPromotionDetails.FirstOrDefault() ?? new OrderPromotionDetail();//拼团订单肯定只有一个订单优惠明细
                var _promotionPoints = promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(o => o.PromotionPoints);
                var promotionProintValue = ProductHelper.GetPriceByPoint(_promotionDetail.ProductMoney, _promotionDetail.ProductBonus, _promotionPoints);
                var promotionPrice = promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(x => x.PromotionPrice) + promotionProintValue;
                return promotionPrice.ToString("F2");
            }
            return promotionItems.Where(x => promotionTypes.Contains(x.Type)).Sum(x => x.PromotionPrice).ToString("F2");
        }


        #region 微信物流助手


        /// <summary>
        /// 订单线上发货--微信物流助手
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> DeliveryOnline(OnlineDeliveryRequest request, CMSUserSModel user)
        {
            Result result = CheckDeliveryData(request);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            var mallConfig = MallConfigBusiness.GetInstance.Get(request.MallID).Data ?? new MallConfig();
            if (!mallConfig.OpenWxMiniExpress)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("当前未开启线上发货"));
                return result;
            }
            var shopShowConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(request.MallID, request.ShopID).Data;
            if (shopShowConfig == null)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("请配置商户配置"));
                return result;
            }
            if (!shopShowConfig.OpenWxExpress)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("当前商户未开启线上发货"));
                return result;
            }
            bool locked = rep_Redis.LockeTake(request.OrderID + "", "OrderSend");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("订单正在处理，请稍后"));
                return result;
            }
            var historyBusiness = new OrderHistoryBusiness();
            historyBusiness.AddOld(request.OrderID, user);
            //修改订单
            using (var work = new UnitOfWork())
            {
                Order order = work.OrderRep.Get(x => x.ID == request.OrderID && x.MallID == request.MallID && x.ShopID == request.ShopID);

                if (order == null)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("订单不存在"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                if (order.OrderStatus != OrderStatus.Accepted && order.OrderStatus != OrderStatus.Send)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("订单状态异常,现状态:" + order.OrderStatus.GetDescription()));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                if (order.IsRefunding)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("订单存在未完成中的退款单"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                if (order.IsAllRefund)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("该笔订单已经全部退款完成"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                if (order.ProductSource3TP == ProductSource3TP.JD || order.ProductSource3TP == ProductSource3TP.JDCPT || order.ProductSource3TP == ProductSource3TP.JDVOP)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("京东订单不支持自主发货"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }

                //校验是否已发货
                var orderOnlineDelivery = orderOnlineDeliveryRepo.GetOne(request.OrderID);
                if (orderOnlineDelivery != null && orderOnlineDelivery.DeliveryStatus != OnlineDeliveryStatus.PickUpFail
                    && orderOnlineDelivery.DeliveryStatus != Enum.OnlineDeliveryStatus.Cancel
                    && orderOnlineDelivery.DeliveryStatus != Enum.OnlineDeliveryStatus.HandCancel)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("当前已发货，请勿重复处理"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }


                var shopAddress = ShopAddressBusiness.GetInstance.Get(request.ShopAddressID, order.MallID).Data;
                if (shopAddress == null)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("参数错误，未获取到商铺地址信息"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }

                var orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == order.ID && x.Status == Status.Normal && x.OrderMode == OrderMode.Order).ToList();
                WxMiniExpressConfig expressConfig = null;
                if (shopShowConfig.WxExpressType == 1 || shopShowConfig.WxExpressType == 2)
                {
                    expressConfig = WxMiniExpressConfigBusiness.GetInstance.GetConfigDeliveryByDeliveryID(request.MallID, shopShowConfig.WxExpressType == 1 ? 0 : request.ShopID, request.DeliveryID);
                }
                else
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("微信助手账号签约类型错误，请检查"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                if (expressConfig == null)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("未查询到指定配置，请检查"));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                OrderOnlineDelivery entity = GetDeliveryEntity(request, shopAddress, user);

                entity.OrderID = order.ID;
                entity.BizID = expressConfig.BizID;
                entity.AccountType = expressConfig.Type;
                var orderReuqest = GetExpressAddOrderRequest(order, entity, expressConfig, orderDetails, mallConfig);
                entity.DeliveryOrderID = orderReuqest.order_id;
                entity.WxMiniAppID = mallConfig.WxMiniAppID;

                var accessTokenRes = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest
                {
                    AppID = mallConfig.WxMiniAppID
                }, request.MallID, request.MallID.ToString());
                if (accessTokenRes.Code != 1)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("获取小程序token失败：" + accessTokenRes.Msg));
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                orderOnlineDeliveryRepo.Insert(entity);
                var res = await ExpressAddOrderService.GetInstance.Execute(orderReuqest, request.MallID, accessTokenRes.Data, order.OrderNo);
                if (!res.IsSuccess())
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("生成运单失败：" + res.errmsg + ";" + res.delivery_resultmsg));
                    entity.Status = Status.Deleted;
                    orderOnlineDeliveryRepo.UpdateOne(x => x.ID == entity.ID, entity);
                    rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                    return result;
                }
                entity.DeliveryOrderID = res.order_id;
                entity.WaybillID = res.waybill_id;
                orderOnlineDeliveryRepo.UpdateOne(x => x.ID == entity.ID, entity);
                if (orderOnlineDelivery != null)
                {
                    orderOnlineDelivery.Status = Status.Deleted;
                    orderOnlineDelivery.UpdateTime = DateTime.Now;
                    orderOnlineDelivery.Updator = user.Name;
                    orderOnlineDelivery.UpdatorID = user.ID;
                    orderOnlineDeliveryRepo.UpdateOne(x => x.ID == orderOnlineDelivery.ID, orderOnlineDelivery);
                }
                //将订单状态变更为 DeliveryMethod
                work.OrderRep.UpdateDeliveryMethod(work, order.ID, DeliveryMethodEnum.Online_WxMini, user.Name, order.UpdatorID);
                work.Save();
                //添加获取轨迹任务（待op接上小程序消息通知）
                orderLogisticsTaskRepo.Insert(new OrderLogisticsTask(order.MallID, order.ID));

                //添加物流信息
                GetExpress(order, entity, user);

                // 拦截时推送
                // 非自提订单发货推送消息
                ClientMessageTaskBusiness.GetInstance.AddTaskForOrderDelivery(order);

                historyBusiness.AddOneOrderHistory(order.ID, order.UID, order.UserName, "上线发货", OrderOperateType.Order_Send);
                historyBusiness.AddNew();
                rep_Redis.LockRelease(request.OrderID + "", "OrderSend");
                return result;
            }
        }

        /// <summary>
        /// 添加物流信息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderOnlineDelivery"></param>
        /// <param name="user"></param>
        private void GetExpress(Order order, OrderOnlineDelivery orderOnlineDelivery, CMSUserSModel user)
        {
            //先删除之前的数据
            expressRep.DeleteMany(x => x.OrderID == order.ID && x.SourceType == Enum.Express.SourceType.Shopping);
            var express = new Express()
            {
                AddressFrom = order.SendAddress,
                AddressTo = order.Address(),
                CheckStatus = ExpressCheckStatus.NoResults,
                CompanyCode = orderOnlineDelivery.DeliveryID,
                CompanyName = orderOnlineDelivery.DeliveryCompany,
                CreateTime = DateTime.Now,
                CreatorID = user.ID,
                CreatorName = user.NickName,
                CurrentStatus = ExpressCurrentStatus.OnWay,
                Desc = "",
                ErrorNumber = 0,
                ExpressNumber = orderOnlineDelivery.WaybillID,
                MallID = order.MallID,
                Message = "",
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ShopID = order.ShopID,
                SourceType = Enum.Express.SourceType.Shopping,
                UpdateTime = DateTime.Now,
            };

            this.expressRep.Insert(express);
        }

        /// <summary>
        /// 组装发货实体
        /// </summary>
        /// <param name="order"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private ThirdParty.Service.Impl.WxMini.Request.ExpressAddOrderRequest GetExpressAddOrderRequest(Order order, OrderOnlineDelivery entity, WxMiniExpressConfig expressConfig, List<OrderDetail> orderDetails, MallConfig mallConfig)
        {

            var request = new ThirdParty.Service.Impl.WxMini.Request.ExpressAddOrderRequest();
            request.insured = new ThirdParty.Service.Impl.WxMini.Request.Insured
            {
                insured_value = Convert.ToInt16(entity.InsuredPrice * 100),
                use_insured = entity.Insured ? 1 : 0
            };
            request.delivery_id = entity.DeliveryID;
            request.order_id = order.OrderNo + DateTime.Now.ToString("yyyyMMddHHmmss");
            request.sender = new ThirdParty.Service.Impl.WxMini.Request.Sender_Receiver
            {
                address = entity.Address,
                province = entity.Province,
                city = entity.City,
                area = entity.District,
                mobile = entity.FromMobile,
                name = entity.FromUser
            };
            request.cargo = new ThirdParty.Service.Impl.WxMini.Request.Cargo
            {
                count = entity.Pakages,
                weight = entity.Weight,
                space_x = entity.Length,
                space_y = entity.Width,
                space_z = entity.Height,
                detail_list = new List<ThirdParty.Service.Impl.WxMini.Request.DetailList>()
            };
            request.add_source = 2;
            request.biz_id = expressConfig.BizID;
            request.custom_remark = "";
            request.wx_appid = mallConfig.WxMiniAppID;
            request.tagid = order.ShopID;
            request.shop = new ThirdParty.Service.Impl.WxMini.Request.Goods();
            var productIds = orderDetails.Select(x => x.ProductID).Distinct().ToList();
            request.expect_time = TimeStampHelper.GetTimeStampByDT(entity.PreTime);
            var photos = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            foreach (var item in orderDetails)
            {
                if (item.Quantity - item.BackQuantity <= 0) { continue; }
                var photo = photos.FirstOrDefault(x => x.RID == item.ProductID);

                request.shop.detail_list.Add(new ThirdParty.Service.Impl.WxMini.Request.GoodsInfo
                {
                    goods_desc = item.PropertyValueNames,
                    goods_name = item.ProductName,
                    goods_img_url = ImageUtility.GetPhotoByUrl(photo.Url)
                });
                request.cargo.detail_list.Add(new ThirdParty.Service.Impl.WxMini.Request.DetailList
                {
                    name = item.ProductName,
                    count = item.Quantity - item.BackQuantity
                });
            }
            request.service = new ThirdParty.Service.Impl.WxMini.Request.ExpressService
            {
                service_name = entity.ServiceName,
                service_type = entity.ServiceType

            };
            request.receiver = new ThirdParty.Service.Impl.WxMini.Request.Sender_Receiver
            {
                address = order.ReceiveAddress,
                province = order.Province,
                city = order.City,
                area = order.District,
                mobile = order.ReceiverPhone,
                name = order.Receiver
            };
            return request;
        }

        /// <summary>
        /// 获取发货实体
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private OrderOnlineDelivery GetDeliveryEntity(OnlineDeliveryRequest request, Entity.Store.ShopAddress shopAddress, CMSUserSModel user)
        {
            OrderOnlineDelivery entity = ModelConverter.ConvertObject<OnlineDeliveryRequest, OrderOnlineDelivery>(request);
            entity.CreateTime = entity.UpdateTime = DateTime.Now;
            entity.Creator = entity.Creator = user.Name;
            entity.CreatorID = entity.CreatorID = user.ID;
            entity.Status = Status.Normal;
            entity.DeliveryStatus = OnlineDeliveryStatus.Pending;
            entity.ProvinceID = shopAddress.ProvinceID;
            entity.Province = shopAddress.Province;
            entity.CityID = shopAddress.CityID;
            entity.City = shopAddress.City;
            entity.District = shopAddress.District;
            entity.DistrictID = shopAddress.DistrictID;
            entity.Town = shopAddress.Town;
            entity.TownID = shopAddress.TownID;
            entity.Address = shopAddress.Address;
            return entity;
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        private Result CheckDeliveryData(OnlineDeliveryRequest request)
        {

            if (request.MallID <= 0 || request.ShopID < 0 || request.OrderID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }


            if (string.IsNullOrEmpty(request.DeliveryCompany) || string.IsNullOrEmpty(request.DeliveryID))
            {
                return Result.Error(CodeEnum.ParamError, "请选择发货公司");
            }

            if (request.ServiceType < 0)
            {
                return Result.Error(CodeEnum.ParamError, "请选择物流服务类型");
            }

            if (request.ShopAddressID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请选择发件地址");
            }

            if (string.IsNullOrEmpty(request.FromUser) || string.IsNullOrEmpty(request.FromMobile))
            {
                return Result.Error(CodeEnum.ParamError, "请输入发件人信息");
            }

            if (!request.PreTime.HasValue)
            {
                return Result.Error(CodeEnum.ParamError, "请选择预约上面取件时间");
            }

            if (request.PreTime.Value < DateTime.Now.AddMinutes(29))
            {
                return Result.Error(CodeEnum.ParamError, "请选择预约时间需提前30分钟");
            }
            if (request.Pakages <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请输入包裹数");
            }
            if (request.Weight <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请输入总重量");
            }
            if (request.Length <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请输入货物长度");
            }
            if (request.Length * 100 != (int)(request.Length * 100))
            {
                return Result.Error(CodeEnum.ParamError, "输入货物长度仅保留两位小数");
            }
            if (request.Width <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请输入货物宽度");
            }
            if (request.Width != (int)request.Width)
            {
                return Result.Error(CodeEnum.ParamError, "输入货物宽度必须是整数");
            }
            if (request.Height <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请输入货物高度");
            }
            if (request.Height != (int)request.Height)
            {
                return Result.Error(CodeEnum.ParamError, "输入货物高度必须是整数");
            }
            if (request.Insured && request.InsuredPrice <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请输入保价金额");
            }
            return Result.Success();
        }

        /// <summary>
        /// 获取订单发货信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result<GetOrderOnlieDeliveryModel>> GetOrderOnlieDelivery(GetOrderOnlieDeliveryRequest request)
        {
            var data = new GetOrderOnlieDeliveryModel();
            var orderOnlineDelivery = orderOnlineDeliveryRepo.Get(x => x.OrderID == request.OrderID && x.Status == Mc.Mall.Enum.Status.Normal, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            if (orderOnlineDelivery != null)
            {
                data.OrderOnlieDelivery = ModelConverter.ConvertObject<OrderOnlineDelivery, OrderOnlieDeliveryModel>(orderOnlineDelivery);
            }

            var mallConfig = MallConfigBusiness.GetInstance.Get(request.MallID).Data;
            if (mallConfig == null)
            {
                return Result<GetOrderOnlieDeliveryModel>.Error(CodeEnum.Error, "参数错误");
            }
            if (!mallConfig.OpenWxMiniExpress)
            {
                data.CanOnlineDelivery = false;
                return Result<GetOrderOnlieDeliveryModel>.Success(data);
            }
            var shopShowConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(request.MallID, request.ShopID).Data;
            if (shopShowConfig == null)
            {
                return Result<GetOrderOnlieDeliveryModel>.Error(CodeEnum.Error, "参数错误");
            }
            data.CanOnlineDelivery = shopShowConfig.OpenWxExpress;
            if (data.CanOnlineDelivery)
            {
                data.WxDeliveryCompanyList = (await WxMiniExpressConfigBusiness.GetInstance.GetConfigDelivery(request.MallID, request.ShopID))?.Data ?? new List<BusinessModel.WxMiniExpress.WxDeliveryCompanyModel>();
            }
            return Result<GetOrderOnlieDeliveryModel>.Success(data);
        }


        /// <summary>
        /// 运单取消
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<Result> OnlineDeliveryCancel(long mallId, long shopId, long orderId, CMSUserSModel user)
        {
            var orderDelivery = orderOnlineDeliveryRepo.Get(x => x.OrderID == orderId && x.MallID == mallId && x.ShopID == shopId && x.Status == Status.Normal);
            if (orderDelivery == null)
            {
                return Result.Error(CodeEnum.ParamError, "未查询到指定");
            }
            if (orderDelivery.DeliveryStatus == OnlineDeliveryStatus.Cancel || orderDelivery.DeliveryStatus == OnlineDeliveryStatus.HandCancel)
            {
                return Result.Error(CodeEnum.Error, "运单已取消");
            }
            bool locked = rep_Redis.LockeTake(orderId + "", "OrderSend");
            if (!locked)
            {
                return Result.Error(CodeEnum.ParamError, "订单正在处理，请稍后");
            }
            var res = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = orderDelivery.WxMiniAppID }, orderDelivery.MallID, orderDelivery.WxMiniAppID);
            if (res.Code != 1)
            {
                rep_Redis.LockRelease(orderId + "", "OrderSend");
                return Result.Error(CodeEnum.Error, "获取token失败:" + res.Msg);
            }
            var cancelRes = await ExpressOrderCancelService.GetInstance.Execute(new ThirdParty.Service.Impl.WxMini.Request.ExpressOrderCancelRequest
            {
                delivery_id = orderDelivery.DeliveryID,
                order_id = orderDelivery.DeliveryOrderID,
                waybill_id = orderDelivery.WaybillID
            }, orderDelivery.MallID, res.Data, orderId.ToString());
            if (!cancelRes.IsSuccess())
            {
                rep_Redis.LockRelease(orderId + "", "OrderSend");
                return Result.Error(CodeEnum.Error, "运单取消失败:" + cancelRes.errmsg);
            }
            orderLogisticsTaskRepo.UpdateMany(x => x.OrderID == orderId, x => x.Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess).Set(t => t.Msg, "手动取消"));
            orderOnlineDeliveryRepo.UpdateOne(x => x.ID == orderDelivery.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.Updator, user.NickName)
            .Set(t => t.UpdatorID, user.ID)
            .Set(t => t.DeliveryStatus, OnlineDeliveryStatus.HandCancel));
            rep_Redis.LockRelease(orderId + "", "OrderSend");
            return Result.Success();
        }



        #endregion

        /// <summary>
        /// 刷数据 更新订单拓展数据
        /// </summary>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result<int> OrderExpandUpd(int page, int size)
        {
            DateTime minTime = new DateTime(2020, 01, 01, 0, 0, 0, 0);
            Dictionary<long, Tuple<long, long>> dictOrder = new Dictionary<long, Tuple<long, long>>();
            using (UnitOfWork work = new UnitOfWork())
            {
                dictOrder = work.OrderRep.GetList(x => x.CreateTime > minTime).OrderByDescending(x => x.ID).Skip((page - 1) * size).Take(size).Select(x => new { x.ID, x.ShopID, x.MallID }).ToList()
                    .ToDictionary(x => x.ID, x => new Tuple<long, long>(x.ShopID, x.MallID));
            }
            var orderIds = dictOrder.Select(x => x.Key).ToList();
            var shopIds = dictOrder.Select(x => x.Value.Item1).Where(x => x != BusinessConfig.VirtulShopID).Distinct().ToList();
            var mallShopList = shopShowConfigRep.GetList(x => shopIds.Contains(x.ShopID)).ToList();
            var orderExpandList = orderExpandRep.GetList(x => orderIds.Contains(x.OrderID), readPreference: ReadPreference.PrimaryPreferred);
            var _orderExpandList = new List<OrderExpand>();
            foreach (var item in dictOrder)
            {
                bool isMallShop = mallShopList.FirstOrDefault(x => x.ShopID == item.Value.Item1)?.IsMallShop ?? false;
                var orderExpand = orderExpandList.FirstOrDefault(x => x.OrderID == item.Key);
                if (orderExpand != null)
                {
                    orderExpandRep.UpdateOne(x => x.OrderID == item.Key, x => x.Set(x => x.IsMallShop, isMallShop));
                }
                else
                {
                    orderExpand = new OrderExpand();
                    orderExpand.OrderID = item.Key;
                    orderExpand.IsMallShop = isMallShop;
                    orderExpand.MallID = item.Value.Item2;
                    orderExpand.ShopID = item.Value.Item1;
                    _orderExpandList.Add(orderExpand);
                }
            }
            if (_orderExpandList.Count > 0)
            {
                orderExpandRep.InsertBatch(_orderExpandList);
            }
            return Result<int>.Success(dictOrder.Count);
        }

        /// <summary>
        /// 订单取消任务创建
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public string FlushOrderCancelTask(long mallId, long orderId)
        {

            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.MallID == mallId && x.ID == orderId);
                if (order == null)
                {
                    return "未查询到订单数据";
                }
                if (order.OrderPayStatus == OrderPayStatus.Payed)
                {
                    return "订单已支付";
                }
                var task = new UnPayOrderCancelTask();
                task.CancelTime = DateTime.Now.AddMinutes(1);
                task.MallID = order.MallID;
                task.ShopID = order.ShopID;
                task.OrderTime = order.CreateTime;
                task.OrderId = order.ID;
                unPayOrderCancelTaskRep.Insert(task);
            }
            return "任务创建成功";
        }
    }

}