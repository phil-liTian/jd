using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 个人账户相关接口要求
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// 开通渠道账户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<AccountSignResult>> GetSignParams(AccountSignRequest request);

        /// <summary>
        /// 查询当前人是否签约
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<AccountCheckSignResult>> CheckSign(AccountCheckSignRequest request);

        /// <summary>
        /// 签约回调
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<AccountSignCallbackResult>> SignCallback(AccountSignCallbackRequest request);

    }
}
