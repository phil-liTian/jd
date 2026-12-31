using OuterApi.Models.Zhuoyue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace OuterApi.Controllers
{
    public class ZhuoyueController : BaseApiController
    {
        [Route("Zhuoyue/exchangecode")]
        [HttpPost]
        public async Task<object> exchangecode(exchangecodeRequest<Mc.Custom.ClientApp.Service.ContractModel.Zhuoyue.exchangecodeRequest> request)
        {
            var result = await Mc.Custom.Client.APIClient.GetInstance.ZhuoYueExchangecode(request.content);
            if (result.Code == 1&&result.Data!=null)
            {
                return new { error_code = result.Data.Item1 ? 0 : 1, error_msg = result.Data.Item2 };
            }
            else
            {
                return new { error_code =  1, error_msg = result.Message };
            }
        }
    }
}
