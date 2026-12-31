using Mallcoo.Extensions;
using Mc.Mall.Enum;
using Mc.UniqueCode.Client;
using MongoDB.Bson.IO;
using Newtonsoft.Json;
using NLog;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;
using ShoppingMall.ContractModel.XinHe.Request;
using ShoppingMall.ContractModel.XinHe.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General;
using ShoppingMall.General.GeneralService;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business.MallShop;
using System.Linq.Expressions;
using OpenRepository = ShoppingMall.Open.Repository;

namespace ShoppingMallService.Business
{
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

        #region Init Repo

        private Logger _logger = NLogFactory.Instance;

        /// <summary>
        /// 商户维度交易分账
        /// </summary>
        TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 订单操作日志记录
        /// </summary>
        OrderLogRepository orderLogRep => RepositoryContainer.Resolve<OrderLogRepository>();

        /// <summary>
        /// 订单历史记录
        /// </summary>
        OrderHistoryRepository orderHistoryRep => RepositoryContainer.Resolve<OrderHistoryRepository>();

        /// <summary>
        /// 订单交易记录
        /// </summary>
        OpenRepository.OrderRecordedRepository orderRecordedRep => RepositoryContainer.Resolve<OpenRepository.OrderRecordedRepository>();



        // <summary>
        /// 重复提交跟踪表
        /// </summary>
        OpenRepository.Mongo.AutoIncrementedRepository autoIncrementedRep => RepositoryContainer.Resolve<OpenRepository.Mongo.AutoIncrementedRepository>();

        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 提货券
        /// </summary>
        DeliveryCouponRepository deliveryCouponRepAcknowledged = new DeliveryCouponRepository(MongoDB.Driver.WriteConcern.Acknowledged);

        /// <summary>
        ///  第三方订单自主购买任务表 仓储
        /// </summary>
        ThirdPartyOrderBuyTaskRepository tpOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        /// <summary>
        ///  商场配置信息 仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 未支付订单 自动取消任务
        /// </summary>
        UnPayOrderCancelTaskRepository unPayOrderCancelTaskRep => RepositoryContainer.Resolve<UnPayOrderCancelTaskRepository>();


        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceRepository invoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 定制订单仓储
        /// </summary>
        private CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();

        private static DrpReturnStockTaskRepository drpReturnStockTaskRep => RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();
        /// <summary>
        /// 状态变更任务
        /// </summary>
        DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();

        /// <summary>
        /// 自动退还积分任务表
        /// </summary>
        BonusReturnTaskRepository BonusReturnTaskRep
        {
            get { return RepositoryContainer.Resolve<BonusReturnTaskRepository>(); }
        }

        /// <summary>
        /// 优惠券回滚任务表
        /// </summary>
        CouponRollbackTaskRepository couponRollbackTaskRep => RepositoryContainer.Resolve<CouponRollbackTaskRepository>();

        /// <summary>
        /// 订单库存归还任务（积分商城）
        /// </summary>
        InventoryReturnNewRepository InventoryReturnNewRep
        {
            get { return RepositoryContainer.Resolve<InventoryReturnNewRepository>(); }
        }

        /// <summary>
        /// 交易单拓展表
        /// </summary>
        OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        /// <summary>
        /// 退款记录表
        /// </summary>
        ReturnOrderRecordRepository returnOrderRecordRep => RepositoryContainer.Resolve<ReturnOrderRecordRepository>();

        /// <summary>
        /// 订单拓展表
        /// </summary>
        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();
        #endregion

