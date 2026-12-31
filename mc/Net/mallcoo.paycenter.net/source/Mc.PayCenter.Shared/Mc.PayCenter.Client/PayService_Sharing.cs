using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 分账相关
    /// </summary>
    public partial class PayService
    {
        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AsyncShareOrderResult>> AsyncCreateShareOrderAsync(AsyncShareOrderRequest request)
        {
            return await _client.PostAsync<AsyncShareOrderRequest, PayResponse<AsyncShareOrderResult>>(Resource.AsyncCreateShareOrder, request);
        }

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<AsyncShareOrderResult> AsyncCreateShareOrder(AsyncShareOrderRequest request)
        {
            return _client.Post<AsyncShareOrderRequest, PayResponse<AsyncShareOrderResult>>(Resource.AsyncCreateShareOrder, request);
        }
    }
}
