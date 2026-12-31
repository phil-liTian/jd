using Mc.ClientUser.Service.ContractModel;
using Mc.Common.Service.Client;
using Mc.Common.Service.ContractModel;
using Mc.Coupon.API.Client;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mobile.API.Util.Filters;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.ContractModel.Coupon;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.Order;
using Mc.Tuan.API.ContractModel.TuanDetail;
using Mc.Tuan.API.Util;
using Mc.Tuan.Code;
using Mc.Tuan.Const;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Enum.Order;
using Mc.Tuan.Service;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using CardVoucherType = Mc.CouponCenter.Enum.CardVoucherType;
using ListResponse = Mc.Tuan.API.ContractModel.Order.ListResponse;
using State = Mc.CouponCenter.Enum.State;
using UseCouponState = Mc.CouponCenter.Enum.UseCouponState;

namespace Mc.Tuan.API.Controllers
{
    /// <summary>
    /// 团购订单
    /// </summary>
    public class OrderController : BaseApiController
    {
        IOrderPayService _orderPayService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderPayService>();
        IOrderCommonService _orderCommonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
        IOrderRefundService _orderRefundService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRefundService>();
        //IMallService _mallService = GlobalAppContext.ServiceProvider.GetRequiredService<IMallService>();
        ITuanSettingService _tuanSettingService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanSettingService>();
        ITuanQueryService _tuanQueryService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
        IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        private MallService mallService = new MallService();
        IUserRiskService userRiskService = SingleInstance<UserRiskService>.Instance;


        /// <summary>
        /// 创建订单
        /// todo:这个方法尽快去掉，现在应该用不到了
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<CreateResponse> Create(CreateRequest request)
        {
            //todo 幂等性检查 request._R
            if (request == null)
                return new CreateResponse { Code = (int)APIResponseCode.OrderCreateRequestEmpty, Message = APIResponseCode.OrderCreateRequestEmpty.GetDesc() };
            var captchResult = await CheckCaptch(request);
            if (captchResult.Code != (int)APIResponseCode.Success)
                return captchResult;
            List<KeyValuePair<string, DateTime>> eventTimes = null;
            if (request._diag)
                eventTimes = DiagnoseHelper.CreateEventTimes();
            request.UserId = UID;
            var res = await _orderPayService.CreateOrderAsync(request, eventTimes);
            if (res.Code == (int)APIResponseCode.Success)
            {
                return new CreateResponse
                {
                    Code = res.Code,
                    Message = request._diag ? DiagnoseHelper.PrintEventTimes(eventTimes) : res.Message,
                    Data = new CreateModel { OrderId = res.Data.ID }
                };
            }
            else
            {
                return new CreateResponse { Code = res.Code, Message = res.Message };
            }
        }

        /// <summary>
        /// 创建订单(支付中心版接口)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<CreateResponse> CreateNew(CreateRequest request)
        {
            try
            {
                if (request == null)
                {
                    return new CreateResponse
                    {
                        Code = (int)APIResponseCode.OrderCreateRequestEmpty,
                        Message = APIResponseCode.OrderCreateRequestEmpty.GetDesc()
                    };
                }

                if (!MutilMallFilter.checkMall(request.MallId, Request))
                {
                    return new CreateResponse() { Code = APIResponseCode.SourceForbidden.GetValue(), Message = APIResponseCode.SourceForbidden.GetDesc() };
                }

                //先判断团购库存是否还有
                var tuan = await _tuanQueryService.GetTuanAsync(request.TuanId, true);
                //由于拼团库存处理方式为库存一次性库存扣减，所以不能通过剩余库存处理
                if (tuan.Type != TuanType.Group)
                {
                    if (tuan.Stock < 1)
                    {
                        //此团购已售罄
                        return new CreateResponse
                        {
                            Code = (int)APIResponseCode.TuanSaleout,
                            Message = APIResponseCode.TuanSaleout.Description()
                        };
                    }
                    // 判断  团购 支持积分抵扣 积分大于0 且
                    if (tuan.Type == TuanType.Common && tuan.IsAllowScoreDeduct && tuan.TuanPayScore > 0 && tuan.IsAllowDynamicDeduct.HasValue && !tuan.IsAllowDynamicDeduct.Value)
                    {
                        var _mess = "此团购仅支持混合支付"; 
                        decimal _scorePrice = 0;
                        if (!request.IsUseScroe)
                        {
                            return new CreateResponse
                            {
                                Code = (int)APIResponseCode.ScoreDeductFailed,
                                Message = _mess
                            };
                        }
                        // 未开启会员优惠的情况下才去做判断
                        if (!tuan.IsOpenMemberLevelDiscount)
                        {
                            if (string.IsNullOrWhiteSpace(request.ScorePrice))
                            {
                                return new CreateResponse
                                {
                                    Code = (int)APIResponseCode.ScoreDeductFailed,
                                    Message = _mess
                                };
                            }
                            if (!decimal.TryParse(request.ScorePrice, out _scorePrice))
                            {
                                return new CreateResponse
                                {
                                    Code = (int)APIResponseCode.ScoreDeductFailed,
                                    Message = _mess
                                };
                            }
                            var _TuanPayAmount = request.TuanPrice * request.Count - _scorePrice;
                            if (_TuanPayAmount < 0)
                            {
                                return new CreateResponse
                                {
                                    Code = (int)APIResponseCode.ScoreDeductFailed,
                                    Message = _mess
                                };
                            }
                            // 团购 需要支付积分，动态积分未打开 
                            if (request.UsedScore < 1 || (request.UsedScore != tuan.TuanPayScore * request.Count) || (Math.Round(tuan.TuanPayAmount * request.Count, 2) != Math.Round(_TuanPayAmount, 2)))
                            {
                                return new CreateResponse
                                {
                                    Code = (int)APIResponseCode.ScoreDeductFailed,
                                    Message = _mess
                                };
                            }
                        }
                        /*else
                        {
                            if(tuan.PaidMemberCardDiscount!= null && tuan.PaidMemberCardDiscount.Count > 0)
                            {

                            }
                            if(tuan.MallCardDiscount != null)
                            {

                            }
                        }*/
                    }
                    //限流要求
                    string tuanLimitCacheKey = string.Format(CacheConst.TuanLimitCacheKey, request.TuanId);
                    //限流数-1，准备按需要测试，如果当前没有缓存，是否可以进去，目前看起来，如果没有数据，会直接下单失败
                    if (!string.IsNullOrEmpty(distributedCache.Get(tuanLimitCacheKey)) && distributedCache.Decre(tuanLimitCacheKey, 1) < 0)
                    {
                        //此流量超过上限
                        return new CreateResponse
                        {
                            Code = (int)APIResponseCode.CreateOrderLimited,
                            Message = APIResponseCode.CreateOrderLimited.Description()
                        };
                    }
                }

                List<KeyValuePair<string, DateTime>> eventTimes = null;
                var captchResult = await CheckCaptch(request);
                if (captchResult.Code != (int)APIResponseCode.Success)
                {
                    return captchResult;
                }
                if (request._diag)
                {
                    eventTimes = DiagnoseHelper.CreateEventTimes();
                }
                var orderIp = GetClientRealIpAddress();
                if (!string.IsNullOrEmpty(orderIp))
                {
                    if (orderIp.Length > 32)
                    {
                        orderIp = orderIp.Substring(0,32);
                    }
                }
                request.UserId = UID;
                var res = await _orderPayService.CreateOrderForPayCenterAsync(request, eventTimes, orderIp: orderIp);
                userRiskService.AnalysisResponse(request.MallId, request.UserId, res.Code);
                if (res.Code == (int)APIResponseCode.Success)
                {
                    var order = res.Data;
                    bool isFullScorePayment = false;
                    if (order.TotalPrice > 0 && order.PayCash <= 0 && order.UsedScore > 0)
                    {
                        isFullScorePayment = true;
                    }
                    return new CreateResponse
                    {
                        Code = res.Code,
                        Message = request._diag ? DiagnoseHelper.PrintEventTimes(eventTimes) : res.Message,
                        Data = new CreateModel
                        {
                            OrderId = res.Data.ID,
                            PayOrderCreated = res.Data.PayOrderCreated,
                            IsFullScorePayment = isFullScorePayment,
                            PayOrderId = res.Data.PayOrderId
                        }
                    };
                }
                else
                {
                    return new CreateResponse { Code = res.Code, Message = res.Message };
                }
            }
            catch (Exception ex)
            {
                return new CreateResponse { Code = 501, Message = ex.ToString() };
            }

        }

