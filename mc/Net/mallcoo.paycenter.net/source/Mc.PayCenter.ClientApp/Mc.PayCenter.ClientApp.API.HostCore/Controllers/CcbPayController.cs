using Mc.PayCenter.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public class CcbPayController : BaseCallBackController
    {

        public CcbPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
        }

        /// <summary>
        /// 建行异步通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> MinCallBack()
        {
            var result = await CallBack(PayChannel.CCBWxMinPay);
            return result;
        }
    }
}
