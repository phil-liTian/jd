
using Mc.DiscountCore.Repository;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

namespace Mc.Park.DiscountService.WebApi.StandardService
{
    public class BasicParkService
    {
        protected ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        protected ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        protected ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        protected MemberRightsLogRepo memberRightsLogRepo = RepositoryContainer.Resolve<MemberRightsLogRepo>();
        //protected CommonPlateRepo commonPlateRepo = RepositoryContainer.Resolve<CommonPlateRepo>();
        //protected ParkFeeInvoiceRepo invoiceRepo = RepositoryContainer.Resolve<ParkFeeInvoiceRepo>();
        protected ParkMemberRightsRepo parkMemberRightsRepo = RepositoryContainer.Resolve< ParkMemberRightsRepo>();
        protected ParkMallAllowanceRepo parkMallAllowanceRepo = RepositoryContainer.Resolve<ParkMallAllowanceRepo>();
        protected ParkFeeOrderRepo orderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        protected RemainSpacesRepo remainSpacesRepo = RepositoryContainer.Resolve<RemainSpacesRepo>();
        protected ParkFeeRefundOrderRepo parkFeeRefundOrderRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderRepo>();
        protected ParkFeeRefundOrderLogRepo parkFeeRefundOrderLogRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo>();
        protected InterfaceFuseLogRepo interfaceFuseLogRepo = RepositoryContainer.Resolve<InterfaceFuseLogRepo>();
        protected CalendarRepo calendarRepo = RepositoryContainer.Resolve<CalendarRepo>();
        protected ParkBonusLogRepo parkBonusLogRepo = RepositoryContainer.Resolve<ParkBonusLogRepo>();
        protected ParkCouponLogRepo parkCouponLogRepo = RepositoryContainer.Resolve<ParkCouponLogRepo>();
        protected EnterInfoRepo enterInfoRepo = RepositoryContainer.Resolve<EnterInfoRepo>();
        protected BindCarInfoRepo bindCarInfoRepo = RepositoryContainer.Resolve<BindCarInfoRepo>();
        protected ParkAuthConfigRepo parkAuthConfigRepo = RepositoryContainer.Resolve<ParkAuthConfigRepo>();
        protected UserAuthInfoRepo userAuthInfoRepo = RepositoryContainer.Resolve<UserAuthInfoRepo>();
        //protected BindCarSettingRepo bindCarSettingRepo = RepositoryContainer.Resolve<BindCarSettingRepo>();
        protected VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        protected TicketRepo ticketRepo = RepositoryContainer.Resolve<TicketRepo>();
        //protected ParkDiscountRepo parkDiscountRepo = RepositoryContainer.Resolve<ParkDiscountRepo>();
        protected ParkOfflineDeductionTypesRepo parkOfflineDeductionTypesRepo = RepositoryContainer.Resolve<ParkOfflineDeductionTypesRepo>();
		protected ParkPaidMemberRepo parkPaidMemberRepo = RepositoryContainer.Resolve<ParkPaidMemberRepo>();
        protected ParkCouponWhiteListRepo parkCouponWhiteListRepo = RepositoryContainer.Resolve<ParkCouponWhiteListRepo>();
        protected DZFRXTDBounsRepo dZFRXTDBounsRepo = RepositoryContainer.Resolve<DZFRXTDBounsRepo>();

        //Discount20
        protected Mc.DiscountCore.Repository.DiscountMallRightsRepo discountMallRightsRepo = RepositoryContainer.Resolve<Mc.DiscountCore.Repository.DiscountMallRightsRepo>();
        protected Mc.DiscountCore.Repository.DiscountSettingRepo discountSettingRepo = RepositoryContainer.Resolve<Mc.DiscountCore.Repository.DiscountSettingRepo>();
        protected Mc.DiscountCore.Repository.DiscountRuleSettingRepo discountRuleSettingRepo = RepositoryContainer.Resolve<Mc.DiscountCore.Repository.DiscountRuleSettingRepo>();
        protected DiscountDeductInfoRepo discountDeductInfoRepo = RepositoryContainer.Resolve<DiscountDeductInfoRepo>();
        protected Mc.DiscountCore.Repository.DiscountSettingDicRepo discountSettingDicRepo = RepositoryContainer.Resolve<Mc.DiscountCore.Repository.DiscountSettingDicRepo>();

        protected RandomReductionRepo randomReductionRepo = RepositoryContainer.Resolve<RandomReductionRepo>();
        protected RandomReductionUseInfoRepo randomReductionUseInfoRepo = RepositoryContainer.Resolve<RandomReductionUseInfoRepo>();
        protected RandomItemRepo randomItemRepo = RepositoryContainer.Resolve<RandomItemRepo>();
        protected RandomItemBudgetDataRepo randomItemBudgetDataRepo = RepositoryContainer.Resolve<RandomItemBudgetDataRepo>();
        protected ShopReductionFactoryRepo shopReductionFactoryRepo = RepositoryContainer.Resolve<ShopReductionFactoryRepo>();
        protected GreenCarSettingRepo greenCarSettingRepo = RepositoryContainer.Resolve<GreenCarSettingRepo>();
        protected NewEnergyUseInfoRepo newEnergyUseInfoRepo = RepositoryContainer.Resolve<NewEnergyUseInfoRepo>();
        protected BonusProSettingRepo bonusProSettingRepo = RepositoryContainer.Resolve<BonusProSettingRepo>();
        protected ParkBonusProLogRepo parkBonusProLogRepo = RepositoryContainer.Resolve<ParkBonusProLogRepo>();
        protected MemberProSettingRepo memberProSettingRepo = RepositoryContainer.Resolve<MemberProSettingRepo>();
        protected MemberProRightsLogRepo memberProRightsLogRepo = RepositoryContainer.Resolve<MemberProRightsLogRepo>();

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

        public ContractModel.RightsModel GetRightsInfo(string orderRecord, Entity.ParkFeeOrder order)
        {
            ContractModel.RightsModel model = new ContractModel.RightsModel();
            try
            {

                if (int.Parse(orderRecord) <= 10)
                {
                    model.RightsID = GetModelValue($"StandardFeeIDs{orderRecord}", order);
                    model.RightsName = GetModelValue($"StandardFeeName{orderRecord}", order);
                    model.Amount = Int32.Parse(GetModelValue($"StandardFeeAmountOffest{orderRecord}", order));
                    model.Minutes = int.Parse(GetModelValue($"StandardFeeTimeOffset{orderRecord}", order));
                }
                else
                {
                    model.RightsID = GetModelValue($"CustomFeeIDs{orderRecord}", order);
                    model.RightsName = GetModelValue($"CustomFeeName{orderRecord}", order);
                    model.Amount = Int32.Parse(GetModelValue($"CustomFeeAmountOffest{orderRecord}", order));
                    model.Minutes = int.Parse(GetModelValue($"CustomFeeTimeOffset{orderRecord}", order));
                }
            }
            catch
            {}
            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isNeedCheck"></param>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<bool> CanUseBindCar(bool isNeedCheck, long mallID, long uid, string plateNo)
        {
            if (isNeedCheck)
            {
                var bindModel = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo && !x.IsDel, readPreference: ReadPreference.Primary);
                return bindModel != null;
            }
            return isNeedCheck;
        }

        public void WriteNLog(string msg)
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Error(msg);
            }
            catch (Exception)
            {
            }
        }
    }
}
