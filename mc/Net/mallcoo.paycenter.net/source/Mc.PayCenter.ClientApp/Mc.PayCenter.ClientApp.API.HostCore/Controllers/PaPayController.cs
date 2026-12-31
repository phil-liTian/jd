using Mc.PayCenter.Enum;
using Newtonsoft.Json;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public class PaPayController:BaseCallBackController
    {

        public PaPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {

        }


        public async Task<string> CallBack()
        {
            return await base.CallBack(PayChannel.PaPay);
        }

        public async Task<PaPayResponse> OffLineCallBack()
        {
            var result= await base.CallBack(PayChannel.PaOffLine);
            return JsonConvert.DeserializeObject<PaPayResponse>(result);
        }
    }

    public class PaPayResponse
    {
        public string respCode { get; set; }
        public string respMsg { get; set; }
    }
}
