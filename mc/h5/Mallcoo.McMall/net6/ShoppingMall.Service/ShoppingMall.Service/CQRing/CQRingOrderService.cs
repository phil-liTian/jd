
using Dop.Api.OrderOrderDetail.Data;
using MongoDB.Driver;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.CQRing.Request;
using ShoppingMall.ContractModel.CQRing.Response;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Express;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Config;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Model.RMIS;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business;
using ShoppingMallService.Business.Express;
using ShoppingMallService.Business.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.CQRing
{
    /// <summary>
    /// 重庆光环 定制
    /// </summary>
    public class CQRingOrderService
    {
        #region GetInstance
        private static Lazy<CQRingOrderService> _lazy = new Lazy<CQRingOrderService>(() => { return new CQRingOrderService(); });
        public static CQRingOrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CQRingOrderService() { }


        #endregion

        #region 仓储
        ExpressGeneralRepository ExpressRep => RepositoryContainer.Resolve<ExpressGeneralRepository>();

        ShopShowConfigRepository ShopShowConfigRep = RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 订单自提信息 仓储
        /// </summary>
        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        /// <summary>
        ///  商场配置信息 仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();


        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        #endregion

        /// <summary>
        /// 订单发货
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel OrderDeliver(CQRingOrderDeliverRequest request)
        {
            if (request.MallID <= 0 || request.LogisticsList == null || request.LogisticsList.Count == 0)
            {
                return ResponseModel.Fail("参数错误");
            }
            foreach (var item in request.LogisticsList)
            {
                if (string.IsNullOrWhiteSpace(item.OrderNo) || string.IsNullOrWhiteSpace(item.DeliveryOrderNo)
                    || string.IsNullOrWhiteSpace(item.DeliveryCompanyName) || string.IsNullOrWhiteSpace(item.DeliveryCompanyCode))
                {
                    return ResponseModel.Fail("参数错误,物流信息不完整");
                }
                if (item.DeliveryTime == default(DateTime))
                {
                    return ResponseModel.Fail("参数错误,发货时间信息不完整");
                }
                item.OrderNo = item.OrderNo.Trim();
                item.DeliveryOrderNo = item.DeliveryOrderNo.Trim();
                item.DeliveryCompanyCode = item.DeliveryCompanyCode.Trim();
                item.DeliveryCompanyName = item.DeliveryCompanyName.Trim();
            }
            var orderNoList = request.LogisticsList.Select(x => x.OrderNo).Distinct().ToList();

            using (UnitOfWork work = new UnitOfWork())
            {
                var orders = work.OrderRep.GetList(x => x.MallID == request.MallID && orderNoList.Contains(x.OrderNo)).ToList();
                var newOrderNoList = orders.Select(x => x.OrderNo).ToList();
                orderNoList.Except(newOrderNoList);
                if (orderNoList.Count == 0)
                {
                    return ResponseModel.Fail($"未查询到订单信息：{string.Join("", orderNoList)}");
                }
                orderNoList = orders.Where(x => x.DeliverType != Enum.DeliverType.Logistics).Select(x => x.OrderNo).ToList();
                if (orderNoList.Count > 0)
                {
                    return ResponseModel.Fail($"存在非物流订单：{string.Join("", orderNoList)}");
                }
                orderNoList = orders.Where(x => x.IsAllRefund).Select(x => x.OrderNo).ToList();
                if (orderNoList.Count > 0)
                {
                    return ResponseModel.Fail($"存在全退订单：{string.Join("", orderNoList)}");
                }
                orderNoList = orders.Where(x => x.IsRefunding).Select(x => x.OrderNo).ToList();
                if (orderNoList.Count > 0)
                {
                    return ResponseModel.Fail($"存在正在退款中订单：{string.Join("", orderNoList)}");
                }
                orderNoList = orders.Where(x => x.OrderStatus != Enum.OrderStatus.Accepted && x.OrderStatus != OrderStatus.Send).Select(x => x.OrderNo + ":" + x.OrderStatus.GetDescription()).ToList();
                if (orderNoList.Count > 0)
                {
                    return ResponseModel.Fail($"订单状态不可发货--{string.Join("", orderNoList)}");
                }
                var orderIds = orders.Select(x => x.ID).ToList();
                var expresssList = ExpressBusiness.GetInstance.GetListByOrderIds(request.MallID, orderIds, Enum.Express.SourceType.Shopping);
                foreach (var item in request.LogisticsList)
                {
                    if (expresssList.Exists(x => x.OrderNo == item.OrderNo && x.ExpressNumber == item.DeliveryOrderNo))
                    {
                        continue;
                    }
                    var order = orders.FirstOrDefault(x => x.OrderNo == item.OrderNo);
                    //发货
                    work.OrderRep.OrderSend(order!.ID, request.OperatorId, request.Operator, OrderStatus.Send, LogisticsStatus.Sent, item.DeliveryTime, item.DeliveryCompanyCode, item.DeliveryCompanyName, item.DeliveryOrderNo);

                    var express = new Entity.Express
                    {
                        AddressFrom = order.SendAddress,
                        AddressTo = order.Address(),
                        OrderID = order.ID,
                        OrderNo = order.OrderNo,
                        CompanyName = item.DeliveryCompanyName,
                        CompanyCode = item.DeliveryCompanyCode,
                        ExpressNumber = item.DeliveryOrderNo,
                        MallID = request.MallID,
                        CheckStatus = ExpressCheckStatus.NoResults,
                        CurrentStatus = ExpressCurrentStatus.OnWay,
                        SourceType = SourceType.Shopping,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                        Updator = request.Operator,
                        UpdatorID = request.OperatorId,
                        CreatorID = request.OperatorId,
                        CreatorName = request.Operator,
                    };
                    ExpressRep.Insert(express);
                    ExpressBusiness.GetInstance.AddExpressSubscribeTask(request.MallID, express.ID, order.ReceiverPhone);
                    OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, request.OperatorId, request.Operator, "订单发货", OrderOperateType.Order_Send);
                }
                return ResponseModel.Success();
            }
        }

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<CQRingGetOrderListModel> GetOrderList(CQRingGetOrderListRequest request)
        {
            var data = new CQRingGetOrderListModel();
            if (request.StartTime == default(DateTime)) {
                return ResponseModel<CQRingGetOrderListModel>.Fail("请输入起始时间");
            }
            if (request.EndTime == default(DateTime)) {
                return ResponseModel<CQRingGetOrderListModel>.Fail("请输入结束时间");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                Expression<Func<Order, bool>> predicate = GetPredicate(request, work);
                var query = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                data.TotalCount = query.Count();
                data.PageIndex = request.PageIndex;
                data.PageSize = request.PageSize;
                query = SortBuilder.OrderBy<Order>(query, "CreateTime", "desc");
                var skip = (request.PageIndex - 1) * request.PageSize;
                var orders = query.Skip(skip).Take(request.PageSize).ToList();
                var orderIds = orders.Select(x => x.ID).ToList();
                var orderDetailList = work.OrderDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.OrderMode == OrderMode.Order).ToList();
                var productIds = orderDetailList.Select(x => x.ProductID).Distinct().ToList();
                var productPhotoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, PhotoType.ProductPhoto);
                var shopIds = orders.Select(x => x.ShopID).Distinct().ToList();
                var shopShowConfigList = ShopShowConfigRep.GetList(x => x.MallID == request.MallID && shopIds.Contains(x.ShopID));
                var orderDetailPickUps = orderDetailPickUpRep.GetList(o => orderIds.Contains(o.OrderID), readPreference: ReadPreference.PrimaryPreferred);
                foreach (var order in orders)
                {
                    var orderModel = ModelConverter.ConvertObject<Order, CQRingOrderModel>(order);
                    orderModel.OrderStatusDesc = order.OrderStatus.GetDescription();
                    var shop = shopShowConfigList.FirstOrDefault(x => x.ShopID == order.ShopID) ?? new Entity.Other.ShopShowConfig();
                    orderModel.ShopName = shop.ShopName;
                    orderModel.ShopCode = shop.ShopCode;
                    orderModel.ShopID = shop.ShopID;
                    var orderDetails = orderDetailList.Where(x => x.OrderID == order.ID);
                    foreach (var orderDetail in orderDetails)
                    {
                        var orderDetailPickUp = orderDetailPickUps.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID) ?? new OrderDetailPickUp();
                        var photoUrl = productPhotoList.FirstOrDefault(x => x.RID == orderDetail.ProductID)?.Url ?? "";
                        if (!string.IsNullOrWhiteSpace(photoUrl))
                        {
                            photoUrl = ImageUtility.GetPhotoByUrl(photoUrl);
                        }
                        //bool supportRefund = false;
                        //if (order.OrderStatus == OrderStatus.Payed)
                        //{
                        //    supportRefund = true;
                        //}
                        //else if (order.OrderStatus == OrderStatus.Accomplished && order.ReceiptTime.HasValue && order.ReceiptTime.Value > DateTime.Now.AddDays(-15))
                        //{
                        //    supportRefund = true;
                        //}

                        //if (orderDetail.IsAllRefund || orderDetail.BackQuantity == orderDetail.Quantity || orderDetail.IsRefunding)
                        //{
                        //    supportRefund = false;
                        //}

                        var productModel = new CQRingProductModel();
                        productModel.ProductID = orderDetail.ProductID;
                        productModel.ProductName = orderDetail.ProductName;
                        productModel.ProductCode = orderDetail.ProductCode;
                        productModel.PropertyNames = orderDetail.PropertyNames;
                        productModel.PropertyValueNames = orderDetail.PropertyValueNames;
                        productModel.BuyCount = orderDetail.Quantity;
                        productModel.RefundCount = orderDetail.BackQuantity;
                        productModel.OriginProductFee = orderDetail.Quantity * (orderDetail.OrlSalePrice.HasValue ? orderDetail.OrlSalePrice.Value : 0);
                        productModel.ProductFee = orderDetail.SubTotalPrice;
                        productModel.ProductPrepaidType = orderDetail.ProductPrepaidType;
                        productModel.ImageUrl = photoUrl;
                        productModel.PickupAddress = $"{orderDetailPickUp.ProvinceName ?? ""}{orderDetailPickUp.CityName ?? ""}{orderDetailPickUp.DistrictName ?? ""}{orderDetailPickUp.TownName ?? ""}{orderDetailPickUp.Address ?? ""}";
                        productModel.PickupDeadtime = orderDetailPickUp.PickUpExpire?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";

                        //productModel.supportRefund = supportRefund;
                        orderModel.Products.Add(productModel);
                    }
                    data.Records.Add(orderModel);
                }
                return ResponseModel<CQRingGetOrderListModel>.Success(data);
            }
        }

        private Expression<Func<Order, bool>> GetPredicate(CQRingGetOrderListRequest request, UnitOfWork work)
        {
            var predicate = PredicateBuilder.True<Order>().And(r => r.MallID == request.MallID && r.Status == Mc.Mall.Enum.Status.Normal && r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));
            var pre_OrderDetail = PredicateBuilder.True<OrderDetail>();
            long? shopId = null;
            if (!string.IsNullOrWhiteSpace(request.ContractNo))
            {
                request.ContractNo = request.ContractNo.Trim();
                var shopShowConfig = ShopShowConfigRep.Get(x => x.MallID == request.MallID && x.ContractNo == request.ContractNo);
                shopId = shopShowConfig?.ShopID ?? 0;
            }
            if (shopId.HasValue)
            {
                predicate = predicate.And(r => r.ShopID == shopId.Value);
                pre_OrderDetail = pre_OrderDetail.And(r => r.ShopID == shopId.Value);
            }
            if (!string.IsNullOrWhiteSpace(request.ProductName))
            {
                pre_OrderDetail = pre_OrderDetail.And(r => r.ProductName.Contains(request.ProductName));
                var orderIDs = work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(pre_OrderDetail).Select(r => r.OrderID);

                predicate = predicate.And(r => orderIDs.Contains(r.ID));
            }
            predicate = predicate.And(r => r.CreateTime >= request.StartTime);
            var time = request.EndTime.AddDays(1).AddSeconds(-1);
            predicate = predicate.And(r => r.CreateTime <= time);

            if (request.Status > 0)
            {
                if (request.Status == 1)
                {
                    predicate = predicate.And(r => r.OrderPayStatus == OrderPayStatus.Unpay && r.OrderStatus == OrderStatus.Unpay);
                }
                else if (request.Status == 2)
                {
                    predicate = predicate.And(r => r.OrderPayStatus == OrderPayStatus.Payed && r.OrderStatus == OrderStatus.Payed);
                }
                else if (request.Status == 3)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.Accepted);
                }
                else if (request.Status == 4)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.Send);
                }
                else if (request.Status == 8)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.Accomplished);
                }
                else if (request.Status == 10)
                {
                    predicate = predicate.And(r => r.OrderStatus == OrderStatus.AuditClose || r.OrderStatus == OrderStatus.SystemClose);
                }
            }

            if (request.ReturnStatus > 0)
            {
                //当前正常退款中
                if (request.ReturnStatus == 1)
                {
                    predicate = predicate.And(r => r.IsRefunding == true && r.IsAllRefund == false);
                }
                //已退款(部分和全部)
                if (request.ReturnStatus == 2)
                {
                    predicate = predicate.And(r => r.IsRefund == true || r.IsAllRefund == true);
                }
                //非退款，指从未退款过
                if (request.ReturnStatus == 3)
                {
                    predicate = predicate.And(r => r.IsRefund == false && r.IsRefunding == false);
                }
                //包含从未退款过、曾经退款过(退款已经完成)
                if (request.ReturnStatus == 4)
                {
                    predicate = predicate.And(r => !r.IsRefunding && !r.IsAllRefund);
                }
                //已退款（部分）
                if (request.ReturnStatus == 5)
                {
                    predicate = predicate.And(r => r.IsRefund == true && r.IsAllRefund == false);
                }
            }
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                predicate = predicate.And(r => r.Mobile == request.Mobile);
            }

            return predicate;
        }

        /// <summary>
        /// 获取订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CQRingGetOrderModel> GetOrder(CQRingGetOrderRequest request)
        {
            Order order = null;
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            List<ReturnOrder> returnOrders = new List<ReturnOrder>();
            OrderTrade orderTrade = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(r => r.MallID == request.MallID && r.OrderNo == request.OrderNo && r.Status == Mc.Mall.Enum.Status.Normal && r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));
                if (order == null)
                {
                    return ResponseModel<CQRingGetOrderModel>.Fail("参数错误，未查询到订单信息");
                }
                orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == order.ID).ToList();
                returnOrders = work.ReturnOrderRep.GetList(x => x.OrderID == order.ID && x.ReturnOrderStatus != ReturnOrderStatus.Canceled && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                orderTrade = work.OrderTradeRep.Get(x => x.ID == order.OrderTradeID);
            }
            var orderModel = ModelConverter.ConvertObject<Order, CQRingGetOrderModel>(order);
            var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => order.ID == o.OrderID && o.Type == OrderPromotionDetailType.Order).ToList();
            var ppRate = OrderBusiness.GetInstance.GetPricePointsRate(request.MallID, new List<long> { order.OrderTradeID });
            Mc.Mall.Service.ContractModel.ShopInfoModel shoInfo = GetShopInfo(request.MallID, order.ShopID);
            orderModel.ShopInfo = GetConvertModel(shoInfo);
            var productIds = orderDetails.Select(x => x.ProductID).Distinct().ToList();
            var productPhotoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, PhotoType.ProductPhoto);
            var shopShowConfigList = ShopShowConfigRep.GetList(x => x.MallID == request.MallID && x.ShopID == order.ShopID);
            var orderDetailPickUps = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
            var mallConfig = mallConfigRep.GetByMallID(request.MallID);
            orderModel.OrderStatusDesc = order.OrderStatus.GetDescription();
            orderModel.TransactionId = orderTrade.PaymentTradeNo;
            if (orderTrade.IsCombinePay)
            {
                var tradeRebate = tradeRebateRep.Get(x => x.TradeRebateNo == order.TradeRebateNo);
                orderModel.TransactionId = tradeRebate?.TransactionId ?? "";
            }
            var orderDetailList = orderDetails.Where(x => x.OrderMode == OrderMode.Order).ToList();
            var orderDetailIds = orderDetailList.Select(x => x.ID).ToList();
            var disOrderDetails = DistributionBusiness.GetInstance.GetDisOrderDetailByOrderDetailIds(orderDetailIds);
            foreach (var orderDetail in orderDetailList)
            {
                var orderDetailPickUp = orderDetailPickUps.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID) ?? new OrderDetailPickUp();
                var photoUrl = productPhotoList.FirstOrDefault(x => x.RID == orderDetail.ProductID)?.Url ?? "";
                var orderPromotoin = orderPromotionDetailList.Where(x => x.OrderDetailId == orderDetail.ID).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(photoUrl))
                {
                    photoUrl = ImageUtility.GetPhotoByUrl(photoUrl);
                }
                bool supportRefund = false;
                if (order.OrderStatus == OrderStatus.Payed)
                {
                    supportRefund = true;
                }
                else if (order.OrderStatus == OrderStatus.Accepted && order.DeliverType == DeliverType.StorePickup && order.IsOpenStockUp && order.IsOpenRefund)
                {
                    supportRefund = true;
                }
                else if (order.OrderStatus == OrderStatus.Accomplished && order.ReceiptTime.HasValue && order.ReceiptTime.Value > DateTime.Now.AddDays(-15))
                {
                    supportRefund = true;
                }
                var disOrderDetail = disOrderDetails.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                //不是经过分销推广购买的猫酷券商品，维权有效期为1年
                if (order.DeliverType == DeliverType.Coupon && order.ReceiptTime.HasValue && disOrderDetail == null)
                {
                    if (order.ReceiptTime.Value.AddYears(1) > DateTime.Now)
                    {
                        supportRefund = true;
                    }
                }
                if (orderDetail.IsAllRefund || orderDetail.BackQuantity == orderDetail.Quantity || orderDetail.IsRefunding)
                {
                    supportRefund = false;
                }
                if (order.OrderStatus == OrderStatus.Accomplished && order.DeliverType == DeliverType.StorePickup && (!mallConfig.IsAllowOfflineReturn.HasValue || mallConfig.IsAllowOfflineReturn.Value == false))
                {
                    supportRefund = false;
                }
                var retunOrderStatus = 0;
                var returnOrder = returnOrders.Where(x => x.OrderDetailID == orderDetail.ID).OrderByDescending(x => x.ID).FirstOrDefault();
                if (returnOrder != null)
                {
                    retunOrderStatus = (int)returnOrder.ReturnOrderStatus;
                }
                var productModel = new CQRingOrderDetialModel();
                productModel.ProductID = orderDetail.ProductID;
                productModel.ProductName = orderDetail.ProductName;
                productModel.ProductCode = orderDetail.ProductCode;
                productModel.PropertyNames = orderDetail.PropertyNames;
                productModel.PropertyValueNames = orderDetail.PropertyValueNames;
                productModel.BuyCount = orderDetail.Quantity;
                productModel.RefundCount = orderDetail.BackQuantity;
                productModel.OriginProductFee = orderDetail.Quantity * (orderDetail.OrlSalePrice.HasValue ? orderDetail.OrlSalePrice.Value : 0);
                productModel.ProductFee = orderDetail.SubTotalPrice;
                productModel.ProductPrepaidType = orderDetail.ProductPrepaidType;
                productModel.ImageUrl = photoUrl;
                productModel.PickupAddress = $"{orderDetailPickUp.ProvinceName ?? ""}{orderDetailPickUp.CityName ?? ""}{orderDetailPickUp.DistrictName ?? ""}{orderDetailPickUp.TownName ?? ""}{orderDetailPickUp.Address ?? ""}";
                productModel.PickupDeadtime = orderDetailPickUp.PickUpExpire?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                productModel.SupportRefund = supportRefund;
                productModel.RefundStatus = retunOrderStatus;

                if (orderPromotoin != null)
                {
                    foreach (var item in orderPromotoin.PromotionItems)
                    {
                        var promotionType = ProductHelper.GetPromotionType(item.Type);
                        var promotionModel = new CQRingPromotionModel();
                        promotionModel.PromotionType = promotionType;
                        promotionModel.PromotionName = promotionType.GetDescription();
                        if (promotionType == PromotionCatetory.Group || promotionType == PromotionCatetory.Seckill)
                        {
                            promotionModel.PromotionPrice = item.PromotionPrice + ProductHelper.GetPriceByPoint(orderPromotoin.ProductMoney, orderPromotoin.ProductBonus, item.PromotionPoints);
                        }
                        else
                        {
                            promotionModel.PromotionPrice = item.PromotionPrice;
                            promotionModel.PromotionPoints = item.PromotionPoints;
                        }
                        orderModel.PromotionList.Add(promotionModel);
                    }
                }
                orderModel.Products.Add(productModel);
            }
            return ResponseModel<CQRingGetOrderModel>.Success(orderModel);
        }

        /// <summary>
        /// 商户信息转换
        /// </summary>
        /// <param name="shoInfo"></param>
        /// <returns></returns>
        private CQRingShopModel GetConvertModel(Mc.Mall.Service.ContractModel.ShopInfoModel shoInfo)
        {
            var model = new CQRingShopModel();
            model.OpStatus = (int)shoInfo.OpStatus;
            model.Address = shoInfo.Address;
            model.BlockName = shoInfo.BlockName;
            model.MallName = shoInfo.MallName;
            model.ShopType = shoInfo.ShopType;
            model.Alias = shoInfo.SecondaryName;
            model.CommercialTypeName = shoInfo.CommercialTypeName;
            model.SubCommercialTypeName = shoInfo.SubCommercialTypeName;
            model.DoorNo = shoInfo.DoorNo;
            model.FloorName = shoInfo.FloorName;
            model.Logo = shoInfo.Logo;
            model.ContactNo = string.IsNullOrWhiteSpace(shoInfo.Phone) ? (shoInfo.TelphoneList?.FirstOrDefault()?.Phone ?? "") : shoInfo.Phone;
            return model;
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        private Mc.Mall.Service.ContractModel.ShopInfoModel GetShopInfo(long mallid, long shopId)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetShopInfo(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallid, ShopID = shopId });
            return res.Data ?? new Mc.Mall.Service.ContractModel.ShopInfoModel();
        }
    }

}
