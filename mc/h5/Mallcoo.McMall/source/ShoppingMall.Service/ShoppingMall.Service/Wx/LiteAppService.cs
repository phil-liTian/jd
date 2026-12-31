using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Service.ContractModel;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity.Record;
using ShoppingMallService.Business.Record;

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
            return await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxaShortCodeAsync(new GetWxaShortCodeRequest
            {
                AppId = appId,
                MallId = mid,
                OrignText = orignText
            });
        }
    }
}
