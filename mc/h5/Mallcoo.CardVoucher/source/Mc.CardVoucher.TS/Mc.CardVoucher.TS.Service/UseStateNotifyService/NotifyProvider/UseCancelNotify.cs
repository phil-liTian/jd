using Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Service.Config;
using Mc.CardVoucher.TS.Service.Core;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.UseStateNotifyService.NotifyProvider
{
    /// <summary>
    /// 撤销核销通知
    /// </summary>
    public class UseCancelNotify : IUseStateNotify
    {
        /// <summary>
        /// 券生命周期 - 仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync CouponLifeRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        CouponChangeType IUseStateNotify.ChangeType => CouponChangeType.CancelVerification;

        async Task<JobResponse<string>> IUseStateNotify.Notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel)
        {
            //拼接撤销核销通知实体
            UseCancelNotifyInfo useCancelInfo = await PacakageUCNotifyInfo(coupon, changeChannel, task.CreateTime);
            try
            {
                MQClient.GetClient().Publish<UseCancelNotifyInfo>(useCancelInfo, ServiceConfig.RabbitMq_UseCancel_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(task.ID, string.Format("任务执行失败，msg：{0}", ex.ToString()));
            }

            return JobResponse.Ok(task.ID, "任务执行成功");
        }

        #region 拼接撤销核销通知实体
        /// <summary>
        /// 拼接撤销核销通知实体
        /// </summary>
        /// <param name="coupon">券实体</param>
        /// <param name="changeChannel">券投放渠道</param>
        /// <param name="operateTime">操作时间</param>
        /// <returns></returns>
        private async Task<UseCancelNotifyInfo> PacakageUCNotifyInfo(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, DateTime operateTime)
        {
            //获取其对应的撤销核销的生命周期
            CouponLifeCycle couponLife = await CouponLifeRepAsync.GetLatestByCouponChange(coupon.MallID, coupon.ShopID
                , coupon.CardVoucherRuleID, coupon.ID, CouponChangeType.CancelVerification);

            UseCancelNotifyInfo useCancelInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, UseCancelNotifyInfo>(coupon);
            useCancelInfo.CouponID = coupon.ID;
            useCancelInfo.CVRID = coupon.CouponCenterRuleID;
            useCancelInfo.ChannelEnumValue = changeChannel;
            useCancelInfo.UseCancelTime = operateTime;
            if (couponLife != null)
            {
                useCancelInfo.CancelDesc = couponLife.CancelDesc;
                useCancelInfo.CancelTypeList = couponLife.CancelTypeList;
                useCancelInfo.OperatorName = couponLife.ChangePeople;
            }

            return useCancelInfo;
        }
        #endregion
    }
}
