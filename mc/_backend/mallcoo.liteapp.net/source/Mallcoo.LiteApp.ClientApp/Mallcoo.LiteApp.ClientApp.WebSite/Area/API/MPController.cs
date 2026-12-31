using Mc.OPService.ContractModel;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    /// 微信
    /// </summary>
    public class MPController : ApiRouteControllerBase
    {
        public async Task<ResponseModel<string>> GetPhoneNumber(Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest request)
        {
            return await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberAsync(request);
        }
    }
}