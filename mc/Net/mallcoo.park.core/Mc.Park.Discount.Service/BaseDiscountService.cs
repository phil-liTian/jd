using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class BaseDiscountService
    {
        protected ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        protected ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        protected ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        protected MemberRightsLogRepo memberRightsLogRepo = RepositoryContainer.Resolve<MemberRightsLogRepo>();
        //protected CommonPlateRepo commonPlateRepo = RepositoryContainer.Resolve<CommonPlateRepo>();
        //protected ParkFeeInvoiceRepo invoiceRepo = RepositoryContainer.Resolve<ParkFeeInvoiceRepo>();
        protected ParkMemberRightsRepo parkMemberRightsRepo = RepositoryContainer.Resolve<ParkMemberRightsRepo>();
        protected ParkMallAllowanceRepo parkMallAllowanceRepo = RepositoryContainer.Resolve<ParkMallAllowanceRepo>();
        protected ParkFeeOrderRepo orderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        protected RemainSpacesRepo remainSpacesRepo = RepositoryContainer.Resolve<RemainSpacesRepo>();
        protected ParkFeeRefundOrderRepo parkFeeRefundOrderRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderRepo>();
        protected ParkFeeRefundOrderLogRepo parkFeeRefundOrderLogRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo>();
        protected InterfaceFuseLogRepo interfaceFuseLogRepo = RepositoryContainer.Resolve<InterfaceFuseLogRepo>();
        protected CalendarRepo calendarRepo = RepositoryContainer.Resolve<CalendarRepo>();
        protected ParkBonusLogRepo parkBonusLogRepo = RepositoryContainer.Resolve<ParkBonusLogRepo>();    
        protected BonusProSettingRepo bonusProSettingRepo = RepositoryContainer.Resolve<BonusProSettingRepo>();
        protected ParkBonusProLogRepo parkBonusProLogRepo = RepositoryContainer.Resolve<ParkBonusProLogRepo>();
        protected ParkCouponLogRepo parkCouponLogRepo = RepositoryContainer.Resolve<ParkCouponLogRepo>();
        protected EnterInfoRepo enterInfoRepo = RepositoryContainer.Resolve<EnterInfoRepo>();
        protected BindCarInfoRepo bindCarInfoRepo = RepositoryContainer.Resolve<BindCarInfoRepo>();
        protected ParkAuthConfigRepo parkAuthConfigRepo = RepositoryContainer.Resolve<ParkAuthConfigRepo>();
        //protected UserAuthInfoRepo userAuthInfoRepo = RepositoryContainer.Resolve<UserAuthInfoRepo>();
        //protected BindCarSettingRepo bindCarSettingRepo = RepositoryContainer.Resolve<BindCarSettingRepo>();
        protected VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        protected TicketRepo ticketRepo = RepositoryContainer.Resolve<TicketRepo>();
        //protected ParkDiscountRepo parkDiscountRepo = RepositoryContainer.Resolve<ParkDiscountRepo>();
        protected ParkOfflineDeductionTypesRepo parkOfflineDeductionTypesRepo = RepositoryContainer.Resolve<ParkOfflineDeductionTypesRepo>();
        protected ParkPaidMemberRepo parkPaidMemberRepo = RepositoryContainer.Resolve<ParkPaidMemberRepo>();
        protected ParkCouponWhiteListRepo parkCouponWhiteListRepo = RepositoryContainer.Resolve<ParkCouponWhiteListRepo>();
        protected DZFRXTDBounsRepo dZFRXTDBounsRepo = RepositoryContainer.Resolve<DZFRXTDBounsRepo>();
        protected DZDiscountUseInfoRepo dzDiscountUseInfoRepo = RepositoryContainer.Resolve<DZDiscountUseInfoRepo>();
        protected XCDiscountUseInfoRepo xcDiscountUseInfoRepo = RepositoryContainer.Resolve<XCDiscountUseInfoRepo>();
        protected DZCommonRightSetRepo dzCommonRightsSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();
        protected IGCDiscountRuleRepo igcDiscountRuleRepo = RepositoryContainer.Resolve<IGCDiscountRuleRepo>();
        protected IGCDiscountBonusRuleRepo igcDiscountBonusRuleRepo = RepositoryContainer.Resolve<IGCDiscountBonusRuleRepo>();
        protected XtdParkBonusSettingRepo xtdParkBonusSettingRepo = RepositoryContainer.Resolve<XtdParkBonusSettingRepo>();
        protected JMRightUseInfoRepo jmRightUseInfoRepo = RepositoryContainer.Resolve<JMRightUseInfoRepo>();
        protected TimeLimitBonusProSettingRepo timeLimitBonusProSettingRepo = RepositoryContainer.Resolve<TimeLimitBonusProSettingRepo>();
        protected InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        protected BonusLimitSettingRepo bonusLimitSettingRepo = RepositoryContainer.Resolve<BonusLimitSettingRepo>();
        protected LimitRightSetRepo limitRightSetRepo = RepositoryContainer.Resolve<LimitRightSetRepo>();

        protected MemberProRightsLogRepo memberProRightsLogRepo = RepositoryContainer.Resolve<MemberProRightsLogRepo>();
        protected MemberProSettingRepo memberProSettingRepo = RepositoryContainer.Resolve<MemberProSettingRepo>();
        protected JDCarCouponRightSetRepo jdCarCouponRightSetRepo = RepositoryContainer.Resolve<JDCarCouponRightSetRepo>();

        protected XHJParkCouponSetRepo xhjParkCouponSetRepo = RepositoryContainer.Resolve<XHJParkCouponSetRepo>();
        protected XHJBonusRightSetRepo xhjBonusRightSetRepo = RepositoryContainer.Resolve<XHJBonusRightSetRepo>();
        protected XHJMemberRightSetRepo xhjMemberRightSetRepo = RepositoryContainer.Resolve<XHJMemberRightSetRepo>();
        protected XHJBlankRecordRepo xhjBlankRecordRepo = RepositoryContainer.Resolve<XHJBlankRecordRepo>();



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

        public DiscountService.ContractModel.RightsModel GetRightsInfo(string orderRecord, Entity.ParkFeeOrder order)
        {
            DiscountService.ContractModel.RightsModel model = new DiscountService.ContractModel.RightsModel();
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
            { }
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

    }
}
