using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 线下消费相关
    /// </summary>
    public partial class PayService
    {
        #region 云闪付交易通知

        /// <summary>
        /// 云闪付交易通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse> YunShanFuTradeAsync(YunShanFuTradeRequest request)
        {
            return await _client.PostAsync<YunShanFuTradeRequest, PayResponse>(Resource.YunShanFuTrade, request);
        }

        /// <summary>
        /// 云闪付交易通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse YunShanFuTrade(YunShanFuTradeRequest request)
        {
            return _client.Post<YunShanFuTradeRequest, PayResponse>(Resource.YunShanFuTrade, request);
        }
        #endregion
    }
}
