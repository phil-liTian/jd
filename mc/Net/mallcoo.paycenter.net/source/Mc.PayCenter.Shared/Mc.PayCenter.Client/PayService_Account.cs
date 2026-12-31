using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 个人账户相关
    /// </summary>
    public partial class PayService
    {
        #region 个人账户相关

        /// <summary>
        /// 获取开通渠道账户需要的参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AccountSignResult>> GetSignParamsAsync(AccountSignRequest request)
        {
            return await _client.PostAsync<AccountSignRequest, PayResponse<AccountSignResult>>(Resource.AccountGetSignParams, request);
        }

        /// <summary>
        /// 获取开通渠道账户需要的参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<AccountSignResult> GetSignParams(AccountSignRequest request)
        {
            return _client.Post<AccountSignRequest, PayResponse<AccountSignResult>>(Resource.AccountGetSignParams, request);
        }


        /// <summary>
        /// 签约回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AccountSignCallbackResult>> SignCallbackAsync(AccountSignCallbackRequest request)
        {
            return await _client.PostAsync<AccountSignCallbackRequest, PayResponse<AccountSignCallbackResult>>(Resource.AccountSignCallback, request);
        }

        /// <summary>
        /// 签约回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<AccountSignCallbackResult> SignCallback(AccountSignCallbackRequest request)
        {
            return _client.Post<AccountSignCallbackRequest, PayResponse<AccountSignCallbackResult>>(Resource.AccountSignCallback, request);
        }

        #endregion
    }
}
