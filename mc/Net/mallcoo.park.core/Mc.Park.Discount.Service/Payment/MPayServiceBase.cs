using Mc.DiscountCore.Repository;
using Mc.MallcooPay.Entity;
using Mc.Park.Entity;
using Mc.Payment.Repository;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class MPayServiceBase
    {
        //protected CinemaConfigRepo cinemaConfigRepo = RepositoryContainer.Resolve<CinemaConfigRepo>();
        //protected CinemaDiscountRepo cinemaDiscountRepo = RepositoryContainer.Resolve<CinemaDiscountRepo>();
        protected PaymentOrderRepo paymentOrderRepo = RepositoryContainer.Resolve<PaymentOrderRepo>();
        //protected CinemaOrderLogRepo cinemaOrderLogRepo = RepositoryContainer.Resolve<CinemaOrderLogRepo>();
        //protected ExternCallLogRepo interfaceCallLogRepo = RepositoryContainer.Resolve<ExternCallLogRepo>();
        protected BonusUseInfoRepo bonusUseInfoRepo = RepositoryContainer.Resolve<BonusUseInfoRepo>();
        protected CouponUseInfoRepo couponUseInfoRepo = RepositoryContainer.Resolve<CouponUseInfoRepo>();
        protected MemberUseInfoRepo memberUseInfoRepo = RepositoryContainer.Resolve<MemberUseInfoRepo>();
        protected BonusRightsSetRepo bonusRightsSetRepo = RepositoryContainer.Resolve<BonusRightsSetRepo>();
        //protected FirstAllowanceUseInfoRepo firstAllowanceUseInfoRepo = RepositoryContainer.Resolve<FirstAllowanceUseInfoRepo>();
        //protected DefaultAllowanceUseInfoRepo defaultAllowanceUseInfoRepo = RepositoryContainer.Resolve<DefaultAllowanceUseInfoRepo>();
        //protected MemberAllowanceUseInfoRepo memberAllowanceUseInfoRepo = RepositoryContainer.Resolve<MemberAllowanceUseInfoRepo>();
        //protected PaidMemberAllowanceUseInfoRepo paidMemberAllowanceUseInfoRepo = RepositoryContainer.Resolve<PaidMemberAllowanceUseInfoRepo>();
        protected CouponRightsSetRepo couponRightsSetRepo = RepositoryContainer.Resolve<CouponRightsSetRepo>();
        protected MemberRightsSetRepo memberRightsSetRepo = RepositoryContainer.Resolve<MemberRightsSetRepo>();
        protected MallAllowancedDataRepo mallAllowancedDataRepo = RepositoryContainer.Resolve<MallAllowancedDataRepo>();
        protected RandomReductionRepo randomReductionRepo = RepositoryContainer.Resolve<RandomReductionRepo>();
        protected RandomReductionUseInfoRepo randomReductionUseInfoRepo = RepositoryContainer.Resolve<RandomReductionUseInfoRepo>();
        protected RandomItemRepo randomItemRepo = RepositoryContainer.Resolve<RandomItemRepo>();
        protected RandomItemBudgetDataRepo randomItemBudgetDataRepo = RepositoryContainer.Resolve<RandomItemBudgetDataRepo>();

        protected QDDZCouponRightsSetRepo qdDZCouponRightsSetRepo = RepositoryContainer.Resolve<QDDZCouponRightsSetRepo>();
        protected FullMinusRightSetRepo fullMinusRightSetRepo = RepositoryContainer.Resolve<FullMinusRightSetRepo>();
        protected FullMinusUseInfoRepo fullMinusUseInfoRepo = RepositoryContainer.Resolve<FullMinusUseInfoRepo>();
        protected FullMinusDataRepo fullMinusDataRepo = RepositoryContainer.Resolve<FullMinusDataRepo>();
        protected FullMinusBudgetDataRepo fullMinusBudgetDataRepo = RepositoryContainer.Resolve<FullMinusBudgetDataRepo>();

        protected BonusAllowancedDataRepo bonusAllowancedDataRepo = RepositoryContainer.Resolve<BonusAllowancedDataRepo>();

        protected GoldGardenCouponRightsSetRepo goldGardenCouponRightsSetRepo = RepositoryContainer.Resolve<GoldGardenCouponRightsSetRepo>();
        protected DZCouponUseInfoRepo dzCouponUseInfoRepo = RepositoryContainer.Resolve<DZCouponUseInfoRepo>();
        protected RedutionCouponRightsSetRepo redutionCouponRightsSetRepo = RepositoryContainer.Resolve<RedutionCouponRightsSetRepo>();
        
        protected PaymentRefundOrderRepo paymentRefundOrderRepo = RepositoryContainer.Resolve<PaymentRefundOrderRepo>();
        protected Park.Service.Repository.BonusRetrunTaskRepo bonusRetrunTaskRepo = RepositoryContainer.Resolve<Park.Service.Repository.BonusRetrunTaskRepo>();

        protected DiscountDeductInfoRepo discountDeductInfoRepo = RepositoryContainer.Resolve<DiscountDeductInfoRepo>();

        public DiscountService.ContractModel.RightsModel GetRightsInfo(string orderRecord, PaymentOrder order)
        {
            DiscountService.ContractModel.RightsModel model = new DiscountService.ContractModel.RightsModel();
            var deduItem = order.DeductionDetails.FirstOrDefault(x => x.OrderRecord == orderRecord);
            if(deduItem !=null)
            {
                model.RightsID = deduItem.Identify;
                model.RightsName = deduItem.RightsName;
                model.Amount = deduItem.AmountOffset;
                model.AllowanceAmount = deduItem.AllowanceAmountOffset;
            }
            return model;
        }


        public async Task<int> FixRefundOrder(long mallID)
        {
            var nowDate = DateTime.Now.AddDays(-7);
            var list = await paymentRefundOrderRepo.GetListAsync(x => x.MallID == mallID && !x.Executed && x.RefundStatus == MallcooPay.Enum.RefundStatus.WaitRefundAuto && x.CreateTime >= nowDate, skip: 0, limit: 1000);
            if (list?.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var model = list[i];
                    await paymentRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, x => x.Set(m => m.Executed, true).Set(m => m.RefundStatus, MallcooPay.Enum.RefundStatus.WaitRefundManual));
                }
                return list.Count;
            }
            return -1;
        }
    }
}
