using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 补差回退订单创建任务，本任务不执行任何请求，只是拆解任务
    /// </summary>
    [DependencyIoc(typeof(SubsidyReturnOrderCreateJob))]
    public class SubsidyReturnOrderCreateJob : JobBase<SubsidyReturnTempOrderTask>
    {
        ISubsidyReturnTempOrderTaskRepository subsidyReturnTempOrderTaskRepository;
        IRefundOrderExtendRepository refundOrderExtendRepository;
        ISubsidyReturnOrderRepository subsidyReturnOrderRepository;
        ISubsidyReturnOrderTaskRepository subsidyReturnOrderTaskRepository;
        ISubsidyOrderRepository subsidyOrderRepository;
        IRefundOrderRepository refundOrderRepository;
        IAppAccountService _accountService;
        ICacheService _cacheService;

        readonly IPaymentOrderRepository _paymentOrderRepository;

        public SubsidyReturnOrderCreateJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            subsidyReturnTempOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyReturnTempOrderTaskRepository>(_services);
            refundOrderExtendRepository = ObjectFactory.GetInstance<IRefundOrderExtendRepository>(_services);
            subsidyReturnOrderRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
            subsidyReturnOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderTaskRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);

            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SubsidyReturnTempOrderTask> GetJobTask(int secons)
        {
            //return null;
            return await subsidyReturnTempOrderTaskRepository.GetOneTask(secons);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task RemoveTask(SubsidyReturnTempOrderTask task)
        {
            await subsidyReturnTempOrderTaskRepository.Remove(task.ID);
        }

        /// <summary>
        /// 执行补差回退相关订单的创建
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubsidyReturnTempOrderTask task, CancellationTokenSource token)
        {
            //首先判断当前退款订单是否需要补差回退
            var refundOrderExtend = await refundOrderExtendRepository.GetRefundOrderExtend(task.ID, task.MallId);
            var refundOrder = await refundOrderRepository.GetAsync(task.ID);
            var subsidyOrder = await subsidyOrderRepository.GetSubsidyOrderByPayOrderId(refundOrder.PayOrderId);
            if (refundOrderExtend.SubsidyReturnData == null || refundOrderExtend.SubsidyReturnData.SubsidyReturnAmount == 0)//不需要补差回退
            {
                return true;
            }
            //获取支付订单
            var payOrder = await _paymentOrderRepository.GetAsync(refundOrder.PayOrderId);
            //获取退款单列表
            var refundOrderList = await refundOrderRepository.GetRefundOrderByOrderNo(refundOrder.PayOrderId, refundOrder.MallId);
            bool isAllRefund = false;
            if (payOrder != null && refundOrderList.Where(p => p.PayOrderId == subsidyOrder.PayOrderId && p.State == Enum.RefundState.Refunded).Sum(x => x.RefundAmount) == payOrder.Amount)
            {
                isAllRefund = true;
            }

            //渠道不能补差或者退款完成并且结算中心补差状态为补差失败
            bool isNotAllowSubsidyRefund = (subsidyOrder.PayChannelSubsidy.SubsidiesStatus == SubsidiesStatus.FAIL && subsidyOrder.PayChannelSubsidy.Code.Trim() == "INVALID_REQUEST" && subsidyOrder.PayChannelSubsidy.Message.Trim() == "对应的订单不能补差")
                || (isAllRefund && subsidyOrder.SettlementSubsidy.SubsidyDataStatus == SubsidyDataStatus.Fail);

            //如果退款已经完成，并且不支持创建补差回退，则不创建补差回退单
            if (refundOrder.State == RefundState.Refunded && isNotAllowSubsidyRefund)
            {
                return true;
            }
            //创建补差回退订单
            var app = await _accountService.GetAccount(task.PayTarget);
            string appName = app?.IdPre ?? "";
            var subsidyReturnOrder = new SubsidyReturnOrder()
            {
                ID = StringUtils.GenerateId(PayCenterConst.SubsidyReturnOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                Channel = refundOrder.Channel,
                Creator = "支付中心",
                CreatorId = 0,
                MallId = refundOrder.MallId,
                MchNo = refundOrderExtend.SubsidyReturnData.SubsidyMchNo,
                PayOrderId = refundOrder.PayOrderId,
                RefundOrderId = refundOrder.Id,
                RefundTransactionNo = refundOrder.RefundTransactionId,
                ReturnAmount = refundOrderExtend.SubsidyReturnData.SubsidyReturnAmount,
                ReturnDescription = refundOrderExtend.SubsidyReturnData.SubsidyReturnDescription,
                SubsidyOrderId = subsidyOrder.ID,
                TransactionNo = refundOrder.TransactionId,
                SPMchNo = refundOrderExtend.SubsidyReturnData.SPMchNo,
                CreateTime = DateTime.Now,
                ShopMchId = subsidyOrder.ShopMchId,
                ChannelSubsidyReturnOrderData = new ChannelSubsidyReturnOrderData()
                {
                    ChannelSubsidyReturnOrderNo = string.Empty,
                    Result = Enum.SubsidyReturnChannelStatus.None.Description(),
                    IsSuccess = false,
                    Code = string.Empty,
                    Message = Enum.SubsidyReturnChannelStatus.None.Description(),
                    SubsidyReturnChannelStatus = Enum.SubsidyReturnChannelStatus.None,
                },
                SettlementUseReturnData = new SettlementUseReturnData()
                {
                    SubsidyBusiness = refundOrderExtend.SubsidyReturnData.SubsidyBusiness,
                    SubsidyPlatform = refundOrderExtend.SubsidyReturnData.SubsidyPlatform,
                    CreateTime = DateTime.Now,
                    Code = 0,
                    Message = Enum.SubsidyReturnSettlementStatus.None.Description(),
                    SubsidyReturnSettlementStatus = Enum.SubsidyReturnSettlementStatus.None
                }
            };
            subsidyReturnOrder.SetCommonData();
            await subsidyReturnOrderRepository.InsertAsync(subsidyReturnOrder);

            //创建回退订单执行任务
            await subsidyReturnOrderTaskRepository.InsertAsync(new SubsidyReturnOrderTask()
            {
                ID = subsidyReturnOrder.ID,
                Channel = refundOrder.Channel,
                MallId = refundOrder.MallId,
                RefundOrderId = refundOrder.Id,
                Amount = refundOrderExtend.SubsidyReturnData.SubsidyReturnAmount,
                Description = refundOrderExtend.SubsidyReturnData.SubsidyReturnDescription,
                MchNo = refundOrderExtend.SubsidyReturnData.SubsidyMchNo,
                RefundTransaction = refundOrder.RefundTransactionId,
                Transaction = refundOrder.TransactionId,

            });
            return true;
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task UnLockTask(SubsidyReturnTempOrderTask task)
        {
            task.Locked = false;
            await subsidyReturnTempOrderTaskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
