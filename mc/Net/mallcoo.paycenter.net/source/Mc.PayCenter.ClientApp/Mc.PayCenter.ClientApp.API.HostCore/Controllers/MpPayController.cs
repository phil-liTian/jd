using Mc.PayCenter.Enum;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 微信支付回调接口
    /// </summary>
    public class MpPayController : BaseCallBackController
    {
        static PayApplication _app;
        public MpPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _app = ObjectFactory.GetInstance<PayApplication>(_services);
        }

        static readonly Log _log = new Log("PayController");

        [HttpPost]
        public async Task<IActionResult> MpCallBack()
        {
            var result = await CallBack(PayChannel.WxMpPay);
            return GetResponse(result, "application/xml");
        }
        [HttpPost]
        public async Task<IActionResult> AppCallBack()
        {
            var result = await CallBack(PayChannel.WxOpenPay);
            return GetResponse(result, "application/xml");
        }

        [HttpPost]
        public async Task<IActionResult> Noseccallback()
        {
            var result = await CallBack(PayChannel.WxNoSec);
            return GetResponse(result, "application/xml");
        }
        [HttpPost]
        public async Task<IActionResult> MiniProgramCallback()
        {
            var result = await CallBack(PayChannel.WxMin);
            return GetResponse(result, "application/xml");
        }

        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> ConsumeCallBack()
        {
            var result = await ConsumeCallBack(PayChannel.WxMpPay);
            return GetResponse(result, "application/xml");
        }


        [HttpPost]
        public async Task<ResponseModel<PayAccountWxMpResponse>> GetWxMchInfo([FromBody]WxMchIdRequest request)
        {
            try
            {
                var response = await _app.GetWxMchInfo(request);
                return new ResponseModel<PayAccountWxMpResponse>()
                {
                    Code = response.Code,
                    Data = response.Data,
                    Message = response.Message
                };
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }
    }
}
