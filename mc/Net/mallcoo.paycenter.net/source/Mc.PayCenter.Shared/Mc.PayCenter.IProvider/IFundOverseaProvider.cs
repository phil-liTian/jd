using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Pay;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    public interface IFundOverseaProvider
    {
        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="customDeclareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<bool> ApplyFundOversea(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record);
        /// <summary>
        /// 资金出境查询
        /// </summary>
        /// <param name="customDeclareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<bool> FundOverseaQuery(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record);

        /// <summary>
        /// 剩余可出境金额查询
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="orderNo"></param>
        /// <param name="payTarget"></param>
        /// <returns></returns>
        Task<long> AvailableAbroadAmountQuery(ShopAccount shopAccount, BasePayAccount account, PaymentOrder paymentOrder);
    }
}
