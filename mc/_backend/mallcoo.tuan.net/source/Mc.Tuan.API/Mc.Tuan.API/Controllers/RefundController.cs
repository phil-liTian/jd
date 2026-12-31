using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mobile.API.Util.Filters;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.Refund;
using Mc.Tuan.Code;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Raven.Rpc.IContractModel;
using State = Mc.CouponCenter.Enum.State;
using UseCouponState = Mc.CouponCenter.Enum.UseCouponState;

namespace Mc.Tuan.API.Controllers
{
    /// <summary>
    /// 退款
    /// </summary>
    public class RefundController : BaseApiController
    {
        IOrderRefundService _refundService = null;
        IOrderCommonService _orderCommonService = null;
        IOrderRefundService _orderRefundService = null;


        private MallService mallService = new MallService();

        //IMallService _mallService = ObjectFactory.GetInstance<IMallService>();

        public RefundController()
        {
            _refundService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRefundService>();
            _orderCommonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
            _orderRefundService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRefundService>();
        }

        /// <summary>
        /// 退款详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<DetailResponse> Detail(DetailRequest request)
        {
            if (request == null)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.UserIdEmpty);
            request.UserId = UID;
            if (string.IsNullOrEmpty(request.OrderId))
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderIdEmpty);
            Order order = await _orderCommonService.GetOrderAsync(request.OrderId);
            if (order == null)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderNotFound);
            if (order.MallId != request.MallId)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.ErrorMall);
            if (order.UserId != request.UserId)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.UserIdError);
            var orderItems = await _orderCommonService.GetOrderItems(request.OrderId);
            if (orderItems == null || orderItems.Count == 0)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderItemNotFound);

            //if (string.IsNullOrEmpty(request.OrderItemId))
            //    return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderItemIdEmpty);
            var orderItem = orderItems[0];
            //if (orderItem == null)
            //    return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.OrderItemNotFound);
            //if (orderItem.RefundStatus == Enum.OrderRefundStatus.None || string.IsNullOrEmpty(orderItem.RefundOrderId))
            //{
            //    DetailModel data1 = new DetailModel
            //    {
            //        OrderItemDetail = orderItem.ConvertToDetailDto(order),
            //        PayOrderCreated = order.PayOrderCreated,
            //    };
            //    return ResponseBuilder.CreateCustomResponse<DetailResponse, DetailModel>(APIResponseCode.Success, data1);
            //}
            RefundOrder refundOrder = await _refundService.GetRefundOrderAsync(orderItem.RefundOrderId);
            //获取订单扩展表
            OrderExtend orderExtend = await _orderCommonService.GetOrderExtendAsync(request.OrderId);
            //获取订单相关数据
            var detailDto = orderItem.ConvertToDetailDto(order, orderExtend);
            //if (detailDto.CanRefund)
            //{
            //    bool refundExpire = order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now;
            //    if (refundExpire)
            //    {
            //        detailDto.InAvailableReason = "退款期限已过";
            //        detailDto.RefundAvailable = false;
            //    }
            //    else
            //    {
            //        var couponCanRefund = await CouponService.CanReturnCouponAsyncV2(request.MallId, request.UserId, orderItem.ID);
            //        detailDto.RefundAvailable = couponCanRefund.Code == (int)APIResponseCode.Success;
            //        if (!detailDto.RefundAvailable)
            //            detailDto.InAvailableReason = couponCanRefund.Message;
            //    }
            //}
            var mallIsEffect = true;
            try
            {
                var malEn = mallService.getMallEn(order.MallId);
                if (!(malEn != null && malEn.MallID == order.MallId))
                {
                    mallIsEffect = false;
                }
            }
            catch
            {

            }

            //分页获取所有订单项对应的券数据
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
            //计算可退款订单项数量
            var refundOrderItemCount = 0;
            //可退款订单项详情
            List<RefundOrderItemInfo> RefundOrderItemList = new List<RefundOrderItemInfo>();

            var orderGoods = await _orderCommonService.GetOrderGoodsInfosByOrderItemIdsAsync(orderItems.Select(p => p.ID).ToList());
            if (orderGoods == null || orderGoods.Count == 0)
                return ResponseBuilder.CreateCustomResponse<DetailResponse>(APIResponseCode.NoGoodsInfos);

            foreach (var item in orderItems)
            {
                if (!allCoupons.ContainsKey(item.ID)) continue;
                //找到订单项下边的所有券列表
                var couponList = allCoupons[item.ID];
                if (couponList == null || couponList.Count <= 0) continue;
                var isRefund = false || (item.RefundStatus == OrderRefundStatus.Auditing ||
                                         item.RefundStatus == OrderRefundStatus.Refunded ||
                                         item.RefundStatus == OrderRefundStatus.AuditSuccess ||
                                         item.RefundStatus == OrderRefundStatus.WaitRefund ||
                                         item.RefundStatus == OrderRefundStatus.ManualRefund);
                var isAllNormal = couponList.All(x => (x.UseState == UseCouponState.Normal || x.UseState == UseCouponState.Expire) && x.State == State.Normal);

                var orderItemGoods = orderGoods.Where(p => p.OrderItemId == item.ID).ToList();
                if (isAllNormal && !isRefund && orderItemGoods != null && orderItemGoods.Count > 0 && couponList.Count == orderItemGoods.Count)
                {
                    refundOrderItemCount++;
                    RefundOrderItemList.Add(new RefundOrderItemInfo { ItemCash = item.ItemCash, ItemScore = item.ItemScore, ID = item.ID });
                }
            }
            if (mallIsEffect)
            {
                detailDto.RefundOrderItemCount = refundOrderItemCount;
            }
            else
            {
                detailDto.RefundOrderItemCount = 0;
            }
            detailDto.RefundOrderItemList = RefundOrderItemList;

            var data = new DetailModel
            {
                OrderItemDetail = detailDto,
                RefundOrder = refundOrder?.ConvertDto(),
                PayOrderCreated = order.PayOrderCreated,
            };
            //if (refundOrder.RefundFlow == Enum.OrderRefundFlow.PayCenterManual)
            //{
            //    var phone = await _mallService.GetPhoneAsync(request.MallId);
            //    data.Phone = phone;
            //}
            return ResponseBuilder.CreateCustomResponse<DetailResponse, DetailModel>(APIResponseCode.Success, data);
        }

        /// <summary>
        /// 退款申请
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUserToken]
        public async Task<ApplyResponse> Apply(ApplyRequest request)
        {
            request.UserId = UID;
            request.RefundReason = XSSHelper.XSSFilter(request.RefundReason);
            var res = await _refundService.ApplyRefundOrderItemAsync(request.MallId, request.UserId, request.OrderId, request.RefundNum, request.RefundReason);
            return new ApplyResponse { Code = res.Code, Message = res.Message, Data = res?.Data?.ID ?? "" };
        }
        /// <summary>
        /// 退款申请详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ApplyDetailResponse> ApplyDetail(ApplyDetailRequest request)
        {
            if (request == null)
                return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.UserIdEmpty);
            request.UserId = UID;
            if (string.IsNullOrEmpty(request.OrderId))
                return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.OrderIdEmpty);
            var orderTask = _orderCommonService.GetOrderAsync(request.OrderId);
            //if (string.IsNullOrEmpty(request.OrderItemId))
            //    return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.OrderItemIdEmpty);
            //OrderItem orderItem = await _orderCommonService.GetOrderItemAsync(request.OrderItemId);
            //if (orderItem == null)
            //    return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.OrderItemNotFound);
            //if (orderItem.MallId != request.MallId)
            //    return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.ErrorMall);
            //if (orderItem.UserId != request.UserId)
            //    return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.UserIdError);
            //if (orderItem.RefundStatus == Enum.OrderRefundStatus.None || string.IsNullOrEmpty(request.RefundOrderId))
            //    return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.Success);
            var orderItems = await _orderCommonService.GetOrderItemsByRefundOrderIdAsync(request.OrderId, request.RefundOrderId);
            if (orderItems == null || orderItems.Count <= 0)
                return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.OrderItemNotFound);
            if (orderItems.Any(x => x.RefundStatus == Enum.OrderRefundStatus.None))
                return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse>(APIResponseCode.Success);

            var refundOrder = await _refundService.GetRefundOrderAsync(request.RefundOrderId);
            ContractModel.Dto.RefundOrderDto refundDto = null;
            if (refundOrder != null)
                refundDto = refundOrder.ConvertDto();
            var order = await orderTask;
            var refundNum = 0;
            var refundOrderItemList = _orderRefundService.GetRefundOrderItemListByRefundOrderId(request.RefundOrderId);
            if (refundOrderItemList != null)
            {
                refundNum = refundOrderItemList.Count;
            }

            //获取订单扩展表
            OrderExtend orderExtend = await _orderCommonService.GetOrderExtendAsync(request.OrderId);

            ApplyDetailModel data = new ApplyDetailModel
            {
                RefundOrder = refundDto,
                TuanBigImage = order?.TuanBigImage,
                TuanSmallImage = order?.TuanSmallImage,
                TuanName = order?.TuanName,
                TuanPrice = order.TuanPrice,
                OrderItemCount = order.BuyCount,
                OrderTotalPrice = order.TotalPrice,
                RefundNum = refundNum,
                GroupId = order.GroupId,
                GroupPrice = order.GroupPrice,
                UsedScore = order.UsedScore,
                ScorePrice = order.ScorePrice,
                TuanType = order.TuanType,
                //会员优惠金额
                MemberDiscountPrice = orderExtend?.MemberDiscountPrice ?? 0,
                PaidMemberDiscountPrice = orderExtend?.PaidMemberDiscountPrice ?? 0,
            };
            return ResponseBuilder.CreateCustomResponse<ApplyDetailResponse, ApplyDetailModel>(APIResponseCode.Success, data);
        }
        /// <summary>
        /// 重置退款申请
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ResetApply(ApplyRequest request)
        {
            if (request == null)
                return ResponseBuilder.CreateCustomResponse<ResponseModel>(APIResponseCode.UserIdEmpty);
            request.UserId = UID;
            var res = await _refundService.ResetApply(request.MallId, request.UserId, request.OrderId, request.RefundOrderId);
            return new ResponseModel { Code = res.Code, Message = res.Message };
        }

        /// <summary>
        /// 取消退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CancelResponse> Cancel(CancelRequest request)
        {
            request.UserId = UID;
            var result = await _refundService.CancelRefundOrderItemAsync(request.MallId, request.UserId, request.OrderItemId);
            return new CancelResponse { Code = result.Code, Message = result.Message };
        }
    }
}