        /// <summary>
        /// 刷新图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CaptchResponse> RefreshCaptch(CaptchRequest request)
        {
            if (request == null)
                return ResponseBuilder.CreateCustomResponse<CaptchResponse>(APIResponseCode.CaptchRequestEmpty);
            var captch = await NewCaptch(request.MallId);
            return ResponseBuilder.CreateCustomResponse<CaptchResponse, CaptchModel>(APIResponseCode.Success, new CaptchModel
            {
                Captch = captch.Data.Image,
                CaptchKey = captch.Data.Keyword,
            });
        }

        /// <summary>
        /// 校验验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        async Task<CreateResponse> CheckCaptch(CreateRequest request)
        {
            var config = await _tuanQueryService.GetGlobalConfig(request.MallId);
            if (config == null)
                return ResponseBuilder.CreateCustomResponse<CreateResponse>(APIResponseCode.Success);
            if (!config.Captch && !config.CaptchForFlash && !config.CaptchForGroup)
                return ResponseBuilder.CreateCustomResponse<CreateResponse>(APIResponseCode.Success);

            bool needCaptch = false;
            //团购可以使用缓存，因为这边只是判断类型
            var tuan = await _tuanQueryService.GetTuanAsync(request.TuanId, true);
            switch (tuan.Type)
            {
                case Enum.TuanType.Common:
                    needCaptch = config.Captch;
                    break;
                case Enum.TuanType.Flash:
                    needCaptch = config.CaptchForFlash;
                    break;
                case Enum.TuanType.Group:
                    needCaptch = config.CaptchForGroup;
                    break;
                default:
                    throw new NotImplementedException("CheckCaptch");
            }
            if (!needCaptch)
                return ResponseBuilder.CreateCustomResponse<CreateResponse>(APIResponseCode.Success);

            if (string.IsNullOrEmpty(request.Captch))
            {
                var vcodeResult = await NewCaptch(request.MallId);
                return ResponseBuilder.CreateCustomResponse<CreateResponse, CreateModel>(APIResponseCode.NeedCaptch, new CreateModel()
                {
                    CaptchKey = vcodeResult.Data.Keyword,
                    Captch = vcodeResult.Data.Image,
                });
            }
            CheckVCodeRequest checkRequest = new CheckVCodeRequest();
            checkRequest.Keyword = request.CaptchKey;
            checkRequest.MallID = request.MallId;
            checkRequest.Scene = MobileType.BuyTuan;
            checkRequest.Type = 2;
            checkRequest.VCode = request.Captch;
            var checkResult = await CommonServiceClient.GetInstance.CheckVCodeSSAsync(checkRequest);
            if (checkResult.Code != (int)APIResponseCode.Success)
            {
                //校验不通过，生成新的图形验证码
                var vcodeResult = await NewCaptch(request.MallId);
                return ResponseBuilder.CreateCustomResponse<CreateResponse, CreateModel>(APIResponseCode.InvalidCaptch, new CreateModel()
                {
                    CaptchKey = vcodeResult.Data.Keyword,
                    Captch = vcodeResult.Data.Image,
                });
            }

            return ResponseBuilder.CreateCustomResponse<CreateResponse>(APIResponseCode.Success);
        }
        /// <summary>
        /// 生成新验证码
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        async Task<GetVCodeResponse> NewCaptch(long mallId)
        {
            GetVCodeRequest vcodeRequest = new GetVCodeRequest();
            vcodeRequest.Width = 75;
            vcodeRequest.Height = 24;
            vcodeRequest.MallID = mallId;
            vcodeRequest.Scene = MobileType.BuyTuan;
            vcodeRequest.Type = 2;
            var vcodeResult = await CommonServiceClient.GetInstance.GetVCodeAsync(vcodeRequest);
            return vcodeResult;
        }

        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel> CreatePayOrder(CreatePayOrderRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Id))
                return ResponseBuilder.CreateCustomResponse<ContractModel.ResponseModel>(APIResponseCode.CreatePayOrderRequestEmpty);
            var res = await _orderPayService.CreatePayOrderAsync(request);
            return new ContractModel.ResponseModel
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<TuanOrderDetailResponse> TuanDetail(TuanOrderDetailRequest request)
        {
            request.UserId = UID;
            if (request == null || string.IsNullOrEmpty(request.OrderId))
            {
                return ResponseBuilder.CreateCustomResponse<TuanOrderDetailResponse>(APIResponseCode.OrderIdEmpty);
            }
            var order = await _orderCommonService.GetOrderAsync(request.OrderId);
            if (order == null)
            {
                return ResponseBuilder.CreateCustomResponse<TuanOrderDetailResponse>(APIResponseCode.OrderNotFound);
            }
            //只是判断券是否支持过期自动退款，所以此处可以使用缓存，因为团购的券是否过期自动退款是不会变化的
            var tuan = await _tuanQueryService.GetTuanAsync(order.TuanId, true);
            if (tuan == null)
            {
                return ResponseBuilder.CreateCustomResponse<TuanOrderDetailResponse>(APIResponseCode.TuanNotFound);
            }
            var orderItems = await _orderCommonService.GetOrderItems(request.OrderId);
            if (orderItems == null || orderItems.Count == 0)
                return ResponseBuilder.CreateCustomResponse<TuanOrderDetailResponse>(APIResponseCode.OrderItemNotFound);

            var orderItemIds = orderItems.Select(o => o.ID).ToList();

            var orderGoods = await _orderCommonService.GetOrderGoodsInfosByOrderItemIdsAsync(orderItemIds);
            if (orderGoods == null || orderGoods.Count == 0)
                return ResponseBuilder.CreateCustomResponse<TuanOrderDetailResponse>(APIResponseCode.NoGoodsInfos);

            var data = new TuanOrderDetailModel();
            data.Order = order.ConvertDto();
            var itemDtoList = new List<OrderItemDto>(orderItems.Count);

            //分页获取所有订单项对应的券数据
            const int pageSize = 10;

            var total = orderItemIds.Count;
            var curPage = 1;
            var totalPage = 0;
            if (total % pageSize == 0)
            {
                totalPage = total / pageSize;
            }
            else
            {
                totalPage = (total / pageSize) + 1;
            }

            var allCoupons = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();

            while (curPage <= totalPage)
            {
                var coupons = await CouponService.GetCouponsByOrderIds(order.MallId, UID, orderItemIds.Skip(pageSize * (curPage - 1)).Take(pageSize));
                if (coupons != null && coupons.Count > 0)
                {
                    foreach (var couponItem in coupons)
                    {
                        allCoupons.Add(couponItem.Key, couponItem.Value);
                    }
                }
                curPage++;
            }

            var refundExpire = order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now;
            var bussinessIds = new List<string>();
            var totalOrderItemCount = orderItems.Count;
            var refundedOrderItemCount = 0;
            //遍历每个订单项，按过滤条件获取对应的券数据
            foreach (var orderItem in orderItems)
            {
                var dto = orderItem.ConvertDto();
                dto.ExpireAutoRefund = tuan.ExpireAutoRefund;

                var couponList = new List<GetCouponListByBusinessIDs_Out>();

                if (allCoupons.ContainsKey(orderItem.ID))
                {
                    //找到订单项下边的所有券列表
                    couponList = allCoupons[orderItem.ID];
                    if (couponList != null && couponList.Count > 0)
                    {
                        var isRefund = false || (orderItem.RefundStatus == OrderRefundStatus.Auditing ||
                         orderItem.RefundStatus == OrderRefundStatus.Refunded ||
                         orderItem.RefundStatus == OrderRefundStatus.AuditSuccess ||
                         orderItem.RefundStatus == OrderRefundStatus.WaitRefund ||
                         orderItem.RefundStatus == OrderRefundStatus.ManualRefund ||
                         orderItem.RefundStatus == OrderRefundStatus.RefundApplying);

                        var orderItemGoods = orderGoods.Where(p => p.OrderItemId == orderItem.ID).ToList();
                        //没有退款，券状态正常，团购允许随时退款，订单项下的券均已发券
                        if (!isRefund && couponList.All(x => (x.UseState == UseCouponState.Normal || x.UseState == UseCouponState.Expire) && x.State == State.Normal) && tuan.CanRefund && orderItemGoods != null && orderItemGoods.Count > 0 && couponList.Count == orderItemGoods.Count)
                        {
                            data.Order.IsCanRefund = true;
                        }
                    }
                }

                if (orderItem.RefundStatus == OrderRefundStatus.Refunded)
                {
                    refundedOrderItemCount++;
                }

                //是否添加订单项
                bool isAddOrderItem = true;

                switch (request.CouponFilterStatus)
                {
                    //未使用
                    case CouponFilterStatus.Normal:
                        //过滤出订单项中所有未使用的券
                        couponList = couponList.Where(x => x.UseState == UseCouponState.Normal && x.State == State.Normal).ToList();
                        //没有券，则删除
                        if (couponList == null || couponList.Count <= 0)
                        {
                            isAddOrderItem = false;
                        }

                        break;
                    //已经使用
                    case CouponFilterStatus.Used:
                        //过滤出订单项中所有已使用的券
                        couponList = couponList.Where(x => x.UseState == UseCouponState.Used).ToList();
                        //没有券，则删除
                        if (couponList == null || couponList.Count <= 0)
                        {
                            isAddOrderItem = false;
                        }
                        break;
                    //退款
                    case CouponFilterStatus.Refunded:
                        //订单项退款状态为退款中或退款完成，才是有效退款数据
                        if (orderItem.RefundStatus == OrderRefundStatus.Auditing ||
                            orderItem.RefundStatus == OrderRefundStatus.Refunded ||
                            orderItem.RefundStatus == OrderRefundStatus.AuditSuccess ||
                            orderItem.RefundStatus == OrderRefundStatus.WaitRefund ||
                            orderItem.RefundStatus == OrderRefundStatus.ManualRefund ||
                            orderItem.RefundStatus == OrderRefundStatus.RefundApplying)
                        {
                            dto.IsRefund = true;
                            couponList.ForEach(x => x.UseState = UseCouponState.GroupbuyCancel);
                        }
                        else
                        {
                            //否则，清空数据，不是有效退款数据
                            couponList = null;
                            isAddOrderItem = false;
                        }
                        break;
                    //全部，默认就全部数据，不过滤,只判断下IsRefund
                    case CouponFilterStatus.None:
                        if (orderItem.RefundStatus == OrderRefundStatus.Auditing ||
                            orderItem.RefundStatus == OrderRefundStatus.Refunded ||
                            orderItem.RefundStatus == OrderRefundStatus.AuditSuccess ||
                            orderItem.RefundStatus == OrderRefundStatus.WaitRefund ||
                            orderItem.RefundStatus == OrderRefundStatus.ManualRefund ||
                            orderItem.RefundStatus == OrderRefundStatus.RefundApplying)
                        {
                            dto.IsRefund = true;
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                //没有券，则删除
                if (!isAddOrderItem)
                {
                    continue;
                }

                if (couponList != null && couponList.Count > 0)
                {
                    //经过过滤后，还有数据才算是有效的券和订单项数据
                    dto.Coupons = couponList.Select(c => new CouponDetail
                    {
                        CardVcode = c.VCode,
                        CouponId = c.CVIID,
                        CouponStatus = c.UseState.Description(),
                        Name = c.Name,
                        ImgUrl = c.CodeUrl,
                    }).ToList();
                }
                itemDtoList.Add(dto);

                if (!dto.CanRefund)
                    continue;
                if (refundExpire)
                {
                    dto.InAvailableReason = "退款期限已过";
                    dto.RefundAvailable = false;
                }
                else
                {
                    bussinessIds.Add(orderItem.ID);
                }
            }

            if (refundedOrderItemCount == totalOrderItemCount)
            {
                data.Order.IsAllRefunded = true;
            }
            if (bussinessIds.Any())
            {
                var couponCanRefund = await CouponService.BatchCanReturnCouponAsyncV2(request.MallId, request.UserId, bussinessIds);
                if (couponCanRefund != null && couponCanRefund.Count > 0)
                {
                    foreach (var tuple in couponCanRefund)
                    {
                        var dto = itemDtoList.FirstOrDefault(c => c.Id == tuple.Item1);
                        if (dto != null)
                        {
                            dto.RefundAvailable = tuple.Item2;
                            if (!dto.RefundAvailable)
                                dto.InAvailableReason = tuple.Item3;
                        }
                    }
                }
            }
            //设置团购单顺序号
            var index = 1;
            itemDtoList.ForEach(x => x.SequenceCode = index++);

            List<RefundOrder> refundOrderList = new List<RefundOrder>();
            //退款单Id列表
            var refundorderIdList = itemDtoList.Select(it => it.RefundOrderId).Distinct().ToList();
            if (refundorderIdList != null && refundorderIdList.Count > 0)
            {
                refundOrderList = await _orderRefundService.GetRefundOrderByMallIdOrderId(request.OrderId, request.MallId);
            }
            for (var i = 0; i < itemDtoList.Count; i++)
            {
                var orderItemDto = itemDtoList[i];
                if (orderItemDto.IsCalculate || orderItemDto.IsRefund == false) continue;
                var refundOrderId = orderItemDto.RefundOrderId;
                OrderRefundStatus orderRefundStatus = orderItemDto.RefundStatus;
                OrderResourceStatus scoreReturnStatus = OrderResourceStatus.None;
                decimal returnedScore = 0;
                decimal returnedCash = 0;
                //退款信息
                if (refundOrderList != null && refundOrderList.Count > 0)
                {
                    RefundOrder refundOrder = refundOrderList.Where(it => it.ID == refundOrderId).FirstOrDefault();
                    if (refundOrder != null)
                    {
                        if (refundOrder.Score > 0 && orderItemDto.RefundStatus != OrderRefundStatus.Auditing && orderItemDto.RefundStatus != OrderRefundStatus.RefundApplying)
                        {
                            if (refundOrder.ScoreRefundStatus == OrderResourceStatus.Returned)
                            {
                                returnedScore = refundOrder.Score;
                            }
                            else
                            {
                                orderRefundStatus = OrderRefundStatus.WaitRefund;
                            }
                        }
                        returnedCash = refundOrder.Cash;
                        scoreReturnStatus = refundOrder.ScoreRefundStatus;
                    }
                }
                var removeCount = itemDtoList.RemoveAll(x => x.RefundOrderId == refundOrderId);
                var newOrderItemDto = new OrderItemDto()
                {
                    RefundOrderId = refundOrderId,
                    SequenceCodeText = removeCount.ToString(),
                    IsCalculate = true,
                    RefundStatus = orderRefundStatus,
                    IsRefund = true,
                    SequenceCodeScore = returnedScore,
                    ScoreReturnStatus = scoreReturnStatus,
                    SequenceRefundedCash = returnedCash,
                };
                itemDtoList.Insert(i, newOrderItemDto);
            }
            data.Orders = itemDtoList;
            return ResponseBuilder.CreateCustomResponse<TuanOrderDetailResponse, TuanOrderDetailModel>(APIResponseCode.Success, data);
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<DetailResponse> Detail(DetailRequest request)
        {
            request.UserId = UID;
            if (request == null || string.IsNullOrEmpty(request.OrderId))
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderIdEmpty);
            Order order = await _orderCommonService.GetOrderAsync(request.OrderId);
            if (order == null)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderNotFound);
            //var tuan = await _tuanQueryService.GetTuanAsync(order.TuanId);
            //if (tuan == null)
            //    return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.TuanNotFound);

            //查询团购商品信息
            var tuanGoodsInfos = await _tuanQueryService.GetTuanGoodsInfosAsync(order.TuanId, true);
            if (tuanGoodsInfos == null || tuanGoodsInfos.Count == 0)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.TuanGoodsInfoNotFound);

            List<OrderItem> orderItems = await _orderCommonService.GetOrderItems(request.OrderId);
            if (orderItems == null || orderItems.Count == 0)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderItemNotFound);

