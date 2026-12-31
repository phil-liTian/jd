using Mc.CouponThird.API.ContractModel.DTO;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.Coupon
{
    /// <summary>
    /// 集团券
    /// </summary>
    public class GroupCouponService //:ICouponService
    {
        #region 仓储
        private static PromotionSignRepo promotionSignRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }

        #endregion


        /// <summary>
        /// 更具核销状态更新报名签到状态
        /// </summary>
        /// <param name="ps"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateVerifyStatus(PromotionSign ps)
        {
            var requestCoupon= new CouponDetailParam(){MallID= ps.MallID ,UserID = ps.UID ,Code= ps.Vcode };
            var responseCoupon = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.CouponDetailAsync(requestCoupon);
            if (responseCoupon.Code != Mc.CouponThird.ClientCode.APIClientCode.Success || responseCoupon.Data == null)
            {
                Mc.Log.Log4Helper.GetInstance.Info("Group_ActivityConsumedTaskService error，Promotion.ID：{0}，PromotionSign.ID：{1}，responseCoupon.Code：{2}，responseCoupon.Message：{3}"
                    , ps.PromotionID, ps.ID, responseCoupon.Code, responseCoupon.Message);

                return false;
            }
            if (responseCoupon.Data.State == Mc.CouponThird.Enum.CouponStatus.Used)
            {
                //将该报名调整为已核销
                await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == ps.ID && (x.AuditStatus == AuditStatus.AuditYes || x.AuditStatus == null)
                && !x.IsConsumed && x.CouponID > 0,
                PromotionSignRepo.Update.Set(x => x.IsConsumed, true));//.Set(x => x.ConsumeTime, responseCoupon.Data).Set(x => x.ConsumeOperator, responseCoupon.Data.OperatorName)

                return true;
            }

            return true;
        }
    }
}
