using Mc.PayCenter.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public class WftPayController:BaseCallBackController
    {

        public WftPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
        }

        [HttpPost]
        public async Task<IActionResult> MpCallBack()
        {
            var result = await CallBack(PayChannel.WftWx);
            return GetResponse(result, "application/xml");
        }
    }
}
