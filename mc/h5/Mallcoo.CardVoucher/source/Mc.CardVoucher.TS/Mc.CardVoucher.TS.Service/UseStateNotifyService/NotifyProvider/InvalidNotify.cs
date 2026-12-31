using Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Service.Config;
using Mc.CardVoucher.TS.Service.Core;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.UseStateNotifyService.NotifyProvider
{
    /// <summary>
    /// 作废通知
    /// </summary>
    public class InvalidNotify : IUseStateNotify
    {
        CouponChangeType IUseStateNotify.ChangeType => CouponChangeType.ReturnCoupon;

        async Task<JobResponse<string>> IUseStateNotify.Notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel)
        {
            #region 拼接消息实体
            InvalidNotifyInfo invalidInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, InvalidNotifyInfo>(coupon);
            invalidInfo.ChannelEnumValue = changeChannel;
            invalidInfo.InvalidTime = task.CreateTime;
            #endregion

            try
            {
                MQClient.GetClient().Publish<InvalidNotifyInfo>(invalidInfo, ServiceConfig.RabbitMq_Invalid_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(task.ID, string.Format("任务执行失败，msg：{0}", ex.ToString()));
            }

            return JobResponse.Ok(task.ID, "任务执行成功");
        }
    }
}
