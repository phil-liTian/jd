using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.Service.Repository;
using System;
using ShoppingMall.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using ShoppingMall.Enum;
using ShoppingMallService.Business;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.ContractModel.OrderModel;
using ShoppingMall.ContractModel.XinHe.Response;
using ShoppingMall.ContractModel.XinHe.Request;
using ShoppingMall.Web.Util;
using ShoppingMall.Entity.Store;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.Entity.Task;
using ShoppingMall.General.Invoice;
using ShoppingMall.Web.Util.Custom;
using Newtonsoft.Json;
using MongoDB.Driver;
using ShoppingMall.General.Respository;
using System.Data.Entity;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.Task.OrderService;
using NLog;
using Mallcoo.Extensions;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 订单 相关Service
    /// </summary>
    public class OrderService
    {
        #region GetInstance
        private static Lazy<OrderService> _lazy = new Lazy<OrderService>(() => { return new OrderService(); });
        public static OrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private OrderService() { }
        #endregion

        #region 仓储
        private PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        private GroupJoinRepository groupJoinRep = RepositoryContainer.Resolve<GroupJoinRepository>();

        /// <summary>
        /// 拼团订单
        /// </summary>
        private GroupOrderRepository groupOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        private OrderDetailPickUpRepository OrderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        private RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();

        /// <summary>
        /// ims 消息 任务
        /// </summary>
        private ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        /// <summary>
        /// 提货券日志
        /// </summary>
        private DeliveryLogsRepository deliveryLogsRep => RepositoryContainer.Resolve<DeliveryLogsRepository>();

        private StorePickUpConfigRepository storePickUpConfigRepo => RepositoryContainer.Resolve<StorePickUpConfigRepository>();

        private DeliveryCouponRepository deliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();

        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private ConsumeTaskRepository consumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();


        /// <summary>
        /// redis仓储
        /// </summary>
        private ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();
        #endregion



        #region 仓储

        private Logger _logger = NLogFactory.Instance;

        private ConsumeTaskRepository ConsumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();


        private static CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();
        /// <summary>
        /// 分销交易单
        /// </summary>
        private static DistributionTradeRepository disTradeRepo => RepositoryContainer.Resolve<DistributionTradeRepository>();

        /// <summary>
        /// 分销订单
        /// </summary>
        private static DistributionOrderRepository disOrderRepo => RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 分销交易解冻任务 仓储
        /// </summary>
        private static DistributionReleaseTaskRepository disReleaseTaskRepo => RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

        private static DistributionOrderDetailRepository distributionOrderDetailRep => RepositoryContainer.Resolve<DistributionOrderDetailRepository>();

        /// <summary>
        /// 分销releaseTask 数据补偿任务
        /// </summary>
        private static DistributionMakeUpTaskRepository disMakeUpTaskRep => RepositoryContainer.Resolve<DistributionMakeUpTaskRepository>();


        private static OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        private static TradeRebateThawTaskRepository trThawTaskRep => RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();

        #endregion


        #region 获取‘交易完成’的订单信息

        /// <summary>
        /// 获取‘交易完成’的订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderResponse> GetCompletedOrders(GetCompletedOrderRequest request)
        {
            ResponseModel<OrderResponse> response = new ResponseModel<OrderResponse>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion
            OrderRequest searchRequest = new OrderRequest()
            {
                MallID = request.MallID,
                Status = 8,
                ReceiptTimeStart = request.ReceiptTimeStart,
                ReceiptTimeEnd = request.ReceiptTimeEnd,
                PageIndex = request.pageIndex,
                PageSize = request.pageSize
            };

            response = OrderBusiness.GetInstance.Search(searchRequest);

            return response;
        }

        #endregion

        #region 批量获取订单信息

        /// <summary>
        /// 批量获取订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderResponse> GetOrderInfoBatch(GetOrderInfoBatchRequest request)
        {
            ResponseModel<OrderResponse> response = new ResponseModel<OrderResponse>();

            #region 基础参数校验
            if (request == null || request.OrderIds == null || request.OrderIds.Count <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "参数异常";
                return response;
            }
            #endregion
            OrderRequest searchRequest = new OrderRequest()
            {
                MallID = request.MallID,
                OrderIds = request.OrderIds,
                PageIndex = 1,
                PageSize = 100
            };

            response = OrderBusiness.GetInstance.Search(searchRequest);

            return response;
        }
        #endregion

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel CancelOrder(CancelOrderRequest request)
        {
            var result = new ResponseModel();
            if (request.MallID <= 0 || request.OrderTradeID <= 0 || request.OperatorID <= 0 || string.IsNullOrWhiteSpace(request.Operator))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            return OrderBusiness.GetInstance.CancelOrder(request.OperatorID, request.Operator, request.MallID, request.OrderTradeID);
        }

        /// <summary>
        /// 根据支付单号获取订单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<XinHeGetOrderShopModel>> GetOrderShopPayAmount(XinHeGetOrderShopRequest request)
        {
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.PayOrderID))
            {
                return ResponseModel<List<XinHeGetOrderShopModel>>.Fail("参数错误");
            }
            return OrderBusiness.GetInstance.GetOrderShopPayAmount(request);
        }

        /// <summary>
        /// 根据支付中心退款单ID 获取退单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<XinHeGetRefundShopModel> GetRefundShopPayAmount(XinHeGetRefundShopRequest request)
        {
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.RefundOrderID))
            {
                return ResponseModel<XinHeGetRefundShopModel>.Fail("参数错误");
            }
            return OrderBusiness.GetInstance.GetRefundShopPayAmount(request);
        }

        /// <summary>
        /// 订单删除
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        public void DelOrder(UnitOfWork work, OrderTrade orderTradeModel, Order order, OrderDetail orderDetail)
        {
            orderTradeModel.Status = order.Status = orderDetail.Status = Status.Deleted;
            work.OrderTradeRep.Update(orderTradeModel);
            work.OrderRep.Update(order);
            work.OrderDetailRep.Update(orderDetail);
            work.Save();
        }


        /// <summary>
        /// 获取自提订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel<VerifyQueryModel>> VerifyQuery(GetPickUpOrderInfoRequest request)
        {
            ResponseModel<VerifyQueryModel> response = new ResponseModel<VerifyQueryModel>();
            if (string.IsNullOrWhiteSpace(request.PickUpCode) || request.MallID <= 0)
            {
                response.Code = -1;
                response.Message = "参数错误，自提码不能为空";
                return response;
            }
            DeliveryCoupon coupon = await OrderDetailPickUpBusiness.GetInstance.GetDeliveryCouponByCode(request.MallID, request.PickUpCode);
            if (coupon == null)
            {
                response.Code = -1;
                response.Message = "参数错误，未获取到指定自提码信息";
                return response;
            }
            Order order = null;
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            using (UnitOfWork work = new UnitOfWork())
            {
                order = await work.OrderRep.GetAsync(x => x.ID == coupon.OrderID);
                orderDetails = await work.OrderDetailRep.GetList(o => o.OrderID == coupon.OrderID && o.OrderMode == OrderMode.Order).ToListAsync();
            }
            if (order.IsOpenStockUp && order.OrderStatus == OrderStatus.Payed)
            {
                response.Code = -1;
                response.Message = "当前订单未备货，请先备货";
                return response;
            }
            ///获取自提点
            var pickUps = await OrderDetailPickUpBusiness.GetInstance.GetOrderDetailPickUp(order.ID);
            var productIds = orderDetails.Select(x => x.ProductID).Distinct().ToList();
            //获取商品图片
            var photos = await photoRep.GetListAsync(x => x.IsDefault && productIds.Contains(x.RID) && x.Type == Enum.PhotoType.ProductPhoto);
            var res = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = order.MallID, ShopID = order.ShopID, IsIgoredStatus = true });
            if (res.Code != 1)
            {
                response.Code = -1;
                response.Message = "获取商户信息失败";
                return response;
            }
            VerifyQueryModel model = GetQueryModel(order, orderDetails, pickUps, photos);
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = order.MallID,
                UserID = order.UID
            });
            if (userRes.Code != 1) {
                response.Code = -1;
                response.Message = "获取会员卡号失败："+userRes.Message;
                return response;
            }
            model.CardNo = userRes.Data?.CardNo??"";
            model.ShopName = res.Data.ShopName;
            model.ShopCode = res.Data.ShopCode;
            response.Data = model;
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <param name="pickUps"></param>
        /// <param name="photos"></param>
        /// <returns></returns>
        private VerifyQueryModel GetQueryModel(Order order, List<OrderDetail> orderDetails, List<OrderDetailPickUp> pickUps, List<Photo> photos)
        {
            VerifyQueryModel model = new VerifyQueryModel();
            List<OrderProductModel> orderProductModels = new List<OrderProductModel>();
            model.OrderNo = order.OrderNo;
            model.ShopID = order.ShopID;
            model.TotalAmount = order.TotalPrice;
            model.TotalPoints = order.TotalPoints;
            foreach (var item in orderDetails)
            {
                OrderProductModel info = ModelConverter.ConvertObject<OrderDetail, OrderProductModel>(item);
                info.Id = item.ID;
                var photo = photos.FirstOrDefault(o => o.RID == item.ProductID);
                info.TotalPrice = item.SubTotalPrice;
                info.TotalPoints = item.SubTotalPoints;

                info.Photo = photo?.Url ?? "";
                if (!string.IsNullOrWhiteSpace(info.Photo))
                {
                    info.Photo = ImageUtility.GetPhotoByUrl(info.Photo);
                }
                var pickUp = pickUps.FirstOrDefault(o => o.OrderDetailID == item.ID);
                if (pickUp != null)
                {
                    info.PickUpAddress = pickUp.ProvinceName + pickUp.CityName + pickUp.DistrictName + pickUp.Address;
                    info.PickUpExpireDate = pickUp.PickUpExpire?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    info.PickUpQuantity = pickUp.PickUpQuantity;
                    info.UnPickUpQuantity = pickUp.Quantity - pickUp.PickUpQuantity;
                    info.PickUpStartDate = pickUp.PickUpStartDate.ToString("yyyy-MM-dd HH:mm:ss");
                }
                if (item.IsAllRefund || item.IsRefunding)
                {
                    info.UnPickUpQuantity = 0;
                }
                orderProductModels.Add(info);
            }
            model.ProductList = orderProductModels;
            return model;
        }


        private readonly string OrderVerify_LockKey = "orderVerify";


        /// <summary>
        /// 自提码核销（开放平台使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<OrderPickUpResult>>> VerifyForThird(PickUpOrderVerifyRequest request)
        {
            var result = new ResponseModel<List<OrderPickUpResult>>();
            result.Data = new List<OrderPickUpResult>();
            var res = await Verify(request);
            result.Code = res.Code;
            result.Message = res.Message;
            if (res.Data == null || res.Data.Count == 0)
            {
                return result;
            }
            foreach (var item in res.Data)
            {
                var model = new OrderPickUpResult();
                model.OrderProductId = item.ID;
                model.Photo = item.Photo;
                if (!string.IsNullOrWhiteSpace(model.Photo))
                {
                    model.Photo = ImageUtility.GetPhotoByUrl(model.Photo);
                }
                model.ProductCode = item.ProductCode;
                model.ProductName = item.ProductName;
                model.ProductSpecCode = item.ProductSpecCode;
                model.PropertyValueNames = item.PropertyValueNames;
                model.PickUpResultDesc = item.PickUpStatusDesc;
                model.PickUpResult = item.PickUpResult;
                model.Quantity = item.Quantity;
                if (model.PickUpResult != 10)
                {
                    model.Quantity = 0;
                }
                result.Data.Add(model);
            }
            return result;
        }

        /// <summary>
        /// 核销（按照mp api 接口来的）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<OrderPickUpDetailM>>> Verify(PickUpOrderVerifyRequest request)
        {
            ResponseModel<List<OrderPickUpDetailM>> response = new ResponseModel<List<OrderPickUpDetailM>>();
            if (string.IsNullOrWhiteSpace(request.OrderNo) || request.MallID <= 0)
            {
                response.Code = -1;
                response.Message = "参数错误";
                return response;
            }

            bool hadLock = rep_Redis.LockeTake(request.OrderNo, OrderVerify_LockKey, 5);
            if (!hadLock)
            {
                response.Code = -1;
                response.Message = "正在操作中";
                return response;
            }
            //获取提货券实体
            DeliveryCoupon coupon = await OrderDetailPickUpBusiness.GetInstance.GetDeliveryCouponByOrderNo(request.MallID, request.OrderNo);
            var nowTime = DateTime.Now;
            //提货券数据校验
            var validityResult = DeliveryCouponValidity(coupon, nowTime);
            if (validityResult.Code != 1)
            {
                response.Message = validityResult.Message;
                response.Code = -1;
                return response;
            }
            var historyBusiness = new OrderHistoryBusiness();
            historyBusiness.AddOld(coupon.OrderID, request.OperatorID, request.Operator);
            Order order = null;
            OrderStatus orderStatus = 0;
            List<OrderDetail> orderDetail = new List<OrderDetail>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //获取订单及订单数据校验
                    var orderReulst = await GetOrderForDeliverCoupon(work, coupon.OrderID);
                    if (orderReulst.Code != (int)CodeEnum.Success)
                    {
                        response.Message = orderReulst.Message;
                        response.Code = (int)CodeEnum.Error;
                        return response;
                    }
                    order = orderReulst.Data;
                    orderDetail = work.OrderDetailRep.GetList(o => o.OrderID == order.ID && o.OrderMode == OrderMode.Order).ToList();
                }
                //拼团订单 校验
                var res = await CheckGroupOrder(order);
                if (res.Code != (int)CodeEnum.Success)
                {
                    response.Message = res.Message;
                    response.Code = (int)CodeEnum.Error;
                    return response;
                }

                var isAllCheckResult = await PickUpVerify(coupon, request.VerifyProducts, orderDetail.ToList(), request.Operator, request.OperatorID);
                if (isAllCheckResult.Code != (int)CodeEnum.Success)
                {
                    response.Message = isAllCheckResult.Message;
                    response.Code = (int)CodeEnum.Error;
                    return response;
                }
                response.Data = isAllCheckResult.Data.Item2;

                #region 自提订单 修改提货提醒任务
                ClientPickUpRemindMsgTaskBusiness.GetInstance.UpdateTask(order.MallID, order.ID, request.VerifyProducts.Select(x => x.OrderProductId).ToList());
                #endregion

                if (!isAllCheckResult.Data.Item1)
                {
                    //没有核销完需要更新一下订单得update相关信息
                    order.UpdateTime = nowTime;
                    order.Updator = request.Operator;
                    order.UpdatorID = request.OperatorID;
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        await work.OrderRep.UpdateOrderTime(order.ID, request.Operator, request.OperatorID);
                        work.Save();
                    }

                    return response;//如果没有全部核销完，将直接返回，不再执行后面的逻辑
                }

                if (coupon.UseStatus != DeliveryCouponUseStatus.Used)
                {

                    await deliveryCouponRep.UpdateOneAsync(r => r.ID == coupon.ID, r => r.Set(t => t.UsedTime, nowTime)
                                                                                 .Set(t => t.OperatorID, request.OperatorID)
                                                                                 .Set(t => t.OperatorName, request.Operator)
                                                                                 .Set(t => t.UseStatus, DeliveryCouponUseStatus.Used));
                }
                orderStatus = order.OrderStatus;

                order.OrderStatus = OrderStatus.Accomplished;
                order.LogisticsStatus = LogisticsStatus.Received;
                order.ReceiptTime = nowTime;
                order.UpdateTime = nowTime;
                order.Updator = request.Operator;
                order.UpdatorID = request.OperatorID;
                using (UnitOfWork work = new UnitOfWork())
                {
                    await work.OrderRep.UpdateOrderReceiptTime(order.ID, OrderStatus.Accomplished, LogisticsStatus.Received, request.Operator, request.OperatorID);
                    work.Save();
                }
                ///添加开票任务
                InvoiceService.GetInstance.AddInvoiceTask(order);

                historyBusiness.AddNew();

                if (!order.IsConsumed)
                {
                    #region 消费积分添加
                    if (orderStatus != OrderStatus.Accomplished && order.PayType != Mc.Mall.Enum.PayType.NoSelect && order.TotalPrice2 > 0)
                    {
                        //如何该商户开启了消费积分，则新增一条消费积分的任务表，并标识该订单为已经消费积分过(任务中标识)
                        var shopConfig = shopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                        if (shopConfig != null && shopConfig.IsConsume)
                        {
                            //创建一条消费积分任务
                            ConsumeTask consumeTask = new ConsumeTask()
                            {
                                OrderID = order.ID
                            };

                            await consumeTaskRep.InsertAsync(consumeTask);
                        }
                    }
                    #endregion
                }

                #region 推进分账任务
                BrokerageShareTask shareTask = generalBrokerageShareTaskRep.ProcessTask(order.ID, DateTime.Now);
                //如果没有分账任务时才需要去做交易分账解冻，否则就会重复解冻导致问题
                if (shareTask == null)
                {
                    #region 交易分账解冻
                    TradeRebateBusiness.GetInstance.CreateTradeRebateThawTask(order);
                    #endregion
                }
                #endregion

                #region 分佣佣金解冻

                DistributionBusiness.GetInstance.AddDisReleaseTasks(order.ID, DateTime.Now);
                #endregion
                return response;

            }
            catch (Exception ex)
            {
                response.Code = 9999;
                response.Message = "接口异常：" + ex.Message;
                return response;
            }
            finally
            {
                rep_Redis.LockRelease(request.OrderNo, OrderVerify_LockKey);
            }
        }

        /// <summary>
        /// 添加核销记录 并判断当前订单是否全部核销完
        /// </summary>
        /// <param name="deliveryCouponID"></param>
        /// <param name="orderId"></param>
        /// <param name="orderDetailIds"></param>
        /// <param name="orderDetails"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private async Task<ResponseModel<Tuple<bool, List<OrderPickUpDetailM>>>> PickUpVerify(DeliveryCoupon deliveryCoupon, List<VerifyProductMv> verifyProducts, IEnumerable<OrderDetail> orderDetails, string userName, long userId)
        {
            var result = new ResponseModel<Tuple<bool, List<OrderPickUpDetailM>>>();
            if (verifyProducts.Count == 0)
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = "核销商品不能为空";
                return result;
            }
            var _list = new List<OrderPickUpDetailM>();
            var orderDetailIds = verifyProducts.Select(x => x.OrderProductId).ToList();
            List<OrderDetailPickUp> orderDetailPickUpList = new List<OrderDetailPickUp>();
            var orderDetailPickUp = await OrderDetailPickUpRep.GetListAsync(o => o.OrderID == deliveryCoupon.OrderID) ?? new List<OrderDetailPickUp>();
            var productIds = orderDetails.Select(x => x.ID).Distinct().ToList();
            var productPickUpConfigs = ProductPickUpConfigBusiness.GetInstance.GetList(productIds);
            var ids = productPickUpConfigs.Select(o => o.StorePickUpConfigID);
            var storePickUpConfigs = await storePickUpConfigRepo.GetListAsync(o => ids.Contains(o.ID)) ?? new List<StorePickUpConfig>();
            _list = OrderDeatilConvert(orderDetails.Where(o => orderDetailIds.Contains(o.ID)).ToList(), orderDetails.FirstOrDefault().OrderID, deliveryCoupon, verifyProducts);

            List<ImsPickUpMessageTask> taskList = new List<ImsPickUpMessageTask>();
            List<DeliveryLog> logs = new List<DeliveryLog>();
            foreach (var item in verifyProducts)
            {
                var _listInfo = _list.FirstOrDefault(o => o.ID == item.OrderProductId);
                var pickUpInfo = orderDetailPickUp.FirstOrDefault(o => o.OrderDetailID == item.OrderProductId) ?? new OrderDetailPickUp();
                if (pickUpInfo.PickUpStatus == PickUpStatusEnum.Used)
                {
                    _listInfo.PickUpStatusDesc = "重复验证";
                    _listInfo.PickUpResult = 11;
                    continue;
                }
                else if (pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpireRefound || pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpireRefounding)
                {
                    _listInfo.PickUpStatusDesc = "超时逾期";
                    _listInfo.PickUpResult = 12;
                    continue;
                }
                else if (_listInfo.Quantity - _listInfo.BackQuantity < item.Quantity)
                {
                    //result.Code = (int)CodeEnum.Error;
                    //result.Message = $"{_listInfo.ProductName}-{_listInfo.PropertyValueNames}:验证数量超过待验证数量";
                    _listInfo.PickUpStatusDesc = "验证数量超过待验证数量";
                    _listInfo.PickUpResult = 13;
                    continue;
                }
                else if (pickUpInfo.Quantity - pickUpInfo.PickUpQuantity < item.Quantity)
                {
                    //result.Code = (int)CodeEnum.Error;
                    //result.Message = $"{_listInfo.ProductName}-{_listInfo.PropertyValueNames}:验证数量超过待验证数量";
                    _listInfo.PickUpStatusDesc = "验证数量超过待验证数量";
                    _listInfo.PickUpResult = 13;
                    continue;
                }
                else if (_listInfo.TimeShowType == 1)
                {
                    //result.Code = (int)CodeEnum.Error;
                    //result.Message = $"{_listInfo.ProductName}-{_listInfo.PropertyValueNames}:提货时间未到，不能提货";
                    _listInfo.PickUpStatusDesc = "提货时间未到，不能提货";
                    _listInfo.PickUpResult = 14;
                    continue;
                }
                var orderDetail = orderDetails.FirstOrDefault(o => o.ID == item.OrderProductId);
                if (orderDetail.Quantity - orderDetail.BackQuantity <= 0)
                {
                    //result.Code = (int)CodeEnum.Error;
                    //result.Message = $"{_listInfo.ProductName}-{_listInfo.PropertyValueNames}:当前商品已无可用数量";
                    _listInfo.PickUpStatusDesc = "当前商品已无可提货数量";
                    _listInfo.PickUpResult = 15;
                    continue;
                }
                pickUpInfo.OrderDetailID = item.OrderProductId;
                pickUpInfo.OrderID = orderDetail.OrderID;
                pickUpInfo.MallID = orderDetail.MallID;
                pickUpInfo.ProductID = orderDetail.ProductID;
                pickUpInfo.PropertyValueIds = orderDetail.PropertyValueIds;
                pickUpInfo.ShopID = orderDetail.ShopID;
                pickUpInfo.PickUpEndDate = DateTime.Now;
                pickUpInfo.PickUpStartDate = pickUpInfo.ID == 0 ? DateTime.Now : pickUpInfo.PickUpStartDate;
                pickUpInfo.Quantity = orderDetail.Quantity - orderDetail.BackQuantity;
                pickUpInfo.PickUpQuantity += item.Quantity;
                //如果没有全部验证完 状态为部分核销
                pickUpInfo.PickUpStatus = pickUpInfo.Quantity == pickUpInfo.PickUpQuantity ? PickUpStatusEnum.Used : (pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpirePartComplete || pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpireComplete) ? PickUpStatusEnum.ExpirePartComplete : PickUpStatusEnum.PartUsed;
                pickUpInfo.UpdateTime = DateTime.Now;
                pickUpInfo.Updator = userName;
                pickUpInfo.UpdatorID = userId;
                pickUpInfo.DeliveryCouponID = deliveryCoupon.ID;
                if (pickUpInfo.ID == 0)
                {
                    var productPickUpConfig = productPickUpConfigs.FirstOrDefault(x => x.ProductID == orderDetail.ProductID) ?? new ProductPickUpConfig();
                    var storePickUpConfig = storePickUpConfigs.FirstOrDefault(x => x.ID == productPickUpConfig.StorePickUpConfigID) ?? new StorePickUpConfig();
                    pickUpInfo.StorePickUpConfigID = storePickUpConfig?.ID ?? 0;
                    GetAreas(pickUpInfo, storePickUpConfig);
                }
                //如单个订单明细已核销完，需更新PickUpCompleteDate时间
                if (pickUpInfo.Quantity == pickUpInfo.PickUpQuantity)
                {
                    pickUpInfo.PickUpCompleteDate = DateTime.Now;
                }
                pickUpInfo.PickUpRecords.Add(new PickUpRecord
                {
                    CreateTime = DateTime.Now,
                    Creator = userName,
                    CreatorID = userId,
                    Quantity = pickUpInfo.PickUpQuantity,
                    PickUpAddress = pickUpInfo.ProvinceName + pickUpInfo.CityName + pickUpInfo.DistrictName + pickUpInfo.Address
                });

                if (pickUpInfo.CreatorID == 0)
                {
                    pickUpInfo.CreateTime = DateTime.Now;
                    pickUpInfo.Creator = userName;
                    pickUpInfo.CreatorID = userId;
                }
                orderDetailPickUpList.Add(pickUpInfo);
                _listInfo.PickUpStatusDesc = "核销成功";
                _listInfo.PickUpResult = 10;
                //ims 消息
                GetImsMessageTask(deliveryCoupon.UID, item.Quantity, orderDetail, taskList);

                //添加提货日志
                var log = new DeliveryLog
                {
                    DeliveryCouponID = deliveryCoupon.ID,
                    MallID = deliveryCoupon.MallID,
                    ShopID = deliveryCoupon.ShopID,
                    OperationTime = DateTime.Now,
                    OperationType = DeliveryOperationType.VerifyCoupon,
                    OperatorID = userId,
                    OperatorName = userName,
                    OrderDetailID = orderDetail.ID,
                    OrderID = orderDetail.OrderID,
                    Quantity = item.Quantity,
                };
                log.GetRemark();
                logs.Add(log);
            }

            if (orderDetailPickUp.Count() == 0)
            {
                await OrderDetailPickUpRep.InsertBatchAsync(orderDetailPickUpList);
                orderDetailPickUp.AddRange(orderDetailPickUpList);
            }
            else
            {
                foreach (var item in orderDetailPickUpList)
                {
                    await OrderDetailPickUpRep.UpdateOneAsync(o => o.ID == item.ID, item);
                }

            }
            if (taskList.Count > 0)
            {
                await imsPickUpMessageTaskRep.InsertBatchAsync(taskList);
            }

            if (logs.Count > 0)
            {
                await deliveryLogsRep.InsertBatchAsync(logs);
            }
            //已核销数量等于订单明细的总数量
            if (orderDetailPickUp.Sum(o => o.PickUpQuantity) == orderDetails.Sum(o => o.Quantity - o.BackQuantity))
            {
                result.Data = new Tuple<bool, List<OrderPickUpDetailM>>(true, _list);
                return result;
            }

            result.Data = new Tuple<bool, List<OrderPickUpDetailM>>(false, _list);
            return result;
        }

        /// <summary>
        /// 获取自提订单列表
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        private List<OrderPickUpDetailM> OrderDeatilConvert(IEnumerable<OrderDetail> orderDetails, long orderID, DeliveryCoupon deliveryCoupon, List<VerifyProductMv> verifyProducts = null)
        {
            var data = JsonConvert.DeserializeObject<List<OrderPickUpDetailM>>(JsonConvert.SerializeObject(orderDetails));
            var productIds = data.Select(o => o.ProductID);
            //获取商品图片
            var photos = photoRep.GetList(x => x.IsDefault && productIds.Contains(x.RID) && x.Type == Enum.PhotoType.ProductPhoto);
            ///获取自提点
            var pickUps = OrderDetailPickUpRep.GetList(o => o.OrderID == orderID);
            var ids = pickUps.Select(o => o.StorePickUpConfigID);

            foreach (var item in orderDetails)
            {
                var info = data.FirstOrDefault(o => o.ID == item.ID);
                var photo = photos.FirstOrDefault(o => o.RID == item.ProductID);
                info.SalePrice = Math.Floor((100 * item.SubTotalPrice / item.Quantity)) / 100;
                info.Photo = photo?.Url ?? "";
                //info.Quantity = item.Quantity - item.BackQuantity;
                var pickUp = pickUps.FirstOrDefault(o => o.OrderDetailID == item.ID);
                var statusList = new List<PickUpStatusEnum> {
                        PickUpStatusEnum.ExpirePartComplete,
                        PickUpStatusEnum.ExpirePartRefound,
                        PickUpStatusEnum.PartUsed,
                        PickUpStatusEnum.UnUse
                    };
                if (pickUp != null)
                {
                    info.PickUpAddress = pickUp.ProvinceName + pickUp.CityName + pickUp.DistrictName + pickUp.Address;
                    info.PickUpStatus = pickUp.PickUpStatus;
                    info.PickUpExpireDate = pickUp.PickUpExpire?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    info.PickUpQuantity = pickUp.PickUpQuantity;
                    info.Quantity = pickUp.Quantity;
                    info.PickUpStartDate = pickUp.PickUpStartDate.ToString("yyyy-MM-dd HH:mm:ss");
                    info.TimeShowType = statusList.IndexOf(pickUp.PickUpStatus) > -1 ? (pickUp.PickUpStartDate > DateTime.Now ? 1 : 2) : 3;
                }
                else
                {
                    switch (deliveryCoupon.UseStatus)
                    {
                        case DeliveryCouponUseStatus.NotUse:
                            break;
                        case DeliveryCouponUseStatus.Out:
                            info.PickUpStatus = PickUpStatusEnum.ExpireCompleting;
                            break;
                        case DeliveryCouponUseStatus.UnUse:
                            info.PickUpStatus = PickUpStatusEnum.UnUse;
                            break;
                        case DeliveryCouponUseStatus.Used:
                            info.PickUpStatus = PickUpStatusEnum.Used;
                            break;
                        default:
                            break;
                    }
                    info.PickUpStartDate = "";
                    info.TimeShowType = statusList.IndexOf(pickUp.PickUpStatus) > -1 ? 2 : 3;
                }

                //核销成功后展示核销数量
                if (verifyProducts != null)
                {
                    info.Quantity = verifyProducts.FirstOrDefault(z => z.OrderProductId == item.ID)?.Quantity ?? 0;
                    info.BackQuantity = 0;
                }
            }

            return data;
        }

        /// <summary>
        /// 获取省市区
        /// </summary>
        /// <param name="pickUpInfo"></param>
        /// <param name="storePickUpConfig"></param>
        private void GetAreas(OrderDetailPickUp pickUpInfo, StorePickUpConfig storePickUpConfig)
        {
            var pid = storePickUpConfig.ProvinceID;
            var cid = storePickUpConfig.CityID;
            var did = storePickUpConfig.DistrictID;
            var regions = regionRep.GetList(o => pid == o.ID || cid == o.ID || did == o.ID);
            pickUpInfo.ProvinceID = pid;
            pickUpInfo.ProvinceName = regions.FirstOrDefault(o => o.ID == pid)?.Name ?? "";
            pickUpInfo.CityID = cid;
            pickUpInfo.CityName = regions.FirstOrDefault(o => o.ID == cid)?.Name ?? "";
            pickUpInfo.DistrictID = did;
            pickUpInfo.DistrictName = regions.FirstOrDefault(o => o.ID == did)?.Name ?? "";
        }

        public void GetImsMessageTask(long userId, int pickUpQuantity, OrderDetail orderDetail, List<ImsPickUpMessageTask> taskList)
        {
            PickUpSeccessedMv model = new PickUpSeccessedMv
            {
                MallID = orderDetail.MallID,
                OrderID = orderDetail.OrderID,
                ShopID = orderDetail.ShopID,
                UserID = userId,
                PickUpEndDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                PickUpQuantity = pickUpQuantity,
                ProductName = orderDetail.ProductName,
                SalePrice = orderDetail.Price * (orderDetail.Quantity - orderDetail.BackQuantity),
                Points = (decimal)orderDetail.SubTotalPoints2,
                Price = (decimal)orderDetail.SubTotalPrice2

            };
            taskList.Add(new ImsPickUpMessageTask
            {
                IMSMessageType = IMSMessageType.PickUpSuccessed,
                CreateTime = DateTime.Now,
                JsonStr = JsonConvert.SerializeObject(model),
                MallID = orderDetail.MallID,
                UpdateTime = DateTime.Now,
                Status = Mc.Mall.Enum.Status.Normal
            }); ;
        }

        /// <summary>
        /// 拼团订单只有在拼团成功的时候才可以核销或受理备货申请退款
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CheckGroupOrder(Order order)
        {
            var result = new ResponseModel();
            if (order.OrderType != OrderType.Group)
            {
                return result;
            }
            var groupJoinItem = await groupJoinRep.GetAsync(o => o.OrderNo == order.OrderNo);
            if (groupJoinItem == null)
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单信息有误";
                return result;
            }
            if (groupJoinItem.JoinStatus != JoinStatus.Success)
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单入团失败";
                return result;
            }
            var gOrder = groupOrderRep.Get(o => o.GroupOrderNo == groupJoinItem.GroupOrderNo);
            if (gOrder == null)
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单信息有误";
                return result;
            }
            string str = string.Empty;
            switch (gOrder.GroupOrderStatus)
            {
                case GroupOrderStatus.None:
                    str = "该订单是拼团订单，该单信息有误";
                    break;
                case GroupOrderStatus.Success:
                    str = string.Empty;
                    break;
                case GroupOrderStatus.Request:
                    str = "该订单是拼团订单，该单未开团";
                    break;
                case GroupOrderStatus.OnGrouping:
                    str = "该订单是拼团订单，该单正在拼团中";
                    break;
                case GroupOrderStatus.Failed:
                    str = "该订单是拼团订单，该单拼团失败";
                    break;
                case GroupOrderStatus.SystemClose:
                    str = "该订单是拼团订单，该单系统已关闭";
                    break;
                default:
                    str = string.Empty;
                    break;
            }
            if (!string.IsNullOrEmpty(str))
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = str;
                return result;
            }

            return result;
        }

        /// <summary>
        /// 提货券核销获取订单信息
        /// </summary>
        /// <returns></returns>
        private async Task<ResponseModel<Order>> GetOrderForDeliverCoupon(UnitOfWork work, long orderId)
        {
            var result = new ResponseModel<Order>();
            Order order = await work.OrderRep.GetAsync(orderId);
            if (order == null)
            {
                result.Message = "未找到提货券对应的订单信息";
                result.Code = (int)CodeEnum.Error;
                return result;
            }
            if (order.IsAllRefund)
            {
                result.Message = "该提货券对应的订单已经退款";
                result.Code = (int)CodeEnum.Error;
                return result;
            }
            if (order.IsRefunding)
            {
                result.Message = "该提货券对应的订单退款中";
                result.Code = (int)CodeEnum.Error;
                return result;
            }
            if (order.OrderStatus == OrderStatus.AuditClose || order.OrderStatus == OrderStatus.SystemClose)
            {
                result.Message = "该提货券对应的订单已经关闭";
                result.Code = (int)CodeEnum.Error;
                return result;
            }
            if (order.IsOpenStockUp && order.OrderStatus != OrderStatus.Accepted && order.OrderStatus != OrderStatus.Accomplished)
            {
                result.Message = "该订单还没有备货，请先备货";
                result.Code = (int)CodeEnum.Error;
                return result;
            }

            result.Data = order;
            return result;

        }

        /// <summary>
        /// 提货券核销接口数据验证
        /// </summary>
        /// <param name="coupon"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private ResponseModel DeliveryCouponValidity(DeliveryCoupon coupon, DateTime nowTime)
        {
            var result = new ResponseModel();
            if (coupon == null)
            {
                result.Message = "提货券不存在";
                result.Code = -1;
                return result;
            }
            if (coupon.StartValidityTime > nowTime)
            {
                result.Message = string.Format("{0} 的提货券还未生效，生效时间：{1}", coupon.OrderNo + "-" + coupon.Name, coupon.StartValidityTime.ToLocalTime().ToString("yyyy/M/d HH:mm"));
                result.Code = -1;
                return result;
            }
            if (coupon.UseStatus == DeliveryCouponUseStatus.Out || coupon.EndValidityTime < nowTime)
            {
                result.Message = string.Format("{0} 的提货券已过期", coupon.OrderNo + "-" + coupon.Name);
                result.Code = -1;
                return result;
            }
            if (coupon.UseStatus == DeliveryCouponUseStatus.Used)
            {
                result.Message = string.Format("{0} 的提货券已使用", coupon.OrderNo + "-" + coupon.Name);
                result.Code = -1;
                return result;
            }
            if (coupon.UseStatus == DeliveryCouponUseStatus.NotUse)
            {
                result.Message = string.Format("{0} 的提货券不可用", coupon.OrderNo + "-" + coupon.Name);
                result.Code = -1;
                return result;
            }
            return result;
        }


        /// <summary>
        /// 已发货的订单超时后自动完成 已迁移至 orderNewService中
        /// </summary>
        /// <param name="sentOutOrder"></param>
        public void CompleteOrder(Order sentOutOrder, bool needInvoice)
        {
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(sentOutOrder.ID);
            }
            if (order == null)
            {
                _logger.Error("订单完成失败，未查询到指定订单");
                return;
            }

            var historySerivce = new OrderHistoryService();
            historySerivce.AddOld(order.ID);
            order.OrderStatus = OrderStatus.Accomplished;
            order.LogisticsStatus = LogisticsStatus.Received;
            order.UpdateTime = DateTime.Now;
            order.ReceiptTime = DateTime.Now;
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.Update(order);
                work.Save();
            }
            historySerivce.AddNew();

            #region 消费积分添加

            if (order.PayType != PayType.NoSelect && order.TotalPrice2 > 0 && sentOutOrder.OrderType != OrderType.CustomTastWineBoxDeposit)
            {
                //创建一条消费积分任务
                var shopConfig = ShopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                if (shopConfig.IsConsume)
                {
                    //创建一条消费积分任务
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = order.ID
                    };
                    ConsumeTaskRep.Insert(consumeTask);
                }
            }

            #endregion

            #region 分佣佣金解冻任务
            AddDisReleaseTasks(order.ID);
            #endregion

            #region 推进订单分账
            BrokerageShareTask shareTask = generalBrokerageShareTaskRep.ProcessTask(order.ID, order.ReceiptTime.Value);
            //如果没有分账任务时才需要去做交易分账解冻，否则就会重复解冻导致问题
            if (shareTask == null)
            {
                #region 交易分账解冻
                CreateTradeRebateThawTask(order);
                #endregion
            }
            #endregion

            if (!CustomHelper.IsCustomOrder(order.OrderType) && needInvoice)
            {
                ///添加开票任务
                InvoiceService.GetInstance.AddInvoiceTask(order);
            }

            if (order.DeliverType == DeliverType.Logistics)
            {
                var model = new OrderConfirmReceiptMv(order.MallID, order.ShopID, order.UID, order.OrderNo, order.TotalPrice3, order.ReceiptTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1);
                ImsPickUpMessageTask task = new ImsPickUpMessageTask
                {
                    IMSMessageType = IMSMessageType.OrderConfirmReceipt,
                    CreateTime = DateTime.Now,
                    JsonStr = JsonConvert.SerializeObject(model),
                    MallID = 0,
                    UpdateTime = DateTime.Now,
                    Status = Mc.Mall.Enum.Status.Normal
                };

                imsPickUpMessageTaskRep.Insert(task);
            }
        }


        /// <summary>
        /// 创建分账交易解冻任务
        /// </summary>
        /// <param name="order"></param>
        private void CreateTradeRebateThawTask(Order order)
        {
            if (string.IsNullOrEmpty(order.TradeRebateNo) == false)
            {
                #region 分账交易单解冻


                Order unDisposeOrders = null;
                using (UnitOfWork work = new UnitOfWork())
                {
                    unDisposeOrders = work.OrderRep.Get(x => x.ID != order.ID && x.TradeRebateNo == order.TradeRebateNo
                    && (x.ReceiptTime.HasValue == false && x.LogisticsStatus != LogisticsStatus.Received && x.IsAllRefund == false));
                }
                //找到该商户维度下 没有确认收货且没有全额退款的 订单
                if (unDisposeOrders == null)
                {
                    #region 创建一条解冻任务
                    TradeRebateThawTask thawTask = new TradeRebateThawTask()
                    {
                        TradeRebateNo = order.TradeRebateNo,
                        OrderTradeID = order.OrderTradeID,
                    };
                    ///券订单 读取商户券解冻配置
                    if (order.DeliverType == DeliverType.Coupon)
                    {
                        var orderExpand = orderExpandRep.Get(x => x.MallID == order.MallID && x.OrderID == order.ID) ?? new OrderExpand();
                        //如果是券核销时 解冻则不添加解冻任务
                        if (orderExpand.ThawType == ThawTypeEnum.CouponVerify)
                        {
                            return;
                        }
                        if (orderExpand.ThawType == ThawTypeEnum.OrderComplete)
                        {

                            CouponOrderThawTaskService.GetInstance.InsertTask(order.MallID, order.ID, orderExpand);
                            return;
                        }

                    }
                    trThawTaskRep.Insert(thawTask);
                    #endregion
                }

                #endregion
            }
        }

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        /// <param name="orderID"></param>
        public void AddDisReleaseTasks(long orderID)
        {
            //获取该订单下，待发放的分销订单
            var dOrder = disOrderRepo.Get(x => x.OrderID == orderID);
            if (dOrder == null)
            {
                //放到任务中进行补偿
                AddDistributionMakeUpTask(orderID);
                return;//不存在，则说明无须解冻
            }

            var dTradeList = disTradeRepo.GetList(x => x.DOrderNo == dOrder.DOrderNo && x.DTradeStatus == Enum.DTradeStatus.UnRelease);
            if (dTradeList.Count == 0)
            {
                //放到任务中进行补偿 
                AddDistributionMakeUpTask(orderID);
                return;//不存在，则说明无须解冻
            }


            #region 查找分销订单明细 以及券明细
            var couponOrderDetails = couponOrderDetailRep.GetCanRefundOrderIds(x => x.OrderID == orderID);
            var orderDetailIds = couponOrderDetails.Select(x => x.OrderDetailID).ToList();
            var disOrderDetails = distributionOrderDetailRep.GetDTradeNos(t => t.OrderID == orderID && t.IsValid && orderDetailIds.Contains(t.OrderDetailID) && t.DOrderDetailType == DOrderDetailType.Order);
            #endregion

            foreach (var dTrade in dTradeList)
            {
                //判断订单是否为电子券以及未自动退与随意退  如果电子券订单 未开启自动退或随意退 则立马解冻分销资金
                var disOrderDetail = disOrderDetails.FirstOrDefault(x => x.DTradeNo == dTrade.DTradeNo);
                bool releaseNow = disOrderDetail != null;
                if (releaseNow)
                {
                    var couponOrderDetail = couponOrderDetails.FirstOrDefault(x => x.OrderDetailID == disOrderDetail.OrderDetailID);
                    releaseNow = couponOrderDetail != null && !couponOrderDetail.AnyRefund && !couponOrderDetail.ExpireAutoRefund;
                }
                var freeTime = releaseNow ? DateTime.Now.AddDays(-15) : DateTime.Now;
                disReleaseTaskRepo.AddTask(dTrade.ID, freeTime);
            }
        }

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="orderId"></param>
        private void AddDistributionMakeUpTask(long orderId)
        {
            var entity = new DistributionMakeUpTask();
            entity.OrderID = orderId;
            entity.IsSuccess = false;
            disMakeUpTaskRep.Insert(entity);
        }
    }
}
