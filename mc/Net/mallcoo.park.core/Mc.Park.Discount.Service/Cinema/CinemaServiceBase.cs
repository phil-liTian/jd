using Mc.Cinema.Entity;
using Mc.Cinema.Repository;
using Mc.Park.Entity;
using System;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class CinemaServiceBase
    {
        protected CinemaConfigRepo cinemaConfigRepo =RepositoryContainer.Resolve<CinemaConfigRepo>();
        protected CinemaDiscountRepo cinemaDiscountRepo = RepositoryContainer.Resolve<CinemaDiscountRepo>();
        protected CinemaOrderRepo cinemaOrderRepo = RepositoryContainer.Resolve<CinemaOrderRepo>();
        protected CinemaOrderLogRepo cinemaOrderLogRepo = RepositoryContainer.Resolve<CinemaOrderLogRepo>();
        protected ExternCallLogRepo interfaceCallLogRepo = RepositoryContainer.Resolve<ExternCallLogRepo>();
        protected BonusAllowanceUseInfoRepo bonusAllowanceUseInfoRepo = RepositoryContainer.Resolve<BonusAllowanceUseInfoRepo>();
        protected CouponAllowanceUseInfoRepo couponAllowanceUseInfoRepo = RepositoryContainer.Resolve<CouponAllowanceUseInfoRepo>();
        protected FirstAllowanceUseInfoRepo firstAllowanceUseInfoRepo = RepositoryContainer.Resolve<FirstAllowanceUseInfoRepo>();
        protected DefaultAllowanceUseInfoRepo defaultAllowanceUseInfoRepo = RepositoryContainer.Resolve<DefaultAllowanceUseInfoRepo>();
        protected MemberAllowanceUseInfoRepo memberAllowanceUseInfoRepo = RepositoryContainer.Resolve<MemberAllowanceUseInfoRepo>();
        protected PaidMemberAllowanceUseInfoRepo paidMemberAllowanceUseInfoRepo = RepositoryContainer.Resolve<PaidMemberAllowanceUseInfoRepo>();
        protected BudgetUseRecordRepo budgetUseRecordRepository= RepositoryContainer.Resolve<BudgetUseRecordRepo>();
        protected DiscountMemberAllowanceUseInfoRepo discountMemberAllowanceUseInfoRepo = RepositoryContainer.Resolve<DiscountMemberAllowanceUseInfoRepo>();
        protected DiscountPaidMemberAllowanceUseInfoRepo discountPaidMemberAllowanceUseInfoRepo = RepositoryContainer.Resolve<DiscountPaidMemberAllowanceUseInfoRepo>();

        public string Revert(double time)
        {
            var days = (time / 60 / 24);
            var daysRound = Math.Floor(days);
            var hours = time / 60 - (24 * daysRound);
            var hoursRound = Math.Floor(hours);
            var minutes = time - (24 * 60 * daysRound) - (60 * hoursRound);
            var minutesRound = Math.Floor(minutes);
            var str = (daysRound > 0 ? daysRound + "天" : "") + (hoursRound > 0 ? hoursRound + "小时" : "") + (minutesRound > 0 ? minutesRound + "分钟" : "");

            return str;
        }

        public DiscountService.ContractModel.RightsModel GetRightsInfo(string orderRecord, CinemaOrder order)
        {
            DiscountService.ContractModel.RightsModel model = new DiscountService.ContractModel.RightsModel();
            try
            {
                model.RightsID = GetModelValue($"CustomFeeIDs{orderRecord}", order);
                model.RightsName = GetModelValue($"CustomFeeName{orderRecord}", order);
                model.Amount = Int32.Parse(GetModelValue($"CustomFeeAmountOffest{orderRecord}", order));
                model.Minutes = int.Parse(GetModelValue($"CustomFeeTimeOffset{orderRecord}", order));
            }
            catch
            { }
            return model;
        }

        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 设置类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="Value"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 预算调整
        protected async Task Insert_Budget(long mallid, long shopid, long cinemaID, int useType,
            long adjustmentAmount, long creatorID, string creator)
        {
            try
            {
                var entity = new BudgetUseRecord()
                {
                    MallID = mallid,
                    ShopID = shopid,
                    CinemaID = cinemaID,
                    UseType = useType,
                    AdjustmentAmount = adjustmentAmount,
                    CreateTime = DateTime.Now,
                    CreatorID = creatorID,
                    Creator = creator
                };
                await budgetUseRecordRepository.Insert_Record(entity: entity);
            }
            catch
            {

            }
        }
        #endregion
    }
}
