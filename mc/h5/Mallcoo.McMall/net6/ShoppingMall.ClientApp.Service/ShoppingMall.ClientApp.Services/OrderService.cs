using Mall.Entity;
using Mc.Mall.Enum;
using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Common;
using ShoppingMall.ClientApp.ServiceModel.Distribution.Request;
using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using ShoppingMall.ClientApp.Business.ProductPromotion;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using ShoppingMall.ClientApp.Repository.Redis;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderService
    {
        #region GetInstance

        private static Lazy<OrderService> _instance = new Lazy<OrderService>(() => new OrderService());
        public static OrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        /// <summary>
        /// Mallcoo.API目录地址
        /// </summary>
        public static readonly string SiteDomain_MallcooAPI = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_MallcooAPI"];
        /// <summary>
        /// 公共库开票绑定商场
        /// </summary>
        public static readonly string InvoiceMall = System.Configuration.ConfigurationManager.AppSettings["InvoiceMall"];


        /// <summary>
        /// 订单详情拓展表
        /// </summary>
        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();


        private OrderOnlineDeliveryRepository orderOnlineDeliveryRepo => RepositoryContainer.Resolve<OrderOnlineDeliveryRepository>();
        private OrderPrePickUpRecordRepository orderPrePickUpRecordRepo => RepositoryContainer.Resolve<OrderPrePickUpRecordRepository>();

        private TiktokAppletOrderRepository tiktokAppletOrderRepo => RepositoryContainer.Resolve<TiktokAppletOrderRepository>();

        private TiktokAppletRefundRepository TiktokAppletRefundRepo => RepositoryContainer.Resolve<TiktokAppletRefundRepository>();

        private CouponOrderDetailRepository couponOrderDetailRepo => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        private StorePickUpConfigRepository storePickUpConfigRep => RepositoryContainer.Resolve<StorePickUpConfigRepository>();


        #region 订单 Order

        #region 订单列表
        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="orderType"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<OrderListSModel> GetList(long uid, long mid, int orderType, int pi = 0, int ps = 10, int Pay_ExpireMintues = 15, int OrderAutoAcceptDay = 15, DeliveryChannelType platform = 0)
        {
            #region 获取订单及相关数据
            //获取Order集合
            List<Order> orderList = OrderBusiness.GetInstance.GetList(uid, mid, orderType, pi, ps, platform);

            //获取其对应的所有订单详情集合
            var orderIds = orderList.Select(x => x.ID).ToList();
            var orderDetailList = OrderBusiness.GetInstance.GetListByOrderIds(orderIds);

            //获取其对应的所有商户集合
            var shopIds = orderList.Select(x => x.ShopID).ToList();
            var shopList = ShopBusiness.GetInstance.GetListByIds(shopIds, mid);

            //获取未支付的订单对应的所有订单交易信息集合
            var orderTradeIds = orderList.Where(x => x.OrderStatus == OrderStatus.Unpay).Select(x => x.OrderTradeID);

            OrderJoinBModel orderBModelUnpay = OrderBusiness.GetInstance.GetListByUnpay(orderTradeIds);
            var orderTradeList = orderBModelUnpay.OrderTradeList;

            //查询所有未支付的订单交易对应的所有订单集合
            var orderListByTrade = orderBModelUnpay.OrderList;

            //查询所有未支付的订单交易对应的所有订单详情集合
            var orderDetaiListByTrade = orderBModelUnpay.OrderDetailList;

            //查询其对应的所有退单申请
            var returnOrderList = ReturnOrderBusiness.GetInstance.GetListByOrderIds(orderIds);

            //获取所有订单的自提信息
            var pickUpList = OrderDetailPickUpBusiness.GetInstance.GetList(orderDetailList.Select(o => o.ID).Distinct());
            var deliveryCouponList = CouponBusiness.GetInstance.GetListByOrderIds(orderList.Select(o => o.ID));

            //获取所有拼团订单信息
            var orderNos_group = orderList.Where(x => x.OrderType == OrderType.Group).Select(x => x.OrderNo).ToList();
            var gJoinList = new List<GroupJoin>();
            var gOrderList = new List<GroupOrder>();
            if (orderNos_group.Count > 0)
            {
                gJoinList = GroupBusiness.GetInstance.GetGJoinByOrderNos(orderNos_group);
                var gOrderNos = gJoinList.Select(x => x.GroupOrderNo).ToList();
                gOrderList = GroupBusiness.GetInstance.GetGOrderListByGOrderNo(gOrderNos);
                gJoinList = GroupBusiness.GetInstance.GetGJoinByGOrderNos(gOrderNos);//获取所有的参与信息（包含其它团员）
            }

            #endregion

            #region 获取其对应的所有商品图片集合
            List<long> productIds = new List<long>();
            var productIds1 = orderDetailList.Select(x => x.ProductID).ToList();
            foreach (var productId in productIds1)
            {
                productIds.Add(productId);
            }
            var productIds2 = orderDetaiListByTrade.Select(x => x.ProductID).ToList();
            foreach (var productId in productIds2)
            {
                productIds.Add(productId);
            }
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            #endregion

            #region 获取当前商场的基础配置
            ShoppingMall.Entity.MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            if (mallConfig == null)
            {
                //若没有的话，则默认给个商场配置，且此方法中用到的IsSPRefund为false
                mallConfig = new ShoppingMall.Entity.MallConfig();
            }
            #endregion

            #region 获取电子券商品的券订单明细信息

            //获取所有电子券订单的券订单明细信息
            var couponOrderDetailList = OrderCouponBusiness.GetInstance.GetDataByOrderIds(orderIds);

            #endregion

            #region 获取订单明细对应的分销明细

            var disOrderDetailList = DistributionBusiness.GetInstance.GetDisOrderDetailByIds(orderDetailList.Select(o => o.ID).ToList());

            #endregion

            /*
             * 我的订单列表显示规则为：
             * 1：未支付订单：按照OrderTrade显示
             * 2：其他的按照Order显示
             */
            List<OrderListSModel> data = new List<OrderListSModel>();
            #region 订单按 已支付/未支付 聚合显示
            var logisticsOrderIds = orderList.Where(x => x.DeliverType == DeliverType.Logistics).Select(x => x.ID).ToList();
            var expressList = ExpressBusiness.GetInstance.GetListByOrderID(logisticsOrderIds);
            foreach (var order in orderList)
            {
                decimal totalPrice = 0;
                decimal totalPoints = 0;
                OrderListSModel sModel = null;
                var express= expressList.FirstOrDefault(x => x.OrderID == order.ID);
                //未支付的订单
                if (order.OrderStatus == OrderStatus.Unpay)
                {
                    var orderTrade = orderTradeList.Where(x => x.ID == order.OrderTradeID).FirstOrDefault();
                    if (orderTrade != null)
                    {
                        totalPrice = orderTrade.TotalAmount;
                        totalPoints = orderTrade.TotalPoints;
                    }
                    var orderS = data.Where(x => x.OrderTradeID == order.OrderTradeID).FirstOrDefault();
                    if (orderS != null)
                    {
                        sModel = orderS;
                    }
                    else
                    {
                        sModel = BusinessModelHelper.ConvertToOrderListSModel(order, express);
                        sModel.TotalPrice = totalPrice;
                        sModel.TotalPrice2 = totalPrice;
                        sModel.TotalPrice3 = totalPrice;
                        sModel.TotalPoints = totalPoints;
                        sModel.TotalPoints2 = totalPoints;
                        sModel.TotalPoints3 = totalPoints;
                        data.Add(sModel);
                    }
                }
                else
                {
                    sModel = BusinessModelHelper.ConvertToOrderListSModel(order, express);
                    //享库存订单判断是否显示兑换码按钮
                    if (order.ProductSource3TP == ProductSource3TP.XKCUN && order.OrderStatus == OrderStatus.Accomplished && !order.IsRefunding && !order.IsAllRefund)
                    {
                        sModel.ShowCouponCode = true;
                    }

                    sModel.TotalPrice = order.TotalPrice + order.PostFee;//用于C端展示所有价格
                    data.Add(sModel);
                }
                if (order.ProductSource3TP == ProductSource3TP.XKCUN || order.ProductSource3TP == ProductSource3TP.AllinPay
                    || order.ProductSource3TP == ProductSource3TP.Fulu || order.ProductSource3TP == ProductSource3TP.ChengQuan || order.ProductSource3TP == ProductSource3TP.JDJingXuan)
                {
                    sModel.HideShoppingCart = true;
                }

                #region 拼团信息

                if (order.OrderType == OrderType.Group)
                {
                    var gJoin = gJoinList.FirstOrDefault(x => x.OrderNo == order.OrderNo);
                    GroupOrder gOrder = gJoin != null ? gOrderList.FirstOrDefault(x => x.GroupOrderNo == gJoin.GroupOrderNo) : null;
                    if (gOrder != null)
                    {
                        sModel.GroupOrderStatus = gOrder.GroupOrderStatus;
                        sModel.GroupOrderID = gOrder.ID;
                        sModel.GroupOrderNo = gOrder.GroupOrderNo;

                        //拼单成功，返回参与成员头像和数量
                        if (gOrder.GroupOrderStatus == GroupOrderStatus.Success)
                        {
                            var gJoins = gJoinList.Where(x => x.GroupOrderNo == gOrder.GroupOrderNo);
                            var joinAvatars = gJoins.GroupBy(x => x.UID).Take(5).Select(x => x.FirstOrDefault()).Select(x => x.Avator).ToList<string>();
                            sModel.JoinAvatars = joinAvatars;
                            sModel.JoinTotalCount = gJoins.Count();
                        }
                    }
                }

                #endregion

                #region 电子券订单信息

                sModel.IsCouponOrder = orderDetailList.Any(x => x.OrderID == order.ID && x.ProductPrepaidType == ProductPrepaidType.Coupon);

                #endregion
            }
            #endregion

            //餐饮订单自提信息
            var orderIdsByTakeOut = data.Where(x => x.OrderType == OrderType.TakeOut).Select(x => x.ID).ToList();
            var orderDetailPickUpList = OrderDetailPickUpBusiness.GetInstance.GetList(orderDetailList.Where(x => orderIdsByTakeOut.Contains(x.OrderID)).Select(x => x.ID).ToList());
            var tokeOutOrderTradeIds = orderList.Where(x => x.OrderType == OrderType.TakeOut).Select(x => x.OrderTradeID).ToList();
            var orderPrePickUpList = orderPrePickUpRecordRepo.GetList(x => tokeOutOrderTradeIds.Contains(x.OrderTradeID));
            var orderExpandList = OrderBusiness.GetInstance.GetOrderExpandList(orderIds);
            foreach (var orderS in data)
            {
                int productSum = 0;
                List<OrderDetail> orderDetaiList_S = null;
                //未支付的订单是获取OrderTrade下的所有OrderDetail，已支付的订单是获取Order下的所有OrderDetail
                if (orderS.OrderStatus == OrderStatus.Unpay)
                {
                    //OrderTrade下的所有OrderDetail
                    orderDetaiList_S = orderDetaiListByTrade.Where(x => x.OrderTradeID == orderS.OrderTradeID).ToList();
                    //计算未支付订单的总运费
                    var orderList_S = orderListByTrade.Where(x => x.OrderTradeID == orderS.OrderTradeID).ToList();
                    decimal postFeeTotal = 0;
                    decimal postFeeToBonusTotal = 0;
                    foreach (var orderO in orderList_S)
                    {
                        if (!orderO.PostFeeToBonus.HasValue)
                        {
                            orderO.PostFeeToBonus = 0;
                        }
                        postFeeTotal += orderO.PostFee;
                        postFeeToBonusTotal += orderO.PostFeeToBonus.Value;
                    }
                    orderS.PostFee = postFeeTotal;
                    orderS.PostFeeToBonus = postFeeToBonusTotal;

                }
                else
                {
                    //Order下的所有OrderDetail
                    orderDetaiList_S = orderDetailList.Where(x => x.OrderID == orderS.ID).ToList();

                }

                //商场配置，看该商场的自提订单在提货后是否还支持退款
                orderS.IsAllowOfflineReturn = mallConfig.IsAllowOfflineReturn;
                if (!orderS.IsAllowOfflineReturn.HasValue)
                {
                    orderS.IsAllowOfflineReturn = false;
                }
                #region 支付剩余，确认剩余时间计算
                orderS.ServerTime = DateTime.Now;
                if (orderS.OrderStatus == OrderStatus.Unpay)
                {
                    orderS.PayRemainTime = orderS.CreateTime.AddMinutes(Pay_ExpireMintues);
                    //抖音小程序 订单待支付时间未5分钟
                    if (platform == DeliveryChannelType.TiktokApplet)
                    {
                        orderS.PayRemainTime = orderS.CreateTime.AddMinutes(5);
                    }
                }
                if (orderS.OrderStatus == OrderStatus.Send && orderS.ShipTime.HasValue)
                {
                    orderS.ReceiptRemainTime = orderS.ShipTime.Value.AddDays(OrderAutoAcceptDay);
                }

                #endregion

                var orderDetailSModelList = orderDetaiList_S.Select(x => BusinessModelHelper.ConvertToOrderDetailListSModel(x)).ToList();
                if (orderS.ShopOrderDetailDic == null)
                {
                    orderS.ShopOrderDetailDic = new Dictionary<long, List<OrderDetailListSModel>>();
                }
                if (orderS.ShopIDList == null)
                {
                    orderS.ShopIDList = new HashSet<long>();
                }


                foreach (var orderDetailS in orderDetailSModelList)
                {
                    //按照商户来分类该订单的每一个商品
                    if (!orderS.ShopOrderDetailDic.Keys.Contains(orderDetailS.ShopID))
                    {
                        orderS.ShopOrderDetailDic.Add(orderDetailS.ShopID, new List<OrderDetailListSModel>());
                    }
                    orderS.ShopIDList.Add(orderDetailS.ShopID);

                    var disOrderDetail = disOrderDetailList.FirstOrDefault(x => x.OrderDetailID == orderDetailS.ID);

                    #region 退款状态
                    var returnOrderS = new ReturnOrder();

                    if (orderDetailS.Quantity != orderDetailS.BackQuantity)//未全部退款
                    {
                        if (orderS.OrderStatus == OrderStatus.Payed || orderS.OrderStatus == OrderStatus.Accepted || orderS.OrderStatus == OrderStatus.Send)
                        {
                            // 未受理前,仅判断未受理前的退款单的状态
                            returnOrderS = returnOrderList.Where(x => x.OrderDetailID == orderDetailS.ID && x.ReturnOrderType == ReturnOrderType.ReturnAmount).OrderByDescending(x => x.ID).FirstOrDefault();
                        }
                        else
                        {
                            //确认收货后，需过滤掉未受理前的退款单状态，仅参考确认收货后的退款单
                            returnOrderS = returnOrderList.Where(x => x.OrderDetailID == orderDetailS.ID && x.ReturnOrderType == ReturnOrderType.ReturnProduct).OrderByDescending(x => x.ID).FirstOrDefault();
                        }

                    }
                    else
                    {//已经全部退款
                        returnOrderS = returnOrderList.Where(x => x.OrderDetailID == orderDetailS.ID).OrderByDescending(x => x.ID).FirstOrDefault();
                    }

                    if (returnOrderS != null && returnOrderS.ID > 0)
                    {
                        orderDetailS.ReturnOrderID = returnOrderS.ID;
                        orderDetailS.ReturnOrderStatus = returnOrderS.ReturnOrderStatus;
                        orderDetailS.ReturnOrderStatusName = DataDict.ReturnOrderStatusFrontDict.GetValue(returnOrderS.ReturnOrderStatus);
                    }
                    #region 为了兼容老数据

                    //为了兼容老数据： 如果存在orderID可以匹配上，OrderDetailID为0的returnOrder

                    var returnOrderOld = returnOrderList.Where(x => x.OrderID == orderDetailS.OrderID && x.OrderDetailID == 0).OrderByDescending(x => x.ID).FirstOrDefault();

                    if (returnOrderOld != null)
                    {
                        orderDetailS.ReturnOrderStatus = returnOrderOld.ReturnOrderStatus;
                        orderDetailS.ReturnOrderStatusName = DataDict.ReturnOrderStatusFrontDict.GetValue(returnOrderOld.ReturnOrderStatus);
                    }

                    #endregion

                    if (orderDetailS.ReturnOrderStatus == null)
                    {
                        orderDetailS.ReturnOrderStatus = 0;
                    }

                    #endregion

                    //购买数量
                    productSum += orderDetailS.Quantity;

                    //图片
                    var photo_S = photoList.Where(x => x.RID == orderDetailS.ProductID).FirstOrDefault();
                    if (photo_S != null)
                    {
                        orderDetailS.Photo = ImageUtility.GetPhotoUrl(photo_S.Url);
                    }
                    //商户
                    var shop_S = shopList.Where(x => x.ID == orderDetailS.ShopID).FirstOrDefault();
                    if (shop_S != null)
                    {
                        orderDetailS.ShopName = shop_S.Name;
                    }

                    #region 判断该订单明细知否支持申请退款或申请售后
                    //订单状态为已支付或成功交易订单
                    if (orderS.OrderStatus == OrderStatus.Payed || orderS.OrderStatus == OrderStatus.Accomplished)
                    {
                        //订单明细没有退款记录(0),退款驳回(2)，退款失败(5),取消退款(8)
                        if (orderDetailS.ReturnOrderStatus == 0 || orderDetailS.ReturnOrderStatus == ReturnOrderStatus.Reject || orderDetailS.ReturnOrderStatus == ReturnOrderStatus.ReturnFail
                            || orderDetailS.ReturnOrderStatus == ReturnOrderStatus.Canceled)
                        {
                            //如果该商场配置了自提的商品在提货后不允许申请退款，则自提的已成功交易订单不显示申请退款按钮（但是自提的已支付订单还是正常显示申请退款按钮）
                            //除了满足基本的订单状态和退款申请状态外，还要满足商场配置的自提商品在提货后是否允许申请退款的条件
                            if (orderS.DeliverType == DeliverType.Logistics || (orderS.DeliverType == DeliverType.StorePickup && (orderS.IsAllowOfflineReturn.Value || (orderS.IsAllowOfflineReturn.Value == false && orderS.OrderStatus == OrderStatus.Payed))))
                            {
                                orderDetailS.IsAllowReturn = true;
                                if (orderS.ReceiptTime.HasValue && orderS.ReceiptTime.Value.AddDays(15) < DateTime.Now)
                                {
                                    orderDetailS.IsAllowReturn = false;
                                }

                                #region 海库订单，当订单创建超过2小时，则不能再申请退款
                                if (orderS.ProductSource3TP == ProductSource3TP.JDInternational)
                                {
                                    Result jdhkCanRefundResult = JDHKBusiness.GetInstance.CanRefund(orderS.PayTime, orderS.ThirdPartyOrderStatus);
                                    if (jdhkCanRefundResult.Code != CodeEnum.Success)
                                    {
                                        orderDetailS.IsAllowReturn = false;
                                    }
                                }
                                #endregion
                            }
                            else if (orderS.DeliverType == DeliverType.Coupon && orderS.ReceiptTime.HasValue)
                            {
                                orderDetailS.IsAllowReturn = true;
                                if (disOrderDetail != null)
                                {
                                    //经过分销推广购买的猫酷券商品，维权有效期为15天
                                    if (orderS.ReceiptTime.Value.AddDays(15) < DateTime.Now)
                                    {
                                        orderDetailS.IsAllowReturn = false;
                                    }
                                }
                                else if (orderS.ReceiptTime.Value.AddYears(1) < DateTime.Now)
                                {
                                    //不是经过分销推广购买的猫酷券商品，维权有效期为1年
                                    orderDetailS.IsAllowReturn = false;
                                }
                            }
                        }
                        else
                        {
                            orderDetailS.IsReturned = true;
                        }
                    }
                    #endregion

                    var tuple = GetPrice(orderDetailList, orderDetailS);
                    orderDetailS.Price = tuple.Item1;
                    orderDetailS.Bonus = tuple.Item2;

                    //显示自提信息  
                    //并且处于已受理状态或者自提自动完成交易的订单,并且判断没有提货的情况下 可以提货
                    if (orderS.DeliverType == DeliverType.StorePickup && (orderS.OrderStatus == OrderStatus.Accepted || orderS.OrderStatus == OrderStatus.Accomplished))
                    {
                        orderDetailS.PickUp = GetPickUp(pickUpList ?? new List<OrderDetailPickUp>(), deliveryCouponList, orderDetailS.OrderID, orderDetailS.ID);
                    }

                    #region 电子券订单的券明细
                    if (orderS.IsCouponOrder)
                    {
                        if (orderDetailList.All(x => x.ProductPlatform != ProductPlatformEnum.TiktokCode))
                        {
                            var _couponOrderDetails = couponOrderDetailList.Where(x => x.OrderDetailID == orderDetailS.ID).ToList();

                            orderDetailS.BusinessIDList = _couponOrderDetails.Select(x => x.BusinessID).ToList();
                        }
                        else
                        {
                            orderDetailS.BusinessIDList = new List<string>();
                        }

                        //移到CheckOrderForReturn接口中处理
                        //if (_couponOrderDetails != null && _couponOrderDetails.Count > 0)
                        //{
                        //    var anyRefund = _couponOrderDetails.All(x => x.AnyRefund);//是否都是可申请退款的
                        //    orderDetailS.IsAllowReturn = orderDetailS.IsAllowReturn && anyRefund;//只有开启了任意退，才能用户申请退款
                        //    orderDetailS.BusinessIDList = _couponOrderDetails.Select(x => x.BusinessID).ToList();
                        //}

                        //获取兑换点信息
                        orderDetailS.PickUp = GetCouponPickUp(pickUpList ?? new List<OrderDetailPickUp>(), orderDetailS.ID);
                    }

                    #endregion

                    //分类该订单的每一个商品
                    orderS.ShopOrderDetailDic[orderDetailS.ShopID].Add(orderDetailS);
                }
                if (orderS.DeliverType == DeliverType.StorePickup && orderS.OrderStatus == OrderStatus.Accepted)
                {
                    orderS.OrderStatusName = "卖家已备货";
                }
                else
                {
                    orderS.OrderStatusName = DataDict.OrderStatusFrontDict.GetValue(orderS.OrderStatus);
                }

                //拼团订单状态
                orderS.OrderStatusName = GetGroupOrderStatus(orderS.OrderStatus, orderS.GroupOrderStatus, orderS.OrderStatusName);

                //订单状态为已完成且未评价时，状态为待评价
                if (orderS.OrderStatus == OrderStatus.Accomplished && !orderS.IsComment)
                {
                    //如果配置隐藏评论 则待评价 改成交易已完成
                    orderS.OrderStatusName = mallConfig.IsHideCommont ? "交易完成" : "待评价";
                }

                #region 退款状态处理
                GetOrderStatusName(orderS, returnOrderList);
                #endregion

                //京东国际（海库）订单状态说明（防止被 退款状态处理 冲掉,仅支付的情况）
                if (orderS.OrderPayStatus == OrderPayStatus.Payed)
                {
                    orderS.OrderStatusName = GetJDHKOrderStatusName(orderS.IsAllRefund, orderS.ProductSource3TP, orderS.ThirdPartyOrderStatus, orderS.OrderStatusName);
                }

                //该订单的商品总数量
                orderS.ProductSum = productSum;
                //物流对应名称
                if (orderS.PostFee > 0)
                {
                    orderS.TransportFormTypeName = "(含运费:" + orderS.PostFee + ")";
                }
                else
                { //自提
                    //orderS.TransportFormTypeName = "自提(免费)";
                }

                #region 自提的订单是否可以提货
                //自提的订单是否可以提货
                orderS.CanPickUp = false;
                if (orderS.IsAllRefund || orderS.IsRefunding) //退款完成或者正在退款中的订单不显示自提码
                {
                    orderS.CanPickUp = false;
                }
                else if (orderS.GroupOrderStatus == GroupOrderStatus.OnGrouping)
                {
                    orderS.CanPickUp = false;//拼单中的订单，不支持提货
                }
                else if (orderS.OrderStatus == OrderStatus.Payed && !orderList.FirstOrDefault(o => o.ID == orderS.ID).IsOpenStockUp && orderS.DeliverType == DeliverType.StorePickup)
                {
                    orderS.CanPickUp = true;
                }
                else if ((orderS.OrderStatus == OrderStatus.Accepted || orderS.OrderStatus == OrderStatus.Accomplished) && orderS.DeliverType == DeliverType.StorePickup)
                {
                    var _pickupList = orderS.ShopOrderDetailDic?.SelectMany(o => o.Value).Where(o => o.PickUp != null).Select(o => o.PickUp).ToList();
                    orderS.CanPickUp = _pickupList == null || _pickupList.Count == 0 || (_pickupList != null && _pickupList.Where(o => o.TimeShowType == 2 || o.PickUpStatus == PickUpStatusEnum.ExpirePartComplete || o.PickUpStatus == PickUpStatusEnum.ExpireComplete).Count() > 0
                        && _pickupList.Where(o => o.PickUpStatus == PickUpStatusEnum.UnUse || o.PickUpStatus == PickUpStatusEnum.ExpireCompleting || o.PickUpStatus == PickUpStatusEnum.PartUsed || o.PickUpStatus == PickUpStatusEnum.ExpireComplete || o.PickUpStatus == PickUpStatusEnum.ExpirePartComplete).Count() > 0);

                    if (!orderS.CanPickUp && orderS.TransportFormType == TransportFormType.DineIn) {
                        orderS.CanPickUp = true;
                    }

                }
                #endregion

                //判断是否隐藏评论 如果设置隐藏 则IsComment为true 已评论
                if (mallConfig.IsHideCommont)
                {
                    orderS.IsComment = true;
                }
                if (orderS.DeliverType == DeliverType.StorePickup)
                {
                    orderS.DeliverTypeName = "自提";
                }

                //餐饮订单 配送方式处理
                orderS.DeliverTypeName = TakeOutOrderDeliverTypeName(orderS.ID, orderS.OrderTradeID, orderS.OrderType, orderDetailPickUpList, orderPrePickUpList, orderS.DeliverTypeName);

                //卡密
                var orderExpnad = orderExpandList.FirstOrDefault(x => x.OrderID == orderS.ID);
                orderS.ShowCardKey = orderExpnad != null && orderExpnad.Recharge != null && orderExpnad.Recharge.Cards != null && orderExpnad.Recharge.Cards.Count > 0;
                UpdateOrderStatusName(orderS);
            }
            return data;
        }

        /// <summary>
        /// 餐饮订单 配送方式处理
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderType"></param>
        /// <param name="orderDetailPickUpList"></param>
        /// <param name="deliverTypeName"></param>
        /// <returns></returns>
        private string TakeOutOrderDeliverTypeName(long orderID, long orderTradeID, OrderType orderType, List<OrderDetailPickUp> orderDetailPickUpList, List<OrderPrePickUpRecord> orderPrePickUpList, string deliverTypeName)
        {
            if (orderType != OrderType.TakeOut)
            {
                return deliverTypeName;
            }

            var orderDetailPickUp = orderDetailPickUpList.FirstOrDefault(x => x.OrderID == orderID);
            if (orderDetailPickUp == null)
            {
                var orderPrePickUp = orderPrePickUpList.FirstOrDefault(x => x.OrderTradeID == orderTradeID) ?? new OrderPrePickUpRecord();
                if (orderPrePickUp.TransportForm == TransportFormType.DineIn)
                {
                    deliverTypeName = "堂食";
                }
                else if (orderPrePickUp.TransportForm == TransportFormType.JustInTime)
                {
                    deliverTypeName = "及时送";
                }
                else
                {
                    deliverTypeName = "到店自提";
                }
                return deliverTypeName;
            }
            if (orderDetailPickUp.TimeType == PickUpTimeType.DineIn)
            {
                deliverTypeName = "堂食";
            }
            else if (orderDetailPickUp.TimeType == PickUpTimeType.PreBookDay || orderDetailPickUp.TimeType == PickUpTimeType.PreBookHour)
            {
                deliverTypeName = "及时送";
            }
            else
            {
                deliverTypeName = "到店自提";
            }
            return deliverTypeName;
        }

        List<ProductSource3TP> productSource3TPs = new List<ProductSource3TP> {
            ProductSource3TP.AllinPay,
            ProductSource3TP.ChengQuan,
            ProductSource3TP.JDJingXuan
        };

        /// <summary>
        /// 订单状态调整
        /// </summary>
        /// <param name="orderS"></param>
        private void UpdateOrderStatusName(OrderListSModel orderS)
        {
            if (orderS.OrderType == OrderType.Group)
            {
                return;
            }
            if (!productSource3TPs.Contains(orderS.ProductSource3TP))
            {
                return;
            }
            if (orderS.IsRefunding)
            {
                orderS.OrderStatusName = "退款中";
                return;
            }
            if (orderS.IsAllRefund)
            {
                orderS.OrderStatusName = "充值失败";
                return;
            }
            if (orderS.OrderStatus == OrderStatus.Accepted || orderS.OrderStatus == OrderStatus.Payed)
            {
                orderS.OrderStatusName = "充值中";
                return;
            }
            else if (orderS.OrderStatus == OrderStatus.Accomplished)
            {
                orderS.OrderStatusName = "已充值";
                return;
            }

            if (orderS.ThirdPartyOrderStatus == ThirdPartyOrderStatus.CreateFailed)
            {
                orderS.OrderStatusName = "充值失败";
                return;
            }
        }

        /// <summary>
        /// 获取京东国际（海库）的订单状态描述
        /// </summary>
        /// <param name="isAllRefund">是否全部退款</param>
        /// <param name="source3TP"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        /// <param name="oldOrderStatusName"></param>
        /// <returns></returns>
        private string GetJDHKOrderStatusName(bool isAllRefund, ProductSource3TP source3TP, ThirdPartyOrderStatus thirdPartyOrderStatus, string oldOrderStatusName)
        {
            if (source3TP != ProductSource3TP.JDInternational)
            {
                return oldOrderStatusName;
            }
            if (isAllRefund)
            {
                return oldOrderStatusName;
            }
            if (thirdPartyOrderStatus == ThirdPartyOrderStatus.HKECM_PayNotCustomDelivery || thirdPartyOrderStatus == ThirdPartyOrderStatus.UnCreated)
            {
                return "已支付待清关";
            }
            else if (thirdPartyOrderStatus == ThirdPartyOrderStatus.HKECM_CustomDeliveryInt)
            {
                return "清关申请中";
            }
            else if (thirdPartyOrderStatus == ThirdPartyOrderStatus.HKECM_Complete)
            {
                return "清关成功";
            }
            else if (thirdPartyOrderStatus == ThirdPartyOrderStatus.HKECM_CustomDeliveryFail)
            {
                return "清关失败";
            }

            return oldOrderStatusName;
        }

        /// <summary>
        /// 计算商品的单价（优惠之后的单价）
        /// 去平均数向上取整
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="returnOrderDetails"></param>
        /// <param name="orderDetailListSModel"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="returnOrderList"></param>
        /// <returns></returns>
        private Tuple<decimal, decimal> GetPrice(List<OrderDetail> orderDetails, OrderDetailListSModel orderDetailListSModel)
        {
            var orderDetail = orderDetails.FirstOrDefault(o => o.ID == orderDetailListSModel.ID);
            if (orderDetail == null)
            {
                return new Tuple<decimal, decimal>(orderDetailListSModel.Price, orderDetailListSModel.Bonus);
            }
            var price = Math.Floor(orderDetail.SubTotalPrice * 100 / orderDetail.Quantity) / 100;
            var points = Math.Ceiling(orderDetail.SubTotalPoints / orderDetail.Quantity);
            return new Tuple<decimal, decimal>(price, points);
        }

        /// <summary>
        /// 计算单价
        /// </summary>
        /// <param name="promotionItems"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        /// <returns></returns>
        private Tuple<decimal, decimal> Get(List<PromotionItem> promotionItems, long quantity, decimal salePrice, decimal? orlSalePrice, decimal? orlSalePoints, decimal points)
        {
            if (promotionItems == null || promotionItems.Count == 0 || !orlSalePrice.HasValue)
            {
                return new Tuple<decimal, decimal>(salePrice, points);
            }
            var amount = promotionItems.Sum(o => o.PromotionPrice);
            var amountPoint = promotionItems.Sum(o => o.PromotionPoints);

            return new Tuple<decimal, decimal>(amount == 0 ? 0 : (orlSalePrice.Value - Math.Ceiling(amount * 100 / quantity) / 100), amountPoint == 0 ? 0 : (orlSalePoints.Value - Math.Ceiling(amountPoint * 100 / quantity)));
        }

        #endregion

        #region 根据ID获取订单详情
        /// <summary>
        /// 根据ID获取订单详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public OrderSModel Get(long id)
        {
            Order order = new Order();
            order = OrderBusiness.GetInstance.Get(id);

            OrderSModel data = new OrderSModel();
            data = ModelConverter.ConvertObject<Order, OrderSModel>(order);
            return data;
        }
        #endregion

        #region 根据orderId 获取订单详情
        /// <summary>
        /// 根据orderId 或 orderTradeId 获取订单详情
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="orderTradeId">订单交易ID</param>
        /// <param name="mid">商场ID</param>
        /// <returns></returns>
        public ResponseModel<List<OrderSModel>> GetDetail(long uid, long? orderId, long? orderTradeId, string orderTradeNo, long mid, int Pay_ExpireMintues = 15, int OrderAutoAcceptDay = 15)
        {
            //此处不管有几条订单信息，都只会对应一条订单交易信息
            ResponseModel<List<OrderSModel>> response = new ResponseModel<List<OrderSModel>>();
            List<OrderSModel> orderSMList = new List<OrderSModel>();
            OrderJoinBModel orderBModel = OrderBusiness.GetInstance.GetOrderDetail(uid, orderId, orderTradeId, orderTradeNo);

            if (orderBModel == null || orderBModel.OrderList == null || orderBModel.OrderList.Count() == 0)
            {
                response.Code = CodeEnum.Error;
                response.Message = "订单不存在";
                return response;
            }
            List<Order> orderList = orderBModel.OrderList;
            bool isCustom = orderList.Exists(x => x.OrderType == OrderType.Custom || x.OrderType == OrderType.CustomCreation);
            #region 获取订单及商品相关信息
            //获取所有订单Id
            var orderIdList = orderList.Select(x => x.ID).ToList();
            //获取所有订单对应的商户Id
            var shopIdList = orderList.Select(x => x.ShopID).ToList();
            //获取订单对应的
            var shopList = ShopBusiness.GetInstance.GetListByIds(shopIdList, mid);
            //获取对应的所有订单详情
            var orderDetailList = orderBModel.OrderDetailList;
            //获取订单对应的所有商品Id
            var productIdList = orderDetailList.Select(x => x.ProductID).ToList();
            //获取商品对应的所有图片
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIdList, ShoppingMall.Enum.PhotoType.ProductPhoto);

            orderSMList = orderList.Select(x => BusinessModelHelper.ConvertToOrderSModel(x)).ToList();

            //查询其对应的所有退单申请
            var returnOrderList = ReturnOrderBusiness.GetInstance.GetListByOrderIds(orderIdList);

            //获取所有订单的自提信息
            var pickUpList = OrderDetailPickUpBusiness.GetInstance.GetList(orderDetailList.Select(o => o.ID).Distinct());
            var deliveryCouponList = CouponBusiness.GetInstance.GetListByOrderIds(orderSMList.Select(o => o.ID));

            #endregion

            #region 获取当前商场的基础配置
            ShoppingMall.Entity.MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            if (mallConfig == null)
            {
                //若没有的话，则默认给个商场配置，且此方法中用到的IsSPRefund为false
                mallConfig = new ShoppingMall.Entity.MallConfig();
            }
            #endregion

            #region 获取拼团相关数据
            var orderNos_group = orderSMList.Where(x => x.OrderType == OrderType.Group).Select(x => x.OrderNo).ToList();
            var gJoinList = new List<GroupJoin>();
            var gOrderSModelList = new List<GroupOrderSModel>();
            if (orderNos_group.Count > 0)
            {
                gJoinList = GroupBusiness.GetInstance.GetGJoinByOrderNos(orderNos_group);
                gOrderSModelList = GroupBusiness.GetInstance.GetGroupOrderSModelBatch(orderNos_group, true, true, 5);

            }

            #endregion

            #region 获取电子券商品的券订单明细信息

            //获取所有电子券订单的券订单明细信息
            var couponOrderDetailList = OrderCouponBusiness.GetInstance.GetDataByOrderIds(orderIdList);

            #endregion

            #region 获取发票
            var orderTradeIds = orderSMList.Select(x => x.OrderTradeID).Distinct().ToList();
            var invoices = OrderBusiness.GetInstance.GetInvoices(orderTradeIds, orderIdList);
            #endregion

            Dictionary<long, string> dict = new Dictionary<long, string>();
            if (isCustom && orderId.HasValue)
            {
                dict = CustomOrderInfoService.GetInstance.GetOrderDetailPhoto(orderId.Value);
            }
            var takeOutOrderTradeIds = orderSMList.Where(x => x.OrderType == OrderType.TakeOut).Select(x => x.OrderTradeID).Distinct().ToList();
            var orderPrePickUpList = orderPrePickUpRecordRepo.GetList(x => takeOutOrderTradeIds.Contains(x.OrderTradeID));
            var orderExpandList = OrderBusiness.GetInstance.GetOrderExpandList(orderIdList);
            var logisticsOrderIds = orderList.Where(x => x.DeliverType == DeliverType.Logistics).Select(x => x.ID).ToList();
            var expressList = ExpressBusiness.GetInstance.GetListByOrderID(logisticsOrderIds);
            foreach (OrderSModel order in orderSMList)
            {
                List<OrderDetail> dList = orderDetailList.Where(x => x.OrderID == order.ID).ToList();

                #region 拼团信息
                if (order.OrderType == OrderType.Group)
                {
                    var _currentgJoin = gJoinList.FirstOrDefault(x => x.OrderNo == order.OrderNo);

                    if (_currentgJoin != null && gOrderSModelList != null)
                    {
                        var gOrderDetail = gOrderSModelList.FirstOrDefault(x => x.GroupOrderNo == _currentgJoin.GroupOrderNo);
                        gOrderDetail.CurrentJoinType = _currentgJoin.JoinType;
                        order.GroupOrderDetail = gOrderDetail;

                        #region 获取邀请金额和积分信息

                        var orderDetail = dList.FirstOrDefault();

                        var inviteInfo = GroupBusiness.GetInstance.GetInvitePrice(gOrderDetail.GAID, gOrderDetail.GLadderID, orderDetail.PropertyValueIds);

                        order.InvitePrice = inviteInfo.Price;
                        order.InvitePoint = inviteInfo.Points;
                        order.InviteMarketPrice = orderDetail.MarketPrice;
                        #endregion
                    }

                }
                #endregion

                #region 电子券信息
                var couponOrderDetails = couponOrderDetailList.Where(x => x.OrderID == order.ID).ToList();
                if (couponOrderDetails.Any())
                {
                    order.IsCouponOrder = true;//标记为电子券商品
                }

                #endregion

                //发货方式
                order.DeliverTypeName = DataDict.DeliverTypeDict[order.DeliverType];

                //重新计算总价
                order.TotalPrice = order.TotalPrice + order.PostFee;

                //配送方式
                if (order.DeliverType == DeliverType.Logistics)
                {
                    order.TransportFormTypeName = DataDict.TransportFormDict[order.TransportFormType];
                }
                //订单状态
                if (order.DeliverType == DeliverType.StorePickup && order.OrderStatus == OrderStatus.Send)
                {
                    order.OrderStatusName = "卖家已备货";
                }
                else
                {
                    order.OrderStatusName = DataDict.OrderStatusFrontDict.GetValue(order.OrderStatus);
                }

                //拼团订单状态
                if (order.OrderType == OrderType.Group && order.GroupOrderDetail != null)
                {
                    order.OrderStatusName = GetGroupOrderStatus(order.OrderStatus, order.GroupOrderDetail.GroupOrderStatus, order.OrderStatusName);
                }
                //京东国际订单状态
                order.OrderStatusName = GetJDHKOrderStatusName(order.IsAllRefund, order.ProductSource3TP, order.ThirdPartyOrderStatus, order.OrderStatusName);

                //订单状态为已完成且未评价时，状态为待评价
                if (order.OrderStatus == OrderStatus.Accomplished && !order.IsComment)
                {
                    order.OrderStatusName = "待评价";
                }


                #region 支付剩余时间，确认收货剩余时间

                order.ServerTime = DateTime.Now;
                if (order.OrderStatus == OrderStatus.Unpay)
                {
                    order.PayRemainTime = order.CreateTime.AddMinutes(Pay_ExpireMintues);
                    //抖音小程序 订单待支付时间未5分钟
                    if (order.DataSource == DataSource.TiktokApplet)
                    {
                        order.PayRemainTime = order.CreateTime.AddMinutes(5);
                    }
                }
                if (order.OrderStatus == OrderStatus.Send && order.ShipTime.HasValue)
                {
                    order.ReceiptRemainTime = order.ShipTime.Value.AddDays(OrderAutoAcceptDay);
                }

                #endregion

                #region 自提的订单是否可以提货

                order.CanPickUp = false;
                //代码下面有判断
                //if (order.OrderStatus == OrderStatus.Accepted && order.TransportFormType == 0)
                //{
                //    order.CanPickUp = true;
                //}

                //商场配置，看该商场的自提订单在提货后是否还支持退款
                order.IsAllowOfflineReturn = mallConfig.IsAllowOfflineReturn;
                if (!order.IsAllowOfflineReturn.HasValue)
                {
                    order.IsAllowOfflineReturn = false;
                }

                #endregion

                #region 判断该订单当前的退款状态

                GetOrderStatusName(order, returnOrderList);

                #endregion

                #region 支付方式的处理

                //支付方式
                //order.PayTypeName = DataDict.PayTypeDict[order.PayType];
                order.PayTypeName = OrderHelper.GetPayDesc(order.OrderPayStatus, order.PayType, order.MemberPay);
                //支付平台编号
                order.PaymentTradeNo = orderBModel.OrderTrade.PaymentTradeNo;//TransactionId
                //支付单ID
                order.PayOrderID = orderBModel.OrderTrade.PayOrderID;

                #endregion

                #region 发票
                if (order.InvoiceTitleType > 0)
                {
                    order.InvoiceTitleTypeName = DataDict.InvoiceTitleTypeDict[order.InvoiceTitleType];
                }
                if (!string.IsNullOrWhiteSpace(order.InvoiceContent))
                {
                    order.InvoiceContent = DataDict.InvoiceContentDict[Convert.ToInt32(order.InvoiceContent)];
                }
                #endregion

                #region 订单明细(即商品)的数据处理

                order.OrderDetailSModelList = dList.Select(x => ModelConverter.ConvertObject<OrderDetail, OrderDetailSModel>(x)).ToList();

                //计算打折之前的总价
                order.TotalPrice4 = order.OrderDetailSModelList.Where(o => o.OrlSalePrice.HasValue).Sum(x => x.OrlSalePrice.Value * x.Quantity);
                var orderOnlineDeliveryList = orderOnlineDeliveryRepo.GetByOrderIds(orderIdList);
                int productNum = 0;
                if (order.OrderDetailSModelList != null)
                {
                    //订单 单售卖折扣率
                    order.DiscountRate = dList.First().DiscountRate;



                    foreach (OrderDetailSModel orderDetailS in order.OrderDetailSModelList)
                    {
                        #region 退款状态
                        var returnOrderS = new ReturnOrder();
                        if (orderDetailS.Quantity != orderDetailS.BackQuantity)//未全部退款
                        {
                            if (order.OrderStatus == OrderStatus.Payed || order.OrderStatus == OrderStatus.Accepted || order.OrderStatus == OrderStatus.Send)
                            {
                                // 未受理前,仅判断未受理前的退款单的状态
                                returnOrderS = returnOrderList.Where(x => x.OrderDetailID == orderDetailS.ID && x.ReturnOrderType == ReturnOrderType.ReturnAmount).OrderByDescending(x => x.ID).FirstOrDefault();
                            }
                            else
                            {
                                //确认收货后，需过滤掉未受理前的退款单状态，仅参考确认收货后的退款单
                                returnOrderS = returnOrderList.Where(x => x.OrderDetailID == orderDetailS.ID && x.ReturnOrderType == ReturnOrderType.ReturnProduct).OrderByDescending(x => x.ID).FirstOrDefault();
                            }

                        }
                        else
                        {//已经全部退款
                            returnOrderS = returnOrderList.Where(x => x.OrderDetailID == orderDetailS.ID).OrderByDescending(x => x.ID).FirstOrDefault();
                        }

                        if (returnOrderS != null && returnOrderS.ID > 0)
                        {
                            orderDetailS.ReturnOrderID = returnOrderS.ID;
                            //如果是退款失败的情况，前端还是展示打款中
                            orderDetailS.ReturnOrderStatus = returnOrderS.ReturnOrderStatus == ReturnOrderStatus.ReturnFail ? ReturnOrderStatus.WaitReturn : returnOrderS.ReturnOrderStatus;
                            orderDetailS.ReturnOrderStatusName = DataDict.ReturnOrderStatusFrontDict.GetValue(orderDetailS.ReturnOrderStatus.Value);
                        }
                        if (orderDetailS.ReturnOrderStatus == null)
                        {
                            orderDetailS.ReturnOrderStatus = 0;
                        }
                        #endregion

                        //抖音专属
                        GetTiktokRefundStatus(order, returnOrderS, orderDetailS);

                        //订单的产品图片
                        ShoppingMall.Entity.Photo photo = photoList.Where(x => x.RID == orderDetailS.ProductID).FirstOrDefault();
                        if (photo != null)
                        {
                            orderDetailS.ProductPhoto = ImageUtility.GetPhotoUrl(photo.Url);
                        }
                        if (dict.ContainsKey(orderDetailS.ID))
                        {
                            orderDetailS.ProductPhoto = ImageUtility.GetPhotoUrl(dict[orderDetailS.ID]);
                        }
                        //订单的总商品数
                        productNum += orderDetailS.Quantity;
                        if (!orderDetailS.OrlSalePrice.HasValue)
                        {
                            orderDetailS.OrlSalePrice = orderDetailS.SalePrice;
                            orderDetailS.OrlSalePoint = orderDetailS.Points;
                        }


                        #region 判断该订单明细知否支持申请退款或申请售后
                        //订单状态为已支付或成功交易订单
                        if (order.OrderStatus == OrderStatus.Payed || order.OrderStatus == OrderStatus.Accomplished || (order.DeliverType == DeliverType.StorePickup && order.OrderStatus == OrderStatus.Accepted))
                        {
                            //订单明细没有退款记录(0),退款驳回(2)，退款失败(5),取消退款(8)
                            if (orderDetailS.ReturnOrderStatus == 0 || orderDetailS.ReturnOrderStatus == ReturnOrderStatus.Reject || orderDetailS.ReturnOrderStatus == ReturnOrderStatus.ReturnFail
                                || orderDetailS.ReturnOrderStatus == ReturnOrderStatus.Canceled)
                            {
                                //如果该商场配置了自提的商品在提货后不允许申请退款，则自提的已成功交易订单不显示申请退款按钮（但是自提的已支付订单还是正常显示申请退款按钮）
                                //除了满足基本的订单状态和退款申请状态外，还要满足商场配置的自提商品在提货后是否允许申请退款的条件
                                if (order.DeliverType == DeliverType.Coupon || order.DeliverType == DeliverType.Logistics || (order.DeliverType == DeliverType.StorePickup && (order.IsAllowOfflineReturn.Value || (order.IsAllowOfflineReturn.Value == false && order.OrderStatus == OrderStatus.Payed))))
                                {
                                    orderDetailS.IsAllowReturn = true;
                                    var pickupInfo = pickUpList.FirstOrDefault(o => o.OrderID == orderDetailS.OrderID && o.OrderDetailID == orderDetailS.ID);
                                    if (order.OrderStatus != OrderStatus.Accomplished && pickupInfo != null && pickupInfo.PickUpStatus == PickUpStatusEnum.Used)
                                    {
                                        orderDetailS.IsAllowReturn = false;
                                    }

                                    #region 拼团订单，当且仅当拼团成功时才允许退款
                                    if (order.GroupOrderDetail != null && order.GroupOrderDetail.GroupOrderStatus != GroupOrderStatus.Success)
                                    {
                                        orderDetailS.IsAllowReturn = false;
                                    }

                                    #endregion

                                    #region 海库订单，当订单创建超过2小时，则不能再申请退款
                                    if (order.ProductSource3TP == ProductSource3TP.JDInternational)
                                    {
                                        Result jdhkCanRefundResult = JDHKBusiness.GetInstance.CanRefund(order.PayTime, order.ThirdPartyOrderStatus);
                                        if (jdhkCanRefundResult.Code != CodeEnum.Success)
                                        {
                                            orderDetailS.IsAllowReturn = false;
                                        }
                                    }
                                    #endregion
                                }
                            }
                            else
                            {
                                orderDetailS.IsReturned = true;
                            }


                        }
                        #endregion  

                        //显示自提信息  
                        //并且处于已受理状态或者自提自动完成交易的订单,并且判断没有提货的情况下 可以提货
                        if (order.DeliverType == DeliverType.StorePickup && (order.OrderStatus == OrderStatus.Payed || order.OrderStatus == OrderStatus.Accepted || order.OrderStatus == OrderStatus.Accomplished))
                        {
                            orderDetailS.PickUp = GetPickUp(pickUpList ?? new List<OrderDetailPickUp>(), deliveryCouponList, orderDetailS.OrderID, orderDetailS.ID);
                        }

                        #region 电子券订单
                        if (order.IsCouponOrder)
                        {
                            if (orderDetailList.All(x => x.ProductPlatform != ProductPlatformEnum.TiktokCode))
                            {
                                var _couponOrderDetails = couponOrderDetails.Where(x => x.OrderDetailID == orderDetailS.ID).ToList();

                                orderDetailS.BusinessIDList = _couponOrderDetails.Select(x => x.BusinessID).ToList();//券码信息
                            }
                            else
                            {
                                orderDetailS.BusinessIDList = new List<string>();
                            }
                            //if (_couponOrderDetails != null && _couponOrderDetails.Count > 0)
                            //{
                            //    //var anyRefund = _couponOrderDetails.All(x => x.AnyRefund);//是否都是可申请退款的
                            //    //orderDetailS.IsAllowReturn = orderDetailS.IsAllowReturn && anyRefund;//只有开启了任意退，才能用户申请退款
                            //    //orderDetailS.BusinessIDList = _couponOrderDetails.Select(x => x.BusinessID).ToList();
                            //}

                            //获取兑换点信息
                            orderDetailS.PickUp = GetCouponPickUp(pickUpList ?? new List<OrderDetailPickUp>(), orderDetailS.ID);
                        }

                        #endregion

                        OrderDetail orderDetail = dList.FirstOrDefault(x => x.ID == orderDetailS.ID) ?? new OrderDetail();
                        if (order.ProductSource3TP == ProductSource3TP.AllinPay || order.ProductSource3TP == ProductSource3TP.Fulu || order.ProductSource3TP == ProductSource3TP.ChengQuan)
                        {
                            orderDetailS.IsAllowReturn = false;
                            orderDetailS.IsReturned = orderDetail.IsRefund;
                        }
                        //物流订单受理状态支持展示申请退款状态，由申请退款接口拦截
                        if (order.DeliverType == DeliverType.Logistics && order.OrderStatus == OrderStatus.Accepted)
                        {
                            if (!orderDetailS.IsAllowReturn
                            && (orderDetailS.ReturnOrderStatus == 0 || orderDetailS.ReturnOrderStatus == ReturnOrderStatus.Canceled))
                            {
                                orderDetailS.IsAllowReturn = true;
                            }

                            if (orderDetailS.ReturnOrderStatus != 0 && orderDetailS.ReturnOrderStatus != ReturnOrderStatus.Reject
                            && orderDetailS.ReturnOrderStatus != ReturnOrderStatus.ReturnFail && orderDetailS.ReturnOrderStatus != ReturnOrderStatus.Canceled)
                            {
                                orderDetailS.IsReturned = true;
                            }
                        }
                    }


                    bool isXKCOrder = (orderList.FirstOrDefault(x => x.ID == order.ID)?.ProductSource3TP ?? ProductSource3TP.None) == ProductSource3TP.XKCUN;

                    if (isXKCOrder && (order.OrderStatus == OrderStatus.Accomplished || order.OrderStatus == OrderStatus.Send) && !order.IsAllRefund && !order.IsRefunding)
                    {
                        order.ShowCouponCode = true;
                    }

                    if (isXKCOrder || order.ProductSource3TP == ProductSource3TP.AllinPay || order.ProductSource3TP == ProductSource3TP.ChengQuan || order.ProductSource3TP == ProductSource3TP.JDJingXuan)
                    {
                        order.HideShoppingCart = true;
                    }
                }

                #endregion

                #region 判断是否显示自提码

                if (order.IsAllRefund || order.IsRefunding) //退款完成或者正在退款中的订单不显示自提码
                {
                    order.CanPickUp = false;
                }
                else if (order.GroupOrderDetail != null && order.GroupOrderDetail.GroupOrderStatus == GroupOrderStatus.OnGrouping)
                {
                    order.CanPickUp = false;//拼单中的订单，不支持提货
                }
                else if (order.OrderStatus == OrderStatus.Payed && !orderList.FirstOrDefault(o => o.ID == order.ID).IsOpenStockUp && order.DeliverType == DeliverType.StorePickup)
                {
                    order.CanPickUp = true;
                }
                else if ((order.OrderStatus == OrderStatus.Accepted || order.OrderStatus == OrderStatus.Accomplished) && order.DeliverType == DeliverType.StorePickup)
                {
                    var pickupList = order.OrderDetailSModelList.Where(o => o.PickUp != null).Select(o => o.PickUp).ToList();
                    order.CanPickUp = pickupList == null || pickUpList.Count == 0 ||
                        (pickupList != null && pickupList.Where(o => o.TimeShowType == 2 || o.PickUpStatus == PickUpStatusEnum.ExpirePartComplete || o.PickUpStatus == PickUpStatusEnum.ExpireComplete).Count() > 0
                        && pickupList.Where(o => o.PickUpStatus == PickUpStatusEnum.UnUse || o.PickUpStatus == PickUpStatusEnum.ExpireCompleting || o.PickUpStatus == PickUpStatusEnum.PartUsed || o.PickUpStatus == PickUpStatusEnum.ExpireComplete || o.PickUpStatus == PickUpStatusEnum.ExpirePartComplete).Count() > 0);

                    if (!order.CanPickUp && order.TransportFormType == TransportFormType.DineIn)
                    {
                        order.CanPickUp = true;
                    }
                }
                #endregion

                #region 商户信息
                Shop shop = shopList.Where(x => x.ID == order.ShopID).FirstOrDefault();
                if (shop != null)
                {
                    order.ShopName = shop.Name;
                    order.ShopPhone = shop.Telphone;
                    if (shop.ShopFloorList != null && shop.ShopFloorList.Count > 0)
                    {
                        order.FloorName = shop.ShopFloorList[0].FloorName;
                        order.DoorNo = shop.ShopFloorList[0].DoorNo;
                        order.FloorID = shop.ShopFloorList[0].FloorID;
                    }
                }
                #endregion

                //产品总数
                order.ProductSum = productNum;

                //订单优惠信息
                GetOrderPromotion(order);

                //手机号加*
                order.ReceiverPhone = PIIHelper.MobileCoverup(order.ReceiverPhone);

                //发票信息
                GetInvoiceInfo(mallConfig, invoices, order, dList);

                // 打包费
                var orlOrder = orderList.FirstOrDefault(x => x.ID == order.ID);
                order.ShowParkingFee = orlOrder.OrderType == OrderType.TakeOut;
                order.ParkingFee = orlOrder.ParkingFee;
                var orderDetailsExpand = orderDetailExpandRep.GetList(x => x.OrderID == order.ID).FirstOrDefault();
                order.RechargeMobile = orderDetailsExpand?.RechargeMobile ?? "";

                order.RechargeAmount = dList.Sum(x => x?.Quantity * x?.MarketPrice) ?? 0;
                if ((order.ProductSource3TP == ProductSource3TP.ChengQuan && (dList?.Exists(x => x.ProductPlatform == ProductPlatformEnum.ChengQuan_Direct) ?? false))
                    || order.ProductSource3TP == ProductSource3TP.JDJingXuan)
                {
                    order.RechargeAmount = 0;
                }

                //获取抖音订单相关
                GetTiktokOrder(order, orderList, dList, orderBModel.OrderTrade);

                //物流信息
                var express = expressList.FirstOrDefault(x => x.OrderID == order.ID)??new Express();
                order.LastFollow = express?.LastFollow ?? "";
                order.LastFollowTime = express.LastFollowTime == default(DateTime) ? order?.ShipTime ?? DateTime.Now : DateTime.Now;
                order.LastFollowNode = express?.CurrentStatus.GetDescription() ?? "已发货";

                //餐饮订单 配送方式处理
                order.DeliverTypeName = TakeOutOrderDeliverTypeName(order.ID, order.OrderTradeID, order.OrderType, pickUpList, orderPrePickUpList, order.DeliverTypeName);
                var orderExpand = orderExpandList.FirstOrDefault(x => x.OrderID == order.ID);
                if (orderExpand == null || orderExpand.Recharge == null) { continue; }
                if (orderExpand.Recharge != null && orderExpand.Recharge.Cards != null && orderExpand.Recharge.Cards.Count > 0)
                {
                    order.ShowCardKey = true;
                }
                if (orderExpand.Recharge != null && orderExpand.Recharge.RechargeList != null)
                {
                    order.RechargeList = ModelConverter.ConvertObject<List<ProductRechargeItem>, List<RechargeItem>>(orderExpand.Recharge.RechargeList.Where(x => x.Code != "chargepwd" && x.Code != "chargepassword").ToList());
                }
            }
            response.Data = orderSMList;
            return response;
        }

        /// <summary>
        /// 发票信息
        /// </summary>
        /// <param name="mallConfig"></param>
        /// <param name="invoices"></param>
        /// <param name="order"></param>
        private static void GetInvoiceInfo(MallConfig mallConfig, List<OrderTradeInvoice> invoices, OrderSModel order, List<OrderDetail> dList)
        {
            order.Invoice = new InvoiceDto();
            var invoice = invoices.OrderByDescending(x => x.ID).FirstOrDefault(x => (x.OrderTradeID == order.OrderTradeID && x.OrderID == 0) || x.OrderID == order.ID);
            if (invoice == null)
            {
                order.Invoice.HaveInvoice = false;
            }
            else
            {
                order.Invoice.HaveInvoice = true;
                order.Invoice.InvoiceContent = invoice.InvoiceContent.ToString();
                order.Invoice.InvoiceType = invoice.InvoiceType;
                order.Invoice.TitleType = invoice.TitleType;
                order.Invoice.TaxNO = invoice.TaxNO;
                order.Invoice.Title = invoice.Title;
                order.Invoice.Email = invoice.Email;
                order.Invoice.UserName = invoice.Receiver ?? "";
                order.Invoice.Mobile = invoice.ReceiverTel ?? "";
                order.Invoice.Address = invoice.Province + invoice.City + invoice.District + invoice.Town + invoice.Address;
                order.Invoice.BackAccount = invoice.BackAccount;
                order.Invoice.CompanyAddress = invoice.CompanyAddress;
                order.Invoice.CompanyBank = invoice.CompanyBank;
                order.Invoice.CompanyMobile = invoice.CompanyMobile;
            }

            //判断是否隐藏评论 如果设置隐藏 则IsComment为true 已评论
            if (mallConfig.IsHideCommont) { order.IsComment = true; }

            var orederExpand = OrderBusiness.GetInstance.GetOrderExpand(order.ID) ?? new OrderExpand();
            if (orederExpand.IsSupportInvoice.HasValue)//有值走新的逻辑
            {
                if (order.TotalPrice2 != 0 && order.OrderStatus != OrderStatus.Unpay && order.OrderStatus != OrderStatus.AuditClose && order.OrderStatus != OrderStatus.SystemClose && !order.IsRefunding && !order.IsAllRefund)
                {
                    order.SupportInvoice = orederExpand?.ShopSupportInvoice ?? false;//仅判断商户层的配置
                    order.SupportVATInvoice = orederExpand?.ShopSupportVATInvoice ?? false;
                    order.VATInvoiceTips = DataDict.VATInvoiceTips;
                    if (order.TransportFormType == TransportFormType.Coupon)
                    {
                        order.SupportInvoice = orederExpand?.ShopSupportCouponInvoice ?? false;
                    }
                    var invoiceStatus = orederExpand?.InvoiceStatus ?? 0;
                    order.InvoiceStatus = invoiceStatus == InvoiceStatusEnum.Fail ? 1 : (int)invoiceStatus;
                    if (order.InvoiceStatus != 0 && !order.SupportInvoice) { order.SupportInvoice = true; }
                    order.InvoiceOrderNo = orederExpand?.InvoiceNo ?? "";
                    order.InvoiceMallId = order.ShopID == RepositoryConfig.VirtulShopID ? long.Parse(InvoiceMall) : order.MallID;

                    //集团公共库导入其他项目商品时
                    var sourceMallId = dList.FirstOrDefault(x => x.SourceMallID > 0)?.SourceMallID ?? 0;
                    if (sourceMallId > 0)
                    {
                        order.InvoiceMallId = sourceMallId;
                    }
                    //已开票
                    if (order.Invoice.HaveInvoice && order.SupportInvoice)
                    {
                        var productIds = dList.Select(x => x.ProductID).Distinct().ToList();
                        var productExpands = ProductBusiness.GetInstance.ExistOpenTax(productIds);
                        if (!OrderInvoiceDetailBusiness.GetInstance.OrderHadInvoiceProduct(order.ID))
                        {
                            order.SupportInvoice = false;
                        }
                    }
                    if (order.SupportInvoice && orederExpand.IsSupportInvoice.HasValue && !orederExpand.IsSupportInvoice.Value && order.Invoice.HaveInvoice)
                    {
                        order.SupportInvoice = false;
                    }

                    if (order.SupportInvoice && order.Invoice.HaveInvoice && order.Invoice.InvoiceType == InvoiceIssuedType.VATInvoice && orederExpand.IsSupportVAT.HasValue && !orederExpand.IsSupportVAT.Value)
                    {
                        order.SupportInvoice = false;
                    }
                }
            }
            else
            {
                var mallId = order.ShopID == RepositoryConfig.VirtulShopID ? 0 : order.MallID;
                var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mallId, order.ShopID);
                if (order.TotalPrice2 != 0 && order.OrderStatus != OrderStatus.Unpay && order.OrderStatus != OrderStatus.AuditClose && order.OrderStatus != OrderStatus.SystemClose && !order.IsRefunding && !order.IsAllRefund)
                {
                    order.SupportInvoice = shopBaseConfig?.SupportInvoice ?? false;//仅判断商户层的配置
                    order.SupportVATInvoice = shopBaseConfig?.SupportVATInvoice ?? false;
                    order.VATInvoiceTips = DataDict.VATInvoiceTips;
                    if (order.TransportFormType == TransportFormType.Coupon)
                    {
                        order.SupportInvoice = shopBaseConfig?.SupportCouponInvoice ?? false;
                    }
                    var invoiceStatus = orederExpand?.InvoiceStatus ?? 0;
                    order.InvoiceStatus = invoiceStatus == InvoiceStatusEnum.Fail ? 1 : (int)invoiceStatus;
                    if (order.InvoiceStatus != 0 && !order.SupportInvoice) { order.SupportInvoice = true; }
                    order.InvoiceOrderNo = orederExpand?.InvoiceNo ?? "";
                    order.InvoiceMallId = order.ShopID == RepositoryConfig.VirtulShopID ? long.Parse(InvoiceMall) : order.MallID;

                    //已开票
                    if (order.Invoice.HaveInvoice && order.SupportInvoice)
                    {
                        var productIds = dList.Select(x => x.ProductID).Distinct().ToList();
                        var productExpands = ProductBusiness.GetInstance.ExistOpenTax(productIds);
                        if (productExpands.Count == 0)
                        {
                            order.SupportInvoice = false;
                        }
                    }
                }

            }

            // 卓悦汇小程序钱包支付 不支持开票
            if (order.PayType == PayType.Injoyminwallet || order.PayType == PayType.XinHeValueCard || order.ProductSource3TP == ProductSource3TP.XKCUN)
            {
                order.Invoice.HaveInvoice = false;
                order.SupportInvoice = false;
                order.SupportVATInvoice = false;
            }
        }

        /// <summary>
        /// 抖音退款状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnOrderS"></param>
        /// <param name="orderDetailS"></param>
        private void GetTiktokRefundStatus(OrderSModel order, ReturnOrder returnOrderS, OrderDetailSModel orderDetailS)
        {
            if (order.DataSource != DataSource.TiktokApplet || order.OrderStatus == OrderStatus.Unpay || order.OrderStatus == OrderStatus.AuditClose || order.OrderStatus == OrderStatus.SystemClose) { return; }
            if (returnOrderS == null || returnOrderS.ID == 0)
            {
                //判断是否核销完成
                var count = couponOrderDetailRepo.Count(x => x.OrderID == order.ID && x.CODetailStatus == CODetailStatus.Sent);
                orderDetailS.TiktokRefundStatus = count > 0 ? 1 : 0;
                return;
            }

            if (returnOrderS.ReturnOrderStatus == ReturnOrderStatus.Request || returnOrderS.ReturnOrderStatus == ReturnOrderStatus.Approved || returnOrderS.ReturnOrderStatus == ReturnOrderStatus.WaitReturn)
            {
                orderDetailS.TiktokRefundStatus = 2;
            }
            else if (returnOrderS.ReturnOrderStatus == ReturnOrderStatus.Returned)
            {
                orderDetailS.TiktokRefundStatus = 3;
            }
            else if (returnOrderS.ReturnOrderStatus == ReturnOrderStatus.ReturnFail)
            {
                orderDetailS.TiktokRefundStatus = 4;
            }
            orderDetailS.TiktokRefundId = TiktokAppletRefundRepo.Get(x => x.RefundOrderID == returnOrderS.ID, sortExp: x => x.ID, sortType: SortType.Descending)?.PayRefundOrderID ?? "";
        }

        /// <summary>
        /// 抖音小程序订单 继续支付处理
        /// </summary>
        /// <param name="order"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void GetTiktokOrder(OrderSModel order, List<Order> orderList, List<OrderDetail> dList, OrderTrade orderTrade)
        {
            if (order.DataSource != DataSource.TiktokApplet) { return; }
            var tiktokOrder = tiktokAppletOrderRepo.Get(x => x.OrderID == order.ID, sortExp: x => x.ID, sortType: SortType.Descending);
            if (tiktokOrder == null)
            {
                return;
            }
            order.TiktokOrderID = tiktokOrder.TiktokOrderID;
            //var dict = new Dictionary<string, Order>();
            //dict.Add(order.OrderNo, orderList.FirstOrDefault(x => x.ID == order.ID));
            //order.TiktokOrderParam = OrderBusiness.GetInstance.SetTiktokOrderParam(orderTrade, dict, dList);
        }

        /// <summary>
        /// 获取商品的自提信息
        /// </summary>
        /// <param name="list"></param>
        /// <param name="storePickUpConfigs"></param>
        /// <param name="orderDetailID"></param>
        /// <returns></returns>
        private PickUpInfo GetPickUp(List<OrderDetailPickUp> list, List<DeliveryCoupon> deliveryCoupons, long orderID, long orderDetailID)
        {
            var result = new PickUpInfo();
            var deliveryCoupon = deliveryCoupons.FirstOrDefault(o => o.OrderID == orderID);
            if (deliveryCoupon == null)
            {
                return null;
            }
            result.PickUpStatus = deliveryCoupon.UseStatus == DeliveryCouponUseStatus.Used ? PickUpStatusEnum.Used :
                 deliveryCoupon.UseStatus == DeliveryCouponUseStatus.UnUse ? PickUpStatusEnum.UnUse :
                 deliveryCoupon.UseStatus == DeliveryCouponUseStatus.NotUse ? PickUpStatusEnum.NoUse :
                 PickUpStatusEnum.ExpireRefound;

            if (list == null || list.Count == 0)
            {
                return result;
            }
            var info = list.FirstOrDefault(o => o.OrderDetailID == orderDetailID);
            if (info == null)
            {
                return result;
            }
            result.PickUpStatus = info.PickUpStatus;
            result.PickUpQuantity = info.PickUpQuantity;

            //自提状态时已核销或不可用的状态时不显示自提信息
            if (info.PickUpStatus == PickUpStatusEnum.NoUse || info.PickUpStatus == PickUpStatusEnum.Used || info.PickUpStatus == PickUpStatusEnum.ExpirePartRefound)
            {
                return result;
            }
            var pickUpConfig = storePickUpConfigRep.Get(x => x.ID == info.StorePickUpConfigID) ?? new Entity.Store.StorePickUpConfig();
            //if (pickUpConfig == null)
            //{
            //    result.Address = "";
            //    return result;
            //}

            result.Latitude = pickUpConfig.Latitude;
            result.Longitude = pickUpConfig.Longitude;
            //if (!info.PickUpExpire.HasValue)
            //{
            //    //堂食 不展示倒计时
            //    if (info.TimeType == PickUpTimeType.DineIn)
            //    {
            //        result.TransportForm = TransportFormType.DineIn;
            //        result.ShowPrePickUp = true;
            //        result.Address = $"{info.ProvinceName}{info.CityName}{info.DistrictName}{info.Address}";
            //        result.PrePickUpTime = $"{info.PrePickUpDate.Value.ToString("MM月dd日")}({TimeHelper.GetWeek(info.PrePickUpDate.Value)}) ";
            //        result.PrePickUpTime += $"{TimeHelper.GetTimeSpan2Str(info.PrePickUpStart.Value)}-{TimeHelper.GetTimeSpan2Str(info.PrePickUpEnd.Value)}";
            //    }

            //    return result;
            //}
            //DateTime dailyDate = info.PickUpExpire.Value;

            //if (dailyDate <= DateTime.Now)
            //{
            //    if (info.OverDueType == PickUpOverDueType.Complete)
            //        result.PickUpStatus = PickUpStatusEnum.ExpireComplete;
            //    else
            //        result.PickUpStatus = PickUpStatusEnum.ExpireRefound;

            //    return result;
            //}
            //result.TimeShowType = 2;
            //if (DateTime.Now < info.PickUpStartDate)
            //{
            //    result.TimeShowType = 1;
            //}
            //if (dailyDate < DateTime.Now)
            //{
            //    result.TimeShowType = 3;
            //}
            result.Address = $"{info.ProvinceName}{info.CityName}{info.DistrictName}{info.Address}";
            //result.ExpirTime = dailyDate.ToString("yyyy-MM-dd HH:mm:ss");
            //result.PickUpStatDate = info.PickUpStartDate.ToString("yyyy-MM-dd HH:mm:ss");
            result.TransportForm = 0;
            if (info.TimeType == PickUpTimeType.DineIn)
            {
                result.TransportForm = TransportFormType.DineIn;
            }
            else if (info.TimeType == PickUpTimeType.PreBookDay || info.TimeType == PickUpTimeType.PreBookHour)
            {
                result.TransportForm = TransportFormType.JustInTime;
            }
            if (result.TimeShowType != 3 && (info.TimeType == PickUpTimeType.PreBookDay || info.TimeType == PickUpTimeType.PreBookHour
                || info.TimeType == PickUpTimeType.PreBookDayToShop || info.TimeType == PickUpTimeType.PreBookHourToShop)
                || info.TimeType == PickUpTimeType.DineIn)
            {
                result.ShowPrePickUp = true;
                //result.PrePickUpTime = $"{info.PrePickUpDate.Value.ToString("MM月dd日")}({TimeHelper.GetWeek(info.PrePickUpDate.Value)}) ";
                //result.PrePickUpTime += $"{TimeHelper.GetTimeSpan2Str(info.PrePickUpStart.Value)}-{TimeHelper.GetTimeSpan2Str(info.PrePickUpEnd.Value)}";
            }
            return result;
        }

        /// <summary>
        /// 获取电子商品兑换点信息
        /// </summary>
        /// <returns></returns>
        private PickUpInfo GetCouponPickUp(List<OrderDetailPickUp> list, long orderDetailID)
        {
            var result = new PickUpInfo();

            if (list == null || list.Count == 0)
            {
                return result;
            }
            var info = list.FirstOrDefault(o => o.OrderDetailID == orderDetailID);
            if (info == null)
            {
                return result;
            }

            //var pickUpConfig = storePickUpConfigs.FirstOrDefault(o => o.ID == info.StorePickUpConfigID);
            //if (pickUpConfig == null)
            //{
            //    result.Address = "";
            //    return result;
            //}

            result.Address = $"{info.ProvinceName}{info.CityName}{info.DistrictName}{info.Address}";
            return result;
        }

        private void GetOrderPromotion(OrderSModel order)
        {
            var promotionList = OrderBusiness.GetInstance.GetOrderPromotionDetailList(new List<long> { order.ID });
            order.PromotionList = new List<PromotionItemModel>();
            if (promotionList != null && promotionList.Count > 0)
            {
                var promotionItems = new List<PromotionItem>();
                //秒杀优惠不展示
                promotionItems = promotionList.SelectMany(o => o.PromotionItems.Where(x => (x.PromotionPrice > 0 || x.PromotionPoints > 0) && x.Type != PromotionType.Seckill)).ToList();

                if (promotionItems.Count > 0)
                {
                    foreach (var x in promotionItems)
                    {
                        var PromotionCatetory = GetPromotionCatetory(x.Type);
                        if (PromotionCatetory == PromotionCatetory.None)
                        {
                            continue;
                        }
                        string promotionName = PromotionCatetory.GetDescription();
                        if (PromotionCatetory != PromotionCatetory.PointsCash)
                        {
                            promotionName += "优惠";
                        }
                        if (x.Type == PromotionType.TiktokAcitvityDiscount)
                        {
                            promotionName = "活动优惠";
                        }
                        if (PromotionCatetory == PromotionCatetory.PointsCash)
                        {
                            order.PromotionList.Add(new PromotionItemModel
                            {
                                PromotionPrice = x.PromotionPrice,
                                PromotionType = PromotionCatetory,
                                PromotionName = promotionName,
                                PromotionPoints = 0,
                                ShowTips = false
                            });
                            order.PromotionList.Add(new PromotionItemModel
                            {
                                PromotionPrice = 0,
                                PromotionType = PromotionCatetory.PointsCashForPoints,
                                PromotionName = PromotionCatetory.PointsCashForPoints.GetDescription(),
                                PromotionPoints = Math.Abs(x.PromotionPoints),
                                ShowTips = false
                            });
                        }
                        else
                        {
                            order.PromotionList.Add(new PromotionItemModel
                            {
                                PromotionPrice = x.PromotionPrice,
                                PromotionType = PromotionCatetory,
                                PromotionName = promotionName,
                                PromotionPoints = x.PromotionPoints,
                                ShowTips = (PromotionCatetory == PromotionCatetory.MoneyOff || PromotionCatetory == PromotionCatetory.MemberPromoton) ? (x.OpenBudget && x.PromotionPrice != x.TheoryPromotionPrice) : false
                            });
                        }
                    }
                    order.PromotionList = (from a in order.PromotionList
                                           group a by a.PromotionType into gp
                                           select new PromotionItemModel
                                           {
                                               PromotionType = gp.Key,
                                               PromotionPrice = gp.Sum(o => o.PromotionPrice),
                                               PromotionName = gp.Select(o => o.PromotionName).FirstOrDefault(),
                                               PromotionPoints = gp.Sum(o => o.PromotionPoints),
                                               ShowTips = gp.Select(o => o.ShowTips).OrderByDescending(x => x).FirstOrDefault()
                                           }).OrderBy(o => o.PromotionType).ToList();
                }

            }
        }
        /// <summary>
        /// 枚举PromotionType 转成 PromotionCatetory
        /// </summary>
        /// <param name="promotionType"></param>
        /// <returns></returns>
        private PromotionCatetory GetPromotionCatetory(PromotionType promotionType)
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
                case PromotionType.MemberPromotion:
                    return PromotionCatetory.MemberPromoton;
                default:
                    return PromotionCatetory.None;
            }
        }
        public ResponseModel<List<OrderSModel>> GetDetailExt(long uid, long? orderId, long? orderTradeId, string orderTradeNo, long mid, int Pay_ExpireMintues = 15, int OrderAutoAcceptDay = 15)
        {
            var result = new ResponseModel<List<OrderSModel>>();
            if (!orderId.HasValue && !orderTradeId.HasValue && string.IsNullOrEmpty(orderTradeNo))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            result = GetDetail(uid, orderId, orderTradeId, orderTradeNo, mid, Pay_ExpireMintues, OrderAutoAcceptDay);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }
            // 获取订单优惠明细
            var orderIds = result.Data.Select(t => t.ID).ToList();
            var promotionDetails = OrderBusiness.GetInstance.GetOrderPromotionDeatilByOrderIds(orderIds, new List<long>());
            // 获取订单明细id对应的秒杀id
            var pairs = promotionDetails.SelectMany(t => t.PromotionItems.Where(s => s.Type == PromotionType.Seckill).Select(s2 => new { t.OrderDetailId, SeckillID = s2.RefId }));
            var seckillOrderDetailIds = pairs.Select(t => t.OrderDetailId);
            var seckillOrderDetails = result.Data.SelectMany(t => t.OrderDetailSModelList).Where(t => seckillOrderDetailIds.Contains(t.ID));
            foreach (var detail in seckillOrderDetails)
            {
                detail.IsSeckillBuy = true;
            }

            // 获取订单明细models
            var orderDetailSModelDict = result.Data.SelectMany(t => t.OrderDetailSModelList).ToDictionary(t => t.ID);

            // 获取秒杀
            var seckillDict = SeckillBusiness.GetInstance.GetCurListByIDs(mid, pairs.Select(t => t.SeckillID).ToList()).ToDictionary(t => t.ID);

            // 补充秒杀信息到订单明细model
            foreach (var pair in pairs)
            {
                if (orderDetailSModelDict.ContainsKey(pair.OrderDetailId) && seckillDict.ContainsKey(pair.SeckillID))
                {
                    var orderDetailSModel = orderDetailSModelDict[pair.OrderDetailId];
                    var seckill = seckillDict[pair.SeckillID];

                    SeckillBusiness.GetInstance.SetCurSeckillInfo(orderDetailSModel, seckill);
                }
            }

            return result;
        }

        #endregion


        #region 计算订单状态，用于C端订单列表页展示

        /// <summary>
        /// 获取订单退款状态
        /// </summary>
        /// <param name="orderS"></param>
        /// <param name="returnOrderList"></param>
        private void GetOrderStatusName(OrderListSModel orderS, List<ReturnOrder> returnOrderList)
        {

            //获取符合条件(非取消退款)的退款申请
            List<ReturnOrder> returnOrderModelAll = returnOrderList.Where(x => x.OrderID == orderS.ID && x.ReturnOrderStatus != ReturnOrderStatus.Canceled && x.ReturnOrderStatus != ReturnOrderStatus.Reject).ToList();

            //当前订单状态处于已支付或已收货的状态
            if (orderS.OrderStatus == OrderStatus.Payed || orderS.OrderStatus == OrderStatus.Accepted)
            {
                //受理前的申请退款单
                List<ReturnOrder> returnOrderModelS = returnOrderModelAll.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnAmount).ToList();

                if (returnOrderModelS != null && returnOrderModelS.Count > 0)
                {
                    ///存在未退款完成，非用户取消，非后台驳回的退单申请时，不允许评价
                    var returnOrderNotReturned = returnOrderModelS.Where(x => x.ReturnOrderStatus != ReturnOrderStatus.Returned).ToList();
                    if (returnOrderNotReturned != null && returnOrderNotReturned.Count > 0)
                    {
                        orderS.OrderStatusName = orderS.GroupOrderStatus == GroupOrderStatus.Failed && orderS.OrderType == OrderType.Group ? "拼单失败,退款中" : "退款中";//存在非用户取消，后台驳回的退单申请时，该订单状态统一为退款中
                        orderS.CanPickUp = false;//不可提货
                    }

                    var returnOrderReturned = returnOrderModelS.Where(x => x.ReturnOrderStatus == ReturnOrderStatus.Returned).ToList();

                    if (returnOrderReturned != null && returnOrderReturned.Count > 0)
                    {
                        orderS.OrderStatusName = orderS.GroupOrderStatus == GroupOrderStatus.Success && orderS.OrderType == OrderType.Group ? "已支付，待拼团" : "买家已经付款";
                    }
                }
            }
            else if (orderS.OrderStatus == OrderStatus.Accomplished)
            {
                //确认收货后的申请售后单
                List<ReturnOrder> returnOrderModelS = returnOrderModelAll.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnProduct).ToList();

                if (returnOrderModelS != null && returnOrderModelS.Count > 0)
                {
                    var returnOrderNotReturned = returnOrderModelS.Where(x => x.ReturnOrderStatus != ReturnOrderStatus.Returned).ToList();

                    ///存在未退款完成，非用户取消，非后台驳回的退单申请时，不允许评价
                    if (returnOrderNotReturned != null && returnOrderNotReturned.Count > 0)
                    {
                        orderS.OrderStatusName = "售后中";//存在非用户取消，后台驳回的退单申请时，该订单状态统一为售后中
                        orderS.IsComment = true;
                        orderS.CanPickUp = false;//不可提货
                    }
                }
            }

            #region 如果已经退款完成的订单明细，退款总额=商品售价，则表示该笔订单已经全部退款，则不支持评价


            if (orderS.IsAllRefund && !orderS.IsRefunding)
            {
                orderS.OrderStatusName = orderS.GroupOrderStatus == GroupOrderStatus.Failed && orderS.OrderType == OrderType.Group ? "拼团失败，已退款" : "已经退款";
                orderS.IsComment = true;//标记为已经评价，不可评价
                orderS.CanPickUp = false;//不可提货
            }

            #endregion

            if (orderS.ProductSource3TP == ProductSource3TP.Fulu || orderS.ProductSource3TP == ProductSource3TP.AllinPay)
            {
                orderS.CanPickUp = false;
            }
        }
        #endregion

        #region 计算订单状态，用于C端订单详情页展示

        /// <summary>
        /// 获取订单退款状态
        /// </summary>
        /// <param name="orderS"></param>
        /// <param name="returnOrderList"></param>
        private void GetOrderStatusName(OrderSModel orderS, List<ReturnOrder> returnOrderList)
        {

            //获取符合条件(非取消退款)的退款申请
            List<ReturnOrder> returnOrderModelAll = returnOrderList.Where(x => x.OrderID == orderS.ID && x.ReturnOrderStatus != ReturnOrderStatus.Canceled && x.ReturnOrderStatus != ReturnOrderStatus.Reject).ToList();

            //当前订单状态处于已支付或已收货的状态
            if (orderS.OrderStatus == OrderStatus.Payed)
            {
                //受理前的申请退款单
                List<ReturnOrder> returnOrderModelS = returnOrderModelAll.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnAmount).ToList();

                if (returnOrderModelS != null && returnOrderModelS.Count > 0)
                {
                    ///存在未退款完成，非用户取消，非后台驳回的退单申请时，不允许评价
                    var returnOrderNotReturned = returnOrderModelS.Where(x => x.ReturnOrderStatus != ReturnOrderStatus.Returned).ToList();
                    if (returnOrderNotReturned != null && returnOrderNotReturned.Count > 0)
                    {
                        orderS.OrderStatusName = orderS.OrderType == OrderType.Group && orderS.GroupOrderDetail != null && orderS.GroupOrderDetail.GroupOrderStatus == GroupOrderStatus.Failed ? "拼单失败,退款中" : "退款中";//存在非用户取消，后台驳回的退单申请时，该订单状态统一为退款中
                        orderS.CanPickUp = false;//不可提货

                    }

                    var returnOrderReturned = returnOrderModelS.Where(x => x.ReturnOrderStatus == ReturnOrderStatus.Returned).ToList();

                    if (returnOrderReturned != null && returnOrderReturned.Count > 0)
                    {
                        orderS.OrderStatusName = orderS.OrderType == OrderType.Group && orderS.GroupOrderDetail != null && orderS.GroupOrderDetail.GroupOrderStatus == GroupOrderStatus.Success ? "已支付，待拼团" : "买家已经付款";
                    }
                }
            }
            else if (orderS.OrderStatus == OrderStatus.Accomplished)
            {
                //确认收货后的申请售后单
                List<ReturnOrder> returnOrderModelS = returnOrderModelAll.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnProduct).ToList();

                if (returnOrderModelS != null && returnOrderModelS.Count > 0)
                {
                    var returnOrderNotReturned = returnOrderModelS.Where(x => x.ReturnOrderStatus != ReturnOrderStatus.Returned).ToList();

                    ///存在未退款完成，非用户取消，非后台驳回的退单申请时，不允许评价
                    if (returnOrderNotReturned != null && returnOrderNotReturned.Count > 0)
                    {
                        orderS.OrderStatusName = "售后中";//存在非用户取消，后台驳回的退单申请时，该订单状态统一为售后中
                        orderS.IsComment = true;
                        orderS.CanPickUp = false;//不可提货
                    }
                }
            }

            #region 如果已经退款完成的订单明细，退款总额=商品售价，则表示该笔订单已经全部退款，则不支持评价


            if (orderS.IsAllRefund && !orderS.IsRefunding)
            {
                orderS.OrderStatusName = orderS.OrderType == OrderType.Group && orderS.GroupOrderDetail != null && orderS.GroupOrderDetail.GroupOrderStatus == GroupOrderStatus.Success ? "拼团失败，已退款" : "已经退款";
                orderS.IsComment = true;//标记为已经评价，不可评价
                orderS.CanPickUp = false;//不可提货
            }

            #endregion

            if (orderS.ProductSource3TP == ProductSource3TP.Fulu || orderS.ProductSource3TP == ProductSource3TP.AllinPay)
            {
                orderS.CanPickUp = false;
            }
        }
        #endregion

        #region 拼团订单状态描述

        /// <summary>
        /// 已支付，待拼团
        /// 拼单失败，退款中（由GetOrderStatusName方法完成）
        /// 拼单失败，已退款（由GetOrderStatusName方法完成）
        /// 拼单成功，待发货
        /// 拼单成功，已发货
        /// </summary>
        /// <param name="orderStatus"></param>
        /// <param name="gOrderStatus"></param>
        /// <param name="oldOrderStatusName"></param>
        /// <returns></returns>
        public string GetGroupOrderStatus(OrderStatus orderStatus, GroupOrderStatus gOrderStatus, string oldOrderStatusName)
        {
            string orderStatusName = "";

            if (orderStatus == OrderStatus.Payed && gOrderStatus == GroupOrderStatus.OnGrouping)
            {
                orderStatusName = "已支付，待拼团";

            }
            else if ((orderStatus == OrderStatus.Payed || orderStatus == OrderStatus.Accepted) && gOrderStatus == GroupOrderStatus.Success)
            {
                orderStatusName = "拼单成功，待发货";
            }
            else if (orderStatus == OrderStatus.Send && gOrderStatus == GroupOrderStatus.Success)
            {
                orderStatusName = "拼单成功，已发货";
            }
            else
            {
                orderStatusName = oldOrderStatusName;
            }

            return orderStatusName;
        }

        #endregion

        #endregion

        #region 订单详情 OrderDetail
        #region 根据订单主Id获取其对应的所有订单明细信息
        /// <summary>
        /// 根据订单主Id获取其对应的所有订单明细信息
        /// </summary>
        /// <param name="orderID">订单Id</param>
        /// <returns></returns>
        public List<OrderDetailSModel> GetActiveOrderDetailByOrderID(long orderId)
        {
            return OrderBusiness.GetInstance.GetActiveOrderDetailByOrderID(orderId);
        }

        /// <summary>
        /// 申请售后前检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckOrderForReturnResponse> CheckOrderForReturn(CheckOrderForReturnRequest request)
        {
            var result = new CheckOrderForReturnResponse();
            var order = OrderBusiness.GetInstance.Get(request.OrderId);
            var orderDetail = OrderBusiness.GetInstance.GetOrderDetailByID(request.OrderDetailId);
            var disOrderDetail = DistributionBusiness.GetInstance.GetDisOrderDetailByOrderDetailId(request.OrderDetailId);
            if (orderDetail == null || order == null)
            {
                throw new Exception("传参错误");
            }
            else if (orderDetail.OrderID != request.OrderId)
            {
                throw new Exception("传参错误");
            }

            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(order.MallID);
            result.IsAllowReturn = true;
            ///只判断成功交易的情况
            if (order.OrderStatus == OrderStatus.Accomplished)
            {
                //物流或者自提并且开启线上申请退款的状态
                if (order.DeliverType == DeliverType.Logistics || (order.DeliverType == DeliverType.StorePickup && mallConfig.IsAllowOfflineReturn.Value))
                {
                    if (order.ReceiptTime.HasValue && order.ReceiptTime.Value.AddDays(15) < DateTime.Now)
                    {
                        result.IsAllowReturn = false;
                        result.Msg = "抱歉，售后保障期已过，您可与商家进一步沟通。";
                        return result;
                    }
                }
                else if (order.DeliverType == DeliverType.Coupon && order.ReceiptTime.HasValue)
                {
                    if (disOrderDetail != null)
                    {
                        //经过分销推广购买的猫酷券商品，维权有效期为15天
                        if (order.ReceiptTime.Value.AddDays(15) < DateTime.Now)
                        {
                            result.IsAllowReturn = false;
                            result.Msg = "抱歉，售后保障期已过，您可与商家进一步沟通，感谢理解。";
                            return result;
                        }
                    }
                    //不是经过分销推广购买的猫酷券商品，维权有效期为1年
                    if (order.ReceiptTime.Value.AddYears(1) < DateTime.Now)
                    {
                        result.IsAllowReturn = false;
                        result.Msg = "抱歉，售后保障期已过，您可与商家进一步沟通。";
                        return result;
                    }
                }
            }

            #region 电子卡券售后检查


            if (orderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                var couponOrderDetailList = OrderCouponBusiness.GetInstance.GetValidDataByOrderDetailID(request.OrderDetailId);
                if (couponOrderDetailList == null || couponOrderDetailList.Count <= 0)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "抱歉，无可退款的订单券";
                    return result;
                }

                var isSupportExpireRefund = couponOrderDetailList.Any(x => x.ExpireAutoRefund);//是否支持过期自动退
                var isSupportAnyRefund = couponOrderDetailList.Any(x => x.AnyRefund);//是否支持随意退

                if (isSupportExpireRefund && isSupportAnyRefund == false)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "该商品仅支持过期自动退";
                    return result;
                }
                else if (isSupportExpireRefund == false && isSupportAnyRefund == false)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通";
                    return result;
                }

                var validBuis = OrderCouponBusiness.GetInstance.GetCanFreezeBusinessIds(order.MallID, order.UID, orderDetail.ID);
                if (validBuis.Code != CodeEnum.Success || validBuis.Data == null || validBuis.Data.Count <= 0)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通";
                    return result;
                }

            }

            #endregion

            #region 开普勒售后检查
            if (order.ProductSource3TP == ProductSource3TP.JDCPT)
            {
                var skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, request.OrderDetailId, ProductSource3TP.JDCPT);

                var res = JDCPTBusiness.GetInstance.CanRefund(orderDetail, skuMapping);
                if (res.Code != CodeEnum.Success)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通。";
                    return result;
                }
            }

            #endregion

            #region 京东全球购售后检查
            if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                Result canRefund = JDWorldwideBusiness.GetInstance.CanRefund(order);
                if (canRefund.Code != CodeEnum.Success)
                {
                    result.IsAllowReturn = false;
                    result.Msg = canRefund.Message;
                    return result;
                }
            }
            #endregion

            #region VOP售后检查
            if (order.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                var skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, request.OrderDetailId, ProductSource3TP.JDVOP);

                var res = JDVOPBusiness.GetInstance.CanRefund(orderDetail, skuMapping);
                if (res.Code != CodeEnum.Success)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通。";
                    return result;
                }
            }

            #endregion

            #region 京东国际售后检查
            if (order.ProductSource3TP == ProductSource3TP.JDInternational)
            {
                Result canRefund = JDHKBusiness.GetInstance.CanRefund(order.PayTime, order.ThirdPartyOrderStatus);
                if (canRefund.Code != CodeEnum.Success)
                {
                    result.IsAllowReturn = false;
                    result.Msg = canRefund.Message;
                    return result;
                }
            }
            #endregion

            #region 享库存
            if (order.ProductSource3TP == ProductSource3TP.XKCUN && orderDetail.ProductPrepaidType == ProductPrepaidType.Virtual)
            {
                var skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, orderDetail.ID, ProductSource3TP.XKCUN);
                Result<List<string>> xkcunResult = await ReturnOrderBusiness.GetInstance.CheckXKCUNBackQuantity(order, orderDetail, 0, skuMapping);
                if (xkcunResult.Code != CodeEnum.Success)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "抱歉，获取券信息失败，请稍后再试。";
                    return result;
                }
                else if (xkcunResult.Data.Count() == 0)
                {
                    result.IsAllowReturn = false;
                    result.Msg = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通。";
                    return result;
                }
            }
            #endregion

            return result;

        }
        #endregion
        #endregion

        #region 确认及提交订单相关
        #region 实时获取优惠金额

        /// <summary>
        /// 实时获取选择优惠券的实际优惠金额
        /// </summary>
        /// <param name="param"></param>
        /// <param name="isGroup"></param>
        /// <returns></returns>
        public ResponseModel<PromotionResult> GetPromotionPriceNew(GetPromotionPriceRequest param, long mallId, long uid, bool isGroup)
        {
            var result = new ResponseModel<PromotionResult>()
            {
                Data = new PromotionResult()
            };
            try
            {
                var res = GetPromotionPrice(mallId, uid, param.VCodes, param.ExtendIn, param.DiscountList, false, param.addrId, true, param.UseBonus, param.Type, param.gaID, param.gLadderID, param.gOrderID, isGroup);
                result.Code = CodeEnum.Success;
                result.Data.Promotions = res.Item1;
                result.Data.Tips = res.Item2;
                result.Data.OrderConfirmDeliverList = res.Item3;
                var totalPoints = res.Item1.Where(x => x.PromotionType == PromotionCatetory.PointsCash)?.Sum(x => x.PromotionPoints) ?? 0;
                decimal RatePoints = res.Item1.Where(x => x.PromotionType == PromotionCatetory.PointsCash).FirstOrDefault()?.RatePoints ?? 0;
                if (param.Type == 1 && param.UseBonus > 0 && param.UseBonus > Math.Abs(totalPoints) + RatePoints)
                {
                    decimal RateMoney = res.Item1.Where(x => x.PromotionType == PromotionCatetory.PointsCash).FirstOrDefault()?.RateMoney ?? 0;
                    result.Data.Promotions = res.Item1.Where(x => x.PromotionType != PromotionCatetory.PointsCash).ToList();
                    result.Data.Promotions.Add(new PromotionSResponse
                    {
                        PromotionType = PromotionCatetory.PointsCash,
                        PromotionPoints = totalPoints,
                        RateMoney = RateMoney,
                        RatePoints = RateMoney,
                    });
                    result.Code = CodeEnum.PointsCashIsNotEnough;
                    result.Message = $"抱歉，商场预算不足，当前最多可使用{totalPoints}积分";
                }
                else if (result.Data.Promotions.Count(x => x.PromotionType != PromotionCatetory.PointsCash) > 0
                    && result.Data.Promotions.Exists(x => x.PromotionType == PromotionCatetory.PointsCash)
                    && result.Data.Promotions.Where(x => x.PromotionType == PromotionCatetory.PointsCash).All(x => x.PromotionPoints == 0))
                {
                    var pointCash = result.Data.Promotions.FirstOrDefault(x => x.PromotionType == PromotionCatetory.PointsCash);
                    pointCash.IsUnUsed = true;
                    pointCash.UnUsedTips = $"最少需使用{pointCash.RatePoints}积分";
                }
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 用户选择优惠券 实时计算价格
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="UID"></param>
        /// <param name="extendIn"></param>
        /// <param name="needDeliver">是否需要获取物流信息（true：需要，false：不需要）</param>
        /// <returns></returns>
        public Tuple<List<PromotionSResponse>, string, List<OrderConfirmDeliverAllSModel>> GetPromotionPrice(long mallId, long UID, List<string> vcodes, string extendIn, string discountList, bool memberDiscount = false,
            long? addrId = null, bool needDeliver = false, decimal useBonus = 0, int useBonusType = 0, long gaID = 0, long gLadderID = 0, long gOrderID = 0, bool isGroup = false)
        {
            var result = new List<PromotionSResponse>();
            string tips = string.Empty;
            List<OrderConfirmDeliverAllSModel> deliverList = null;
            try
            {
                var discountInData = JsonConvert.DeserializeObject<List<DiscountIn_Items>>(discountList ?? "") ?? new List<DiscountIn_Items>();
                //自动获取最优满减优惠

                List<int> orderRecords = new List<int> { DataDict.MoneyOff_FullMoney, DataDict.MoneyOff_FullQuantity };
                orderRecords.AddRange(discountInData.Select(x => x.OrderRecord));
                //用户实际剩余积分
                decimal userPoints = (decimal)MemberBusiness.GetInstance.GetUserBonus_Real(UID, mallId);
                List<ExtendOut> outList = new List<ExtendOut>();



                //页面初始时 无相关优惠extendIn 需要前端填入promotionProduct 商品信息,再转成统一格式
                if (!isGroup)
                {
                    var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extendIn) ?? new ExtendIn();
                    var rightsIdList = discountInData.Where(x => x.OrderRecord == DataDict.CouponNoFold || x.OrderRecord == DataDict.CouponFold).Select(x => x.RightsID).ToList();
                    var couponVCodeList = new List<string>();
                    foreach (var rightsId in rightsIdList)
                    {
                        if (string.IsNullOrWhiteSpace(rightsId))
                        {
                            continue;
                        }
                        couponVCodeList.AddRange(rightsId.Split(",").ToList());
                    }
                    extendInData.CouponAndMoneyOff = PromotionBusiness.Instance.HandleShowMoneyOff(mallId, UID, extendIn, couponVCodeList);
                    ExtendOutModel outModel = OrderBusiness.GetInstance.GetMoneyOffByAuto(mallId, UID, couponVCodeList, JsonConvert.SerializeObject(extendInData), orderRecords, true);
                    outList = outModel.ExtendOuts;
                    extendIn = outModel.ExtendIn;
                    ProductPormotionFactory.GetInstance.GetExtendOutResult(new GetExtendOutResultRequest
                    {
                        MallID = mallId,
                        DiscountInData = discountInData,
                        UID = UID,
                        ExtendIn = extendIn ?? "",
                        VCodes = vcodes ?? new List<string>(),
                        UserPoints = userPoints,
                        UsePoints = useBonus,
                        UseBonusType = useBonusType,
                    }, outList);

                }
                else
                {
                    PromotionByMemberService.GetInstance.GetExtendOutResult(new GetExtendOutResultRequest
                    {
                        MallID = mallId,
                        DiscountInData = discountInData,
                        UID = UID,
                        ExtendIn = extendIn ?? "",
                        VCodes = vcodes ?? new List<string>(),
                        UserPoints = userPoints,
                        UsePoints = useBonus,
                        UseBonusType = useBonusType,
                    }, outList);


                }

                PromotionDetailList list = GetPromotionDetailList(outList);

                //用于分析优惠后的金额在每笔订单明细（商品）上的分布情况
                List<OrderDetail> orderDetailList = null;

                if (discountInData.Where(o => o.OrderRecord == DataDict.BonusToMoney).Count() > 0)
                {
                    result.Add(new PromotionSResponse
                    {
                        PromotionType = 0,
                        PromotionPoints = list.pointsDetailBModels.Sum(o => o.DiscountPoint),
                        PromotionPrice = list.pointsDetailBModels.Sum(o => o.DiscountPrice),
                        PromotionName = ""
                    });

                    //获取积分动态抵扣的订单明细集合
                    orderDetailList = GetOrderDetailListByBonusToMoney(mallId, extendIn, userPoints);
                }
                else
                {

                    var obj = JsonConvert.DeserializeObject<ExtendIn>(extendIn);
                    //空判断
                    //if (list.medalBModels.Count == 0 && list.moneyOffDeatils.Count == 0 && list.pointsDetailBModels.Count == 0 && list.promotionDetails.Count == 0)
                    //{
                    //    return new Tuple<List<PromotionSResponse>, string, List<OrderConfirmDeliverAllSModel>>(new List<PromotionSResponse>(), "", null);
                    //}
                    if (useBonusType == 1 && useBonus > 0 && useBonus > userPoints)
                    {
                        throw new Exception("当前积分不足");
                    }

                    if (useBonusType == 1 && useBonus == 0)
                    {
                        throw new Exception("请输入大于0的整数");
                    }
                    if (isGroup)
                    {
                        //过滤集团商品
                        var filterPropertyValueIds = ProductBusiness.GetInstance.FiterGroupSku(mallId, obj?.ExtendIn_Items?.Select(x => x.PropertyValueIds).ToList() ?? new List<string>());
                        if (filterPropertyValueIds.Count > 0)
                        {
                            throw new Exception("当前商品不可参加拼团");
                        }
                    }
                    var res = OrderBusiness.GetInstance.GetPromotionPrice(mallId, UID, list, obj?.ExtendIn_Items ?? new List<ExtendIn_Items>(), memberDiscount, extendIn, discountInData, userPoints, useBonus, useBonusType, gaID, gLadderID, gOrderID, isGroup);
                    var promotionList = res.Item1;
                    orderDetailList = res.Item3;
                    var pointsCashDto = res.Item5 ?? new BusinessModel.Response.PointsCashPromotionDto();

                    if (promotionList != null && promotionList.Count > 0)
                    {
                        foreach (var promotion in promotionList)
                        {
                            var category = ProductHelper.GetPromotionType(promotion.Type);
                            var promotionItem = new PromotionSResponse
                            {
                                PromotionType = category,
                                PromotionPoints = promotion.SubPromotionPoints,
                                PromotionPrice = promotion.SubPromotionPrice,
                                PromotionName = category.GetDescription() + (category == PromotionCatetory.MoneyOff ? "优惠" : ""),
                                ShowTips = category == PromotionCatetory.MoneyOff ? promotionList.Exists(x => (x.Type == PromotionType.FullMoney || x.Type == PromotionType.FullQuantity) && x.OpenBudget && x.PromotionPrice != x.TheoryPromotionPrice) : false
                            };
                            if (category == PromotionCatetory.PointsCash)
                            {
                                promotionItem.RateMoney = pointsCashDto.RateMoney;
                                promotionItem.RatePoints = pointsCashDto.RatePoints;
                                promotionItem.ShowTips = pointsCashDto.HasBudget;
                                promotionItem.FriendlyTips = pointsCashDto.FriendlyTips;
                                promotionItem.InputTips = pointsCashDto.InputTips;
                                if (pointsCashDto.ShowTypeDict.Count > 0)
                                {
                                    promotionItem.IsUnUsed = true;
                                    promotionItem.UnUsedTips = pointsCashDto.ShowTypeDict.FirstOrDefault().Value;
                                }
                                else if (pointsCashDto.HasBudget && pointsCashDto.Under5Percent)
                                {
                                    promotionItem.UnUsedTips = "当前积分抵现活动有优惠金额上限，实际优惠金额以活动剩余金额为准。";
                                }
                            }
                            else if (category == PromotionCatetory.MemberPromoton)
                            {
                                promotionItem.ShowTips = promotionList.Exists(x => x.Type == PromotionType.MemberPromotion && x.OpenBudget && x.PromotionPrice != x.TheoryPromotionPrice);
                            }

                            result.Add(promotionItem);

                        }
                        result = (from a in result
                                  group a by a.PromotionType into gp
                                  select new PromotionSResponse
                                  {
                                      PromotionType = gp.Key,
                                      PromotionName = gp.FirstOrDefault().PromotionName,
                                      ShowTips = gp.FirstOrDefault().ShowTips,
                                      PromotionPoints = gp.Sum(x => x.PromotionPoints),
                                      PromotionPrice = gp.Sum(x => x.PromotionPrice),
                                      RateMoney = gp.FirstOrDefault().RateMoney,
                                      RatePoints = gp.FirstOrDefault().RatePoints,
                                      IsUnUsed = gp.FirstOrDefault().IsUnUsed,
                                      UnUsedTips = gp.FirstOrDefault().UnUsedTips,
                                      FriendlyTips = gp.FirstOrDefault().FriendlyTips,
                                      InputTips = gp.FirstOrDefault().InputTips,
                                  }).ToList();
                        if (pointsCashDto.ShowTypeDict.Count > 0 && !result.Exists(x => x.PromotionType == PromotionCatetory.PointsCash))
                        {
                            var promotionItem = new PromotionSResponse
                            {
                                PromotionType = PromotionCatetory.PointsCash,
                                PromotionName = PromotionCatetory.PointsCash.GetDescription(),
                                ShowTips = pointsCashDto.HasBudget,
                                IsUnUsed = true,
                                UnUsedTips = pointsCashDto.ShowTypeDict.FirstOrDefault().Value,
                                RateMoney = pointsCashDto.RateMoney,
                                RatePoints = pointsCashDto.RatePoints,
                                FriendlyTips = pointsCashDto.FriendlyTips,
                                InputTips = pointsCashDto.InputTips,
                            };

                            result.Add(promotionItem);
                        }
                    }
                    if (pointsCashDto.ShowTypeDict?.Count > 0 && !result.Exists(x => x.PromotionType == PromotionCatetory.PointsCash))
                    {
                        var promotionItem = new PromotionSResponse
                        {
                            PromotionType = PromotionCatetory.PointsCash,
                            PromotionName = PromotionCatetory.PointsCash.GetDescription(),
                            ShowTips = pointsCashDto.HasBudget,
                            IsUnUsed = true,
                            UnUsedTips = pointsCashDto.ShowTypeDict.FirstOrDefault().Value,
                            RateMoney = pointsCashDto.RateMoney,
                            RatePoints = pointsCashDto.RatePoints,
                            FriendlyTips = pointsCashDto.FriendlyTips,
                            InputTips = pointsCashDto.InputTips,
                        };
                        result.Add(promotionItem);
                    }
                    if (res.Item2)
                    {
                        tips = "部分商品最低优惠至0.01元";
                    }
                }




                result = (from a in result
                          group a by a.PromotionType into gp
                          select new PromotionSResponse
                          {
                              PromotionType = gp.Key,
                              PromotionName = gp.FirstOrDefault().PromotionName,
                              ShowTips = gp.FirstOrDefault().ShowTips,
                              PromotionPrice = gp.Sum(x => x.PromotionPrice),
                              PromotionPoints = gp.Sum(x => x.PromotionPoints),
                              IsUnUsed = gp.FirstOrDefault().IsUnUsed,
                              RateMoney = gp.FirstOrDefault().RateMoney,
                              RatePoints = gp.FirstOrDefault().RatePoints,
                              UnUsedTips = gp.FirstOrDefault().UnUsedTips,
                              FriendlyTips = gp.FirstOrDefault().FriendlyTips,
                              InputTips = gp.FirstOrDefault().InputTips
                          }).ToList();


                //物流信息（与订单确认接口返回的物流信息结构一致，数据是优惠后的金额）
                if (needDeliver)
                {
                    var deliverResult = GetDeliverForPromotionPrice(mallId, UID, addrId, extendIn, orderDetailList);
                    if (deliverResult.Code == CodeEnum.Success)
                    {
                        deliverList = BusinessModelHelper.ConvertToListWithOrderConfirmDeliverAllSModel(deliverResult.Data);
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            result = result.Where(x => x.PromotionType != PromotionCatetory.Group && x.PromotionType != PromotionCatetory.Seckill).ToList();
            return new Tuple<List<PromotionSResponse>, string, List<OrderConfirmDeliverAllSModel>>(result, tips, deliverList);
        }


        /// <summary>
        /// 优惠信息整合
        /// </summary>
        /// <param name="outList"></param>
        /// <returns></returns>
        private static PromotionDetailList GetPromotionDetailList(List<ExtendOut> outList)
        {
            PromotionDetailList list = new PromotionDetailList();
            if (outList == null || outList.Count == 0)
            {
                return list;
            }
            foreach (var item in outList)
            {
                if (item.ExtendOut_Coupons?.Count > 0)
                {
                    foreach (var x in item.ExtendOut_Coupons)
                    {
                        list.promotionDetails.Add(new PromotionDetailBModel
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
                    }
                }

                if (item.ExtendOut_MoneyOffItems?.Count > 0)
                {
                    foreach (var x in item.ExtendOut_MoneyOffItems)
                    {
                        List<MoneyOffBudgetDetailBModel> bugdetList = new List<MoneyOffBudgetDetailBModel>();
                        if (x.BudgetList != null && x.BudgetList.Count > 0)
                        {
                            bugdetList = ModelConverter.ConvertObject<List<ExtendOut_MoneyOffBudget>, List<MoneyOffBudgetDetailBModel>>(x.BudgetList);
                        }
                        list.moneyOffDeatils.Add(new MoneyOffDetailBModel
                        {
                            MoneyOffType = x.MoneyOffType,
                            DiscountPrice = x.Amount,
                            TheoryPrice = x.TheoryAmount,
                            ShopIDList = x.ShopIDList,
                            PropertyValueIdList = x.PropertyValueIdList,
                            MoneyOffID = x.MoneyOffID,
                            BudgetList = bugdetList,
                        });
                    }
                }

                if (item.ExtendOut_PointsItems?.Count > 0)
                {
                    foreach (var x in item.ExtendOut_PointsItems)
                    {
                        list.pointsDetailBModels.Add(new PointsDetailBModel
                        {
                            DiscountPoint = x.Points,
                            DiscountPrice = x.Amount,
                            PropertyValueIdList = new List<string> { x.PropertyValueIds }
                        });
                    }
                }

                if (item.ExtendOut_MedalItems?.Count > 0)
                {
                    foreach (var x in item.ExtendOut_MedalItems)
                    {
                        list.medalBModels.Add(new MedalBModel
                        {

                            DiscountPrice = x.Amount,
                            ShopIdList = x.ShopIdList,
                            SkuIdList = x.SkuIdList,
                            ActivityId = x.ActivityId,
                            RuleStr = x.RuleStr,
                            Medals = x.MedalDtos.Select(g => new MedalDto
                            {
                                Id = g.MedalID,
                                Name = g.MedalName,
                                RuleType = g.RuleType
                            }).ToList()
                        });
                    }
                }

                if (item.ExtendOut_Members?.Count > 0)
                {

                    foreach (var it in item.ExtendOut_Members)
                    {
                        list.memberBModels.Add(new MemberBModel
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
            }
            return list;
        }

        /// <summary>
        /// 获取积分动态抵扣的订单明细集合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="extendIn"></param>
        /// <param name="userPoints"></param>
        /// <returns></returns>
        private static List<OrderDetail> GetOrderDetailListByBonusToMoney(long mallId, string extendIn, decimal? userPoints)
        {
            List<OrderDetail> orderDetailList;
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extendIn);
            //商品规格
            var specList = ProductBusiness.GetInstance.GetListByPropertyValueIds(extendInData.ExtendIn_Items.Select(x => x.PropertyValueIds).ToList());

            //分解积分抵扣优惠，看实际在每个订单明细上分别优惠了多少钱
            List<ExtendOut_Points> extendOut_PointList = new List<ExtendOut_Points>();
            Entity.MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallId);
            PromotionBusiness.Instance.VerifyPointRule(mallId, userPoints.Value, extendIn, mallConfig, extendOut_PointList);

            orderDetailList = new List<OrderDetail>();
            foreach (ExtendOut_Points extendOut_Points in extendOut_PointList)
            {
                ProductSpec spec = specList.First(x => x.PropertyValueIds == extendOut_Points.PropertyValueIds);
                ExtendIn_Items extendInItem = extendInData.ExtendIn_Items.FirstOrDefault(x => x.PropertyValueIds == spec.PropertyValueIds);
                orderDetailList.Add(new OrderDetail()
                {
                    ProductID = spec.ProductID,
                    PropertyValueIds = spec.PropertyValueIds,
                    SubTotalPrice = extendInItem.SumPrice * extendInItem.BuyCount,
                    DiscountPrice = Math.Abs(extendOut_Points.Amount)
                });
            }

            return orderDetailList;
        }


        /// <summary>
        /// 获取优惠后信息对应的物流信息（按实付金额包邮）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="addrId"></param>
        /// <param name="extendIn"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private Result<Dictionary<string, List<OrderConfirmDeliverBModel>>> GetDeliverForPromotionPrice(long mallID, long uid, long? addrId, string extendIn
            , List<OrderDetail> orderDetailList)
        {
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extendIn);
            List<ExtendIn_Items> extendIn_Items = extendInData.ExtendIn_Items;
            List<string> propertyValueIdss = extendIn_Items.Select(x => x.PropertyValueIds).ToList();
            if (propertyValueIdss == null || propertyValueIdss.Count == 0)
            {
                return null;
            }

            //获取用户选择的收货地址
            UserAddress address = OrderBusiness.GetInstance.GetUserAddressByDefault(false, addrId, uid);

            //商品规格
            var specList = ProductBusiness.GetInstance.GetListByPropertyValueIds(propertyValueIdss);
            if (specList == null || specList.Count == 0)
            {
                return null;
            }
            var specDict = specList.ToDictionary(x => string.Format("{0}_{1}", x.ProductID, x.PropertyValueIds));

            List<long> productSpecIDs = specList.Select(x => x.ID).ToList();
            var specExpensesListOnPcl = ProductBusiness.GetInstance.GetListWhenPCL(productSpecIDs);

            //商品
            SortedDictionary<string, ChooseItemBModel> itemModelSortDict = new SortedDictionary<string, ChooseItemBModel>();
            foreach (ProductSpec spec in specList)
            {
                var extendInItem = extendIn_Items.First(x => x.PropertyValueIds == spec.PropertyValueIds);

                string key = string.Format("{0}_{1}", spec.ProductID, spec.PropertyValueIds);
                itemModelSortDict.Add(key, new ChooseItemBModel()
                {
                    ProductID = spec.ProductID,
                    PropertyValueIds = spec.PropertyValueIds,
                    BuyQuantity = extendInItem.BuyCount,
                });
            }

            List<long> productIDs = specList.Select(x => x.ProductID).ToList();
            propertyValueIdss = specList.Select(x => x.PropertyValueIds).ToList();
            List<OrderConfirmProductBModel> productList = ProductBusiness.GetInstance.GetListByProductIDs(mallID, productIDs, propertyValueIdss);

            Result<Dictionary<string, List<OrderConfirmDeliverBModel>>, bool, bool> deliverResult = OrderBusiness.GetInstance.GetDeliverForConfirm(mallID, address, specExpensesListOnPcl, itemModelSortDict, productList);
            if (deliverResult.Code != CodeEnum.Success)
            {
                return new Result<Dictionary<string, List<OrderConfirmDeliverBModel>>>() { Code = deliverResult.Code, Message = deliverResult.Message };
            }

            //将商品价格替换为优惠后的金额
            OrderBusiness.GetInstance.DeliverToPromition(deliverResult.Data, orderDetailList);

            //餐饮商品不需要计算
            if (productList.Exists(x => x.Product.ProductPrepaidType == ProductPrepaidType.TakeOut))
            {
                var res = new Result<Dictionary<string, List<OrderConfirmDeliverBModel>>>();
                res.Data = deliverResult.Data;
                return res;
            }
            //计算物流价格
            var CalculateFreightRes = DeliverTemplateBusiness.GetInstance.CalculateFreight(deliverResult.Data, address);
            return CalculateFreightRes;
        }

        #endregion
        #region 订单确认

        /// <summary>
        /// 订单确认（根据商品id和规格id获取Product）
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="mallId">商场Id</param>
        /// <param name="shoppingCartIdsStr">购物车ID（多个用,分割）</param>
        /// <param name="productId">商品Id</param>
        /// <param name="propertyValueIds">商品规格值</param>
        /// <param name="quantity">商品购买数量</param>
        /// <param name="addrId">用户收货地址主键</param>
        /// <param name="backupfield1">备用字段1</param>
        /// <param name="backupfield2">备用字段2</param>
        /// <param name="supportSeckill">true|支持秒杀功能，false|不支持秒杀功能（兼容旧版本小程序及h5）</param>
        /// <returns></returns>
        public ResponseModel<OrderConfirmResponse> OrderConfirm(long uid, long mallId, string shoppingCartIdsStr, long? productId
            , string propertyValueIds, int? quantity, long? addrId = null, string backupfield1 = null, string backupfield2 = null, bool supportSeckill = false
            , string distributerNo = null, long daid = 0)
        {
            ///data ：商品信息集合
            ///data2：用户收货地址
            ///data3：商品与运费模板集合键值对
            ///data4：是否为自提商品
            ResponseModel<OrderConfirmResponse> response = new ResponseModel<OrderConfirmResponse>();
            var result = OrderBusiness.GetInstance.GetProduceListForOrderConfirm(uid, mallId, shoppingCartIdsStr, productId, propertyValueIds, quantity, addrId, backupfield1, backupfield2, distributerNo, daid);
            if (result.Code != CodeEnum.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            OrderConfirmResponse orderConfirmModel = new OrderConfirmResponse();
            orderConfirmModel.OrderPromotionSModelList = new List<PromotionItemModel>();
            orderConfirmModel.OrderConfirmProductList = result.Data.Select(x => BusinessModelHelper.ConvertToOrderConfirmProductSModel(x)).ToList();
            //获取该商品对应的商户名称
            List<long> shopids = orderConfirmModel.OrderConfirmProductList.Select(x => x.ShopID).ToList();
            List<Shop> shopList = ShopBusiness.GetInstance.GetListByIds(shopids, mallId);
            var mallConfig = MallConfigBusiness.GetInstance.GetByCache(mallId);
            if (!mallConfig.IsUseGroup && orderConfirmModel.OrderConfirmProductList.Exists(x => x.GroupID > 0 && x.MallID != mallId))
            {
                response.Code = CodeEnum.Error;
                response.Message = "存在不可售卖商品，请返回刷新后重试";
                return response;
            }
            var groupShopIds = orderConfirmModel.OrderConfirmProductList.Where(x => x.GroupID > 0 && x.MallID != mallId).Select(x => x.ShopID).Distinct().ToList();
            if (groupShopIds.Count > 0)
            {
                var groupConfig = ShopBaseConfigBusiness.GetInstance.GetByGroupID(mallConfig.GroupID) ?? new ShopBaseConfig();
                shopList.Add(new Shop
                {
                    ID = groupConfig.ShopID,//转成集团公共库的虚拟商铺iD，todo 待验证
                    Name = groupConfig.ShopName
                });
                foreach (var item in orderConfirmModel.OrderConfirmProductList)
                {
                    if (item.GroupID == 0 || item.MallID == mallId)
                    {
                        continue;
                    }

                    item.MallID = mallId;
                    item.ShopID = groupConfig.ShopID;
                }
            }
            //获取该商品对应的渠道名称
            List<long> channelids = orderConfirmModel.OrderConfirmProductList.Select(x => x.ChannelID).ToList();
            List<ProductChannel> channelList = new List<ProductChannel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                channelList = work.ProductChannelRep.GetListByIds(channelids);
            }

            foreach (var p in orderConfirmModel.OrderConfirmProductList)
            {
                Shop shop_B = shopList.FirstOrDefault(x => x.ID == p.ShopID);
                p.ShopName = shop_B?.Name;

                List<ProductChannel> channelList_B = channelList.Where(x => x.ID == p.ChannelID).ToList();
                if (channelList_B != null && channelList_B.Count > 0)
                {
                    p.ChannelName = channelList_B[0].Name;
                }

            }
            orderConfirmModel.UserAddressModel = ModelConverter.ConvertObject<UserAddress, OrderConfirmUserAddressSModel>(result.Data2);
            //orderConfirmModel.OrderConfirmDeliverList = BusinessModelHelper.ConvertToListWithOrderConfirmDeliverAllSModel(result.Data3);

            orderConfirmModel.OrderConfirmJudgeSModel = ModelConverter.ConvertObject<OrderConfirmJudgeBModel, OrderConfirmJudgeSModel>(result.Data4);
            orderConfirmModel.TaxInfoModel = ModelConverter.ConvertObject<OrderConfirmTaxInfoBModel, OrderConfirmTaxInfoSModel>(result.Data5);

            #region 订单来源
            //购物车过来
            if (!string.IsNullOrWhiteSpace(shoppingCartIdsStr))
            {
                orderConfirmModel.Source = 1;
            }
            else
            {
                orderConfirmModel.Source = 2;
            }
            #endregion

            #region 补充最新秒杀价信息以及秒杀优惠

            if (supportSeckill)
            {
                SetSeckillInfo(orderConfirmModel, uid, mallId, shoppingCartIdsStr, productId, propertyValueIds);
            }

            #endregion

            //#region 商品折扣价格计算
            //// 秒杀sku不参与会员卡折扣
            //var orderConfirmProductList_NoSeckill = orderConfirmModel.OrderConfirmProductList.Where(t => t.IsInSeckill == false).ToList();

            //var ppdRateBModelList = ModelConverter.ConvertObject<List<OrderConfirmProductSModel>, List<ProductPriceDiscountRateBModel>>(orderConfirmProductList_NoSeckill);
            //OrderBusiness.GetInstance.ProductPriceRate(mallId, uid, ppdRateBModelList);
            //for (int i = 0; i < orderConfirmProductList_NoSeckill.Count; i++)
            //{
            //    var confirmProduct = orderConfirmProductList_NoSeckill[i];
            //    confirmProduct.ProductSpecPrice2 = ppdRateBModelList[i].ProductSpecPrice2;
            //    confirmProduct.ProductSpecBonus2 = ppdRateBModelList[i].ProductSpecBonus2;
            //    confirmProduct.DiscountPrice = ppdRateBModelList[i].DiscountPrice;
            //    confirmProduct.DiscountBonus = ppdRateBModelList[i].DiscountBonus;
            //    if (ppdRateBModelList[i].CardLevelDRConfig != null)
            //    {
            //        confirmProduct.DiscountRate = ppdRateBModelList[i].CardLevelDRConfig.DiscountRate;
            //    }
            //}
            //#endregion

            //#region 计算不同优惠总金额 便于前端展示（暂时只有会员等级优惠）
            //orderConfirmModel.OrderPromotionSModelList.AddRange(BusinessModelHelper.ConverToListWithOrderProductSModel(orderConfirmProductList_NoSeckill));

            //#endregion

            #region 最后计算物流价格（要包含秒杀等优惠）
            Result<Dictionary<string, List<OrderConfirmDeliverBModel>>> CalculateFreightRes = OrderBusiness.GetInstance.CalculateFreightForPromition(result, orderConfirmModel);
            orderConfirmModel.OrderConfirmDeliverList = BusinessModelHelper.ConvertToListWithOrderConfirmDeliverAllSModel(CalculateFreightRes.Data);
            #endregion


            // 商场基配置(友情提示文案)
            orderConfirmModel.ReminderText = mallConfig.ReminderText;

            //获取开票配置
            GetInvoiceConfig(result, orderConfirmModel, shopids, mallConfig);

            //获取打包费/起送价
            GetProductParkingFee(orderConfirmModel, result.Data);

            //获取虚拟商品信息
            HandleVirtualInfo(orderConfirmModel, result.Data, uid, mallId);

            //西瓜券
            HandleXiGuanCouponInfo(orderConfirmModel, result.Data);
            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = orderConfirmModel;
            return response;
        }

        /// <summary>
        /// 获取开票配置
        /// </summary>
        /// <param name="result"></param>
        /// <param name="orderConfirmModel"></param>
        /// <param name="shopids"></param>
        /// <param name="config"></param>
        private static void GetInvoiceConfig(Result<List<OrderConfirmProductBModel>, UserAddress, Dictionary<string, List<OrderConfirmDeliverBModel>>, OrderConfirmJudgeBModel, OrderConfirmTaxInfoBModel> result, OrderConfirmResponse orderConfirmModel, List<long> shopids, MallConfig config)
        {
            orderConfirmModel.Config = new ConfigResponse();
            orderConfirmModel.Config.SupportInvoice = true;//仅判断商户层是否开启

            //如全部都是虚拟商品则不支持开票
            bool allUnInvoice = result.Data.Where(x => x.Product != null).All(x => x.Product.ProductSource3TP == ProductSource3TP.XKCUN);
            if (allUnInvoice)
            {
                orderConfirmModel.Config.SupportInvoice = false;
            }
            List<long> mallIds = result.Data.Select(x => x.Product.MallID).ToList();

            if (shopids.Contains(RepositoryConfig.VirtulShopID))
            {
                mallIds.Add(0);
            }
            var tup = ShopBaseConfigBusiness.GetInstance.SupportInvoice(mallIds, shopids);
            orderConfirmModel.Config.SupportInvoice = tup.Item1;
            orderConfirmModel.Config.SupportVATInvoice = tup.Item2;
            orderConfirmModel.Config.VATInvoiceTips = DataDict.VATInvoiceTips;
            if (result.Data.Where(x => x.Product != null).All(x => x.Product.DeliverType == DeliverType.Coupon))
            {
                orderConfirmModel.Config.SupportInvoice = ShopBaseConfigBusiness.GetInstance.SupportCouponInvoice(mallIds, shopids);
            }
        }



        /// <summary>
        /// 西瓜券相关
        /// </summary>
        /// <param name="orderConfirmModel"></param>
        /// <param name="data"></param>
        private void HandleXiGuanCouponInfo(OrderConfirmResponse orderConfirmModel, List<OrderConfirmProductBModel> data)
        {
            var list = data.Select(x => x.Product).Where(x => x.ProductPrepaidType == ProductPrepaidType.Coupon && x.ProductPlatform == ProductPlatformEnum.XGCoupon).ToList();
            if (list.Count > 0)
            {
                orderConfirmModel.ShowType = ClientShowType.XiGuaCoupon_Agreement;
            }
        }

        /// <summary>
        /// 获取虚拟商品信息
        /// </summary>
        /// <param name="orderConfirmModel"></param>
        /// <param name="data"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void HandleVirtualInfo(OrderConfirmResponse orderConfirmModel, List<OrderConfirmProductBModel> data, long uid, long mallId)
        {
            if (data.Select(x => x.Product).Any(t => t.ProductPrepaidType == ProductPrepaidType.Virtual && t.ProductPlatform == ProductPlatformEnum.Fulu))
            {
                orderConfirmModel.ShowType = ClientShowType.Fulu_Product;
                orderConfirmModel.RechargeAmount = data.Sum(x => x?.Quantity * x?.ProductSpec?.Item2?.MarketPrice) ?? 0;
                if (data.Select(x => x.Product).Any(x => x.ProductPrepaidType == ProductPrepaidType.Virtual && x.ProductPlatform == ProductPlatformEnum.Fulu && x.PlatformLimitType == PlatformLimitTypeEnum.OrderUser))
                {
                    orderConfirmModel.ShowItemType = 1;
                }
                return;
            }
            if (data.Select(x => x.Product).Any(x => x.ProductSource3TP == ProductSource3TP.ChengQuan))
            {
                var productBModel = data.FirstOrDefault();
                var rechargeAccountType = productBModel.ProductExpand.RechargeAccountTypeList;
                if (productBModel.Product.ProductPlatform == ProductPlatformEnum.ChengQuan_Tel || (rechargeAccountType.Count == 1 && rechargeAccountType.Contains(RechargeAccountType.Mobile)))
                {
                    var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
                    orderConfirmModel.RechargeMobile = user?.Mobile ?? "";
                    orderConfirmModel.ShowType = ClientShowType.ChenQuan_Tel;
                }
                if (productBModel.Product.ProductPlatform == ProductPlatformEnum.ChengQuan_Tel)
                {
                    orderConfirmModel.RechargeAmount = data.Sum(x => x?.Quantity * x?.ProductSpec?.Item2?.MarketPrice) ?? 0;
                }
                else if (productBModel.Product.ProductPlatform == ProductPlatformEnum.ChengQuan_Direct)
                {
                    GetRechargeTips(orderConfirmModel, rechargeAccountType);
                    orderConfirmModel.ShowType = ClientShowType.ChenQuan_Recharge;
                }
                var list = data.Select(x => x.Product).Where(x => x.ProductPrepaidType == ProductPrepaidType.Virtual && x.ProductPlatform == ProductPlatformEnum.AllinPay).ToList();
                if (list.Count == 0) { return; }

                orderConfirmModel.RechargeMobile = "";
                if (list.Exists(x => x.PlatformLimitType == PlatformLimitTypeEnum.OrderUser))
                {
                    orderConfirmModel.ShowType = ClientShowType.RechargeProduct_Limit;
                }
                else
                {
                    orderConfirmModel.ShowType = ClientShowType.RechargeProduct_NoLimit;
                }
                if (orderConfirmModel.ShowType == ClientShowType.RechargeProduct_Limit)
                {
                    var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
                    orderConfirmModel.RechargeMobile = user?.Mobile ?? "";
                }
                orderConfirmModel.RechargeAmount = data.Sum(x => x?.Quantity * x?.ProductSpec?.Item2?.MarketPrice) ?? 0;
                return;
            }

            if (data.Select(x => x.Product).Any(x => x.ProductSource3TP == ProductSource3TP.JDJingXuan))
            {
                var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
                orderConfirmModel.RechargeMobile = user?.Mobile ?? "";
                orderConfirmModel.ShowType = ClientShowType.JDJingXuan_Plus;
                return;
            }
        }

        /// <summary>
        /// 获取充值说明
        /// </summary>
        /// <param name="orderConfirmModel"></param>
        /// <param name="rechargeAccountType"></param>
        private static void GetRechargeTips(OrderConfirmResponse orderConfirmModel, List<RechargeAccountType> rechargeAccountType)
        {
            orderConfirmModel.RechargeTips = "请输入";
            int index = 0;
            foreach (var type in rechargeAccountType)
            {
                if (index > 0)
                {
                    orderConfirmModel.RechargeTips += "/";
                }
                switch (type)
                {
                    case RechargeAccountType.Mobile:
                        orderConfirmModel.RechargeTips += "手机号";
                        break;
                    case RechargeAccountType.WeChat:
                        orderConfirmModel.RechargeTips += "微信号";
                        break;
                    case RechargeAccountType.QQ:
                        orderConfirmModel.RechargeTips += "QQ号";
                        break;
                    case RechargeAccountType.KuGouID:
                        orderConfirmModel.RechargeTips += "酷狗ID";
                        break;
                    case RechargeAccountType.SinaUserName:
                        orderConfirmModel.RechargeTips += "新浪微博用户昵称";
                        break;
                }
                index++;
            }
        }

        /// <summary>
        /// 获取打包费用与起送价
        /// </summary>
        /// <param name="orderConfirmModel"></param>
        /// <param name="data"></param>
        private void GetProductParkingFee(OrderConfirmResponse orderConfirmModel, List<OrderConfirmProductBModel> data)
        {
            orderConfirmModel.ShowParkingFee = data.Select(x => x.Product).ToList().Exists(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut);
            if (!orderConfirmModel.ShowParkingFee)
            {
                return;
            }
            orderConfirmModel.ParkingFee = data.Sum(x => x.Quantity * x.Product.ParkingFee);
            var product = data.FirstOrDefault().Product;
            orderConfirmModel.StartAmount = ShopBaseConfigBusiness.GetInstance.GetByShopId(product.MallID, product.ShopID)?.StartAmount ?? 0;
            orderConfirmModel.ShowType = ClientShowType.Repast_Order;
        }

        /// <summary>
        /// 补充最新秒杀价信息
        /// </summary>
        private void SetSeckillInfo(OrderConfirmResponse orderConfirmResponse, long uid, long mallId, string shoppingCartIdsStr, long? productId, string propertyValueIds)
        {
            /*** 补充秒杀价信息
             * 场景一：立即购买入口的一个sku。
             * 场景二：购物车入口的一个或多个sku。
             * 自动获取最新可用秒杀价等信息，将秒杀信息补充后响应model中。
             ***/

            var targetModels = orderConfirmResponse.OrderConfirmProductList;

            // 自动获取最新可用秒杀价
            var propertyValueIdsList = targetModels.Select(t => t.PropertyValueIds).ToList();
            var seckillPrices = SeckillBusiness.GetInstance.GetCurSeckillPrices(mallId, propertyValueIdsList);

            // 补充秒杀信息到目标model
            foreach (var targetModel in targetModels)
            {
                // 有秒杀价的
                var seckillSku = seckillPrices.FirstOrDefault(t => t.PropertyValueIds == targetModel.PropertyValueIds);
                if (seckillSku == null)
                {
                    continue;
                }

                // 秒杀价必须小于sku销售价
                if (!(seckillSku.SeckillPrice < targetModel.SumPrice))
                {
                    continue;
                }

                // 标记为当前秒杀
                SeckillBusiness.GetInstance.SetCurSeckillInfo(targetModel, seckillSku);

                // 秒杀时，划线价为销售价（TODO 秒杀时划线价还原）
                targetModel.ProductSpecPrice = targetModel.SumPrice;

                // 设置秒杀价 TODO(待确认)
                //targetModel.ProductSpecPrice2 = seckillSku.SeckillPrice;
                targetModel.ProductSpecPrice2 = seckillSku.SKPrice;
                targetModel.ProductSpecBonus2 = seckillSku.SKPoints;


                // 设置秒杀积分，优惠的积分以sku销售价为基准比较，因此原积分为0，折扣后积分为0，优惠的积分为0
                targetModel.ProductSpecBonus = 0;
                //targetModel.ProductSpecBonus2 = 0;
            }

            // 秒杀优惠统计, 秒杀订单确认页面不显示秒杀优惠
            var promotionAmount = targetModels.Where(t => t.IsInSeckill).Sum(item => (item.ProductSpecPrice - item.ProductSpecPrice2) * item.Quantity);
            var promotionPoints = targetModels.Where(t => t.IsInSeckill).Sum(item => (item.ProductSpecBonus - item.ProductSpecBonus2) * item.Quantity);
            if (promotionAmount > 0 || promotionPoints > 0)
            {
                orderConfirmResponse.OrderPromotionSModelList.Add(new PromotionItemModel
                {
                    PromotionType = PromotionCatetory.Seckill,
                    PromotionPrice = promotionAmount,
                    PromotionName = PromotionCatetory.Seckill.GetDescription() + "优惠",
                    PromotionPoints = promotionPoints
                });
            }

        }


        #endregion

        #region 订单提交


        /// <summary>
        /// 接口限流
        /// </summary>
        private int API_LIMIT = 20;

        /// <summary>
        /// 订单提交数据准备
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderSubmitInfoSModel> OrderSubmitPre(OrderSubmitRequest request, long uid, long mallId, string completePay_Url, int pay_ExpireMintues)
        {
            ResponseModel<OrderSubmitInfoSModel> response = new ResponseModel<OrderSubmitInfoSModel>();
            bool isAllowed = OrderRep_Redis.IsRequestAllowed(mallId.ToString(), API_LIMIT, TimeSpan.FromSeconds(1));
            if (!isAllowed)
            {
                response.Code = CodeEnum.SystemBusy;
                response.Message = "服务繁忙，请稍后再试";
                return response;
            }

            List<OrderProductSModel> productModelList = new List<OrderProductSModel>();
            #region 商品信息处理
            try
            {
                JArray jArray = JArray.Parse(request.itemsStr);
                foreach (var jToken in jArray)
                {
                    productModelList.Add(ModelUtil.GetOrderProductSModel(jToken));
                }
            }
            catch
            {
                response.Code = CodeEnum.Error;
                response.Message = "选购商品信息错误";
                return response;
            }
            #endregion
            if (string.IsNullOrWhiteSpace(request.guid))
            {
                response.Code = CodeEnum.Error;
                response.Message = "传输数据错误";
                return response;
            }
            #region 订单传入实体赋值
            OrderSubmitSModel requestModel = new OrderSubmitSModel()
            {
                UserID = uid,
                MallID = mallId,
                ShoppingCartIdsStr = request.shoppingCartIds,
                AddrId = request.addrId,
                Guid = request.guid,
                IdentityName = request.identityName,
                IdentityNo = request.identityNo,
                ProductModelList = productModelList,
                CompletePay_Url = completePay_Url,
                Pay_ExpireMintues = pay_ExpireMintues,
                DataSource = request.dataSource,
                promotionData = request.promotionData,
                UserInvoiceId = request.userInvoiceId,
                MsgAuthApplyId = request.MsgAuthApplyId,
                GdtVid = request.GdtVid,
                RechargeMobile = request.RechargeMobile,
                AgreementType = request.AgreementType,
                DeliveryInfo = request.DeliveryInfo,
                RechargeList = request.RechargeList,
                UseBonus = request.UseBonus,
            };
            #endregion
            //订单提交
            var result = OrderSubmit(requestModel);
            return result;
        }

        /// <summary>
        /// 订单提交
        /// </summary>
        /// <param name="requestModel">接口入参</param>
        /// <returns></returns>
        private ResponseModel<OrderSubmitInfoSModel> OrderSubmit(OrderSubmitSModel requestModel)
        {
            ResponseModel<OrderSubmitInfoSModel> response = new ResponseModel<OrderSubmitInfoSModel>();

            //#region 前置做商品可用库存判断
            //if (requestModel.ProductModelList != null && requestModel.ProductModelList.Count > 0)
            //{
            //    var productIds = requestModel.ProductModelList.Select(x => x.ProductID);
            //    var propertyValueIds = requestModel.ProductModelList.Select(x => x.PropertyValueIds).ToList();
            //    //商品规格
            //    var specList = ProductBusiness.GetInstance.GetListByPVIds(propertyValueIds, productIds);

            //    foreach (OrderProductSModel productModel in requestModel.ProductModelList)
            //    {
            //        ProductSpecBModel specModel = specList.FirstOrDefault(x => x.ProductID == productModel.ProductID && x.PropertyValueIds == productModel.PropertyValueIds);
            //        if (specModel == null)
            //        {
            //            response.Code = CodeEnum.Error;
            //            response.Message = string.Format("选购商品信息不存在");
            //            return response;
            //        }
            //        if (productModel.Quantity > specModel.StoreCount)
            //        {
            //            response.Code = CodeEnum.ProductNoStock;
            //            response.Message = string.Format("选购商品{0}({1})库存不足", productModel.ProductName, specModel.PropertyValueNames);
            //            return response;
            //        }
            //    }
            //}
            //#endregion

            ////同一个productID，不同的规格也累积在同一个商品的购买数量中
            #region 商品配置的会员权限检查 - 仅当立即购买时判断，购物车过来的不做判断
            if (string.IsNullOrWhiteSpace(requestModel.ShoppingCartIdsStr))
            {
                if (requestModel.ProductModelList.Count != 1)
                {
                    response.Code = CodeEnum.ParameterError;
                    response.Message = "参数异常";
                    return response;
                }

                ResponseModel<bool> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRights(requestModel.UserID, requestModel.ProductModelList[0].ProductID, requestModel.MallID);
                if (checkVipRightsResponse.Code != CodeEnum.Success)
                {
                    response.Code = checkVipRightsResponse.Code;
                    response.Message = checkVipRightsResponse.Message;
                    return response;
                }
            }
            #endregion

            if (response.Code == CodeEnum.Success)
            {
                var user = UserBusiness.GetInstance.GetByUID(requestModel.UserID, requestModel.MallID);
                requestModel.UserName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);
                requestModel.Mobile = user.Mobile;
                //订单提交
                var result = OrderBusiness.GetInstance.OrderSubmit(requestModel);

                response.Code = result.Code;
                response.Message = result.Message;
                response.Data = BusinessModelHelper.ConvertToOrderSubmitInfoSModel(result.Data.OrderTrade);
                //response.Data.TiktokOrderParam = result.Data.TiktokOrderParam;
            }

            return response;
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
        public ResponseModel<OrderPreCheckResponse> OrderPreCheck(long uid, long mid, long productId, string skuId = "")
        {
            return OrderBusiness.GetInstance.OrderPreCheck(uid, mid, productId, skuId);
        }
        #endregion

        #endregion

        #region 确认收货
        /// <summary>
        /// 确认收货
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="orderId">订单Id</param>
        /// <param name="mallId">MallID</param>
        /// <returns>1为成功，0为失败</returns>
        public ResponseModel ConfirmReceive(long uid, long orderId, long mallId)
        {
            var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
            ResponseModel response = new ResponseModel();
            var count = OrderBusiness.GetInstance.ConfirmReceive(uid, user.NickName, orderId);
            if (count == 0)
            {
                response.Code = CodeEnum.Error;
                response.Message = "未知异常";
            }
            return response;
        }
        #endregion

        #region 取消订单
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public ResponseModel CancelOrder(long uid, long mid, long orderTradeId)
        {
            var user = UserBusiness.GetInstance.GetByUID(uid, mid);
            ResponseModel response = new ResponseModel();
            var result = OrderBusiness.GetInstance.CancelOrder(uid, user.NickName, mid, orderTradeId);
            response.Code = result.Code;
            response.Message = result.Message;
            return response;
        }
        #endregion

        /// <summary>
        /// 刷新所有没有VCode的提货券
        /// </summary>
        /// <returns></returns>
        public ResponseModel<List<string>> FlushCouponVCode()
        {
            return OrderBusiness.GetInstance.FlushCouponVCode();
        }

        #region 查看储值卡信息

        /// <summary>
        /// 调用Mallcoo.API从第三方接口中查询储值卡信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="orderNo">订单编号</param>
        /// <param name="posNum">交易终端号（POS机号）</param>
        /// <returns></returns>
        public ResponseModel<List<CardViewSModel>> GetPrepaidCardStatus(long mid, string orderNo, string posNum)
        {
            ResponseModel<List<CardViewSModel>> response = new ResponseModel<List<CardViewSModel>>();
            //第三方申请单号（修改为传递去除smo的订单编号(orderNO)，已发邮件与甲方确认做此修改）
            if (orderNo.StartsWith("smo", StringComparison.CurrentCultureIgnoreCase))
            {
                orderNo = orderNo.Substring(3);
            }
            string ywType = "1";
            string requestUrl = string.Format("{0}/Services/GetPrepaidCardStatus?mid={1}&billNo={2}&posNo={3}&ywType={4}", SiteDomain_MallcooAPI, mid, orderNo, posNum, ywType);
            try
            {
                string result = string.Empty;
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(SiteDomain_MallcooAPI);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    using (HttpResponseMessage response1 = client.GetAsync(requestUrl).Result)
                    {
                        result = response1.Content.ReadAsStringAsync().Result;
                    }
                }
                #region 保存第三方接口调用日志
                ThirdPartyApiLog thirdLogModel = new ThirdPartyApiLog()
                {
                    RequestID = "实体储值卡申请单状态查询：功能代码217",
                    RequestInfo = requestUrl,
                    ResponseInfo = result,
                    CreateTime = DateTime.Now
                };
                ThirdPartyApiLogBusiness.GetInstance.Add(thirdLogModel);
                #endregion

                if (string.IsNullOrEmpty(result))
                {
                    response.Code = CodeEnum.Error;
                    response.Message = "没有获取到卡信息，请重试";
                    return response;
                }

                JObject contentJO = JObject.Parse(result);
                long m = contentJO.Value<long>("m");
                if (m == 0)
                {
                    response.Code = CodeEnum.Error;
                    response.Message = contentJO.Value<string>("e");
                    return response;
                }
                string d = contentJO.Value<string>("d");
                d = d.Replace("\r\n", "");

                #region xml格式示范
                /*
                 * 返回结果的xml格式字符串的结构如下所示：
                 * 
                 *  <?xml version="1.0" encoding="UTF-8"?>
                    <OutputParameter>   
                        <BillNo>销售申请单单据号</BillNo>
                        <DataSet>
                            <!—Record可以存在多条-->
                            <Record>
                                <BillNo>销售单单据号</BillNo>
                                <JzDate>记账日期</JzDate>
                                <XsCount>销售数量</XsCount>
                                <YsTotal>正常销售金额</YsTotal>
                                <ZkTotal>折扣额</ZkTotal>
                                <SsTotal>实收金额</SsTotal>
                                <DataSet>--如果输入节点的YwType为空则返回这个数据集，不返回CardData数据集
                                    <!—Record可以存在多条-->
                                    <Record>
                                        < CardTypeCode>卡类型编码</ CardTypeCode>
                                        <ParValue>发行面值</ParValue>
                                        <Num>购买的商品数量</Num>
                                        <ZkTotal>折扣金额</ZkTotal>
                                        <YsTotal>应收金额</SaleYsTotal>
                                    </Record>
                                </DataSet>
                                <CardData>--如果输入节点的YwType为1则返回这个数据集，不返回DataSet数据集
                                    <CardRec>--卡明细记录，可多条
                                        <CardTypeCode> 卡类型编码</CardTypeCode>
                                        <CardFaceNo>卡面号</CardFaceNo >
                                        <ParValue>发行面值</ParValue>
                                    </CardRec>
                                </CardData>
                            </Record>
                        </DataSet>
                    </OutputParameter>
                 */
                #endregion

                List<CardViewSModel> cardViewSModelList = new List<CardViewSModel>();
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(d);
                XmlNode xmlNode = xmlDoc.DocumentElement;
                //销售单记录，可以存在多条
                XmlNodeList xmlNode_RecordList = xmlNode.SelectNodes("DataSet/Record");
                foreach (XmlNode xmlNode_Record in xmlNode_RecordList)
                {
                    //卡明细记录，可以存在多条
                    XmlNodeList xmlNode_Two_RecordList = xmlNode_Record.SelectNodes("CardData/CardRec");
                    foreach (XmlNode xmlNode_Two_Record in xmlNode_Two_RecordList)
                    {
                        CardViewSModel cardViewSModel = new CardViewSModel()
                        {
                            CardFaceNo = xmlNode_Two_Record.SelectSingleNode("CardFaceNo").InnerText,
                            ParValue = long.Parse(xmlNode_Two_Record.SelectSingleNode("ParValue").InnerText)
                        };
                        cardViewSModelList.Add(cardViewSModel);
                    }
                }

                response.Data = cardViewSModelList;
                return response;
            }
            catch
            {
                response.Code = CodeEnum.Error;
                response.Message = "获取卡信息出错，请重试";
                return response;
            }
        }

        #endregion

        /// <summary>
        /// 获取享库存 订单券码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetXKCUNOrderVercodeDto>>> GetXKCUNOrderVercode(GetXKCUNOrderVercodeRequest request)
        {
            if (request.OrderId <= 0)
            {
                return new ResponseModel<List<GetXKCUNOrderVercodeDto>>
                {
                    Code = CodeEnum.ParameterError,
                    Message = "参数有误"
                };
            }
            return await OrderBusiness.GetInstance.GetXKCUNOrderVercode(request);
        }


        /// <summary>
        /// 获取订单开发票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetOrderInvoiceModel>> GetOrderInvoice(GetOrderInvoiceRequest request, long uid)
        {
            return await OrderBusiness.GetInstance.GetOrderInvoice(request.OrderID, request.MallID, uid);
        }


        /// <summary>
        /// 分销员永久绑定
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel DisPermanentBinding(DisPermanentBindingRequest request, long userID)
        {
            return OrderBusiness.GetInstance.DisPermanentBinding(request.MallID, userID, request.DistributerNo);
        }


        /// <summary>
        /// 获取卡密信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<List<CardModel>> GetOrderCardList(GetFuluOrderCardRequest request, long uid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.MallID == request.MallID && x.ID == request.OrderID && x.UID == uid);
                if (order == null)
                {
                    return ResponseModel<List<CardModel>>.Error(CodeEnum.ParameterError, "参数错误，未查询到订单信息");
                }
            }
            var orderExpand = OrderBusiness.GetInstance.GetByOrderID(request.OrderID);
            if (orderExpand == null || orderExpand.Recharge == null || orderExpand.Recharge.Cards == null || orderExpand.Recharge.Cards.Count == 0)
            {
                return ResponseModel<List<CardModel>>.Success(new List<CardModel>());
            }

            return ResponseModel<List<CardModel>>.Success(ModelConverter.ConvertObject<List<Card>, List<CardModel>>(orderExpand.Recharge.Cards));
        }
    }
}
