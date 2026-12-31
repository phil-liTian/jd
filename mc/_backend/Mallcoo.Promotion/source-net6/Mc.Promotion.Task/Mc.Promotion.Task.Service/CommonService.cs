using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Park.DiscountCore.ContractModel;
using Mc.Promotion.TaskCore.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 公共使用
    /// </summary>
    public class CommonService
    {
        #region 仓储与构造
        /// <summary>
        /// 每次最多处理数量
        /// </summary>
        private const int maxCountPerTime = 50;
        private CouponUseInfoRepo useCouponReop;
        private ActivityDiscountRefundRecordRepo discountRefundRecordRepo;
        public CommonService(CouponUseInfoRepo couponUseInfoRep, ActivityDiscountRefundRecordRepo discountRefundRecordRepo)
        {
            this.useCouponReop = couponUseInfoRep;
            this.discountRefundRecordRepo = discountRefundRecordRepo;
        }
        #endregion

        #region 回滚权益
        /// <summary>
        /// 回滚权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(PromotionOrder order)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse() { Code = 0 };
            try
            {                
                var discountResult = await Mc.Discount.Service.Client.ServiceClient.GetInstance.RollBackDiscounts(new Discount.Service.ContractModel.RollBackDiscountRequest()
                {
                    MallID = order.MallID,
                    BusiType = 3,
                    //BusiID = order.PromotionID.ToString(),
                    BusinessID = order.ID.ToString(),
                    UID = order.UserID
                });
                if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                {
                    await AddActivityDiscount(order);
                }
                else
                {
                    order.OrderRightsID.Split(',').ToList().ForEach(x =>
                            useCouponReop.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UserID && u.CouponCode == x));
                }
            }
            catch (Exception ex)
            {
                await AddActivityDiscount(order, desc: ex.Message);
            }

            return result;
        }
        #endregion

        #region 增加记录
        private async System.Threading.Tasks.Task AddActivityDiscount(PromotionOrder order, string desc = "")
        {
            await discountRefundRecordRepo.InsertAsync(new ActivityDiscountRefundRecord
            {
                MallID = order.MallID,
                BusiType = 3,
                PromotionID = order.PromotionID,
                OrderID = order.ID,
                UserID = order.UserID,
                TryCount = 3,
                RetryOverCount = 3,
                Desc = desc,
                Status = PromotionTaskStatus.Queue,
                CreateTime = DateTime.Now
            });
        }
        #endregion

    }
}
