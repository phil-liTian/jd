using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.ChangeCouponSync
{
    /// <summary>
    /// 券变更接口补全任务推入hangfire 接口
    /// </summary>
    internal interface IChangeSyncToHangfire
    {
        ///// <summary>
        ///// 判定当前对象是否要处理此类别
        ///// </summary>
        ///// <param name="changeType">券变更类别</param>
        ///// <returns></returns>
        //bool Check(CouponChangeType changeType);

        /// <summary>
        /// 获取当前对象应该处理的变更类别
        /// </summary>
        CouponChangeType ChangeType { get; }

        /// <summary>
        /// 同步到hangfire中
        /// </summary>
        /// <param name="task">待处理的任务</param>
        /// <returns>是否压入hangfire成功</returns>
        bool SyncToHangfire(ChangeCouponFollowUpTask task);
    }
}
