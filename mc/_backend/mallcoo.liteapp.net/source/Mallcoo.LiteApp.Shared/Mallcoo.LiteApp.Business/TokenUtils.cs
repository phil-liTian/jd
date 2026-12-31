namespace Mallcoo.LiteApp.Business
{
    public class TokenUtils
    {

        /// <summary>
        /// 获取公众号AccessToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.OPService.ContractModel.ResponseModel<string>> GetAccessToken(Mc.OPService.ContractModel.AccessTokenRequest request)
        {
            var response = await Mc.OPService.Client.APIClient.GetInstance.GetAccessTokenAsync(request);
            return response;
        }

        /// <summary>
        /// 获取AccessToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.OPService.ContractModel.ResponseModel<string>> GetAppAccessToken(Mc.OPService.ContractModel.AccessTokenRequest request)
        {
            var response = await Mc.OPService.Client.APIClient.GetInstance.GetMiniAccessTokenAsync(request);
            return response;
        }

        /// <summary>
        /// 获取开放平台的token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.OPService.ContractModel.ResponseModel<string>> GetOPTokenAsync(Mc.OPService.ContractModel.GetCATokenRequest request)
        {
            var response = await Mc.OPService.Client.APIClient.GetInstance.GetCATokenAsync(request);
            return response;
        }

        /// <summary>
        /// 获取小程序token
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public static async Task<string> GetMiniToken(string appId)
        {
            string result = string.Empty;

            //配置文件中获取token  测试用
            result = GlobalConfigContainerUtil.Instance().MiniAccessToken;
            if (!string.IsNullOrEmpty(result))
            {
                return result;
            }

            Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
            {
                appID = appId
            };
            var response = await GetAppAccessToken(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }
            return result;
        }

        /// <summary>
        /// 通过appid和appsecret获取token
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="appSecret"></param>
        /// <returns></returns>
        public static async Task<string> GetToken(string appId, string appSecret)
        {
            string result = string.Empty;
            Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
            {
                appID = appId,
                //appSecret = appSecret
            };
            var response = await GetAccessToken(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }
            return result;
        }
    }
}
