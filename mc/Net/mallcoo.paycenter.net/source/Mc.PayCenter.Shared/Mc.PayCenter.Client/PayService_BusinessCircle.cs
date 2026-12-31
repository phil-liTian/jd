using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 商圈相关
    /// </summary>
   public partial class PayService
    {
        #region 商圈进入

        /// <summary>
        /// 异步方法商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<BusinessCircleEntranceResponse>> BusinessCircleEntranceAsync(BusinessCircleEntranceRequest request)
        {
            return await _client.PostAsync<BusinessCircleEntranceRequest, PayResponse<BusinessCircleEntranceResponse>>(Resource.BusinessCircleEntrance, request);
        }

        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<BusinessCircleEntranceResponse> BusinessCircleEntrance(BusinessCircleEntranceRequest request)
        {
            return _client.Post<BusinessCircleEntranceRequest, PayResponse<BusinessCircleEntranceResponse>>(Resource.BusinessCircleEntrance, request);
        }

        #endregion
    }
}
