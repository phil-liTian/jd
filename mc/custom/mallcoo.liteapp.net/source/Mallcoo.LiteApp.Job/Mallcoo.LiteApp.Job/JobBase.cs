using Mallcoo.LiteApp.Business;

namespace Mallcoo.LiteApp.Job
{
    public abstract class JobBase:DistributeJob
    {
        protected async Task<string> GetMiniToken(string appId)
        {
            string result = string.Empty;
            Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
            {
                appID = appId
            };
            var response = await TokenUtils.GetAppAccessToken(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }
            return result;
        }
    }
}
