using Dop.Api.OrderOrderDetail.Data;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol.LaKaLa.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.ContractModel.TiktokApplet.Request;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Tiktok;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.Service.DouYinApplet
{
    /// <summary>
    /// 抖音订单相关
    /// </summary>
    public class TiktokOrderService
    {
        #region GetInstance
        private static Lazy<TiktokOrderService> _lazy = new Lazy<TiktokOrderService>(() => { return new TiktokOrderService(); });
        public static TiktokOrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private TiktokOrderService() { }

        #endregion

        #region 仓储

        private TiktokAppletConfigRepository douYinConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();

        private TiktokAppletOrderRepository tiktokAppletOrderRep => RepositoryContainer.Resolve<TiktokAppletOrderRepository>();

        private CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();
        private TiktokAppletRefundRepository tiktokAppletRefundRep => RepositoryContainer.Resolve<TiktokAppletRefundRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        private ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 商户的短信提醒配置表
        /// </summary>
        ShopMessageConfigRepository shopMessageConfigRep => RepositoryContainer.Resolve<ShopMessageConfigRepository>();

        /// <summary>
        /// 商品拓展表
        /// </summary>
        private static ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        private static ProductSkuHistoryRepository productSkuHistoryRep => RepositoryContainer.Resolve<ProductSkuHistoryRepository>();

        private static ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private static TiktokAppletRefundAutoTaskRepository tiktokAppletRefundAutoRep => RepositoryContainer.Resolve<TiktokAppletRefundAutoTaskRepository>();

        /// <summary>
        /// 用户购买过的商品数量记录仓储
        /// </summary>
        private General.GeneralRepository.UserGetProductRecordRepository ugprRep => RepositoryContainer.Resolve<General.GeneralRepository.UserGetProductRecordRepository>();

        private OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 订单生成事件
        /// </summary>
        private OrderCreateEventTaskRepository orderCreateEventTaskRep => RepositoryContainer.Resolve<OrderCreateEventTaskRepository>();



        private TiktokAppletQueryTaskRepository tiktokAppletQueryTaskRep => RepositoryContainer.Resolve<TiktokAppletQueryTaskRepository>();

        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        private static CouponOrderDetailRepository cuponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();


        private JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        /// <summary>
        /// 请求头签名字段
        /// </summary>
        private static string SIGN_KEY = "Byte-Signature";

        /// <summary>
        /// 请求头时间戳字段
        /// </summary>
        private static string TIMESTAMP = "Byte-Timestamp";
        #endregion


        /// <summary>
        /// 预下单节点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public TiktokBaseModel<TiktokPreCreateOrderModel> PreCreateOrder(Dictionary<string, string> headerDict, TiktokNotifyRequest request)
        {
            //接口幂等 
            var result = new TiktokBaseModel<TiktokPreCreateOrderModel>();
            var verifyResult = TiktokRSAService.VerifySignature(request.HttpBody, headerDict);
            if (!verifyResult)
            {
                result.err_no = -1;
                result.err_tips = "验签失败";
                return result;
            }
            TiktokPreCreateOrderJsonData data = JsonConvert.DeserializeObject<TiktokPreCreateOrderJsonData>(request.Msg, jsonSerializerSettings);

            if (!rep_Redis.LockeTake(data.order_id, "tt", 20))
            {
                result.err_no = -1;
                result.err_tips = "正在下单，请稍后";
                return result;
            }
            var config = douYinConfigRep.Get(x => x.AppID == data.app_id && x.Status == Mc.Mall.Enum.Status.Normal);
            if (config == null)
            {
                result.err_no = -1;
                result.err_tips = "未获取到指定配置";
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }
            var ttOrder = tiktokAppletOrderRep.Get(x => x.TiktokOrderID == data.order_id, readPreference: ReadPreference.PrimaryPreferred);
            if (ttOrder != null)
            {
                ttOrder.ItemOrderIdList = data.goods?.FirstOrDefault()?.item_order_id_list ?? new List<string>();
                ttOrder.ItemOrderInfoList = data.goods?.FirstOrDefault()?.item_order_info?.Select(x => new Entity.Tiktok.ItemOrderInfo
                {
                    ItemOrderId = x.item_order_id,
                    price = x.price
                }).ToList() ?? new List<Entity.Tiktok.ItemOrderInfo>();
                tiktokAppletOrderRep.UpdateOne(x => x.ID == ttOrder.ID, x => x.Set(t => t.TiktokOrderID, data.order_id)
                .Set(t => t.ExpireTime, ttOrder.ExpireTime)
                .Set(t => t.ItemOrderInfoList, ttOrder.ItemOrderInfoList)
                .Set(t => t.ItemOrderIdList, ttOrder.ItemOrderIdList));
                Entity.Order order = null;
                using (UnitOfWork work = new UnitOfWork())
                {
                    order = work.OrderRep.Get(x => x.ID == ttOrder.OrderID && x.Status == Mc.Mall.Enum.Status.Normal);
                }
                result.data = new TiktokPreCreateOrderModel();
                result.data.out_order_no = order.OrderTradeNo;
                result.data.pay_expire_seconds = ttOrder.ExpireTime;
                //订单详情页面
                result.data.order_entry_schema = new OrderEntrySchema
                {
                    @params = "{\"orderId\":" + order.ID + "}",
                    path = "v/shopping/order/detail",
                };
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }

            if (data.goods == null || data.goods.Count == 0)
            {
                result.err_no = -1;
                result.err_tips = "未获取到商品信息";
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }
            var goodId = data.goods.FirstOrDefault().goods_id;
            var buyCount = (int)data.goods.FirstOrDefault().quantity;
            decimal totalAmount = Convert.ToDecimal(data.total_amount - data.discount) / 100;
            decimal discount = Convert.ToDecimal(data.discount) / 100;
            var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatch(new Mc.ClientUser.Service.ContractModel.GetUserBatchRequest
            {
                GetList = new List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>
                {
                    new Mc.ClientUser.Service.ContractModel.GetUserBatchModel{
                    MallID=config.MallID,
                    ParaType=10,
                    ParaValue=data.open_id,
                    RefID=data.open_id
                    }
                }
            });
            if (res.Code != 1 || res.Data == null || res.Data.UserBatchDic == null || res.Data.UserBatchDic.Count == 0 || !res.Data.UserBatchDic.ContainsKey(data.open_id))
            {
                result.err_no = -1;
                result.err_tips = "获取用户信息错误:" + res.Message;
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }
            var user = res.Data.UserBatchDic[data.open_id];
            if (user == null)
            {
                result.err_no = -1;
                result.err_tips = "未获取到用户信息";
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var productDelieryChannel = work.ProductDeliveryChannels.Get(x => x.ThirdProductID == goodId && !x.IsDeleted && x.Status == Status.Normal);
                if (productDelieryChannel == null)
                {
                    result.err_no = -1;
                    result.err_tips = "当前商品不支持抖音下单";
                    rep_Redis.LockRelease(data.order_id, "tt");
                    return result;
                }
                var product = work.ProductRep.Get(x => x.ID == productDelieryChannel.ProductID && x.Status == Status.Normal);
                if (product == null)
                {
                    result.err_no = -1;
                    result.err_tips = "当前商品不存在";
                    rep_Redis.LockRelease(data.order_id, "tt");
                    return result;
                }
                if (product.OnSaleStatus != OnSaleStatus.OnSale || (product.PutawayEndTime.HasValue && product.PutawayEndTime.Value <= DateTime.Now))
                {
                    result.err_no = -1;
                    result.err_tips = "当前商品已下架";
                    rep_Redis.LockRelease(data.order_id, "tt");
                    return result;
                }
                var productSpec = work.ProductSpecRep.Get(x => x.ProductID == product.ID && x.Status == Status.Normal);
                if (productSpec == null)
                {
                    result.err_no = -1;
                    result.err_tips = "商品信息有误";
                    rep_Redis.LockRelease(data.order_id, "tt");
                    return result;
                }
                if (productSpec.StoreCount < buyCount)
                {
                    result.err_no = -1;
                    result.err_tips = "商品库存不足，请稍后";
                    rep_Redis.LockRelease(data.order_id, "tt");
                    return result;
                }
                //获取商户名称
                var shop = shopShowConfigRep.Get(x => x.ShopID == product.ShopID);
                long uid = user.UserID;
                string uName = user.UserName;
                if (string.IsNullOrWhiteSpace(uName))
                {
                    uName = user.NickName;
                }
                string mobile = user.Mobile;
                string cardNo = user.CardNo;

                var nowTime = DateTime.Now;

                if (product.HasQtyLimit)
                {
                    var ugpR = ugprRep.GetByProduct(config.MallID, product.ID, uid) ?? new Entity.Record.UserGetProductRecord();
                    if ((ugpR.Count + buyCount) > product.QtyLimit)
                    {
                        result.err_no = -1;
                        result.err_tips = "抱歉，已超过限购数量，无法购买";
                        return result;
                    }
                }

                ProductSpecExpenses productSpecExpenses = work.ProductSpecExpensesRep.Get(x => x.ProductSpecID == productSpec.ID);

                //1、创建交易单
                OrderTrade orderTradeModel = GetOrderTrade(work, product, uid, totalAmount, nowTime);

                //2、创建订单
                var order = GetOrder(work, orderTradeModel, product, shop, uid, uName, mobile, cardNo, totalAmount, discount, nowTime, data.phone_num);

                //3、创建订单明细
                OrderDetail orderDetail = GetOrderDetail(work, order, shop, product, productSpec, productSpecExpenses, buyCount, nowTime);

                //4、扣库存
                //Dictionary<long, Tuple<long, int, string>> stockDict = new Dictionary<long, Tuple<long, int, string>>();
                //stockDict.Add(productSpec.ID, new Tuple<long, int, string>(product.ID, buyCount, productSpec.PropertyValueIds));
                bool isOk = work.ProductSpecRep.StockDeductSingle(product.ID, productSpec.ID, buyCount);
                if (!isOk)
                {
                    result.err_no = -1;
                    result.err_tips = "商品库存不足";
                    // 删除已有订单
                    DelOrder(work, orderTradeModel, order, orderDetail);
                    rep_Redis.LockRelease(data.order_id, "tt");
                    return result;
                }

                //添加限购数据
                if (product.HasQtyLimit)
                {
                    ugprRep.QtyLimitUpdateCount(config.MallID, uid, product.ID, buyCount);
                }
                // 保存优惠信息
                SavePromotion(order, orderDetail, discount);

                //订单生成任务，保存订单优惠类型
                SaveTask(order, orderTradeModel, discount, shop);
                var productExpand = productExpandRep.Get(x => x.ProductId == orderDetail.ProductID);

                ttOrder = new TiktokAppletOrder();
                ttOrder.MallID = order.MallID;
                ttOrder.OrderID = order.ID;
                ttOrder.TiktokOrderID = data.order_id;
                ttOrder.AppID = data.app_id;
                ttOrder.OpenID = data.open_id;
                ttOrder.UnionID = data.union_id;
                ttOrder.OrderDetailID = orderDetail.ID;
                ttOrder.ItemOrderIdList = data.goods?.FirstOrDefault()?.item_order_id_list ?? new List<string>();
                ttOrder.ItemOrderInfoList = data.goods?.FirstOrDefault()?.item_order_info?.Select(x => new Entity.Tiktok.ItemOrderInfo
                {
                    ItemOrderId = x.item_order_id,
                    price = x.price
                }).ToList() ?? new List<Entity.Tiktok.ItemOrderInfo>();

                if (orderDetail.ProductPlatform == ProductPlatformEnum.TiktokCode)
                {
                    ttOrder.TiktokCodeETime = productExpand.TiktokCodeETime;
                    ttOrder.TiktokCodeSTime = productExpand.TiktokCodeSTime;
                    ttOrder.TiktokShopIdList = productExpand.TiktokShopIdList;
                    ttOrder.TiktokCodeTimeType = productExpand.TiktokCodeTimeType;
                    ttOrder.TiktokCodeValidDay = productExpand.TiktokCodeValidDay;
                    ttOrder.TiktokOrderType = 10;
                }

                ttOrder.ExpireTime = GetExpireTime(order);
                tiktokAppletOrderRep.Insert(ttOrder);
                //work.OrderRep.UpdateThirdOrderNo(work, orderTrade.ID, Enum.ThirdPartyOrderStatus.UnPayed, "预下单节点", 0);
                //work.Save();
                result.data = new TiktokPreCreateOrderModel();

                //抖音码
                if (orderDetail.ProductPlatform == ProductPlatformEnum.TiktokCode)
                {
                    result.data.cp_delivery_type = 0;
                }

                result.data.pay_expire_seconds = ttOrder.ExpireTime;
                //插入查询任务
                tiktokAppletQueryTaskRep.Insert(new TiktokAppletQueryTask(orderTradeModel.MallID, 1, orderTradeModel.OrderTradeNo));
                result.data.out_order_no = orderTradeModel.OrderTradeNo;
                //订单详情页面
                result.data.order_entry_schema = new OrderEntrySchema
                {
                    @params = "{\"orderId\":" + order.ID + "}",
                    path = "v/shopping/order/detail",
                };

                // POI商品不传
                result.data.order_valid_time = new List<OrderValidTime>();

                result.data.order_goods_info = new List<OrderGoodsInfo>();

                result.data.pay_notify_url = $"{BusinessConfig.PayCenter_CallBack}shopping/open/TiktokApplet/PayNotify";

                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }


        }
        /// <summary>
        /// 添加相关任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="discount"></param>
        private void SaveTask(Order order, OrderTrade orderTradeModel, decimal discount, ShopShowConfig shop)
        {
            //var cancelTask = new UnPayOrderCancelTask
            //{
            //    MallID = order.MallID,
            //    OrderId = order.ID,
            //    OrderTime = order.CreateTime,
            //    ShopID = order.ShopID,
            //    CancelTime = order.CreateTime.AddMinutes(15)
            //};
            //unPayOrderCancelTaskRep.Insert(cancelTask);

            var orderExpand = new OrderExpand();
            orderExpand.OrderID = order.ID;
            orderExpand.IsMallShop = shop?.IsMallShop ?? false;
            orderExpand.MallID = order.MallID;
            orderExpand.ShopID = order.ShopID;
            orderExpandRep.Insert(orderExpand);
            if (discount > 0)
            {
                orderCreateEventTaskRep.Insert(new OrderCreateEventTask(order.MallID, orderTradeModel.ID));
            }
        }

        private void DelOrder(UnitOfWork work, OrderTrade orderTradeModel, Order order, OrderDetail orderDetail)
        {
            orderTradeModel.Status = order.Status = orderDetail.Status = Status.Deleted;
            work.OrderTradeRep.Update(orderTradeModel);
            work.OrderRep.Update(order);
            work.OrderDetailRep.Update(orderDetail);
            work.Save();
        }

        private void SavePromotion(Order order, OrderDetail orderDetail, decimal discount)
        {
            if (discount <= 0) { return; }
            var promotion = new OrderPromotionDetail();
            promotion.MallID = order.MallID;
            promotion.CreateTime = DateTime.Now;
            promotion.UpdateTime = DateTime.Now;
            promotion.Updator = orderDetail.Updator;
            promotion.UpdatorID = orderDetail.UpdatorID;
            promotion.OrderID = order.ID;
            promotion.OrderDetailId = orderDetail.ID;
            promotion.MallID = order.MallID;
            promotion.ShopID = order.ShopID;
            promotion.PropertyValueIds = orderDetail.PropertyValueIds;
            promotion.OrderNo = orderDetail.OrderNo;
            promotion.OrderDetailNbr = orderDetail.OrderDetailNbr;
            promotion.Type = OrderPromotionDetailType.Order;
            promotion.PromotionItems = new List<PromotionItem> {
            new PromotionItem{
              PromotionPrice =discount,
                    PromotionPoints = 0,
                    SubPromotionPrice = discount,
                    SubPromotionPoints = 0,
                    Type = PromotionType.TiktokAcitvityDiscount,
                    RefId = 0,
            }
            };
            orderPromotionDetailRep.Insert(promotion);
        }

        private OrderDetail GetOrderDetail(UnitOfWork work, Entity.Order order, ShopShowConfig shop, Product product, ProductSpec productSpec, ProductSpecExpenses productSpecExpenses, int buyCount, DateTime nowTime)
        {
            var orderDetail = new OrderDetail();
            orderDetail.OrderID = order.ID;
            orderDetail.OrderTradeNo = order.OrderTradeNo;
            orderDetail.OrderTradeID = order.OrderTradeID;
            orderDetail.CreateTime = nowTime;
            orderDetail.PropertyIds = productSpec.PropertyIds;
            orderDetail.PropertyNames = productSpec.PropertyNames;
            orderDetail.PropertyValueIds = productSpec.PropertyValueIds;
            orderDetail.PropertyValueNames = productSpec.PropertyValueNames;
            orderDetail.UID = order.UID;
            orderDetail.UserName = order.UserName;
            orderDetail.ProductID = product.ID;
            orderDetail.ProductName = product.Name;
            orderDetail.ProductSpecCode = productSpec.Code;
            orderDetail.OrlSalePrice = productSpecExpenses.SumPrice;
            orderDetail.OrlSalePoint = 0;
            //商品备用字段
            orderDetail.ProductRemark1 = product.Remark1;
            orderDetail.ProductRemark2 = product.Remark2;

            orderDetail.OrderNo = order.OrderNo;
            orderDetail.VipCode = order.CardNo;
            orderDetail.MallID = product.MallID;
            orderDetail.ShopID = product.ShopID;
            orderDetail.ShopCode = shop.ShopCode;
            orderDetail.SubTotalPrice = order.TotalPrice;
            orderDetail.SubTotalPrice2 = Convert.ToDouble(order.TotalPrice);
            orderDetail.ProductPrepaidType = ProductPrepaidType.Coupon;
            orderDetail.ProductPlatform = product.ProductPlatform;

            //商品编码
            orderDetail.ProductCode = product.Code;

            orderDetail.OrderProcessState = order.OrderProcessState;

            orderDetail.MarketPrice = productSpecExpenses.MarketPrice;
            orderDetail.Price = productSpecExpenses.SumPrice;
            orderDetail.SalePrice = productSpecExpenses.Price;
            orderDetail.Quantity = (int)buyCount;
            orderDetail.BackQuantity = 0;

            orderDetail.ExpensesType = product.ExpensesType;

            work.OrderDetailRep.Insert(orderDetail);
            work.Save();
            return orderDetail;
        }

        private Entity.Order GetOrder(UnitOfWork work, OrderTrade orderTradeModel, Product product, ShopShowConfig shop, long uid, string uName, string mobile, string cardNo, decimal totalAmount, decimal discount, DateTime nowTime, string phone_num)
        {
            uName = RepositoryConfig.GetEnCodeParam(uName);
            var order = new Entity.Order();
            order.CreateTime = nowTime;
            order.UpdateTime = nowTime;
            order.Updator = uName;
            order.UpdatorID = uid;
            order.Mobile = mobile;
            order.CardNo = cardNo;
            order.UID = uid;
            order.UserName = uName;

            order.OrderTradeID = orderTradeModel.ID;
            order.OrderTradeNo = orderTradeModel.OrderTradeNo;
            order.TradeRebateNo = "";

            order.OrderStatus = OrderStatus.Unpay;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;//第三方订单状态
            order.OrderPayStatus = OrderPayStatus.Unpay;
            order.LogisticsStatus = LogisticsStatus.UnSend;
            order.ProductSource3TP = product.ProductSource3TP;//订单的商品来源(订单已经按商品渠道拆分过，所以同一个订单下的商品来源应该是一致的)
            order.IsComment = false;

            order.MallID = product.MallID;
            order.ShopID = product.ShopID;
            order.ShopCode = shop.ShopCode;
            order.ChannelID = product.ChannelID;
            order.TransportFormType = TransportFormType.Coupon;
            order.DeliverType = DeliverType.Coupon;

            order.OrderPoints = 0;
            order.OrderPointsDeductionPrice = 0;
            order.TotalPrice = totalAmount;
            order.TotalPrice2 = totalAmount;
            order.TotalPrice3 = totalAmount;
            order.TotalPoints = order.TotalPoints2 = 0;
            order.TotalPoints3 = 0;
            order.PostFee = 0;
            order.BackTotalPrice = 0;
            order.InvoiceIssuedType = InvoiceIssuedType.Ordinary;
            order.Status = Status.Normal;
            order.TotalDiscountPrice = discount;
            order.DataSource = DataSource.TiktokApplet;

            //订单
            order.OrderProcessState = OrderProcessState.Processed | OrderProcessState.Succes;
            //在此时还没有调用第三方接口·
            order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;

            order.OrderNo = AutoIncrementedBusiness.GetInstance.GetOrderNo(product.MallID);

            order.OrderType = OrderType.Common;
            if (product.ProductPlatform == ProductPlatformEnum.TiktokCode)
            {
                order.OrderType = OrderType.TiktokCode;
            }

            order.ClientRemark = phone_num;

            work.OrderRep.Insert(order);
            work.Save();
            return order;
        }

        /// <summary>
        /// 创建交易单
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="uid"></param>
        /// <param name="totalAmount"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private OrderTrade GetOrderTrade(UnitOfWork work, Product product, long uid, decimal totalAmount, DateTime nowTime)
        {
            var orderTradeModel = new OrderTrade();
            orderTradeModel.CreateTime = nowTime;
            orderTradeModel.SumPrice = 0;
            orderTradeModel.TotalAmount = totalAmount;
            orderTradeModel.TotalPoints = 0;
            orderTradeModel.MallID = product.MallID;
            orderTradeModel.OrderPayStatus = OrderPayStatus.Unpay;
            orderTradeModel.UID = uid;
            orderTradeModel.OrderMode = OrderMode.Order;
            orderTradeModel.OrderTradeNo = AutoIncrementedBusiness.GetInstance.GetOrderTradeNo(product.MallID);//编号需要先生成
            orderTradeModel.IsCombinePay = false;
            orderTradeModel.PaymentTradeNo = "";
            orderTradeModel.PayOrderID = "";
            work.OrderTradeRep.Insert(orderTradeModel);
            work.Save();
            return orderTradeModel;
        }

        /// <summary>
        /// 获取过期时间
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private long GetExpireTime(Entity.Order order)
        {
            long expressTime = 5 * 60;//改成5分钟
            long readyTime = Convert.ToInt64((DateTime.Now - order.CreateTime).TotalSeconds);
            if (readyTime < 0) { readyTime = 0; }
            expressTime -= readyTime;
            //不能给0 给0 会默认300s
            if (expressTime <= 0)
            {
                expressTime = 2;
            }
            return expressTime;
        }


        /// <summary>
        /// 获取指定头信息
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public Dictionary<string, string> GetHeaderValue(Microsoft.AspNetCore.Http.HttpRequest request)
        {
            Dictionary<string, string> headDict = new Dictionary<string, string>();
            if (request.Headers != null)
            {
                foreach (var item in request.Headers)
                {
                    headDict.Add(item.Key, item.Value.FirstOrDefault().ToString());
                }
            }
            return headDict;
        }


        /// <summary>
        /// 退款节点
        /// </summary>
        /// <param name="authorization"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public TiktokBaseModel<TiktokRefundCallbackModel> RefundCallback(Dictionary<string, string> headerDict, TiktokNotifyRequest request)
        {
            var result = new TiktokBaseModel<TiktokRefundCallbackModel>();
            var verifyResult = TiktokRSAService.VerifySignature(request.HttpBody, headerDict);
            if (!verifyResult)
            {
                result.err_no = -1;
                result.err_tips = "验签失败";
                return result;
            }

            TiktokRefundCallbackJsonData data = JsonConvert.DeserializeObject<TiktokRefundCallbackJsonData>(request.Msg, jsonSerializerSettings);

            if (!rep_Redis.LockeTake(data.order_id, "tt_r", 20))
            {
                result.err_no = -1;
                result.err_tips = "正在下单，请稍后";
                return result;
            }
            var resData = new TiktokRefundCallbackModel();
            var ttOrder = tiktokAppletOrderRep.Get(x => x.TiktokOrderID == data.order_id, readPreference: ReadPreference.PrimaryPreferred);
            if (ttOrder == null)
            {
                result.err_no = -1;
                result.err_tips = "未查询到指定订单数据";
                return result;
            }
            //抖音码(改动太大，不调整原方法--(无账号测试))
            if (ttOrder.TiktokOrderType == 10)
            {
                return RefundCallback(request, data, ttOrder);
            }
            var config = douYinConfigRep.Get(x => x.MallID == ttOrder.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (config == null)
            {
                result.err_no = -1;
                result.err_tips = "未获取到指定配置";
                rep_Redis.LockRelease(data.order_id, "tt_r");
                return result;
            }
            MallConfig mallConfig = ReturnOrderBusiness.GetInstance.GetMallConfig(config.MallID);
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                var ttRefundOrder = tiktokAppletRefundRep.Get(x => x.MallID == config.MallID && x.TiktokRefundID == data.refund_id, readPreference: ReadPreference.PrimaryPreferred);
                order = work.OrderRep.Get(x => x.ID == ttOrder.OrderID && x.Status == Mc.Mall.Enum.Status.Normal);
                if (ttRefundOrder != null)
                {
                    GetResult(result, resData, order.ID, ttRefundOrder?.PayRefundOrderID ?? "");
                    rep_Redis.LockRelease(data.order_id, "tt_r");
                    return result;
                }

                if (!rep_Redis.LockeTake(order.OrderNo, "tt_r", 20))
                {
                    result.err_no = -1;
                    result.err_tips = "当前订单正在处理，请稍后";
                    return result;
                }
                var orderTrade = work.OrderTradeRep.Get(x => x.ID == order.OrderTradeID);
                var orderDetail = work.OrderDetailRep.Get(x => x.OrderID == order.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.OrderMode == Enum.OrderMode.Order);
                if (orderDetail.BackQuantity >= orderDetail.Quantity)
                {
                    var refundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(ttOrder.MallID);
                    if (data.need_refund_audit != 2)
                    {
                        GetResult(result, resData, order.ID, refundNo);
                    }
                    result.err_tips = "退单失败:超过可退数量";
                    result.data = resData;
                    tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 2, refundNo, data.refund_id, "退单失败:超过可退数量"));
                    rep_Redis.LockRelease(data.order_id, "tt_r");
                    rep_Redis.LockRelease(order.OrderNo, "tt_r");
                    return result;
                }
                int backQuantity = (int)data.refund_item_detail.item_order_quantity;
                //抖音码不需要处理
                if (orderDetail.ProductPlatform != ProductPlatformEnum.TiktokCode)
                {
                    var validBuis = OrderCouponBusiness.GetInstance.GetCanFreezeBusinessIds(order.MallID, order.UID, orderDetail.ID);

                    if (validBuis.Count < backQuantity)
                    {
                        var refundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(ttOrder.MallID);
                        if (data.need_refund_audit != 2)
                        {
                            GetResult(result, resData, order.ID, refundNo);
                        }
                        tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 2, refundNo, data.refund_id, "退单失败:可退券码数量不足"));
                        result.err_tips = "退单失败:可退券码数量不足";
                        result.data = resData;
                        rep_Redis.LockRelease(data.order_id, "tt_r");
                        rep_Redis.LockRelease(order.OrderNo, "tt_r");
                        return result;
                    }
                    //指定券冻结
                    var orderItemIds = data.refund_item_detail?.item_order_detail?.Select(x => x.item_order_id).ToList() ?? new List<string>();
                    var couponOrderDetailList = couponOrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && validBuis.Contains(x.BusinessID) && orderItemIds.Contains(x.ThirdItemOrderID));
                    if (couponOrderDetailList.Count == 0 && orderItemIds.Count != couponOrderDetailList.Count)
                    {
                        var refundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(ttOrder.MallID);
                        if (data.need_refund_audit != 2)
                        {
                            GetResult(result, resData, order.ID, refundNo);
                        }
                        result.data = resData;
                        tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 2, refundNo, data.refund_id, "退单失败:可退券码数量不足"));
                        result.err_tips = "退单失败:可退券码数量不足";
                        rep_Redis.LockRelease(data.order_id, "tt_r");
                        rep_Redis.LockRelease(order.OrderNo, "tt_r");
                        return result;
                    }

                    List<string> freezedBusIds = couponOrderDetailList.Select(x => x.BusinessID).ToList();
                    freezedBusIds = OrderCouponBusiness.GetInstance.FreezeCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, freezedBusIds);

                    if (freezedBusIds.Count != couponOrderDetailList.Count)
                    {
                        //冻结数量不对，需要解冻已经冻结的券
                        OrderCouponBusiness.GetInstance.ThawCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, freezedBusIds);
                        result.err_no = -1;
                        result.err_tips = "退单失败:冻结失败";
                        rep_Redis.LockRelease(data.order_id, "tt_r");
                        rep_Redis.LockRelease(order.OrderNo, "tt_r");
                        return result;
                    }
                }




                //获取商户名称
                var shop = shopShowConfigRep.Get(x => x.ShopID == order.ShopID);
                string returnNote = data.refund_description ?? "";
                string returnReason = string.Join(",", data.refund_reason);
                if (!string.IsNullOrWhiteSpace(returnReason) && returnReason.Length > 255)
                {
                    returnReason = returnReason.Substring(0, 255);
                }
                var returnAmount = Convert.ToDecimal(data.refund_total_amount) / 100;
                //work.ReturnOrderRep.UpdateReturnType(order.ID, ReturnOrderType.ReturnAmount);
                work.Save();
                var resRO = initReturnOrders(work, order, orderDetail, mallConfig, ttOrder.MallID, backQuantity, order.UID, order.UserName, shop, returnNote, returnReason, returnAmount, isTiktok: true);

                if (resRO.Code != CodeEnum.Success.GetValue())
                {
                    result.err_no = -1;
                    result.err_tips = "退单失败：" + resRO.Message;
                    rep_Redis.LockRelease(data.order_id, "tt_r");
                    rep_Redis.LockRelease(order.OrderNo, "tt_r");
                    return result;
                }
                var returnOrderDetail = resRO.Data.Item2;
                var returnOrder = resRO.Data.Item1;

                //var res = ReturnOrderBusiness.GetInstance.CreateRefund(order, returnOrder.UID, returnOrder.Updator, returnOrder, orderTrade, backQuantity, orderDetail.Quantity, orderDetail.Quantity);
                //if (res.Code != 1)
                //{
                //    result.err_no = -1;
                //    result.err_tips = "生成退单失败：" + res.Message;
                //    rep_Redis.LockRelease(data.order_id, "tt_r");
                //    return result;
                //}
                resData.out_refund_no = returnOrder.RefundNo;
                var refundOrder = new TiktokAppletRefund();
                refundOrder.MallID = order.MallID;
                refundOrder.OrderID = order.ID;
                refundOrder.OrderDetailID = orderDetail.ID;
                refundOrder.AppID = data.app_id;
                refundOrder.RefundSource = data.refund_source;
                refundOrder.TiktokRefundID = data.refund_id;
                refundOrder.RefundOrderID = returnOrder.ID;
                refundOrder.PayRefundOrderID = returnOrder.RefundNo;
                refundOrder.OpenID = data.open_id;
                refundOrder.CreateRefundTime = TimeStampHelper.GetLocalDateTimeByTime(data.create_refund_time);
                refundOrder.RefundAuditDeadline = TimeStampHelper.GetLocalDateTimeByTime(data.refund_audit_deadline);
                refundOrder.NeedRefundAudit = data.need_refund_audit;
                tiktokAppletRefundRep.Insert(refundOrder);

                //插入查询任务
                tiktokAppletQueryTaskRep.Insert(new TiktokAppletQueryTask(refundOrder.MallID, 2, returnOrder.RefundNo));

                //自动退款
                if (data.need_refund_audit == 2)
                {

                    var shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(order.MallID, order.ShopID);
                    ReturnOrderBusiness.GetInstance.AutoRefundPay(order.UID, order.UserName, mallConfig, order, orderTrade, orderDetail, returnOrder, returnOrderDetail, shopMessageConfig, false);
                }

                //resData.order_entry_schema = new OrderEntrySchema
                //{
                //    @params = "{\"orderId\":" + order.ID + ",\"returnOrderId\":" + returnOrder.ID + "}",
                //    path = "v/shopping/order/applyrefunddetail"
                //};
                if (data.refund_source == 3 && data.need_refund_audit != 2)
                {
                    tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 1, returnOrder.RefundNo, data.refund_id, "过期自动退"));
                }
                else if (!config.RefundApprove)
                {
                    tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 1, returnOrder.RefundNo, data.refund_id, "自动审批"));
                }

                GetResult(result, resData, order.ID, returnOrder.RefundNo);
            }
            result.data = resData;
            rep_Redis.LockRelease(data.order_id, "tt_r");
            rep_Redis.LockRelease(order.OrderNo, "tt_r");
            return result;

        }


        /// <summary>
        /// 退款节点--抖音码
        /// </summary>
        /// <param name="authorization"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public TiktokBaseModel<TiktokRefundCallbackModel> RefundCallback(TiktokNotifyRequest request, TiktokRefundCallbackJsonData data, TiktokAppletOrder ttOrder)
        {
            var result = new TiktokBaseModel<TiktokRefundCallbackModel>();
            var resData = new TiktokRefundCallbackModel();

            var config = douYinConfigRep.Get(x => x.MallID == ttOrder.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (config == null)
            {
                result.err_no = -1;
                result.err_tips = "未获取到指定配置";
                rep_Redis.LockRelease(data.order_id, "tt_r");
                return result;
            }
            MallConfig mallConfig = ReturnOrderBusiness.GetInstance.GetMallConfig(config.MallID);
            Order order = null;
            OrderTrade orderTrade = null;
            OrderDetail orderDetail;

            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == ttOrder.OrderID && x.Status == Mc.Mall.Enum.Status.Normal);
                orderTrade = work.OrderTradeRep.Get(x => x.ID == order.OrderTradeID);
                orderDetail = work.OrderDetailRep.Get(x => x.OrderID == order.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.OrderMode == Enum.OrderMode.Order);
            }

            var ttRefundOrder = tiktokAppletRefundRep.Get(x => x.MallID == config.MallID && x.TiktokRefundID == data.refund_id, readPreference: ReadPreference.PrimaryPreferred);
            if (ttRefundOrder != null)
            {
                GetResult(result, resData, order.ID, ttRefundOrder?.PayRefundOrderID ?? "");
                rep_Redis.LockRelease(data.order_id, "tt_r");
                return result;
            }
            if (!rep_Redis.LockeTake(order.OrderNo, "tt_r", 20))
            {
                result.err_no = -1;
                result.err_tips = "当前订单正在处理，请稍后";
                return result;
            }

            if (orderDetail.BackQuantity >= orderDetail.Quantity)
            {
                var refundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(ttOrder.MallID);
                if (data.need_refund_audit != 2)
                {
                    GetResult(result, resData, order.ID, refundNo);
                }
                result.err_tips = "退单失败:超过可退数量";
                result.data = resData;
                tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 2, refundNo, data.refund_id, "退单失败:超过可退数量"));
                rep_Redis.LockRelease(data.order_id, "tt_r");
                rep_Redis.LockRelease(order.OrderNo, "tt_r");
                return result;
            }
            int backQuantity = (int)data.refund_item_detail.item_order_quantity;
            List<string> validBuis = new List<string>();


            //指定券冻结
            var orderItemIds = data.refund_item_detail?.item_order_detail?.Select(x => x.item_order_id).ToList() ?? new List<string>();
            List<CouponOrderDetail> couponOrderDetailList = couponOrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && orderItemIds.Contains(x.ThirdItemOrderID));

            //获取商户名称
            var shop = shopShowConfigRep.Get(x => x.ShopID == order.ShopID);
            string returnNote = data.refund_description ?? "";
            string returnReason = string.Join(",", data.refund_reason);
            if (!string.IsNullOrWhiteSpace(returnReason) && returnReason.Length > 255)
            {
                returnReason = returnReason.Substring(0, 255);
            }
            var returnAmount = Convert.ToDecimal(data.refund_total_amount) / 100;

            ReturnOrder returnOrder;
            OrderDetail returnOrderDetail;
            using (UnitOfWork work = new UnitOfWork())
            {

                var resRO = initReturnOrders(work, order, orderDetail, mallConfig, ttOrder.MallID, backQuantity, order.UID, order.UserName, shop, returnNote, returnReason, returnAmount, isTiktok: true);
                if (resRO.Code != CodeEnum.Success.GetValue())
                {
                    result.err_no = -1;
                    result.err_tips = "退单失败：" + resRO.Message;
                    rep_Redis.LockRelease(data.order_id, "tt_r");
                    rep_Redis.LockRelease(order.OrderNo, "tt_r");
                    return result;
                }
                returnOrderDetail = resRO.Data.Item2;
                returnOrder = resRO.Data.Item1;
            }
            var couponOrderDetailIds = couponOrderDetailList.Select(x => x.ID).ToList();
            couponOrderDetailRep.UpdateMany(x => couponOrderDetailIds.Contains(x.ID), u => u.Set(x => x.CODetailStatus, CODetailStatus.Freezed).Set(t => t.UpdateTime, DateTime.Now));

            resData.out_refund_no = returnOrder.RefundNo;
            var refundOrder = new TiktokAppletRefund();
            refundOrder.MallID = order.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderDetailID = orderDetail.ID;
            refundOrder.AppID = data.app_id;
            refundOrder.RefundSource = data.refund_source;
            refundOrder.TiktokRefundID = data.refund_id;
            refundOrder.RefundOrderID = returnOrder.ID;
            refundOrder.PayRefundOrderID = returnOrder.RefundNo;
            refundOrder.OpenID = data.open_id;
            refundOrder.CreateRefundTime = TimeStampHelper.GetLocalDateTimeByTime(data.create_refund_time);
            refundOrder.RefundAuditDeadline = TimeStampHelper.GetLocalDateTimeByTime(data.refund_audit_deadline);
            refundOrder.NeedRefundAudit = data.need_refund_audit;
            tiktokAppletRefundRep.Insert(refundOrder);

            //插入查询任务
            tiktokAppletQueryTaskRep.Insert(new TiktokAppletQueryTask(refundOrder.MallID, 2, returnOrder.RefundNo));

            //自动退款
            if (data.need_refund_audit == 2)
            {

                var shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(order.MallID, order.ShopID);
                ReturnOrderBusiness.GetInstance.AutoRefundPay(order.UID, order.UserName, mallConfig, order, orderTrade, orderDetail, returnOrder, returnOrderDetail, shopMessageConfig, false);
            }

            if (data.refund_source == 3 && data.need_refund_audit != 2)
            {
                tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 1, returnOrder.RefundNo, data.refund_id, "过期自动退"));
            }
            else if (!config.RefundApprove)
            {
                tiktokAppletRefundAutoRep.Insert(new TiktokAppletRefundAutoTask(ttOrder.MallID, 1, returnOrder.RefundNo, data.refund_id, "自动审批"));
            }

            GetResult(result, resData, order.ID, returnOrder.RefundNo);
            result.data = resData;
            rep_Redis.LockRelease(data.order_id, "tt_r");
            rep_Redis.LockRelease(order.OrderNo, "tt_r");
            return result;

        }
        private static void GetResult(TiktokBaseModel<TiktokRefundCallbackModel> result, TiktokRefundCallbackModel resData, long orderId, string payRefundOrderId)
        {
            resData.out_refund_no = payRefundOrderId;
            //resData.order_entry_schema = new OrderEntrySchema
            //{
            //    @params = "{\"orderId\":" + order.ID + ",\"returnOrderId\":" + returnOrder.ID + "}",
            //    path = "v/shopping/order/applyrefunddetail"
            //};
            resData.order_entry_schema = new OrderEntrySchema
            {
                @params = "{\"orderId\":" + orderId + "}",
                path = "v/shopping/order/detail",
            };
            resData.notify_url = $"{BusinessConfig.PayCenter_CallBack}shopping/open/TiktokApplet/RefundNotify";
            result.err_tips = "success";
            result.data = resData;
        }

        private ResponseModel<Tuple<ReturnOrder, OrderDetail, bool>> initReturnOrders(UnitOfWork work, Order order, OrderDetail orderDetail, MallConfig mallConfig, long mallId, int backQuantity, long uid, string uName, ShopShowConfig shop, string returnNote
            , string returnReason, decimal returnAmount, bool isAllProgress = false, bool isTiktok = false)
        {
            ResponseModel<Tuple<ReturnOrder, OrderDetail, bool>> result = new ResponseModel<Tuple<ReturnOrder, OrderDetail, bool>>();
            bool isReturnPostFee = false;

            #region 保存退单申请相关信息
            DateTime nowTime = DateTime.Now;

            ReturnOrder returnOrder = new ReturnOrder()
            {
                ApplyReturnTime = nowTime,
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                OrderNo = order.OrderNo,
                RefundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(mallId),
                ShopName = shop.ShopName,
                ReturnNote = returnNote,
                ReturnReason = returnReason,
                Status = Mc.Mall.Enum.Status.Normal,
                ReturnOrderStatus = order.DataSource == DataSource.TiktokApplet ? ReturnOrderStatus.Request : ReturnOrderStatus.WaitReturn,//自动退款时，退款单状态直接修改为已经退款
                MallID = mallId,
                ShopID = order.ShopID,
                UID = uid,
                CreateTime = nowTime,
                UpdateTime = nowTime,
                Updator = uName,
                UpdatorID = uid,
                ReturnAmount = returnAmount,
                ReturnBonus = 0, //退还积分需要在下面综合计算
                ReturnOrderType = order.OrderStatus == OrderStatus.Payed ? ReturnOrderType.ReturnAmount : ReturnOrderType.ReturnProduct,//是受理前的申请退款，还是受理后的申请售后
                ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.None,
                GroupID = order.GroupID,
                SourceMallID = order.SourceMallID,
                SourceShopID = order.SourceShopID
            };

            OrderDetail returnOrderDetail = null;
            #endregion

            //保存对应退单的订单详细
            var tuple = SaveReturnOrderDetail(order, uid, orderDetail.ID, backQuantity, work, returnAmount);
            returnOrderDetail = tuple.Item1;
            work.Save();

            #region 退还金额和积分处理
            order.BackTotalPoints += Convert.ToDecimal(returnOrderDetail.BackPoints);
            order.BackTotalPrice += Convert.ToDecimal(returnOrderDetail.BackPrice);
            returnOrder.ReturnAmount = Convert.ToDecimal(returnOrderDetail.BackPrice);
            returnOrder.ReturnBonus = Convert.ToDecimal(returnOrderDetail.BackPoints);
            //returnOrderDetail = work.OrderDetailRep.GetList(x => x.SourceOrderDetailID == orderDetail.ID && x.OrderMode == OrderMode.ReplenishOrder).OrderByDescending(x => x.CreateTime).FirstOrDefault();
            returnOrder.ReturnOrderDetailID = returnOrderDetail.ID;

            order.TotalPoints2 = order.TotalPoints2 - Convert.ToDecimal(returnOrderDetail.BackPoints);
            order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus.Value;
            order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
            order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
            order.BackParkingFee += returnOrderDetail.BackParkingFee;
            order.IsRefunding = true;//表示当前订单正在退款

            #endregion

            var orderHistory = OrderBusiness.GetInstance.AddOld(order.ID, uid, uName);
            OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, isTiktok ? "抖音通知" : uName, isTiktok ? "抖音创建退款单" : "创建猫酷退款单", isTiktok ? OrderOperateType.Refund_Pay_Tiktok : OrderOperateType.Refund_Create);

            //修改订单退单数据
            var res = work.OrderRep.ApplyRefundOrder(uid, uName, order.ID, order.BackTotalPoints, order.BackTotalPrice, order.TotalPoints2, order.BackParkingFee, isAllProgress);

            if (res != 1)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                return result;
            }
            //修改订单明细数据
            var BackQuantity = orderDetail.BackQuantity += returnOrderDetail.BackQuantity;
            var BackPrice = orderDetail.BackPrice += returnOrderDetail.BackPrice;
            var BackPoints = orderDetail.BackPoints += returnOrderDetail.BackPoints;
            var SubTotalPrice2 = orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
            var SubTotalPoints2 = orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
            orderDetail.BackParkingFee += returnOrderDetail.BackParkingFee;
            var resOD = work.OrderDetailRep.ApplyRefundOrderDetail(uid, uName, orderDetail.ID, BackQuantity, BackPrice, BackPoints, SubTotalPrice2, SubTotalPoints2, orderDetail.BackParkingFee, isAllProgress);
            if (resOD != 1)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                return result;
            }



            work.ReturnOrderRep.Add(returnOrder);
            work.OrderRep.Update(order);
            work.Save();
            //保存订单变更记录
            if (tuple.Item2 != null && tuple.Item2.PromotionItems.Count > 0)
            {
                tuple.Item2.OrderID = returnOrder.OrderID;
                tuple.Item2.ReturnOrderID = returnOrder.ID;
                tuple.Item2.OrderDetailId = returnOrderDetail.ID;
                tuple.Item2.Updator = uName;
                tuple.Item2.UpdatorID = uid;
                tuple.Item2.OrderNo = returnOrderDetail.OrderNo;
                orderPromotionDetailRep.Insert(tuple.Item2);
            }
            //保存订单变更记录
            OrderBusiness.GetInstance.AddNew(orderHistory);

            result.Data = new Tuple<ReturnOrder, OrderDetail, bool>(returnOrder, returnOrderDetail, isReturnPostFee);

            return result;
        }

        /// <summary>
        /// 保存退单明细  - 仅用于自动退款
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <param name="work"></param>
        private Tuple<OrderDetail, OrderPromotionDetail> SaveReturnOrderDetail(Order order, long uid, long orderDetailId, int backQuantity, UnitOfWork work, decimal returnAmount)
        {
            //获取订单明细
            var orderDetail = work.OrderDetailRep.Get(orderDetailId);
            OrderPromotionDetail orderPromotionDetail = GetOrderPrmotion(orderDetail, backQuantity, returnAmount);
            //生成退款单明细数据
            var returnOrderDetail = new OrderDetail()
            {
                BackPoints = 0,
                BackPrice = Convert.ToDouble(returnAmount),
                BackQuantity = backQuantity,
                ClientRemark = orderDetail.ClientRemark,
                DiscountPrice = orderDetail.DiscountPrice,
                ExpensesType = orderDetail.ExpensesType,
                InventoryThirdType = orderDetail.InventoryThirdType,
                MallID = orderDetail.MallID,
                MarketPrice = orderDetail.MarketPrice,
                OrderDetailStatus = order.DataSource == DataSource.TiktokApplet ? OrderDetailStatus.Refunding : OrderDetailStatus.RefundAudited,//自动退款时，直接将状态修改为退款已审核
                OrderID = orderDetail.OrderID,
                OrderMode = OrderMode.ReplenishOrder,
                OrderNo = orderDetail.OrderNo,
                OrderProcessState = orderDetail.OrderProcessState,
                OrderTradeID = 0,
                OrderTradeNo = "",
                Points = orderDetail.Points,
                Price = orderDetail.Price,
                ProductCode = orderDetail.ProductCode,
                ProductPrepaidType = orderDetail.ProductPrepaidType,
                ProductID = orderDetail.ProductID,
                ProductName = orderDetail.ProductName,
                ProductRemark1 = orderDetail.ProductRemark1,
                ProductRemark2 = orderDetail.ProductRemark2,
                ProductSpecCode = orderDetail.ProductSpecCode,
                PropertyIds = orderDetail.PropertyIds,
                PropertyNames = orderDetail.PropertyNames,
                PropertyValueIds = orderDetail.PropertyValueIds,
                PropertyValueNames = orderDetail.PropertyValueNames,
                Quantity = orderDetail.Quantity,
                SalePrice = orderDetail.SalePrice,
                ShopID = orderDetail.ShopID,
                SourceOrderDetailID = orderDetail.ID,
                Status = Mc.Mall.Enum.Status.Normal,
                SubTotalPoints = 0,
                SubTotalPoints2 = 0,
                SubTotalPrice = 0,
                SubTotalPrice2 = 0,
                UID = uid,
                VipCode = orderDetail.VipCode,
                OrlSalePoint = orderDetail.OrlSalePoint,
                OrlSalePrice = orderDetail.OrlSalePrice,
                BackParkingFee = orderDetail.ParkingFee * backQuantity / orderDetail.Quantity,
            };
            var orderreturnDetail = work.OrderDetailRep.Add(returnOrderDetail);
            return new Tuple<OrderDetail, OrderPromotionDetail>(orderreturnDetail, orderPromotionDetail);

        }

        private OrderPromotionDetail GetOrderPrmotion(OrderDetail orderDetail, int backQuantity, decimal returnAmount)
        {
            var orderPromoteDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            if (orderPromoteDetail == null) { return null; }
            var promotionItems = new List<PromotionItem>();
            if (orderDetail.Quantity - orderDetail.BackQuantity == backQuantity)
            {
                orderPromoteDetail.PromotionItems.ForEach(x =>
                {
                    promotionItems.Add(new PromotionItem
                    {
                        CouponCode = x.CouponCode,
                        CouponID = x.CouponID,
                        BackPromotionPrice = x.SubPromotionPrice,
                        BackPromotionPoints = x.SubPromotionPoints,
                        BackSCAmount = x.SubSCAmount,
                        RefId = x.RefId,
                        RefItemId = x.RefItemId,
                        OpenBudget = x.OpenBudget,
                        ShopIds = x.ShopIds,
                        Type = x.Type,
                        VCode = x.VCode
                    });
                    x.BackPromotionPrice = x.SubPromotionPrice;
                    x.BackPromotionPoints = x.SubPromotionPoints;
                    x.BackSCAmount = x.SubSCAmount;

                    x.SubPromotionPrice = 0;
                    x.SubPromotionPoints = 0;
                    x.SubSCAmount = 0;
                });

            }
            else
            {
                orderPromoteDetail.PromotionItems.ForEach(x =>
                {
                    var backPromotionPrice = orderDetail.OrlSalePrice.Value * backQuantity - returnAmount;
                    var backPromotionPoints = 0;

                    var backSCAmount = Math.Floor(x.SCAmount * backQuantity * 100 / orderDetail.Quantity) / 100;
                    promotionItems.Add(new PromotionItem
                    {
                        CouponCode = x.CouponCode,
                        CouponID = x.CouponID,
                        BackPromotionPrice = backPromotionPrice,
                        BackPromotionPoints = backPromotionPoints,
                        BackSCAmount = backSCAmount,
                        RefId = x.RefId,
                        RefItemId = x.RefItemId,
                        OpenBudget = x.OpenBudget,
                        ShopIds = x.ShopIds,
                        Type = x.Type,
                        VCode = x.VCode
                    });
                    x.SubPromotionPrice = x.SubPromotionPrice - backPromotionPrice;
                    x.SubPromotionPoints = x.SubPromotionPoints - backPromotionPoints;
                    x.SubSCAmount = x.SubSCAmount - backSCAmount;

                    x.BackPromotionPrice += backPromotionPrice;
                    x.BackPromotionPoints += backPromotionPoints;
                    x.BackSCAmount += backSCAmount;
                });
            }
            orderPromotionDetailRep.UpdateOne(o => o.ID == orderPromoteDetail.ID, orderPromoteDetail);
            var info = new OrderPromotionDetail();
            info.CreateTime = DateTime.Now;
            info.Type = OrderPromotionDetailType.OrderBack;
            info.UpdateTime = DateTime.Now;
            info.PromotionItems = promotionItems;
            info.MallID = orderDetail.MallID;
            info.ShopID = orderDetail.ShopID;
            return info;
        }



        /// <summary>
        /// 商品审核通知
        /// </summary>
        /// <param name="v"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public TiktokBaseModel<object> ProductNotify(Dictionary<string, string> headerDict, TiktokProductSyncRequest request)
        {
            var result = new TiktokBaseModel<object>();
            var verifyResult = TiktokRSAService.VerifySignature(request.HttpBody, headerDict);
            if (!verifyResult)
            {
                result.err_no = -1;
                result.err_tips = "验签失败";
                return result;
            }
            //幂等 与验签
            var ttProductId = request.product_id;
            using (UnitOfWork work = new UnitOfWork())
            {
                var productDeliveryChannel = work.ProductDeliveryChannels.Get(x => x.ThirdProductID == ttProductId && x.Status == Mc.Mall.Enum.Status.Normal && !x.IsDeleted && x.ChannelType == Enum.DeliveryChannelType.TiktokApplet);
                if (productDeliveryChannel == null)
                {
                    result.err_no = -1;
                    result.err_tips = "未获取到相关商品";
                    return result;
                }
                var product = work.ProductRep.Get(x => x.ID == productDeliveryChannel.ProductID && x.Status != Mc.Mall.Enum.Status.Deleted);
                if (product == null)
                {
                    result.err_no = -1;
                    result.err_tips = "未获取到商品信息";
                    return result;
                }
                if (request.status == "PASS")
                {
                    //判重处理
                    if (productDeliveryChannel.SaleStatus == Enum.ProductDelivery.DeliveryChannelStatus.OnSale)
                    {
                        return result;
                    }
                    productDeliveryChannel.SaleStatus = Enum.ProductDelivery.DeliveryChannelStatus.OnSale;
                    product.OnSaleStatus = OnSaleStatus.OnSale;
                    product.OnSaleTime = DateTime.Now;
                    product.UpdateTime = DateTime.Now;
                    var productHistoryList = SaveProductHistory(work, product, OnSaleStatus.OnSale, OnSaleStatus.Offline, product.Status);
                    productSkuHistoryRep.SaveHistoryList(productHistoryList);
                }
                else
                {
                    //判重处理
                    if (productDeliveryChannel.SaleStatus == Enum.ProductDelivery.DeliveryChannelStatus.ApprovalFail)
                    {
                        return result;
                    }
                    productDeliveryChannel.SaleStatus = Enum.ProductDelivery.DeliveryChannelStatus.ApprovalFail;
                    product.OnSaleStatus = OnSaleStatus.RejectOnSale;
                    product.RejctOnSaleTime = DateTime.Now;
                    product.UpdateTime = DateTime.Now;
                    SaveRejectReson(request.reason, product);
                }
                work.ProductRep.Update(product);
                work.ProductDeliveryChannels.Update(productDeliveryChannel);
                work.Save();
            }
            return result;
        }

        /// <summary>
        /// 保存商品上下架日志
        /// </summary>
        /// <param name="work"></param>
        /// <param name="model"></param>
        /// <param name="request"></param>
        private List<ProductSkuHistory> SaveProductHistory(UnitOfWork work, Product model, OnSaleStatus udpOnSaleStatus, OnSaleStatus onSaleStatus, Status productStatus)
        {
            var list = new List<ProductSkuHistory>();
            var skus = work.ProductSpecRep.GetList(x => x.ProductID == model.ID && x.Status != Status.Deleted).Select(x => new
            {
                x.PropertyValueNames,
                x.PropertyValueIds,
                x.Status,
            }).ToList();

            if (skus.Count == 0)
            {
                return list;
            }
            //删除算下架 ，仅记录已上架的上的内容
            if (productStatus == Status.Deleted)
            {
                foreach (var sku in skus)
                {
                    var entity = new ProductSkuHistory(model.MallID, model.ShopID, model.ID, model.Name, sku.PropertyValueIds, sku.PropertyValueNames, DataOperateType.Offline, model.Updator, model.UpdatorID);
                    entity.IsDelete = true;
                    list.Add(entity);
                }
                return list;
            }
            if (onSaleStatus == udpOnSaleStatus || udpOnSaleStatus == OnSaleStatus.ApplyOnSale
                || udpOnSaleStatus == OnSaleStatus.RejectOnSale)
            {
                return list;
            }
            DataOperateType dataOperateType = udpOnSaleStatus == OnSaleStatus.Offline ? DataOperateType.Offline : DataOperateType.Online;
            foreach (var sku in skus)
            {
                list.Add(new ProductSkuHistory(model.MallID, model.ShopID, model.ID, model.Name
                    , sku.PropertyValueIds, sku.PropertyValueNames
                    , dataOperateType, model.Updator, model.UpdatorID));
            }

            return list;

        }

        /// <summary>
        /// 填写驳回原因
        /// </summary>
        /// <param name="rejectReson"></param>
        /// <param name="product"></param>
        private void SaveRejectReson(string rejectReson, Product product)
        {
            if (string.IsNullOrWhiteSpace(rejectReson)) { return; }
            var productExpand = productExpandRep.Get(x => x.ProductId == product.ID);
            if (productExpand != null)
            {
                productExpandRep.UpdateOne(x => x.ID == productExpand.ID, x => x.Set(t => t.RejectReson, rejectReson)
                .Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                productExpand = new ProductExpand();
                productExpand.CreateTime = DateTime.Now;
                productExpand.Creator = product.Updator;
                productExpand.CreatorID = product.UpdatorID;
                productExpand.UpdateTime = DateTime.Now;
                productExpand.Updator = product.Updator;
                productExpand.UpdatorID = product.UpdatorID;
                productExpand.ProductId = product.ID;
                productExpand.MallId = product.MallID;
                productExpand.ShopId = product.ShopID;
                productExpand.RejectReson = rejectReson;
                productExpandRep.Insert(productExpand);
            }
        }

        /// <summary>
        /// 获取抖音token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<TiktokClientTokenModel>> GetTiktokClientToken(GetTiktokClientTokenRequest request)
        {
            var result = new ContractModel.ResponseModel<TiktokClientTokenModel>();
            result.Data = new TiktokClientTokenModel();
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.AppID))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var config = douYinConfigRep.Get(x => x.MallID == request.MallID && request.AppID == x.AppID && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (config == null)
            {
                result.Code = -1;
                result.Message = "当前商场无抖音相关配置";
                return result;
            }
            if (config.ExpiresTime < DateTime.Now || string.IsNullOrWhiteSpace(config.ClientToken))
            {
                var res = await GetClientTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.TiktokApplet.Request.GetClientTokenRequest { AppId = config.AppID, Secret = config.AppSecret }, request.MallID, config.ClientToken, request.MallID.ToString());
                if (!res.Data.IsSuccess())
                {
                    result.Code = -1;
                    result.Message = "获取token失败:" + res.Message;
                    return result;
                }
                config.ClientToken = res.Data.AccessToken;
                var expiresTime = DateTime.Now.AddSeconds(res.Data.ExpiresIn).AddMinutes(-5);
                douYinConfigRep.UpdateOne(x => x.ID == config.ID, x => x.Set(t => t.ClientToken, res.Data.AccessToken).Set(t => t.ExpiresTime, expiresTime));
            }
            result.Data.ClientToken = config.ClientToken;
            return result;
        }


        /// <summary>
        /// 抖音码订单处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void SetTiktokCodeOrder(Order order, List<OrderDetail> orderDetailList, DateTime paymentTime)
        {
            if (order.DataSource != DataSource.TiktokApplet || !orderDetailList.Exists(x => x.ProductPlatform == ProductPlatformEnum.TiktokCode))
            {
                return;
            }
            var tiktokAppletOrder = tiktokAppletOrderRep.Get(x => x.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (tiktokAppletOrder == null)
            {
                return;
            }
            var couponOrderDetails = cuponOrderDetailRep.GetList(x => x.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
            List<CouponOrderDetail> couponOrderDetailList = new List<CouponOrderDetail>();

            //抖音仅一个商品
            var orderDetail = orderDetailList.FirstOrDefault();
            DateTime useStartTime = DateTime.Now.Date + new TimeSpan(00, 00, 00);
            DateTime useEndTime = DateTime.Now;
            if (tiktokAppletOrder.TiktokCodeTimeType == 1)
            {
                useStartTime = tiktokAppletOrder.TiktokCodeSTime.Value.Date + new TimeSpan(00, 00, 00);
                useEndTime = tiktokAppletOrder.TiktokCodeETime.Value.Date + new TimeSpan(23, 59, 59);
            }
            else
            {
                useEndTime = useStartTime.AddDays(tiktokAppletOrder.TiktokCodeValidDay - 1);
                useEndTime = useEndTime.Date + new TimeSpan(23, 59, 59);
            }
            foreach (var item in tiktokAppletOrder.ItemOrderInfoList)
            {
                if (couponOrderDetails.Any(x => x.ThirdItemOrderID == item.ItemOrderId))
                {
                    continue;
                }
                var coDetail = new CouponOrderDetail()
                {
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    OrderID = order.ID,
                    OrderDetailID = orderDetail!.ID,
                    ExpireAutoRefund = true,//过期自动退
                    AnyRefund = true,//任意退
                    PutInID = 0,
                    CVRID = 0,
                    BusinessID = "",
                    TraceID = "",
                    VCode = "",//核销后补充
                    UserID = order.UID,
                    UserName = order.UserName,
                    Mobile = order.Mobile,
                    CardNo = order.CardNo,
                    CODetailStatus = CODetailStatus.Sent,//发券后回写
                    SendFailMsg = "",//发券失败后需要回写原因
                    PutInChannelID = 0,
                    ThirdItemOrderID = item.ItemOrderId,
                    CoupoonCategory = 1,
                    UseStartTime = useStartTime,
                    UseEndTime = useEndTime,
                };

                couponOrderDetailList.Add(coDetail);
            }
            if (couponOrderDetailList.Count > 0)
            {
                couponOrderDetailRep.InsertBatch(couponOrderDetailList);
            }
            OrderService.GetInstance.CompleteOrder(order, false);
        }
    }
}
