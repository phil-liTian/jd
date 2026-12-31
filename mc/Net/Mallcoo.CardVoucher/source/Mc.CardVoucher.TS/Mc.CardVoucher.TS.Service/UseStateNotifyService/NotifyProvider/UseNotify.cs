using Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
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
    /// 核销通知
    /// </summary>
    public class UseNotify : IUseStateNotify
    {
        CouponChangeType IUseStateNotify.ChangeType => CouponChangeType.Use;

        async Task<JobResponse<string>> IUseStateNotify.Notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel)
        {
            #region 拼接消息实体
            UseNotifyInfo unInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, UseNotifyInfo>(coupon);
            unInfo.CouponID = coupon.ID;
            unInfo.CVRID = coupon.CouponCenterRuleID;   //对外统一用券中心的券模板ID
            unInfo.ChannelEnumValue = changeChannel;
            unInfo.PICMID = coupon.PutInCouponManageID;
            unInfo.PICMIDEncrypt = CouponBusiness.PICMIDEncrypt(coupon.PutInCouponManageID);
            unInfo.SendTime = coupon.CreateTime;
            #endregion
            try
            {
                //发布消息
                MQClient.GetClient().Publish<UseNotifyInfo>(unInfo, ServiceConfig.RabbitMq_Use_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(task.ID, string.Format("任务执行失败，msg：{0}", ex.ToString()));
            }

            return JobResponse.Ok(task.ID, "任务执行成功");
        }
    }
}
