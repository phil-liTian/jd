using Mallcoo.LiteApp.Business;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.API.Service
{
    public abstract class BaseService
    {
        /// <summary>
        /// 获取optoken
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetOpenToken()
        {
            string result = string.Empty;
            Mc.OPService.ContractModel.GetCATokenRequest request = new Mc.OPService.ContractModel.GetCATokenRequest()
            {
                AuthKey = ConfigurationManager.AppSettings["OpAuthKey"]
            };
            var response = await TokenUtils.GetOPTokenAsync(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }
            return result;
        }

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

        protected async Task<string> GetAccessToken(long mallId)
        {
            string result = string.Empty;
            Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
            {
                MallID = mallId
            };
            var response = await TokenUtils.GetAccessToken(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }
            return result;
        }
    }
}