        #region 订单列表查询

        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="search"></param>
        /// <param name="isExport">是否是导出数据</param>
        /// <returns></returns>
        public ResponseModel<OrderResponse> Search(OrderRequest search)
        {
            ResponseModel<OrderResponse> result = new ResponseModel<OrderResponse>()
            {
                Data = new OrderResponse()
            };

            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 基础数据获取

                    var predicate = GetSearchWhere(search, work);
                    var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    query = SortBuilder.OrderBy<Order>(query, "CreateTime", "");
                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Skip(skip).Take(search.PageSize).ToList();

                    var orders = entitys;
                    var orderIds = orders.Select(r => r.ID).ToList();

                    var orderTradeIds = orders.Select(r => r.OrderTradeID).ToList();
                    var orderTrades = work.OrderTradeRep.GetList(r => orderTradeIds.Contains(r.ID)).ToDictionary(x => x.ID);

                    var orderDetailsList = work.OrderDetailRep.GetList(r => orderIds.Contains(r.OrderID) && r.OrderMode == OrderMode.Order).ToList();
                    var orderDetails = orderDetailsList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                    var orderDetailIds = orderDetailsList.Select(o => o.ID).ToList();

                    var orderReturns = work.Set<ReturnOrder>().Where(r => orderIds.Contains(r.OrderID)).OrderByDescending(r => r.CreateTime).ToList().GroupBy(x => x.OrderID).ToDictionary(x => x.Key);

                    #endregion

                    List<Mc.Mall.Service.ContractModel.ShopInfoModel> shopInfos = new List<Mc.Mall.Service.ContractModel.ShopInfoModel>();
                    Dictionary<long, Product> productsDic = new Dictionary<long, Product>();
                    Dictionary<long, ProductChannel> channelsDic = new Dictionary<long, ProductChannel>();
                    Dictionary<string, TradeRebate> tradeRebateDic = new Dictionary<string, TradeRebate>();
                    Dictionary<long, IGrouping<long, OrderPromotionDetail>> orderPromotionDetailDic = new Dictionary<long, IGrouping<long, OrderPromotionDetail>>();
                    Dictionary<long, Tuple<decimal, decimal>> ppRate = new Dictionary<long, Tuple<decimal, decimal>>();
                    if (orders.Count > 0)
                    {
                        #region 商场商户
                        Dictionary<long, List<long>> orderGroupByMalls = new Dictionary<long, List<long>>();
                        orders.GroupBy(A => A.MallID).ForEach(x =>
                        {
                            var shopids = x.Select(s => s.ShopID).Distinct().ToList();
                            orderGroupByMalls.Add(x.Key, shopids);
                        });

                        shopInfos = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(orderGroupByMalls);
                        #endregion

                        #region 商品信息
                        var productIDs = orderDetailsList.Select(x => x.ProductID).Distinct().ToList();
                        productsDic = work.ProductRep.GetList(x => productIDs.Contains(x.ID)).ToDictionary(x => x.ID);

                        #endregion

                        #region 渠道信息
                        var channelIDs = productsDic.Select(x => x.Value.ChannelID).Distinct().ToList();
                        channelsDic = work.ProductChannelRep.GetList(x => channelIDs.Contains(x.ID)).ToDictionary(x => x.ID);

                        #endregion

                        #region 合单交易单信息
                        var tradeRebateNos = orders.Select(x => x.TradeRebateNo).Distinct().ToList();

                        if (tradeRebateNos.Count > 0)
                        {
                            tradeRebateDic = tradeRebateRep.GetList(x => tradeRebateNos.Contains(x.TradeRebateNo)).ToDictionary(x => x.TradeRebateNo);
                        }

                        #endregion

                        #region 优惠明细信息
                        var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => orderIds.Contains(o.OrderID) && o.Type == OrderPromotionDetailType.Order).ToList();
                        orderPromotionDetailDic = orderPromotionDetailList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
                        #endregion

                        //获取订单的积分兑换比例
                        ppRate = GetPricePointsRate(search.MallID, orders.Where(x => x.TotalPoints > 0).Select(x => x.OrderTradeID).Distinct().ToList());
                    }
                    #region 拼接结果集数据

