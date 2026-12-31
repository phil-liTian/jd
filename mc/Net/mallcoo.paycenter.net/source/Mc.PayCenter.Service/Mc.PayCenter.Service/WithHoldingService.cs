using Mc.PayCenter.Data;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 代扣相关接口
    /// </summary>
    [DependencyIoc(typeof(IWithHoldingService))]
    public class WithHoldingService : IWithHoldingService
    {
        private ICombineOrderRepository combineOrderRepository = null;
        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public WithHoldingService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
            combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
        }

        /// <summary>
        /// 分期试算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<WithHoldingPlanCalculateResponse>> PlanCalculate(WithHoldingPlanCalculateRequest request)
        {
            //先验证相关基础参数
            if (request.MallId < 1 || string.IsNullOrEmpty(request.PayOrderId) || request.PayChannel == (int)Enum.PayChannel.None)
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }

            //再查询订单的相关参数
            var combineOrder = await combineOrderRepository.GetAsync(request.PayOrderId);
            if (combineOrder == null)
            {
                throw new McPayException(Enum.ResponseCode.OrderNotExists);
            }

            //查询分期信息
            var withHoldingProvider = ObjectFactory.GetInstance<IWithHoldingProvider>(services, request.PayChannel);
            if (withHoldingProvider == null)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }

            var response = await withHoldingProvider.PlanCalculate(combineOrder);
            var result = new WithHoldingPlanCalculateResponse()
            {
                PlanBillInfo = new List<PlanBillInfo>()
            };
            response.PlanBillInfos.ForEach(l =>
            {
                result.PlanBillInfo.Add(new PlanBillInfo()
                {
                    PlanFee = l.PlanFee,
                    TotalFee = l.TotalFee,
                    TotalAmount = l.TotalAmount,
                    Rate = l.Rate,
                    PlanNum = l.PlanNum,
                    PerPay = l.PerPay,
                    IsUseOrder = l.IsUseOrder
                });
            });
            return PayResponse<WithHoldingPlanCalculateResponse>.Success(result);
        }

        public Task<PayResponse<WithHoldingAuthCodeSendResponse>> AuthCodeSend(WithHoldingAuthCodeSendRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<PayResponse<WithHoldingCheckUserStatusResponse>> CheckUserStatus(WithHoldingCheckUserStatusRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<PayResponse<WithHoldingGetOpenParamsResponse>> GetOpenParams(WithHoldingGetOpenParamsRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
