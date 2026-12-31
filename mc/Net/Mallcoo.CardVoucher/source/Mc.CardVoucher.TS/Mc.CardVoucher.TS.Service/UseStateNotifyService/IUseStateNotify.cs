using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.UseStateNotifyService
{
    /// <summary>
    /// 券状态变更通知业务
    /// </summary>
    public interface IUseStateNotify
    {
        /// <summary>
        /// 获取当前对象应该处理的类别
        /// </summary>
        CouponChangeType ChangeType { get; }

        /// <summary>
        /// 发送通知
        /// </summary>
        /// <param name="task"></param>
        /// <param name="coupon"></param>
        /// <param name="changeChannel"></param>
        /// <returns></returns>
        Task<JobResponse<string>> Notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel);
    }
}
