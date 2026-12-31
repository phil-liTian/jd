using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface ICmbSignService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<UserSignResponse>> GetSignHtml(UserSignRequest request);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<CmbCheckSignResponse>> CheckSign(CmbCheckSignRequest request);

        /// <summary>
        /// 关闭支付协议的免密支付功能
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<CloseNoSecPayResponse>> CloseNoSecPayAction(CloseNoSecPayRequest request);
        /// <summary>
        /// 获取免密支付签约字符串
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<UserSignResponse>> GetNoSecSignHtml(UserSignRequest request);
    }
}
