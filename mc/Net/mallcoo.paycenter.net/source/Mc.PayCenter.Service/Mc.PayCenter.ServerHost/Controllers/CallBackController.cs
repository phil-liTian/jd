using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 回调
    /// </summary>
    [Route("CallBack/[action]")]
    public class CallBackController : ApiControllerBase
    {
        readonly ICallBackService _service;
        readonly ICombineOrderService _combineOrderService;
        private IPayChannelService payChannelService;
        readonly Log _log;
        public CallBackController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _service = ObjectFactory.GetInstance<ICallBackService>(_services);
            _combineOrderService = ObjectFactory.GetInstance<ICombineOrderService>(_services);
            payChannelService = ObjectFactory.GetInstance<IPayChannelService>(_services);
            _log = new Log("CallBackController");
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<string>> PayCallBack(CallBackRequest request)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"支付回调开始，渠道：{request.Channel},通知信息：{request.NotifyStr}");
            string result = "";
            var payChannelInfo = await payChannelService.GetPayChannelInfo(request.Channel);
            if (payChannelInfo != null && payChannelInfo.SupportCombine)
            {
                result = await _combineOrderService.CallBack(request.NotifyStr, request.Channel);
            }
            else
            {
                result = await _service.CallBack(request.NotifyStr, request.Channel);
            }

            sb.AppendLine($"回调响应:{result}");
            return new PayResponse<string>(result);
        }


        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayCallbackResponse>> PayCallBackCommon(CallBackRequest request)
        {
            var result = await _service.CallBackCommon(request.NotifyStr, request.Channel);
            return new PayResponse<PayCallbackResponse>(result);
        }


        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<RefundCallbackResponse>> RefundCallBack(CallBackRequest request)
        {
            try
            {
                var result = await _service.RefundCallBack(request.NotifyStr, request.Channel);
                return new PayResponse<RefundCallbackResponse>(result);
            }
            catch (McPayException ex)
            {
                return PayResponse<RefundCallbackResponse>.Error(ex.Code, ex.Msg);
            }
            catch (System.Exception ex)
            {
                _log.Error(ex);
                return PayResponse<RefundCallbackResponse>.Error(-1, ex.Message);
            }
        }

        /// <summary>
        /// 招行一网通用户签约
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<string>> CmbUserSignCallBack(CmbUserSignCallBackRequest request)
        {
            string result = await _service.CmbUserSignCallBack(request.NotifyStr);
            return new PayResponse<string>(result);
        }
        /// <summary>
        /// 招行一网通免密支付用户签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> CmbNoSecUserSignCallBack(CmbUserSignCallBackRequest request)
        {
            string result = await _service.CmbUserSignCallBack(request.NotifyStr);
            return new PayResponse<string>(result);
        }

    }
}