            //RefundOrder refundOrder = null;
            //if (order.OrderStatus == Enum.OrderStatus.Expire && order.CashPayStatus == Enum.MoneyPayStatus.Payed && !string.IsNullOrEmpty(order.SystemRefundOrderId))
            //{
            //    refundOrder = await _orderRefundService.GetRefundOrderAsync(order.SystemRefundOrderId);
            //}

            var data = new DetailModel
            {
                NewPay = _tuanSettingService.UseNewPay(request.MallId),
                Order = order.ConvertDto()
            };
            //todo 获取订单扩展，如果有买家留言，则查该团购的买家留言标题
            //await _orderCommonService.SetBuyerMsg(data.Order);
            //List<OrderItemDto> itemDtoList = new List<OrderItemDto>(orderItems.Count);
            //bool refundExpire = order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now;
            const int pageSize = 10;
            var orderItemIds = orderItems.Select(o => o.ID).ToList();
            var total = orderItemIds.Count;
            var curPage = 1;
            var totalPage = 0;
            if (total % pageSize == 0)
            {
                totalPage = total / pageSize;
            }
            else
            {
                totalPage = (total / pageSize) + 1;
            }
            var couponList = new List<GetCouponListByBusinessIDs_Out>();
            while (curPage <= totalPage)
            {
                var coupons = await CouponService.GetCouponsByOrderIds(order.MallId, UID, orderItemIds.Skip(pageSize * (curPage - 1)).Take(pageSize));
                if (coupons != null && coupons.Count > 0)
                {
                    foreach (var couponItem in coupons)
                    {
                        var couponItemList = couponItem.Value;
                        if (couponItemList != null && couponItemList.Count > 0)
                        {
                            couponList.AddRange(couponItemList);
                        }
                    }
                }
                curPage++;
            }

