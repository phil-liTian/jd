using Mc.PayCenter.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public  class UnionPayController:BaseCallBackController
    {

        public UnionPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {

        }

        [HttpPost]
        public async Task<string> CallBack()
        {
            return await CallBack(PayChannel.UnionPay);
        }
        [HttpPost]
        public async Task<string> RefundCallBack()
        {
            return await RefundCallBack(PayChannel.UnionPay);
        }
    }
}
