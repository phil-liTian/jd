using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.CustomDeclare;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 报关相关接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomDeclareController : ApiControllerBase
    {

        private ICustomDeclareService customDeclareService;

        public CustomDeclareController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            customDeclareService = ObjectFactory.GetInstance<ICustomDeclareService>(_services);
        }




        /// <summary>
        /// 报关资料填写，需要业务订单已经支付成功
        /// 此接口会进行实际的报关，报关之后，请注意失败之后，系统依然会给一个失败通知到队列中
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<CustomDeclareOrderReponse>> CustomDeclareOrder(CustomDeclareOrderRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<CustomDeclareOrderReponse>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Data = new CustomDeclareOrderReponse { },
                    Message = string.Format(ResponseCode.InvalidParam.Description(), "报单")
                };
            }
            return await customDeclareService.CustomDeclareOrder(request);
        }

        /// <summary>
        /// 获取报关单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetCustomDeclareOrderInfoResponse>> GetCustomDeclareOrderInfo(GetCustomDeclareOrderInfoRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<GetCustomDeclareOrderInfoResponse>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Data = new GetCustomDeclareOrderInfoResponse { },
                    Message = string.Format(ResponseCode.InvalidParam.Description(), "报单")
                };
            }
            return await customDeclareService.GetCustomDeclareOrderInfo(request);
        }
    }
}
