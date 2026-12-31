using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;

namespace Mc.CardVoucher.TS.Service.ChangeCouponSync
{
    /// <summary>
    /// 券核销接口补全任务推入hangfire 接口
    /// </summary>
    internal class UseSyncToHangfire : IChangeSyncToHangfire
    {
        CouponChangeType IChangeSyncToHangfire.ChangeType
        {
            get => CouponChangeType.Use;
        }

        bool IChangeSyncToHangfire.SyncToHangfire(ChangeCouponFollowUpTask task)
        {
            return StagingServiceFactory.Instance.Send(new StagingRequestString()
            {
                AppID = Config.ServiceConfig.Hangfire_AppID_UseCouponFollowUpTask,
                RouteUrl = Config.ServiceConfig.Hangfire_Route_UseCouponFollowUpTask,
                Data = task.ID
            }).IsSuccess;
        }
    }
}
