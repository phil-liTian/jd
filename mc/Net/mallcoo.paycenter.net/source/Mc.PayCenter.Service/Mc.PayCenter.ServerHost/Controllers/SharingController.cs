using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Sharing.request;
using Mc.PayCenter.Protocol.Sharing.result;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{

    [Route("[controller]/[action]")]
    public class SharingController : ApiControllerBase
    {
        private ISharingService sharingService;

        public SharingController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            sharingService = ObjectFactory.GetInstance<ISharingService>(_services);
        }

        /// <summary>
        /// 完结分账接口即将分账金额全部解冻，注意这个接口调用之后，在调用请求分账会失败
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<SharingFinishOrderResult>> SharingFinishOrder(SharingFinishOrderRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<SharingFinishOrderResult>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Message = ResponseCode.InvalidParam.Description(),
                    Data = new SharingFinishOrderResult()
                };
            }
            return await sharingService.SharingFinishOrder(request);
        }


        /// <summary>
        /// 分账金额全部解冻、补差金额解冻、收款分账解冻、抽佣分账解冻
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<UnfreezeSharingOrderResult>> UnfreezeSharingOrder(UnfreezeSharingOrderRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<UnfreezeSharingOrderResult>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Message = ResponseCode.InvalidParam.Description(),
                    Data = new UnfreezeSharingOrderResult()
                };
            }
            return await sharingService.UnfreezeSharingOrder(request);
        }

        /// <summary>
        ///异步分账
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AsyncShareOrderResult>> AsyncCreateShareOrder(AsyncShareOrderRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<AsyncShareOrderResult>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Message = ResponseCode.InvalidParam.Description(),
                    Data = new AsyncShareOrderResult()
                    {
                        IsSuccess = false
                    }
                };
            }
            return await sharingService.AsyncCreateShareOrder(request);
        }


        /// <summary>
        /// 添加分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AddShopPayAccountResult>> AddSharePayAccount(AddShopPayAccountRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<AddShopPayAccountResult>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Data = new AddShopPayAccountResult
                    {
                        MchId = 0
                    },
                    Message = string.Format(ResponseCode.InvalidParam.Description(), "添加分账支付账号")
                };
            }
            return await sharingService.AddSharePayAccount(request);
        }

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ActiveShareReceiverResult>> ActiveShareReceiver(ActiveShareReceiverRequest request)
        {
            if (!request.Validate())
            {
                new PayResponse<ActiveShareReceiverResult>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Data = new ActiveShareReceiverResult
                    {
                        IsSuccess = false
                    },
                    Message = ResponseCode.InvalidParam.Description(),
                };
            }
            return await sharingService.ActiveShareReceiver(request);
        }
    }
}
