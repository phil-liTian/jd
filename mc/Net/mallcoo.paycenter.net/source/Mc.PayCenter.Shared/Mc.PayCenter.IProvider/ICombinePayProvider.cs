using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 合单支付相关实现方法
    /// </summary>
    public interface ICombinePayProvider
    {

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        Task<PayParams> PayParams(CombinePaymentOrder order, string openid = "", string returnUrl = "", string appId = "", int selectPlan = 0);

    }
}
