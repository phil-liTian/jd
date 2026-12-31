using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 资金相关provider
    /// </summary>
    public interface IFundProvider
    {
        /// <summary>
        /// 查询商户实时余额
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        Task<FundBalance> FundBalanceQuery(long MchId, long shopId, long mallId, int channel);

        /// <summary>
        /// 查询服务商实时余额
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<string> MerchantFundBalanceQuery(long mallId, int channel);

        /// <summary>
        /// 资金提现
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="WithdrawAmount"></param>
        /// <returns></returns>
        Task<FundWithdrawResult> FundWithdraw(FundWithdraw withdraw);

        /// <summary>
        /// 查询提现数据的状态
        /// </summary>
        /// <returns></returns>
        Task<bool> FundWithdrawStateQuery(FundWithDrawTask task);

        /// <summary>
        /// 获取商户账号资金余额
        /// </summary>
        /// <param name="MchId"></param>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ShopAccountFundBalance> GetShopAccountFundBalance(long mchId, long shopId, long mallId, int channel);
        
    }
}
