using Mallcoo.LiteApp.Service.ContractModel.Std;
using Mallcoo.LiteApp.Service.ContractModel.Std.DTO;

namespace ShoppingMall.Service
{
    public class LiteAppService
    {
        #region GetInstance
        private static Lazy<LiteAppService> _lazy = new Lazy<LiteAppService>(() => { return new LiteAppService(); });
        public static LiteAppService GetInstance
        {
            get { return _lazy.Value; }
        }
        private LiteAppService() { }
        #endregion
       
        /// <summary>
        /// 获取微信小程序 太阳码
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="appId"></param>
        /// <param name="orignText"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeResponse>> GetWxaShortCode(long mid, string appId, string orignText)
        {
            return await Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.GetWxaShortCodeAsync(new GetWxaShortCodeRequest
            {
                AppId = appId,
                MallId = mid,
                OrignText = orignText
            });
        }
    }
}
