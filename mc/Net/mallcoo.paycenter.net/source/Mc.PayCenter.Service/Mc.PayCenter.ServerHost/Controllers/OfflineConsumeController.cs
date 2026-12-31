using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.CustomDeclare;
using Mc.PayCenter.Protocol.OfflineConsume;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 线下消费
    /// </summary>
    [Route("[controller]/[action]")]
    public class OfflineConsumeController : ApiControllerBase
    {

        readonly IOffLineConsumeService _offlineConsumeService;

        public OfflineConsumeController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _offlineConsumeService = ObjectFactory.GetInstance<IOffLineConsumeService>(_services);
        }

        /// <summary>
        /// 获取线下消费订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<OrderListGetResponse>> OrderList(OrderListGetRequest request)
        {
            try
            {
                if (request.MallId <= 0)
                {
                    return PayResponse<OrderListGetResponse>.Error((int)ResponseCode.MallIdError, ResponseCode.MallIdError.Description());
                }

                DateTime beginTime = DateTime.MinValue;
                DateTime endTime = DateTime.MinValue;

                //交易不能为空
                if (string.IsNullOrEmpty(request.TradeStartTime) || string.IsNullOrEmpty(request.TradeEndTime))
                {
                    return PayResponse<OrderListGetResponse>.Error((int)ResponseCode.OfflineTradeTimeCannotNull, ResponseCode.OfflineTradeTimeCannotNull.Description());
                }

                if (!DateTime.TryParse(request.TradeStartTime, out beginTime) || !DateTime.TryParse(request.TradeEndTime, out endTime))
                {
                    return PayResponse<OrderListGetResponse>.Error((int)ResponseCode.OfflineTradeTimeFormatError, ResponseCode.OfflineTradeTimeFormatError.Description());
                }

                var timeSpan = endTime - beginTime;
                if (timeSpan.TotalDays > 90)
                {
                    return PayResponse<OrderListGetResponse>.Error((int)ResponseCode.OfflineTradeTimeNoMoreThreeMonths, ResponseCode.OfflineTradeTimeNoMoreThreeMonths.Description());
                }
                //获取消费时间列表
                var list = await _offlineConsumeService.GetOrderList(request);
                return new PayResponse<OrderListGetResponse>(list);
            }
            catch (System.Exception ex)
            {
                return PayResponse<OrderListGetResponse>.Error(-1, ex.Message);
            }
        }
        /// <summary>
        /// 获取线下消费退单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<RefundOrderListGetResponse>> GetRefundOrderList(RefundOrderListGetRequest request)
        {
            try
            {
                var list = await _offlineConsumeService.GetRefundOrderList(request);
                return new PayResponse<RefundOrderListGetResponse>(list);
            }
            catch (System.Exception ex)
            {
                return PayResponse<RefundOrderListGetResponse>.Error(-1, ex.Message);
            }
        }

        /// <summary>
        /// 导出线下消费订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<bool>> ExportOrderList(OrderListGetRequest request)
        {
            try
            {
                if (request.MallId <= 0)
                {
                    return PayResponse<bool>.Error((int)ResponseCode.MallIdError, ResponseCode.MallIdError.Description());
                }

                DateTime beginTime = DateTime.MinValue;
                DateTime endTime = DateTime.MinValue;

                //交易不能为空
                if (string.IsNullOrEmpty(request.TradeStartTime) || string.IsNullOrEmpty(request.TradeEndTime))
                {
                    return PayResponse<bool>.Error((int)ResponseCode.OfflineTradeTimeCannotNull, ResponseCode.OfflineTradeTimeCannotNull.Description());
                }

                if (!DateTime.TryParse(request.TradeStartTime, out beginTime) || !DateTime.TryParse(request.TradeEndTime, out endTime))
                {
                    return PayResponse<bool>.Error((int)ResponseCode.OfflineTradeTimeFormatError, ResponseCode.OfflineTradeTimeFormatError.Description());
                }

                var timeSpan = endTime - beginTime;
                if (timeSpan.TotalDays > 90)
                {
                    return PayResponse<bool>.Error((int)ResponseCode.OfflineTradeTimeNoMoreThreeMonths, ResponseCode.OfflineTradeTimeNoMoreThreeMonths.Description());
                }
                //获取消费时间列表
                var list = await _offlineConsumeService.ExportOrderList(request);
                return new PayResponse<bool>(list);
            }
            catch (System.Exception ex)
            {
                return PayResponse<bool>.Error(-1, ex.Message);
            }
        }


        /// <summary>
        /// 验证是否开启自动积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<CheckOpenAutoBonusPointResponse>> CheckOpenAutoBonusPoint(CheckOpenAutoBonusPointRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<CheckOpenAutoBonusPointResponse>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Data = new CheckOpenAutoBonusPointResponse { },
                    Message = string.Format(ResponseCode.InvalidParam.Description(), "验证是否开启自动积分")
                };
            }
            var result = await _offlineConsumeService.CheckAutoBonusPoint(request);
            return new PayResponse<CheckOpenAutoBonusPointResponse>(result);
        }
    }
}
