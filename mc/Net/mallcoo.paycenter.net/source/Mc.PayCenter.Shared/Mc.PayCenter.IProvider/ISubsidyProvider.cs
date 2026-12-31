using Mc.PayCenter.Entity;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 补差相关provider
    /// </summary>
    public interface ISubsidyProvider
    {

        /// <summary>
        /// 补差接口
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> SubsidyCreate(SubsidyOrderTask task);

        /// <summary>
        /// 补差回退
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> SubsidyReturn(SubsidyReturnOrderTask order);
    }
}
