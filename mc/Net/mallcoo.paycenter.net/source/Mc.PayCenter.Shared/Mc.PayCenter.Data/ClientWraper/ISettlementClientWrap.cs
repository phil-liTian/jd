using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    public interface ISettlementClientWrap
    {
        /// <summary>
        /// 占用金额，本接口如果失败将丢弃
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<ClientWrapResponse> Pre(SubsidyOrderTask task);

        /// <summary>
        /// 二次确认占用情况，支持确认和回滚
        /// </summary>
        /// <returns></returns>
        Task Ensure(SubsidyOrder order, bool commit);

        /// <summary>
        /// 补差订单进行退回
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<ClientWrapResponse> UseReturn(SubsidyReturnOrder order);
    }
}
