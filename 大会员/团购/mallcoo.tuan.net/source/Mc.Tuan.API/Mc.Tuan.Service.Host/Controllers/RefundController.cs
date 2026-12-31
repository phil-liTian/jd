using Mc.Tuan.API.ContractModel.Refund;
using Mc.Tuan.Code;
using Mc.Tuan.Entity;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service.Host.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class RefundController : ControllerBase
    {
        IOrderRefundService _orderRefundService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRefundService>();


        /// <summary>
        /// 查询审核中的团购退单数量和跳转地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AuditingOrderCountResponse> AdudingOrderCount(AuditingOrderCountRequest request)
        {
            var data = await _orderRefundService.GetAdudingOrderCount(request.MallId);
            return ResponseBuilder.CreateCustomResponse<AuditingOrderCountResponse, AuditingOrderCountModel>(APIResponseCode.Success, data);
        }

        /// <summary>
        /// 查询单个退款单所对应的子单信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<QueryRefundOrderResponse, int>> QueryRefundOrder(QueryRefundOrderRequest request)
        {
            QueryRefundOrderResponse data = new QueryRefundOrderResponse() { RefundOrderItemList = new List<RefundOrderItemEntity>() };
            RefundOrder refundOrder = await _orderRefundService.GetRefundOrderAsync(request.RefundOrderId);
            if (refundOrder == null || refundOrder.MallId != request.MallId || refundOrder.UserId != request.UserId)
            {
                return ResponseBuilder.Create(APIResponseCode.UserDataError, data);
            }

            var refundOrderItemList = _orderRefundService.GetRefundOrderItemListByRefundOrderId(request.RefundOrderId);
            if (refundOrderItemList != null && refundOrderItemList.Count > 0)
            {
                data.RefundOrderItemList = refundOrderItemList.Select(l => new RefundOrderItemEntity() { OrderItemId = l.OrderItemId }).ToList();
            }
            data.TuanId = refundOrder.TuanId;
            data.Cash = refundOrder.Cash;
            data.Score = refundOrder.Score;
            return ResponseBuilder.Create(APIResponseCode.Success, data);
        }
    }
}
