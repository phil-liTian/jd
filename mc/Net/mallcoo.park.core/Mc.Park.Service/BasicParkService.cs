

using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;

namespace Mc.Park.Service
{
    public class BasicParkService
    {
        protected ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        protected ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        protected ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        protected MemberRightsLogRepo memberRightsLogRepo = RepositoryContainer.Resolve<MemberRightsLogRepo>();
        protected CommonPlateRepo commonPlateRepo = RepositoryContainer.Resolve<CommonPlateRepo>();
        protected ParkFeeInvoiceRepo invoiceRepo = RepositoryContainer.Resolve<ParkFeeInvoiceRepo>();
        protected ParkMemberRightsRepo parkMemberRightsRepo = RepositoryContainer.Resolve<ParkMemberRightsRepo>();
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
        protected BindCarSettingRepo bindCarSettingRepo = RepositoryContainer.Resolve<BindCarSettingRepo>();
        protected VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        protected TicketRepo ticketRepo = RepositoryContainer.Resolve<TicketRepo>();
        protected ParkDiscountRepo parkDiscountRepo = RepositoryContainer.Resolve<ParkDiscountRepo>();
        protected ParkOfflineDeductionTypesRepo parkOfflineDeductionTypesRepo = RepositoryContainer.Resolve<ParkOfflineDeductionTypesRepo>();
        protected MallRightsRepo mallRightsRepo = RepositoryContainer.Resolve<MallRightsRepo>();
        protected ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();
        protected ParkFeeInvoiceSetRepo parkFeeInvoiceSetRepo = RepositoryContainer.Resolve<ParkFeeInvoiceSetRepo>();

        protected ParkInvoiceCenterRepo iCenterRepo = RepositoryContainer.Resolve<ParkInvoiceCenterRepo>();
        protected ParkingFeeLogRepo parkingFeeLogRepo = RepositoryContainer.Resolve<ParkingFeeLogRepo>();
        protected InterfaceRepo interfaceRepo = RepositoryContainer.Resolve<InterfaceRepo>();
        protected CUPBindRepo cupBindRepo = RepositoryContainer.Resolve<CUPBindRepo>();
        protected CMBBindRepo cmbBindRepo = RepositoryContainer.Resolve<CMBBindRepo>();
        protected JDPayBindRepo jdPayBindRepo = RepositoryContainer.Resolve<JDPayBindRepo>();
        protected DZHuaRunCDSettingRepo dzHuaRunCDSettingRepo = RepositoryContainer.Resolve<DZHuaRunCDSettingRepo>();
        protected DeductionLogRepo deductionLogRepo = RepositoryContainer.Resolve<DeductionLogRepo>();
        protected MallPayChannelOrderRepo mallPayChannelOrderRepo = RepositoryContainer.Resolve<MallPayChannelOrderRepo>();
        protected MallPayChannelRepo mallPayChannelRepo = RepositoryContainer.Resolve<MallPayChannelRepo>();
        protected ParkFeeOrderLogRepo_Backup parkFeeOrderLogRepo_Backup = RepositoryContainer.Resolve<ParkFeeOrderLogRepo_Backup>();
        protected Repository.OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<Repository.OrderExportTaskRepo>();
        protected Repository.OrderExportTaskLogRepo orderExportTaskLogRepo = RepositoryContainer.Resolve<Repository.OrderExportTaskLogRepo>();

        //3.1
        protected DiscountCore.Repository.DiscountMallRightsRepo discountMallRightsRepo = RepositoryContainer.Resolve<DiscountCore.Repository.DiscountMallRightsRepo>();
        protected DiscountCore.Repository.DiscountSettingRepo discountSettingRepo = RepositoryContainer.Resolve<DiscountCore.Repository.DiscountSettingRepo>();

        protected Repository.UUIDInfoRepo _uuidInfoRepo = RepositoryContainer.Resolve<Repository.UUIDInfoRepo>();

        protected Repository.OrderNodeTaskRepo orderNodeTaskRepo = RepositoryContainer.Resolve<Repository.OrderNodeTaskRepo>();
        protected Repository.PorscheOrderTaskRepo porscheOrderTaskRepo = RepositoryContainer.Resolve<Repository.PorscheOrderTaskRepo>();

        protected RandomReductionRepo randomReductionRepo = RepositoryContainer.Resolve<RandomReductionRepo>();
        protected RandomItemRepo randomItemRepo = RepositoryContainer.Resolve<RandomItemRepo>();
        protected RandomReductionUseInfoRepo randomReductionUseInfoRepo = RepositoryContainer.Resolve<RandomReductionUseInfoRepo>();

        protected ShopReductionStatisticTaskRepo shopReductionStatisticTaskRepo = RepositoryContainer.Resolve<ShopReductionStatisticTaskRepo>();
        protected ShopReductionFactoryRepo shopReductionFactoryRepo = RepositoryContainer.Resolve<ShopReductionFactoryRepo>();
        protected ShopReductionDayStatisticRepo shopReductionDayStatisticRepo = RepositoryContainer.Resolve<ShopReductionDayStatisticRepo>();
        protected ShopReductionBudgetRepo shopReductionBudgetRepo = RepositoryContainer.Resolve<ShopReductionBudgetRepo>();
        
        protected CMBEnterNotifyTaskRepo cmbEnterNotifyTaskRepo = RepositoryContainer.Resolve<CMBEnterNotifyTaskRepo>();
        protected UUIDUpdateTaskRepo uUIDUpdateTaskRepo = RepositoryContainer.Resolve<UUIDUpdateTaskRepo>();
        protected OrderInvoiceFixTaskRepo orderInvoiceFixTaskRepo = RepositoryContainer.Resolve<OrderInvoiceFixTaskRepo>();

        protected EventUnitRepo eventUnitRepo = RepositoryContainer.Resolve<EventUnitRepo>();
        protected EventUnitFactory eventUnitFactory = RepositoryContainer.Resolve<EventUnitFactory>();

        protected AuthChannelsEnterNodeTaskRepo authChannelsEnterNodeTaskRepo = RepositoryContainer.Resolve<AuthChannelsEnterNodeTaskRepo>();
        protected AliPayOrderNodeTaskRepo aliPayOrderNodeTaskRepo = RepositoryContainer.Resolve<AliPayOrderNodeTaskRepo>();

        protected ParkUserOperateLogRepo parkUserOperateLogRepo = RepositoryContainer.Resolve<ParkUserOperateLogRepo>();
        protected AliMYMallIDSetsRepo aliMYMallIDSetsRepo = RepositoryContainer.Resolve<AliMYMallIDSetsRepo>(); 
        protected InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>(); 
        
        protected JDCarCouponRightSetRepo jdCarCouponRightSetRepo = RepositoryContainer.Resolve<JDCarCouponRightSetRepo>();
        protected JMRightUseInfoRepo jmRightUseInfoRepo = RepositoryContainer.Resolve<JMRightUseInfoRepo>();

    }
}