            //List<string> bussinessIds = new List<string>();
            //foreach (OrderItem orderItem in orderItems)
            //{
            //    OrderItemDto dto = orderItem.ConvertDto();
            //    dto.ExpireAutoRefund = tuan.ExpireAutoRefund;
            //    if (coupons != null && coupons.ContainsKey(orderItem.ID))
            //    {
            //        var couponList = coupons[orderItem.ID];
            //        dto.Coupons = couponList.Select(c => new CouponDetail
            //        {
            //            CardVcode = c.VCode,
            //            CouponId = c.CVIID,
            //            CouponStatus = c.UseState.Description(),
            //            Name = c.Name,
            //            ImgUrl = c.CodeUrl,
            //        }).ToList();
            //    }
            //    itemDtoList.Add(dto);
            //    if (!dto.CanRefund)
            //        continue;
            //    if (refundExpire)
            //    {
            //        dto.InAvailableReason = "退款期限已过";
            //        dto.RefundAvailable = false;
            //    }
            //    else
            //    {
            //        //tasks.Add(CheckCancel(orderItem.ID,request.MallId,request.UserId,dto));
            //        //var couponCanRefund = await CouponService.CanReturnCouponAsync(request.MallId, request.UserId, orderItem.ID);
            //        //dto.RefundAvailable = couponCanRefund.Code == (int)APIResponseCode.Success;
            //        //if (!dto.RefundAvailable)
            //        //    dto.InAvailableReason = couponCanRefund.Message;
            //        bussinessIds.Add(orderItem.ID);
            //    }
            //}
            //if (bussinessIds.Any())
            //{
            //    var couponCanRefund = await CouponService.BatchCanReturnCouponAsyncV2(request.MallId, request.UserId, bussinessIds);
            //    if (couponCanRefund != null && couponCanRefund.Count > 0)
            //    {
            //        foreach (var tuple in couponCanRefund)
            //        {
            //            var dto = itemDtoList.FirstOrDefault(c => c.Id == tuple.Item1);
            //            if (dto != null)
            //            {
            //                dto.RefundAvailable = tuple.Item2;
            //                if (!dto.RefundAvailable)
            //                    dto.InAvailableReason = tuple.Item3;
            //            }
            //        }
            //    }
            //}
            //data.Orders = itemDtoList;

