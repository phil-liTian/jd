using Mc.Mall.Enum;
using Mc.PayCenter.Enum.Std;
using Mc.PayCenter.Protocol.Std;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Order;
using Mc.Tuan.API.ContractModel.Refund;
using Mc.Tuan.Code;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service.Host.Controllers
{


    [ApiController]
    [Route("[controller]/[action]")]
    public class OrderController : ControllerBase
    {
        IOrderPayService _orderPayService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderPayService>();
        IRefundFlowService _refundFlowService = GlobalAppContext.ServiceProvider.GetRequiredService<IRefundFlowService>();
        IOrderCommonService _orderCommonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
        IOrderRefundService _orderRefundService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRefundService>();
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="channel">支付渠道</param>
        /// <param name="orderId">订单号</param>
        /// <param name="payNumber">第三方支付单号</param>
        /// <param name="fee">钱</param>
        /// <param name="payTime">支付时间</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayCallback(int channel, string orderId, string payNumber, decimal fee, DateTime payTime)
        {
            return await _orderPayService.PaySuccessCallback(channel, orderId, payNumber, fee, payTime);
        }
        /// <summary>
        /// 支付中心支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public Raven.Rpc.IContractModel.ResponseModel<int> PayCallbackNew(AppPayNewNotify notify)
        {
            string orderId = notify.OrderNo;
            string transactionId = notify.TransactionId;

            if (notify.OrderPayNotify != null && notify.OrderPayNotify.Count > 0)
            //if (notify.PayChannel == (int)PayChannel.WxBusinessCirclePay && notify.OrderPayNotify!=null && notify.OrderPayNotify.Count>0)
            //去掉商圈支付通的判断
            {
               var orderPayNofity= notify.OrderPayNotify.Where(p => p.OrderNo == orderId).FirstOrDefault();
                if (orderPayNofity != null)
                {
                    transactionId = orderPayNofity.TransactionId;
                }
            }
            return _orderPayService.PaySuccessCallbackForPayCenter(notify.PayChannel, orderId, transactionId, notify.Amount, notify.PaymentTime);
        }

        ///// <summary>
        ///// 支付中心异常支付转入退款通知
        ///// </summary>
        ///// <param name="notify"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> InvalidPayCallback(AppRefundNotify notify)
        //{
        //    if (notify.ExceptionCode == (int)PayCenter.Enum.ResponseCode.PayOutOfTime)//过期支付
        //    {
        //        var res = await _orderCommonService.ExpireOrderAsync(notify.OrderNo, "支付中心过期支付");
        //        if (res.Code != (int)Code.APIResponseCode.Success)
        //            return res;
        //        return await _orderRefundService.SyncPayCenterRefundOrderAsync(res.Data, notify.RefundDes, PayType.AliPayWap, notify.RefundNo);
        //    }
        //    return ResponseBuilder.Create(Code.APIResponseCode.Success);
        //}

        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallback(AppRefundNotify notify)
        {
            //新版本退款流程
            if (notify.Success)
            {
                return await _refundFlowService.RefundSuccess2(notify.RefundNo, notify.RefundId, notify.RefundTime);
            }
            else
            {
                return await _refundFlowService.RefundFailed2(notify.RefundNo, notify.RefundId, notify.ErrMsg);
            }
            //if (notify.ExceptionCode == (int)PayCenter.Enum.ResponseCode.RepeatPay)//重复支付不处理
            //    return ResponseBuilder.Create(Code.APIResponseCode.Success);
            //switch (notify.RefundState)
            //{
            //    //case PayCenter.Enum.RefundState.Refunded://自动退款成功
            //    //    return await _refundFlowService.RefundSuccess(notify.RefundNo, notify.RefundTime);
            //    //case PayCenter.Enum.RefundState.Manual://自动退款失败转入手动退款
            //    //    switch (notify.ManualState)
            //    //    {
            //    //        case PayCenter.Enum.ManualRefundState.Processing://手动退款处理中
            //    //            return await _refundFlowService.ManualRefund(notify.RefundNo, notify.ManualReson);
            //    //        case PayCenter.Enum.ManualRefundState.Processed://手动退款完成
            //    //            return await _refundFlowService.ManualRefundSuccess(notify.RefundNo, notify.RefundTime, notify.ManualRefundChannel);
            //    //        case PayCenter.Enum.ManualRefundState.Canceled://手动退款撤销
            //    //            return await _refundFlowService.RefundFailed(notify.RefundNo, notify.ManualRemark, notify.ProcesserUserId, notify.ProcesserName);
            //    //    }
            //    //    break;
            //    case PayCenter.Enum.RefundState.None:
            //        //新版本退款流程
            //        if (notify.Success)
            //        {
            //            return await _refundFlowService.RefundSuccess2(notify.RefundNo, notify.RefundTime);
            //        }
            //        else
            //        {
            //            return await _refundFlowService.RefundFailed2(notify.RefundNo, notify.ErrMsg);
            //        }
            //}
            //throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<ResponseModel> CouponExpiredNotify(CouponExpiredNotify notify)
        {
            return
                await _orderRefundService.CouponExpiredNotify(notify.BussinessId, notify.CouponId, notify.ExpiredTime);
        }

        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderListModel, int>> OrderList(OrderListParam request)
        {
            return await _orderCommonService.OrderList(request);
        }
        /// <summary>
        /// 查询团购订单明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderDetailResponse, int>> QueryOrderDetail(OrderDetailParam request)
        {
            return await _orderCommonService.QueryOrderDetail(request);
        }

        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<QueryOrderResponse, int>> QueryOrder(QueryOrderParam request)
        {
            var list = await _orderCommonService.GetOrderItems(request.OrderId);
            var order = await _orderCommonService.GetOrderAsync(request.OrderId);
            if (order.UserId != request.UserId || order.MallId != request.MallId)
            {
                //这边异常为用户数据错误，并不贴切
                return ResponseBuilder.Create(APIResponseCode.UserIdError, new QueryOrderResponse());
            }

            return new Raven.Rpc.IContractModel.ResponseModel<QueryOrderResponse, int>()
            {
                Code = 1,
                Data = new QueryOrderResponse()
                {
                    MallId = request.MallId,
                    OrderId = request.OrderId,
                    TuanId = order.TuanId,
                    TuanName = order.TuanName,
                    TuanType = order.TuanType,
                    PayCash = order.PayCash,
                    UsedScore = order.UsedScore,
                    OrderDetailList = list.Select(l => new API.ContractModel.Order.QueryOrderDetail()
                    {
                        OrderDetailId = l.ID
                    }).ToList()
                }
            };
        }

        /// <summary>
        /// 查询商场列表数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderListResponse, int>> GetOrderList(GetOrderListParam request)
        {
            return await _orderCommonService.GetOrderList(request);
        }

    }
}
