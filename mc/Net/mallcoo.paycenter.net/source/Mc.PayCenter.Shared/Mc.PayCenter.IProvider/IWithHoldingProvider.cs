using Mc.PayCenter.Entity;
using Mc.PayCenter.ProviderEntity.WithHolding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 此为代扣相关方法
    /// </summary>
    public interface IWithHoldingProvider
    {
        /// <summary>
        /// 账户开通
        /// </summary>
        void AccountOpen();

        /// <summary>
        /// 账户查询
        /// </summary>
        void AccountQuery();

        /// <summary>
        /// 账户关闭
        /// </summary>
        void AccountClose();

        /// <summary>
        /// 分期查询
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<PlanCalculateResult> PlanCalculate(CombinePaymentOrder order);
    }
}
