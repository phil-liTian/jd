using Mc.PayCenter.Protocol;

namespace Mc.PayCenter.IService
{
    public interface ISettlementService
    {
        /// <summary>
        /// 结算中心资金使用确认,本接口额外编写提供给结算中心
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<PayResponse<SettlementCheckResponse>> SettlementConfirm(SettlementCheckRequest task);
    }
}
