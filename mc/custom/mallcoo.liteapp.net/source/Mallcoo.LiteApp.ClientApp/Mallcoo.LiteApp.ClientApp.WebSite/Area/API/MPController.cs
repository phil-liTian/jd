using Mc.OPService.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    /// 微信
    /// </summary>
    public class MPController : ApiRouteControllerBase
    {
        [HttpGet]
        [HttpPost]
        public async Task<ResponseModel<string>> GetPhoneNumber(Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest request)
        {
            return await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberAsync(request);
        }
    }
}