            //if (refundOrder != null)
            //    data.RefundOrder = refundOrder.ConvertDto();
            var goodsInfoDtoList = new List<TuanGoodsInfoDto>();

            //已支付状态下，判断是否已发券(拼单订单只有等到拼单成功才会发券)
            bool isDelivered = false;
            if (order.TuanType == TuanType.Group && order.GroupId > 0)
            {
                if (order.GroupStatus == GroupStatus.SpellSuccess)
                {
                    isDelivered = true;
                }
            }
            else
            {
                isDelivered = true;
            }

            if (order.OrderStatus == OrderStatus.Payed && isDelivered || order.OrderStatus == OrderStatus.Deliveried)
            {//已经支付，从卡券获取数据
                var totalCount = orderItems.Count;
                foreach (var tuanGoodsInfo in tuanGoodsInfos)
                {
                    //根据券规则ID获取券数据列表
                    var remainingCount = 0;
                    var imageUrl = "";
                    var vcode = "";
                    var expDate = "";
                    var goodsName = "";
                    var goodsCouponList = couponList.Where(x => x.CouponRuleID == tuanGoodsInfo.CVRID).ToList();
                    if (goodsCouponList.Count > 0)
                    {
                        //在未使用券中取第一个数据

                        //expDate = goodsCouponList.First().ValidityPeriodDesc;
                        expDate = goodsCouponList.First().EnableTime.ToString("yyyy-MM-dd")
                            + "至" + goodsCouponList.First().OverdueTime.ToString("yyyy-MM-dd") + "有效";
                        goodsName = goodsCouponList.First().Name;
                        var remainingList = goodsCouponList
                            .Where(c => c.UseState == UseCouponState.Normal && c.State == State.Normal).ToList();
                        if (remainingList != null && remainingList.Count > 0)
                        {
                            imageUrl = remainingList[0].CodeUrl;
                            vcode = remainingList[0].VCode;
                            remainingCount = remainingList.Count;
                        }

                        var goodsInfo = new TuanGoodsInfoDto()
                        {
                            GoodsName = goodsName,
                            CardVoucherType = tuanGoodsInfo.CardVoucherTypeID,
                            CardVoucherTypeShort =
                                CouponUtil.GetCouponTypeShort(
                                    (CardVoucherType)System.Enum.Parse(typeof(CardVoucherType),
                                        tuanGoodsInfo.CardVoucherTypeID.ToString())),
                            RemainingCount = remainingCount,
                            TotalCount = totalCount,
                            ImageUrl = imageUrl,
                            CardVcode = vcode,
                            ExpDate = expDate,
                            CouponPutId = tuanGoodsInfo.CouponPutId,
                            BusinessIDList = orderItemIds
                        };
                        goodsInfoDtoList.Add(goodsInfo);
                    }
                }
            }
            else //未支付或订单关闭,从卡券规则获取数据
            {
                var couponRuleList =
                    await CouponService.GetBatchCVRByMallIDAndID(order.MallId, tuanGoodsInfos.Select(x => x.CVRID));
                if (couponRuleList != null && couponRuleList.Count > 0)
                {
                    foreach (var couponRule in couponRuleList)
                    {
                        var tuangoodInfo = tuanGoodsInfos.Where(it => it.CVRID == couponRule.CVRID).FirstOrDefault();

                        var goodsInfo = new TuanGoodsInfoDto()
                        {
                            GoodsName = couponRule.Name,
                            CardVoucherTypeShort =
                                CouponUtil.GetCouponTypeShort(
                                    (CardVoucherType)System.Enum.Parse(typeof(CardVoucherType),
                                        couponRule.Type.ToString())),
                            ExpDate = couponRule.ExpDate,
                            CouponPutId = tuangoodInfo != null && tuangoodInfo.CouponPutId > 0 ? tuangoodInfo.CouponPutId : 0,
                        };
                        goodsInfoDtoList.Add(goodsInfo);
                    }
                }
            }

