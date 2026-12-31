using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.ProviderEntity;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 补差相关provider
    /// </summary>
    public interface ICombineSubsidyProvider
    {
        /// <summary>
        /// 补差创建
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<CommonRspResult> CreateSubsidyOrderInfo(CombinePaymentOrder combinePaymentOrder, List<PaymentOrder> subOrderList, List<PayOrderExtend> orderExtends);

        /// <summary>
        /// 补差检查
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<CommonRspResult> CheckSubsidyProfitOrderInfo(SubsidyCombineCheckOrderTask task);

        /// <summary>
        /// 补差接口 (无需调用结算中心)
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> SubsidyCreateWithoutSettlement(SubsidyOrderTask task);

        /// <summary>
        /// 补差查询接口 
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> SubsidyQuery(SubsidyOrderQueryTask task);
    }
}
