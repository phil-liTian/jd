using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{

    [Route("Susbsidy/Settlement/[action]")]
    public class SettlementController : ApiControllerBase
    {
        private ISettlementService settlementService;

        public SettlementController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            settlementService = ObjectFactory.GetInstance<ISettlementService>(_services);
        }

        /// <summary>
        /// 额度回调查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SettlePayResponse<int>> Check(SettlementCheckRequest request)
        {
            if (!request.Validate())
            {
                return new SettlePayResponse<int>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Message = string.Format(ResponseCode.InvalidParam.Description(), "补差结算回调查询")
                };
            }
            var response = await settlementService.SettlementConfirm(request);
            var result = new SettlePayResponse<int>()
            {
                Code = response.Code,
                Data = (int)response.Data.SettlementTransaction
            };
            return result;
        }
    }
}