            data.GoodsInfos = goodsInfoDtoList;

            if (order.OrderStatus == Enum.OrderStatus.Created)
            {
                string rawStr = string.Format("mid={0}&m={1}&orderno={2}&totalamount={3}{4}", request.MallId, UID, order.ID, order.PayCash, "*&^%%^uhgfg7645FGJH745F$%&^");
                data.Sign = Mc.Util.EncryptHelper.MD5EncryptTo32(rawStr).ToUpper();
            }


            var phone = mallService.getMallTelphone(request.MallId);
            data.Phone = phone;
            //默认开启买家留言
            bool isOpenBuyerMsg = true;

            TuanBuyerMsgDto buyerMsgModule = new TuanBuyerMsgDto()
            {

                IsOpenBuyerMsg = true
            };

            //获取全局配置
            var globalconfig = await _tuanQueryService.GetGlobalConfig(request.MallId);
            //是否展示买家留言
            if (globalconfig != null && globalconfig.IsOpenBuyerMsg.HasValue && globalconfig.IsOpenBuyerMsg == false)
            {
                isOpenBuyerMsg = false;
            }
            data.IsOpenBuyerMsg = isOpenBuyerMsg;

            //获取订单扩展，如果有买家留言，则查该团购的买家留言标题
            var orderExtend = await _orderCommonService.GetOrderExtendAsync(order.ID);

