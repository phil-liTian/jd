using Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository.CouponCenter;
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
    /// 发券通知
    /// </summary>
    public class SendNotify : IUseStateNotify
    {
        /// <summary>
        /// 券附属模板信息 - 仓储
        /// </summary>
        private CouponAffiliateRepositoryAsync affiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        CouponChangeType IUseStateNotify.ChangeType => CouponChangeType.Receive;

        async Task<JobResponse<string>> IUseStateNotify.Notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel)
        {
            CouponAffiliate affiliate = await affiliateRepAsync.GetForUseStateNotify(coupon.ID);

            SendNotifyInfo sendInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, SendNotifyInfo>(coupon);
            sendInfo.SendTime = coupon.CreateTime;

            #region 券码处理
            sendInfo.VCode = string.Empty;
            if (coupon.IsThirdVCode.HasValue && coupon.IsThirdVCode.Value)
            {
                sendInfo.VCode = CouponBusiness.GetVCodeByShowType(coupon.VCode, affiliate.ShowType);
            }
            #endregion

            #region 券模板数据
            sendInfo.CardVoucherRuleID = coupon.CouponCenterRuleID; //对外统一用券中心的券模板ID
            sendInfo.SingleCosts = affiliate.SingleCosts;
            sendInfo.Subsidy = affiliate.Subsidy;
            #endregion

            sendInfo.ChannelEnumValue = changeChannel;
            try
            {
                //发布消息
                MQClient.GetClient().Publish<SendNotifyInfo>(sendInfo, ServiceConfig.RabbitMq_Send_RouteKey, ServiceConfig.RabbitMq_Send_Exchange);
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(task.ID, string.Format("任务执行失败，msg：{0}", ex.ToString()));
            }

            return JobResponse.Ok(task.ID, "任务执行成功");
        }
    }
}