                    foreach (var order in orders)
                    {
                        var orderSModel = new OrderSModel();
                        orderSModel.OrderItem = ModelConverter.ConvertObject<Order, OrderItem>(order);

                        #region 汇总交易信息到OrderItem上
                        var orderTrade = orderTrades[order.OrderTradeID];
                        if (orderTrade.IsCombinePay && string.IsNullOrEmpty(order.TradeRebateNo) == false && tradeRebateDic.ContainsKey(order.TradeRebateNo))
                        {
                            var tradeRebate = tradeRebateDic[order.TradeRebateNo];
                            orderSModel.OrderItem.PayOrderID = tradeRebate.PayOrderId;
                            orderSModel.OrderItem.TransactionID = tradeRebate.TransactionId;
                        }
                        else
                        {
                            orderSModel.OrderItem.PayOrderID = orderTrade.PayOrderID;
                            orderSModel.OrderItem.TransactionID = orderTrade.PaymentTradeNo;
                        }

                        #endregion

                        #region 优惠信息

                        if (orderPromotionDetailDic != null && orderPromotionDetailDic.Count > 0 && orderPromotionDetailDic.ContainsKey(order.ID))
                        {
                            //含有积分的情况需要转换
                            var _orderPromotionDetails = orderPromotionDetailDic.ContainsKey(order.ID) ? orderPromotionDetailDic[order.ID].ToList() : new List<OrderPromotionDetail>();
                            foreach (var item in _orderPromotionDetails)
                            {
                                var detailItems = item.PromotionItems ?? new List<PromotionItem>();
                                foreach (var it in detailItems)
                                {
                                    //优惠积分转换
                                    it.PromotionPrice += ProductHelper.GetPriceByPoint(item.ProductMoney, item.ProductBonus, it.PromotionPoints);
                                    it.SubPromotionPrice += ProductHelper.GetPriceByPoint(item.ProductMoney, item.ProductBonus, it.SubPromotionPoints);
                                    it.BackPromotionPrice += ProductHelper.GetPriceByPoint(item.ProductMoney, item.ProductBonus, it.BackPromotionPoints);
                                }
                            }
                            orderSModel.OrderPromotionDetailItems = ModelConverter.ConvertObject<List<OrderPromotionDetail>, List<OrderPromotionDetailItem>>(_orderPromotionDetails);
                        }

                        #endregion

                        #region OrderDetail信息

                        var _orderDetails = orderDetails[order.ID];
                        var shopInfo = shopInfos.FirstOrDefault(x => x.ShopID == _orderDetails.FirstOrDefault().ShopID && x.MallID == _orderDetails.FirstOrDefault().MallID);
                        _orderDetails.ForEach(x =>
                        {
                            var _orderDetailItem = ModelConverter.ConvertObject<OrderDetail, OrderDetailItem>(x);

                            var _product = productsDic.ContainsKey(x.ProductID) ? productsDic[x.ProductID] : new Product();

                            _orderDetailItem.MallName = shopInfo != null ? shopInfo.MallName : "";
                            _orderDetailItem.ShopName = shopInfo != null ? shopInfo.ShopName : "";
                            _orderDetailItem.ChannelName = channelsDic.ContainsKey(_product.ChannelID) ? channelsDic[_product.ChannelID].Name : "自建";

                            if (order.ProductSource3TP == ProductSource3TP.JD || order.ProductSource3TP == ProductSource3TP.JDCPT || order.ProductSource3TP == ProductSource3TP.JDVOP)
                            {
                                _orderDetailItem.CostPrice = 0;//京东自营商品的成本价，不对外展示
                            }
                            _orderDetailItem.Remark1 = _product.Remark1;
                            _orderDetailItem.Remark2 = _product.Remark2;
                            if (ppRate.ContainsKey(order.OrderTradeID))
                            {
                                var productMoney = ppRate[order.OrderTradeID].Item1;
                                var productBonus = ppRate[order.OrderTradeID].Item2;
                                if (x.OrlSalePrice.HasValue)
                                {
                                    var pointMoney = (x.Price) * (x.Quantity - x.BackQuantity) - (x.SubTotalPrice + orderSModel.OrderPromotionDetailItems.Where(t => t.OrderDetailId == x.ID).SelectMany(t => t.PromotionItems).Sum(o => o.SubPromotionPrice));
                                    if (pointMoney <= 0)
                                    {
                                        pointMoney = (x.Price - x.OrlSalePrice.Value) * x.BackQuantity;
                                    }
                                    _orderDetailItem.PointsDeductionPrice = ProductHelper.GetPriceByPoint(productMoney, productBonus, x.SubTotalPoints);
                                    if (pointMoney < _orderDetailItem.PointsDeductionPrice)
                                    {
                                        _orderDetailItem.PointsDeductionPrice = pointMoney;
                                    }
                                }
                                else
                                {
                                    _orderDetailItem.PointsDeductionPrice = ProductHelper.GetPriceByPoint(productMoney, productBonus, x.SubTotalPoints);
                                }
                            }
                            orderSModel.OrderDetailItems.Add(_orderDetailItem);
                        });

                        #endregion



                        if (orderReturns.ContainsKey(order.ID))
                        {
                            orderSModel.ReturnOrderItems = ModelConverter.ConvertObject<List<ReturnOrder>, List<ReturnOrderItem>>(orderReturns[order.ID].ToList());
                        }
                        if (ppRate.ContainsKey(order.OrderTradeID))
                        {
                            var productMoney = ppRate[order.OrderTradeID].Item1;
                            var productBonus = ppRate[order.OrderTradeID].Item2;
                            orderSModel.OrderItem.OrderPointsDeductionPrice = ProductHelper.GetPriceByPoint(productMoney, productBonus, orderSModel.OrderItem.TotalPoints);
                        }

                        result.Data.OrderSModels.Add(orderSModel);
                    }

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
        /// 获取积分兑换比例
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeIds"></param>
        /// <returns></returns>
        public Dictionary<long, Tuple<decimal, decimal>> GetPricePointsRate(long mallID, List<long> orderTradeIds)
        {
            var dict = new Dictionary<long, Tuple<decimal, decimal>>();
            orderTradeIds = orderTradeIds.Distinct().ToList();
            var orderTradeExpands = orderTradeExpandRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID));
            var mallConfig = mallConfigRep.GetByMallID(mallID);
            foreach (var orderTradeId in orderTradeIds)
            {
                var orderTradeExpand = orderTradeExpands.FirstOrDefault(x => x.OrderTradeID == orderTradeId);
                if (orderTradeExpand == null)
                {
                    dict.Add(orderTradeId, new Tuple<decimal, decimal>(mallConfig.ProductMoney, mallConfig.ProductBonus));
                    continue;
                }
                dict.Add(orderTradeId, new Tuple<decimal, decimal>(orderTradeExpand.ProductMoney, orderTradeExpand.ProductBonus));
            }
            return dict;
        }

        /// <summary>
        /// 根据订单交易流水号获取订单列表
        /// </summary>
        /// <param name="orderTradeId"></param>
        /// <returns></returns>
        public List<Order> GetListByTradeId(long orderTradeId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetList(x => x.OrderTradeID == orderTradeId).ToList();
            }
        }



        #region 订单列表查询专用 Private Method
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private Expression<Func<Order, bool>> GetSearchWhere(OrderRequest search, OrderUnitOfWork work)
        {
            var predicate = PredicateBuilder.True<Order>().And(r => r.Status == Mc.Mall.Enum.Status.Normal && r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));
            var pre_OrderDetail = PredicateBuilder.True<OrderDetail>();

            #region 核销状态过滤
            if (search.ShopID > 0)
            {
                predicate = predicate.And(r => r.ShopID == search.ShopID).And(x => x.MallID == search.MallID);

                pre_OrderDetail = pre_OrderDetail.And(r => r.ShopID == search.ShopID);

            }
            else if (search.MallID > 0)
            {
                predicate = predicate.And(r => r.MallID == search.MallID);
                pre_OrderDetail = pre_OrderDetail.And(r => r.MallID == search.MallID);

            }
            #endregion

            if (search.ChannelID > 0)
            {
                predicate = predicate.And(r => r.ChannelID == search.ChannelID);
            }

            if (!string.IsNullOrWhiteSpace(search.OrderNo))
            {
                predicate = predicate.And(r => r.OrderNo.Contains(search.OrderNo));
            }
            if (search.OrderIds != null && search.OrderIds.Count > 0)
            {
                predicate = predicate.And(r => search.OrderIds.Contains(r.ID));
            }

            #region 商品名称
            if (!string.IsNullOrWhiteSpace(search.ProductName))
            {
                pre_OrderDetail = pre_OrderDetail.And(r => r.ProductName.Contains(search.ProductName));

                var orderIDs = work.Set<OrderDetail>().AsNoTracking().AsExpandable().Where(pre_OrderDetail).Select(r => r.OrderID).ToList();

                predicate = predicate.And(r => orderIDs.Contains(r.ID));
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
            if (search.OrderLevel > 0)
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
                    predicate = predicate.And(r => (r.OrderStatus == OrderStatus.Accepted && r.DeliverType == DeliverType.Logistics)
                    || (r.OrderStatus == OrderStatus.Payed && r.DeliverType == DeliverType.StorePickup));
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
                    predicate = predicate.And(r => (r.OrderStatus == OrderStatus.Payed) || (r.OrderStatus == OrderStatus.Accepted && r.DeliverType == DeliverType.Logistics));
                }
                #endregion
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

            return predicate;
        }

        /// <summary>
        /// 将PayType拼接到数据库查询条件中
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="ownPayType"></param>
        private Tuple<bool, System.Linq.Expressions.Expression<Func<Order, bool>>> UpdatePayTypePredicate(System.Linq.Expressions.Expression<Func<Order, bool>> predicate, int ownPayType)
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


        #endregion

        #endregion

        #region 订单明细信息查询
        /// <summary>
        /// 根据订单交易ID（tradeId）获取订单详情列表
        /// </summary>
        /// <param name="tradeId"></param>
        /// <returns></returns>
        public List<OrderDetail> GetDetailListByTradeId(long tradeId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetList(x => x.OrderTradeID == tradeId).ToList();
            }
        }

        /// <summary>
        /// 根据订单ID（orderId）获取订单详情列表
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<OrderDetail> GetDetailListByOrderId(long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetList(x => x.OrderID == orderId && x.OrderMode == OrderMode.Order).ToList();
            }
        }
        #endregion

        #region 订单交易详情
        /// <summary>
        /// 根据OrderTradeNo获取交易信息
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <returns></returns>
        public OrderTrade GetOrderTradeByOrderTradeNo(string orderTradeNo)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderTradeRep.Get(x => x.OrderTradeNo == orderTradeNo);
            }
        }
        /// <summary>
        /// 现金支付完成
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="payPrice"></param>
        /// <param name="pt"></param>
        /// <param name="payStatus"></param>
        /// <param name="payTradeNo"></param>
        /// <param name="payDateTime"></param>
        /// <returns></returns>
        public int CashPayOrderTrade(long mallID, long orderTradeID, string orderTradeNo, decimal payPrice, PayType pt, OrderPayStatus payStatus, string payTradeNo, DateTime payDateTime)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                int query = work.OrderTradeRep.CashPayOrderTrade(orderTradeNo, payPrice, pt, payStatus, payTradeNo, payDateTime);
                #region 将支付成功的交易流水保存下来
                if (query == 1 && payStatus == OrderPayStatus.Payed)
                {
                    OrderTradeDetail tradeDetail = new OrderTradeDetail()
                    {
                        MallID = mallID,
                        MemberPay = false,
                        TradePipelineType = TradePipelineType.Pay,
                        OrderTradeID = orderTradeID,
                        OrderTradeNo = orderTradeNo,
                        UpdateTime = payDateTime,
                        PayType = pt,
                        TotalAmount = payPrice
                    };
                    work.OrderTradeDetailRep.Add(tradeDetail);
                }
                #endregion

                work.Save();

                return query;
            }
        }

        /// <summary>
        /// 商户维度订单列表
        /// </summary>
        /// <param name="tradeRebateNoList"></param>
        /// <returns></returns>
        public List<TradeRebate> GetTradeRebateByTradeRebateNoList(List<string> tradeRebateNoList)
        {
            return tradeRebateRep.GetList(x => tradeRebateNoList.Contains(x.TradeRebateNo));
        }

        /// <summary>
        /// 更新商户维度交易单号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="transactionId"></param>
        public void UpdateTradeRebateTransactionid(long id, string transactionId)
        {
            tradeRebateRep.FindOneAndUpdate(x => x.ID == id, u => u.Set(x => x.TransactionId, transactionId));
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

            orderHistoryRep.Insert(orderHistory);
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

        public ResponseModel AddNew(OrderHistory orderHistory)
        {
            ResponseModel result = new ResponseModel();
            if (orderHistory != null)
            {
                using (var work = new UnitOfWork())
                {
                    var orderID = orderHistory.OldOrder.ID;
                    orderHistory.NewOrder = work.OrderRep.Get(orderID);
                    orderHistory.NewOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
                }
                orderHistoryRep.Insert(orderHistory);
            }
            else
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "订单历史记录不存在";
            }
            return result;
        }
        #endregion

        #region 订单操作
        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public int UpdateStatus(Order order)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.UpdateStatus(order);
            }
        }

        #endregion

        #region 自提订单操作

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

                deliveryCouponRepAcknowledged.Insert(itemcoupon);

                //防止第三方接口出问题
                try
                {
                    var codeResult = UniqueCodeAPIClient.GetInstance.GetNum10ByID(UCodeType.ShoppingMallDeliveryCoupon, itemcoupon.ID);
                    if (codeResult.Code == Mc.UniqueCode.Code.CodeEnum.Success)
                    {
                        itemcoupon.VCode = System.Configuration.ConfigurationManager.AppSettings["PickUpPrefix"] + codeResult.Data;
                        deliveryCouponRepAcknowledged.UpdateVCode(itemcoupon.ID, itemcoupon.VCode);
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
            var info = shopShowConfigRep.Get(o => o.ShopID == shopId && o.MallID > 1);
            if (info != null)
            {
                return info.ShopName;
            }

            return shopId + "";
        }
        #endregion

        #region 第三方订单任务

        /// <summary>
        /// 第三方下单的商品，提交到自主下单任务表中
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="payInfo"></param>
        public void ThirdPartyOrderBuyTaskAdd(Order order, string payInfo)
        {
            if (order.ProductSource3TP == ProductSource3TP.None || order.ProductSource3TP == ProductSource3TP.MallCoo)
            {
                return;
            }
            try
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
                    UpdateTime = order.UpdateTime
                };
                //京东开普勒的订单延迟两个小时执行，因为抖店可能下单支付后会去退单
                if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                {
                    tpobTask.ExplainTime = DateTime.Now.AddHours(2);
                }

                tpOrderBuyTaskRep.Insert(tpobTask);
            }
            catch (Exception ex)
            {
                SetOrderLog("订单支付完成回调方法", string.Format("保存订单到自主购买任务表出错，出错的订单OrderID是：{0}，错误信息是：{1}，支付信息是：{2}", order.ID, ex.ToString(), payInfo));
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
                orderLogRep.Insert(orderLog);

                if (orderLog == null || orderLog.ID == 0)
                {
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "保存日志出错";
                }
            }
            catch (Exception ex) { }
            return response;
        }

        #endregion

        #region 订单支付完成后添加订单记录信息（保存到订单推送表中）,注意，CMS中也有个类似的保存订单记录方法
        /// <summary>
        /// 添加订单记录(注：此方法为支付完成，添加订单记录到MongoDB中)
        /// </summary>
        /// <param name="orderList">订单列表</param>
        /// <returns></returns>
        public ResponseModel AddOrderRecorded(long tradeId, List<Order> orderList)
        {
            ResponseModel result = new ResponseModel();
            try
            {
                string posNum = "";

                if (orderList == null || orderList.Count == 0)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "添加订单记录出错";
                    return result;
                }

                //获取该商场设置的POS机号（注：一起提交的订单肯定都属于同一个商场）
                MallConfig mc = mallConfigRep.GetByMallID(orderList[0].MallID);
                if (mc != null && mc.ID > 0)
                {
                    posNum = mc.OrderNoPrefix;
                }

                List<OrderDetail> allOrderDetailList = GetDetailListByTradeId(tradeId);
                foreach (Order item in orderList)
                {
                    //第三方流水号
                    ShoppingMall.OpenEntity.AutoIncremented autoIncremented = autoIncrementedRep.FindModifyOrAdd("OrderRecorded", "TPOrderNo", 1, item.MallID, 1);
                    //不足9999则前面补0凑成4位，超过9999则直接累积
                    string autoIncrementedTPOrderNo = autoIncremented.IncrementID > 9999 ? autoIncremented.IncrementID.ToString() : autoIncremented.IncrementID.ToString().PadLeft(4, '0');
                    //{日期}{POS机号}{顺序号}
                    string TpOrderDefNo = string.Format("{0}{1}{2}", autoIncremented.RelationValue, posNum, autoIncrementedTPOrderNo);

                    ShoppingMall.OpenEntity.OrderRecorded orderRecorded = new ShoppingMall.OpenEntity.OrderRecorded();
                    {
                        #region 订单详情
                        orderRecorded.OrderID = item.ID;
                        orderRecorded.OrderNo = item.OrderNo;
                        orderRecorded.OrderTradeNo = item.OrderTradeNo;
                        orderRecorded.UID = item.UID;
                        orderRecorded.TransportFormType = item.TransportFormType;
                        orderRecorded.DeliverType = item.DeliverType;
                        orderRecorded.SendAddress = item.SendAddress;
                        orderRecorded.Receiver = item.Receiver;
                        orderRecorded.ReceiverPhone = item.ReceiverPhone;
                        orderRecorded.Province = item.Province;
                        orderRecorded.City = item.City;
                        orderRecorded.District = item.District;
                        orderRecorded.ReceiveAddress = item.ReceiveAddress;
                        orderRecorded.ZipCode = item.ZipCode;
                        orderRecorded.UserRemark = item.UserRemark;
                        orderRecorded.InvoiceIssuedType = item.InvoiceIssuedType;
                        orderRecorded.InvoiceTitleType = item.InvoiceTitleType;
                        orderRecorded.InvoiceTitle = item.InvoiceTitle;
                        orderRecorded.InvoiceContent = item.InvoiceContent;
                        orderRecorded.InvoiceNO = item.InvoiceNO;
                        orderRecorded.ExpressComCode = item.ExpressComCode;
                        orderRecorded.ExpressComName = item.ExpressComName;
                        orderRecorded.ExpressNumber = item.ExpressNumber;
                        orderRecorded.TotalPrice = item.TotalPrice;
                        orderRecorded.PostFee = item.PostFee;
                        orderRecorded.TotalPrice3 = item.TotalPrice3;
                        orderRecorded.OrderMode = OrderMode.Order;
                        orderRecorded.PayType = item.PayType;
                        orderRecorded.PayTime = item.PayTime;
                        orderRecorded.MallID = item.MallID;
                        orderRecorded.ShopID = item.ShopID;
                        orderRecorded.CreateTime = item.CreateTime;
                        orderRecorded.UpdateTime = item.UpdateTime;
                        orderRecorded.Status = item.Status;
                        orderRecorded.PayTypeName = DataDict.PayTypeDict[item.PayType];
                        //第三方流水号
                        orderRecorded.TPOrderNo = TpOrderDefNo;
                        //该订单是否为储值卡订单
                        orderRecorded.IsPrepaidCard = item.IsPrepaidCard;
                        //真实姓名和身份证号
                        orderRecorded.IdentityName = item.IdentityName;
                        orderRecorded.IdentityNo = item.IdentityNo;
                        //订单流水号前缀（POS机号）
                        orderRecorded.OrderNoPrefix = posNum;
                        #endregion
                    };
                    orderRecorded.OrderDetailRecordedList = allOrderDetailList.Where(x => x.OrderID == item.ID).Select(x => new ShoppingMall.OpenEntity.OrderDetailRecorded
                    {
                        #region 订单商品详情
                        OrderDetailID = x.ID,
                        OrderNo = x.OrderNo,
                        OrderTradeNo = x.OrderTradeNo,
                        UID = x.UID,
                        ProductID = x.ProductID,
                        ProductName = x.ProductName,
                        ProductSpecCode = x.ProductSpecCode,
                        PropertyIds = x.PropertyValueIds,
                        PropertyNames = x.PropertyNames,
                        PropertyValueIds = x.PropertyValueIds,
                        PropertyValueNames = x.PropertyValueNames,
                        SalePrice = x.SalePrice,
                        //市场价
                        MarketPrice = x.MarketPrice,
                        Quantity = x.Quantity,
                        SubTotalPrice = x.SubTotalPrice,
                        ClientRemark = x.ClientRemark,
                        ExpensesType = x.ExpensesType,
                        OrderMode = x.OrderMode,
                        MallID = x.MallID,
                        ShopID = x.ShopID,
                        //是否为储值卡商品
                        ProductPrepaidType = x.ProductPrepaidType,
                        ProductRemark1 = x.ProductRemark1,
                        ProductRemark2 = x.ProductRemark2,
                        CreateTime = x.CreateTime,
                        UpdateTime = x.UpdateTime
                        #endregion
                    }).ToList();
                    orderRecordedRep.AddOrderRecorded(orderRecorded);
                }
                result.Code = CodeEnum.Success.GetValue();
                result.Message = "添加订单记录成功";


            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "添加订单记录出错";
            }
            return result;
        }

        #endregion

        /// <summary>
        /// 订单支付后 删除逾期未支付取消订单任务
        /// </summary>
        public void DelUnPayOrderCancelTask(List<Order> orders)
        {
            var orderIds = orders.Select(x => x.ID).ToList();
            if (orderIds.Count > 0)
            {
                unPayOrderCancelTaskRep.DeleteMany(x => orderIds.Contains(x.OrderId));
            }
        }

        /// <summary>
        /// 更新订单优惠明细 OrderTime字段
        /// </summary>
        /// <param name="orderList"></param>
        public void UpdateOrderPromotion(List<Order> orderList)
        {
            //支付成功更新优惠明细的 OrderTime值
            var orderIds = orderList.Select(x => x.ID).ToList();
            orderPromotionDetailRep.UpdateMany(x => orderIds.Contains(x.OrderID) && x.Type == OrderPromotionDetailType.Order, x => x.Set(t => t.OrderTime, DateTime.Now));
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

        #region 订单取消
        public ResponseModel CancelOrder(long uid, string uName, long mid, long orderTradeId)
        {
            ResponseModel result = new ResponseModel();
            #region 并发锁
            bool locked = rep_Redis.LockeTake(orderTradeId.ToString(), "CancelOrder");
            if (!locked)
            {
                result.Code = -1;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            #endregion 
            //将未修改的订单信息保存在订单历史表中
            var orderHistoryList = AddOldForCancelOrder(orderTradeId, uid, uName);

            OrderTrade orderTrade = null;
            Order order = null;
            List<OrderDetail> orderDetailList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                #region 基础数据获取及校验
                orderTrade = work.OrderTradeRep.GetOrderTradeById(orderTradeId, mid);
                if (orderTrade == null)
                {
                    result.Code = -1;
                    result.Message = "订单不存在[01]";
                    //解除并发锁
                    rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
                    return result;
                }
                //获取订单交易对应的所有订单详细
                order = work.OrderRep.GetList(x => x.OrderTradeID == orderTradeId).FirstOrDefault();

                //支付状态
                if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay && order.ProductSource3TP != ProductSource3TP.ChengQuan && order.ProductSource3TP != ProductSource3TP.JDJingXuan)
                {
                    result.Code = -1;
                    result.Message = "只能取消未支付订单";
                    rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
                    return result;
                }


                if (order.OrderStatus == OrderStatus.SystemClose || order.OrderStatus == OrderStatus.AuditClose)
                {
                    result.Code = -1;
                    result.Message = "订单已取消，请勿重复";
                    rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
                    return result;
                }

                orderDetailList = work.OrderDetailRep.GetListOrderDetailByOrderTradeId(orderTradeId).ToList();
                if (order == null || orderDetailList == null || orderDetailList.Count == 0)
                {
                    result.Code = -1;
                    result.Message = "订单不存在[02]";
                    rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
                    return result;
                }

                #endregion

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
                try
                {
                    //退积分（如果有使用积分支付的话）
                    work.OrderRep.CancelOrder(uid, uName, orderTradeId);
                }
                catch (Exception ex)
                {

                    throw ex;
                }


                //保存订单历史记录
                AddOneOrderHistory(order.ID, uid, uName, "用户取消订单", OrderOperateType.Order_Cancel);

                //保存订单历史记录数据
                AddNewForCancelOrder(orderHistoryList, orderTradeId);

                if (order.ProductSource3TP != ProductSource3TP.ChengQuan)
                {
                    //取消定制订单
                    CancelCustomOrder(order, uid, uName);

                    //退积分（如果有使用积分支付的话）
                    ReturnBonus(orderTrade, order);

                    //重置用户对于该商品的购买数量记录
                    ProductCommonBusiness.GetInstance.QtyLimitUpdateCountReset(orderTrade.OrderTradeNo, orderDetailList);
                    //券回滚 
                    OrderCancelRollbackCoupon(mid, order.UID, orderTrade, orderDetailList);
                }

                #region 拼团订单参团时，需要回滚剩余可参与人数
                if (order.OrderType == OrderType.Group)
                {
                    GroupBusiness.GetInstance.ResetGroupOrder(order.OrderNo);
                    GroupBusiness.GetInstance.CloseGroupJoin(order.OrderNo);//关闭拼团参与
                }
                #endregion
                AddMsgPool(order, orderDetailList);
            }

            DelUnPayOrderCancelTask(orderDetailList.Select(x => x.OrderID).Distinct().ToList());
            result.Message = "取消订单成功";
            rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
            return result;
        }

        /// <summary>
        ///指定订单状态变更添加消息池
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        private void AddMsgPool(Order order, List<OrderDetail> orderDetailList)
        {
            if (order.ProductSource3TP != ProductSource3TP.ChengQuan && order.ProductSource3TP != ProductSource3TP.JDJingXuan)
            {
                return;
            }
            var orderExpand = orderExpandRep.GetByOrderID(order.ID) ?? new OrderExpand();
            if (string.IsNullOrWhiteSpace(orderExpand.DownstreamOrderNo))
            {
                _logger.Error($"橙券订单取消未获取到业务单号,需重新添加到消息池");
                return;
            }
            var content = Newtonsoft.Json.JsonConvert.SerializeObject(new CQOrderMsgModel(orderExpand.DownstreamOrderNo, (int)orderDetailList.FirstOrDefault()!.ProductPlatform, 30));
            MsgPoolService.GetInstance.AddOrderMsg(ShoppingMall.Enum.other.SubMessageType.ORDER_RECHARGE_RESULT, orderExpand.DownstreamOrderNo, content, order.ProductSource3TP, order.MallID);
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
        /// 退库存（包括本地库存和第三方库存）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        public void ReturnInventroy(Order order, List<OrderDetail> orderDetailList)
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
        /// 退还积分
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="uid"></param>
        /// <param name="orderTrade"></param>
        /// <param name="orderDetailList"></param>
        private void OrderCancelRollbackCoupon(long mid, long uid, OrderTrade orderTrade, List<OrderDetail> orderDetailList)
        {
            var orderDetailIds = orderDetailList.Select(o => o.ID);
            List<OrderPromotionDetail> orderPromotionDetail = orderPromotionDetailRep.GetList(o => orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order);
            bool isPromotion = false;
            var promotions = orderPromotionDetail.SelectMany(o => o.PromotionItems);
            if (promotions.Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Count() > 0)
            {
                isPromotion = true;
            }
            if (isPromotion)
            {
                OrderRollBack(mid, uid, orderTrade.OrderTradeNo);
            }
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
        }

        private void ReturnBonus(OrderTrade orderTrade, Order order)
        {
            if (!orderTrade.MemberPay)
            {
                //没有积分支付方式时，无需做积分退还操作
                return;
            }

            #region 将退还积分任务添加到定时任务中
            BonusReturnTask brTaskEntity = new BonusReturnTask()
            {
                Bonus = (double)orderTrade.TotalPoints,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = orderTrade.OrderTradeNo,
                OrderTradeNo = orderTrade.OrderTradeNo,
                MallID = orderTrade.MallID,
                UserID = orderTrade.UID,
                Reason = (order.OrderType == OrderType.Custom || order.OrderType == OrderType.CustomCreation) ? "订单取消（用户手动取消）退还酒币" : "订单取消（用户手动取消）退还积分"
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
        /// 取消定制订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="updateID"></param>
        /// <param name="updator"></param>
        private void CancelCustomOrder(Order order, long updateID, string updator)
        {
            if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation)
            {
                return;
            }
            //取消订单
            customOrderRep.Cancel(order.OrderTradeID, updateID, updator);
            var task = new DrpOrderCreateTask(order.MallID, order.OrderTradeID, true);
            task.UID = order.UID;
            drpOrderCreateTaskRep.Insert(task);
            //只要存在售后，分销侧 展示已售后
            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(order.MallID, order.OrderTradeID, 0, COrderStatus.UserClose));
        }


        /// <summary>
        /// 一次修改多个Order时保存订单历史记录（专为取消订单服务）
        /// </summary>
        /// <param name="orderHistoryList"></param>
        /// <param name="orderTradeId"></param>
        private ResponseModel AddNewForCancelOrder(IEnumerable<OrderHistory> orderHistoryList, long orderTradeId)
        {
            ResponseModel result = new ResponseModel();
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
                orderHistoryRep.InsertBatch(orderHistoryList);
            }
            else
            {
                result.Code = -1;
                result.Message = "订单历史记录不存在";
            }
            return result;
        }

        private void DelUnPayOrderCancelTask(List<long> orderIds)
        {
            if (orderIds == null || orderIds.Count == 0)
            {
                return;
            }
            unPayOrderCancelTaskRep.DeleteMany(x => orderIds.Contains(x.OrderId));
        }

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

        #endregion


        internal void UpdateAddress(long orderID, string receiver, string receiverPhone, int provinceID, string province, int cityID, string city
            , int districtID, string district, int townID, string town, string receiveAddress, long updateID, string updateName)
        {
            using (var work = new OrderUnitOfWork())
            {
                work.OrderRep.UpdateAddress(orderID, receiver, receiverPhone, provinceID, province, cityID, city, districtID, district, townID, town, receiveAddress, updateID, updateName);
            }

            AddOneOrderHistory(orderID, updateID, updateName, "变更订单收货地址信息", OrderOperateType.UpdateAddress);
        }

        /// <summary>
        /// 根据支付单号获取订单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<XinHeGetOrderShopModel>> GetOrderShopPayAmount(XinHeGetOrderShopRequest request)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var orderTrade = work.OrderTradeRep.Get(x => x.MallID == request.MallID && x.PayOrderID == request.PayOrderID);
                if (orderTrade == null)
                {
                    return ResponseModel<List<XinHeGetOrderShopModel>>.Fail("参数有误，未查询到指定订单信息");
                }
                var orders = work.OrderRep.GetList(x => x.MallID == request.MallID && x.OrderTradeID == orderTrade.ID).Where(x => x.TotalPrice3 > 0).Select(t => new
                {
                    t.ShopID,
                    t.TotalPrice3
                }).ToList();
                var data = from a in orders
                           group a by a.ShopID into gp
                           select new XinHeGetOrderShopModel
                           {
                               ShopID = gp.Key,
                               PayAmount = gp.Sum(t => t.TotalPrice3)
                           };
                return ResponseModel<List<XinHeGetOrderShopModel>>.Success(data.ToList());
            }
        }

        /// <summary>
        /// 根据支付中心退款单ID 获取退单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<XinHeGetRefundShopModel> GetRefundShopPayAmount(XinHeGetRefundShopRequest request)
        {
            var record = returnOrderRecordRep.Get(x => x.MallId == request.MallID && x.PayCenterRefundId == request.RefundOrderID);
            if (record == null)
            {
                return ResponseModel<XinHeGetRefundShopModel>.Fail("未查询到相关记录");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var returnOrder = work.ReturnOrderRep.Get(x => x.ID == record.ReturnOrderId);
                return ResponseModel<XinHeGetRefundShopModel>.Success(new XinHeGetRefundShopModel
                {
                    RefundAmount = returnOrder.ReturnAmount,
                    ShopID = returnOrder.ShopID
                });
            }
        }
    }
}
