using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.Coupon;
using MongoDB.Driver;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.PromotionTask
{
    /// <summary>
    /// 活动报名是否签到刷新任务
    /// </summary>
    public class ActivityConsumedTaskService
    {
        #region 仓储
        private static PromotionSignRepo promotionSignRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }

        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 执行Job
        /// </summary>
        /// <returns></returns>
        public static async Task ActivityConsumedJob()
        {
            var nowTime = DateTime.Now;
            /*
             * 需要执行活动报名是否核销更新的活动至少需要满足以下几个基本条件
             * 1. 状态是正常且需要报名的
             * 2. 活动未结束或活动结束时间距离当前时间不超过一定时间的
             */
            var ACTaskEndTimeHour = Convert.ToInt32(ConfigurationManager.AppSettings["ACTaskEndTimeHour"]);
            var promotionList = await promotionRepo.GetListAsync(x => x.Status == Status.Normal && x.IsNeedSign && (x.EndTime > nowTime.AddHours(-ACTaskEndTimeHour)));
            if (promotionList == null || promotionList.Count == 0)
            {
                return;
            }
            var promotionIDList = promotionList.Select(x => x.ID);
            //获取其对应的所有活动报名信息（已审核通过（或不需要审核）但还未核销且已经发券的报名）
            var promotionSignList = await promotionSignRepo.GetListAsync(x => promotionIDList.Contains(x.PromotionID) && (x.AuditStatus == AuditStatus.AuditYes || x.AuditStatus == null) && !x.IsConsumed && x.CouponID > 0);
            if (promotionSignList == null || promotionSignList.Count == 0)
            {
                return;
            }
            foreach (var ps in promotionSignList)
            {
                var responseCoupon = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetMallByUser_Lapp(ps.MallID, ps.UID, ps.CouponID);
                if (responseCoupon.Code != CardVoucher.Enum.Code.Success || responseCoupon.Data == null)
                {
                    Mc.Log.Log4Helper.GetInstance.Info("ActivityConsumedTaskService error，Promotion.ID：{0}，PromotionSign.ID：{1}，responseCoupon.Code：{2}，responseCoupon.Message：{3}"
                        , ps.PromotionID, ps.ID, responseCoupon.Code, responseCoupon.Message);
                    continue;
                }
                if (responseCoupon.Data.UseState == CardVoucher.Enum.UseCouponState.Used)
                {
                    //将该报名调整为已核销
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == ps.ID && (x.AuditStatus == AuditStatus.AuditYes || x.AuditStatus == null)
                    && !x.IsConsumed && x.CouponID > 0,
                    PromotionSignRepo.Update.Set(x => x.IsConsumed, true).Set(x => x.ConsumeTime, responseCoupon.Data.OperatorTime)
                    //.Set(x => x.ConsumeOperatorID, responseCoupon.Data.OperatorID)
                    .Set(x => x.ConsumeOperator, responseCoupon.Data.OperatorName));
                }
            }
        }

        /// <summary>
        /// 执行Job(猫酷券或集团券)
        /// </summary>
        /// <returns></returns>
        public static async Task ActivityConsumedJob1()
        {
            var nowTime = DateTime.Now;
            /*
             * 需要执行活动报名是否核销更新的活动至少需要满足以下几个基本条件
             * 1. 状态是正常且需要报名的
             * 2. 活动未结束或活动结束时间距离当前时间不超过一定时间的
             */
            var ACTaskEndTimeHour = Convert.ToInt32(ConfigurationManager.AppSettings["ACTaskEndTimeHour"]);
            var promotionList = await promotionRepo.GetListAsync(x => x.Status == Status.Normal && x.IsNeedSign && (x.EndTime > nowTime.AddHours(-ACTaskEndTimeHour)));
            if (promotionList == null || promotionList.Count == 0)
            {
                return;
            }
            var promotionIDList = promotionList.Select(x => x.ID);
            //获取其对应的所有活动报名信息（已审核通过（或不需要审核）但还未核销且已经发券的报名）
            var promotionSignList = await promotionSignRepo.GetListAsync(x => promotionIDList.Contains(x.PromotionID) && (x.AuditStatus == AuditStatus.AuditYes || x.AuditStatus == null) && !x.IsConsumed && x.CouponID > 0);
            if (promotionSignList == null || promotionSignList.Count == 0)
            {
                return;
            }

            await CouponService.Instance.DealPromSign(promotionSignList);
        }



    }
}