            if (isOpenBuyerMsg)
            {
                data.Order.BuyerMsg = orderExtend?.BuyerMessage ?? "";
                var tuan = await _tuanQueryService.GetTuanAsync(order.TuanId);
                data.Order.BuyerMsgTitle = tuan.BuyerMessageTitle ?? "";
            }
            //会员优惠金额
            data.Order.MemberDiscountPrice = orderExtend?.MemberDiscountPrice ?? 0;
            data.Order.PaidMemberDiscountPrice = orderExtend?.PaidMemberDiscountPrice ?? 0;
            //支付中心订单号
            data.Order.PayOrderId = orderExtend?.PayOrderId ?? "";

            return ResponseBuilder.CreateCustomResponse<DetailResponse, DetailModel>(APIResponseCode.Success, data);
        }

        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ListResponse> ListById(ListRequestById request)
        {
            int inThread = Thread.CurrentThread.ManagedThreadId;

            if (request == null)
                return ResponseBuilder.CreateCustomResponse<ListResponse>(APIResponseCode.UserIdEmpty);
            List<KeyValuePair<string, DateTime>> eventTimes = null;
            if (request._diag)
                eventTimes = DiagnoseHelper.CreateEventTimes();
            request.UserId = UID;
            if (eventTimes != null)
                eventTimes.Add(new KeyValuePair<string, DateTime>("GetOrders", DateTime.Now));
            var res = await _orderCommonService.GetUserOrdersAsync(request.MallId, request.UserId, request.Count, request.CutId, request.OrderStatus, request.PageIndex);
            if (eventTimes != null)
                eventTimes.Add(new KeyValuePair<string, DateTime>("ConvertDto", DateTime.Now));
            var response = new ListResponse
            {
                Code = (int)APIResponseCode.Success,
            };
            if (res != null && res.Count > 0)
                response.Data = res.Select(o => o.ConvertDto()).ToList();
            response.Message = request._diag ? DiagnoseHelper.PrintEventTimes(eventTimes) + string.Format("in thread:{0}, out thread:{1}", inThread, Thread.CurrentThread.ManagedThreadId) : null;
            return response;
        }

        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ListResponse2> ListById2(ListRequestById request)
        {
            if (request == null)
                return ResponseBuilder.CreateCustomResponse<ListResponse2>(APIResponseCode.UserIdEmpty);


            bool isWxMin = false;
            if (request.DataSource.HasValue && request.DataSource == 10)
            {
                isWxMin = true;
            }

            request.UserId = UID;
            var res = await _orderCommonService.GetUserOrdersAsync(request.MallId, request.UserId, request.Count, request.CutId, request.OrderStatus, request.PageIndex, isWxMin);
            var response = new ListResponse2
            {
                Code = (int)APIResponseCode.Success,
            };
            if (res != null && res.Count > 0)
                response.Data = new ListResponse2Model
                {
                    Orders = res.Select(o => o.ConvertDto()).ToList(),
                    NewPay = _tuanSettingService.UseNewPay(request.MallId),
                };
            return response;
        }

        ///// <summary>
        ///// 获取支付票据
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckUserToken]
        //public async Task<PayResponse> GetPayToken(PayRequest request)
        //{
        //    request.UserId = UID;
        //    return await _orderPayService.GetPayTokenAsync(request);
        //}

        ///// <summary>
        ///// 获取支付类型
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //public async Task<PayTypeResponse> GetPayType(PayTypeRequest request)
        //{
        //    var res = await _orderPayService.GetPayType(mid: request.MallId, datasource: request.datasource);
        //    return res;
        //}

        /// <summary>
        /// 查看券包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<ContractModel.Coupon.ListResponse> CouponList(ContractModel.Coupon.ListRequest request)
        {
            request.UserId = UID;
            var result = await CouponService.GetCouponList(request.MallId, request.UserId, request.OrderId);
            if (result != null)
            {
                var list = result.Select(item => new ListModel
                {
                    Id = item.CVIID,
                    LifeTime = item.ValidityPeriodDesc,
                    Name = item.Name,
                    Type = item.Type.GetValue()
                }).ToList();
                return new ContractModel.Coupon.ListResponse
                {
                    Code = 1,
                    Message = "ok",
                    Data = list
                };
            }
            else
            {
                return new ContractModel.Coupon.ListResponse() { Code = -1, Message = "获取数据失败" };
            }
        }

        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<ContractModel.Coupon.CouponListResponse> CouponListByOrder(ContractModel.Coupon.ListRequest request)
        {
            var orders = await _orderCommonService.GetOrderItems(request.OrderId);
            var oids = orders?.Select(o => o.ID).ToList();
            if (oids?.Any() != true)
                return new ContractModel.Coupon.CouponListResponse { Code = -1, Message = "未找到订单信息" };
            request.UserId = UID;
            var result = await CouponService.GetCouponsByOrderIds(request.MallId, request.UserId, oids);
            if (result != null)
            {
                var list = result.Select(t => new OrderItemCoupon
                {
                    OrderItemId = t.Key,
                    List = t.Value.Select(a => new CouponDetail
                    {
                        CardVcode = "",
                        CouponId = 0,
                        CouponStatus = "",
                    }).ToList(),
                }).ToList();
                return new ContractModel.Coupon.CouponListResponse
                {
                    Code = 1,
                    Message = "ok",
                    Data = list
                };
            }
            else
            {
                return new ContractModel.Coupon.CouponListResponse() { Code = -1, Message = "获取数据失败" };
            }
        }

        /// <summary>
        /// 查询支付结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<PayResultResponse> GetPayResult(PayResultRequest request)
        {
            var order = await _orderCommonService.GetOrderAsync(request.OrderId);
            if (order == null)
                return ResponseBuilder.CreateCustomResponse<PayResultResponse>(APIResponseCode.OrderNotFound);
            bool payed = false;
            if (order.CashPayStatus == Enum.MoneyPayStatus.Payed)
            {
                payed = true;
            }
            else if (order.PayOrderCreated)
            {
                try
                {
                    PayCenter.Protocol.Std.OrderQueryRequest queryRequest = new PayCenter.Protocol.Std.OrderQueryRequest() { };
                    queryRequest.MallId = request.MallId;
                    queryRequest.OrderNo = request.OrderId;
                    PayCenter.Protocol.Std.PayResponse<Mc.PayCenter.Protocol.Std.Responses.PayOrderStatus> queryResult = await PayCenter.Client.PayService.Instance.OrderStateQueryAsync(queryRequest);

                    payed = queryResult != null && queryResult.Code == 1 && queryResult.Data != null && queryResult.Data.PayOrderState == PayCenter.Enum.Std.PayState.Success;
                }
                catch { }
            }
            //订单已关闭，交易失败
            if (order.OrderStatus == OrderStatus.GroupExpire || order.OrderStatus == OrderStatus.Expire || order.OrderStatus == OrderStatus.ScoreDeductFailed || order.OrderStatus == OrderStatus.UserCanceled)
            {
                payed = false;
            }
            long groupId = order.GroupId > 0 ? order.GroupId : 0;
            var data = new PayResult
            {
                Payed = payed,
                Coupons = new List<CouponDetail>(),
                GroupId = groupId,
                TuanId = order.TuanId,
                TuanType = order.TuanType,
                ScoreStatus = OrderResourceStatus.None,
                IsUsedScore = false
            };
            //支付成功，获取券信息
            if (payed)
            {
                if (order.UsedScore > 0)
                {
                    data.IsUsedScore = true;
                    data.ScoreStatus = order.ScoreStatus;
                }
                try
                {
                    var orderItems = await _orderCommonService.GetOrderItems(request.OrderId);
                    var oids = orderItems.Select(o => o.ID).ToList();
                    var coupons = await CouponService.GetCouponsByOrderIds(order.MallId, UID, oids);
                    if (coupons != null)
                    {
                        foreach (var coupon in coupons)
                        {
                            data.Coupons.AddRange(coupon.Value.Where(c => !string.IsNullOrEmpty(c.VCode)).Select(c => new CouponDetail
                            {
                                CardVcode = c.VCode,
                                CouponId = c.CVIID,
                                CouponStatus = c.UseState.Description(),
                                Name = c.Name,
                                ImgUrl = c.CodeUrl,
                            }).ToList());
                        }
                    }
                }
                catch (Exception ex)
                {
                    //
                }
            }

            return ResponseBuilder.CreateCustomResponse<PayResultResponse, PayResult>(APIResponseCode.Success, data);
        }
        ///// <summary>
        ///// 暂时使用并发请求卡券，避免一张订单多张券时超时
        ///// </summary>
        ///// <param name="id"></param>
        ///// <param name="mallId"></param>
        ///// <param name="userId"></param>
        ///// <param name="dto"></param>
        ///// <returns></returns>
        //private async Task CheckCancel(string id,long mallId,long userId, OrderItemDto dto)
        //{
        //    var couponCanRefund = await CouponService.CanReturnCouponAsyncV2(mallId, userId, id);
        //    dto.RefundAvailable = couponCanRefund.Code == (int)APIResponseCode.Success;
        //    if (!dto.RefundAvailable)
        //        dto.InAvailableReason = couponCanRefund.Message;
        //}
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<CancelOrderResponse> CancelOrder(CancelOrderRequest request)
        {
            try
            {
                if (request == null)
                    return new CancelOrderResponse { Code = (int)APIResponseCode.OrderCreateRequestEmpty, Message = APIResponseCode.OrderCreateRequestEmpty.GetDesc() };
                request.UserId = UID;
                var res = await _orderCommonService.CancelOrderAsync(request);
                if (res.Code == (int)APIResponseCode.Success)
                {
                    return new CancelOrderResponse
                    {
                        Code = res.Code,
                        Data = new CancelOrderModel { OrderCanceled = res.Data }
                    };
                }
                else
                {
                    return new CancelOrderResponse { Code = res.Code, Message = res.Message };
                }
            }
            catch (Exception ex)
            {
                return new CancelOrderResponse { Code = 500, Message = ex.ToString() };
            }

        }

        #region 获取客户端真实IP地址
        /// <summary>
        /// 获取客户端真实IP地址
        /// </summary>
        /// <returns>客户端IP地址</returns>
        private string GetClientRealIpAddress()
        {
            try
            {
                var httpContext = HttpContext;
                if (httpContext == null)
                    return string.Empty;

                // 首先检查X-Forwarded-For头，这是在代理服务器后获取真实IP的标准方式
                var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
                if (!string.IsNullOrEmpty(forwardedFor))
                {
                    // X-Forwarded-For可能包含多个IP，第一个是原始客户端IP
                    var ips = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries);
                    if (ips.Length > 0)
                    {
                        return ips[0].Trim();
                    }
                }

                // 检查X-Real-IP头，这是另一种常见的代理头
                var realIp = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
                if (!string.IsNullOrEmpty(realIp))
                {
                    return realIp.Trim();
                }

                // 检查CF-Connecting-IP头，这是Cloudflare使用的头
                var cfConnectingIp = httpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault();
                if (!string.IsNullOrEmpty(cfConnectingIp))
                {
                    return cfConnectingIp.Trim();
                }

                // 最后，使用直接连接的远程IP地址
                return httpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
            }
            catch
            {
                return "";
            }
        }
        #endregion

    }
}
