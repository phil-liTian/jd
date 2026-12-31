using Mc.Coupon.Weixin.ThirdService.ContractModel;
using Mc.Coupon.Weixin.ThirdService.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ThirdService.Service
{
    /// <summary>
    /// 平安
    /// </summary>
    public class WecloudxService
    {
        #region GetInstance
        private static Lazy<WecloudxService> _lazy = new Lazy<WecloudxService>(() => { return new WecloudxService(); });
        public static WecloudxService GetInstance => _lazy.Value;
        private WecloudxService() { }
        #endregion

        #region RepositoryInit

        #endregion

        /// <summary>
        /// 核销通知微云
        /// </summary>
        /// <param name="request"></param>
        /// <param name="identityID"></param>
        /// <param name="cert"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<WecloudxResponse> UseNotice(WecloudxRequest request, string identityID, string cert, string url)
        {
            try
            {
                //对数据进行加密
                request.encrypt_data = WecloudxRSAUtil.Encrypt(request.encrypt_data, cert);

                url = url.Replace("{id}", identityID);

                HttpContent httpContent = WecloudxHttpUtil.GetInstance.GetHttpContent(cert, request);

                var response = await WecloudxHttpUtil.GetInstance._client.PostAsync(url, httpContent);
                WecloudxResponse result = await WecloudxHttpUtil.GetInstance.ReadAsAsync<WecloudxResponse>(response.Content);
                return result;
            }
            catch (Exception ex)
            {
                return new WecloudxResponse() { code = -1, message = ex.ToString() };
            }

        }



    }
}
