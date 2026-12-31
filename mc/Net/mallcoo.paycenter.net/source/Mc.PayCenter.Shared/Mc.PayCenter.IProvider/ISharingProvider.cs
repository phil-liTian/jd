using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 分账相关渠道能力
    /// </summary>
    public interface ISharingProvider
    {
        /// <summary>
        /// 添加分账方
        /// </summary>
        /// <returns></returns>
        Task<bool> ReceiversAdd(long mchId, long MallId, int channel);

        /// <summary>
        /// 查询分账订单任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task OrderSharingQuery(SharingOrderQueryTask task);

        /// <summary>
        /// 分账回退处理
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> DoOrderSharingRefund(SharingOrderReturn order);

        /// <summary>
        /// 分账回退查询
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task OrderSharingReturnQuery(SharingOrderReturn order);

        /// <summary>
        /// 结束分账
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        Task<bool> FinishOrderSharing(FinishSharingOrderTask sharingOrder);

        /// <summary>
        /// 完结分账接口查询
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> FinishOrderSharingQuery(FinishSharingOrderStatusQueryTask task);

        /// <summary>
        /// 执行分账任务
        /// </summary>
        /// <returns></returns>
        Task<bool> OrderSharingExcute(ProfitSharingOrder order);
    }
}
