using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.CustomDeclare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 报关相关接口
    /// </summary>
    public partial class PayService
    {
        #region 报关接口

        /// <summary>
        /// 报关接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CustomDeclareOrderReponse>> CustomDeclareOrderAsync(CustomDeclareOrderRequest request)
        {
            return await _client.PostAsync<CustomDeclareOrderRequest, PayResponse<CustomDeclareOrderReponse>>(Resource.CustomDeclareOrder, request);
        }

        /// <summary>
        /// 报关接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<CustomDeclareOrderReponse> CustomDeclareOrder(CustomDeclareOrderRequest request)
        {
            return _client.Post<CustomDeclareOrderRequest, PayResponse<CustomDeclareOrderReponse>>(Resource.CustomDeclareOrder, request);
        }

        #endregion


        #region 获取报关单信息

        /// <summary>
        /// 异步获取报关单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetCustomDeclareOrderInfoResponse>> GetCustomDeclareOrderInfoAsync(GetCustomDeclareOrderInfoRequest request)
        {
            return await _client.PostAsync<GetCustomDeclareOrderInfoRequest, PayResponse<GetCustomDeclareOrderInfoResponse>>(Resource.GetCustomDeclareOrderInfo, request);
        }

        /// <summary>
        /// 获取报关单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<GetCustomDeclareOrderInfoResponse> GetCustomDeclareOrderInfo(GetCustomDeclareOrderInfoRequest request)
        {
            return _client.Post<GetCustomDeclareOrderInfoRequest, PayResponse<GetCustomDeclareOrderInfoResponse>>(Resource.GetCustomDeclareOrderInfo, request);
        }

        #endregion

    }
}
