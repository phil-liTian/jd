using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Subsidy;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Repository.Mongo.Subsidy;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.SubsidyProvider
{
    /// <summary>
    /// 基类补差实现
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseSusbsidyProvider<TAccount> : ISubsidyProvider where TAccount : BasePayAccount
    {
        private readonly ISubsidyOrderRepository subsidyOrderRepository;
        private readonly ISettlementClientWrap settlementClientWrap;
        private readonly ISubsidyReturnOrderRepository subsidyReturnOrderRepository;
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IPayOrderExtendRepository _OrderExtendRepository;
        protected readonly ISubsidyOrderQueryTaskRepository subsidyOrderQueryTaskRepository;
        protected readonly Log _log;
        protected readonly ISubsidyCombineOrderRepository subsidyCombineOrderRepository;

        public BaseSusbsidyProvider(Log log, Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _log = log;
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            settlementClientWrap = ObjectFactory.GetInstance<ISettlementClientWrap>(_services);
            subsidyReturnOrderRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _OrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            subsidyOrderQueryTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderQueryTaskRepository>(_services);
            subsidyCombineOrderRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderRepository>(_services);
        }

        /// <summary>
        /// 拿去支付账号
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<TAccount> GetAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<TAccount>(mallId, channel, platformId);
        }


        /// <summary>
        /// 补差接口
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<bool> SubsidyCreate(SubsidyOrderTask task)
        {
            var subsidyOrder = await subsidyOrderRepository.GetAsync(task.ID);
            //先去结算中心使用金额，并且记录相关数据，如果扣减成功，就进行补差接口调用
            var preResponse = await settlementClientWrap.Pre(task);
            subsidyOrder.UpdateTime = DateTime.Now;
            subsidyOrder.SettlementSubsidy.Code = preResponse.Code;
            subsidyOrder.SettlementSubsidy.CreateTime = DateTime.Now;
            subsidyOrder.SettlementSubsidy.Message = preResponse.Message;
            subsidyOrder.SettlementSubsidy.CompleteTime = DateTime.Now;

            //继续请求渠道方的补差接口
            if (preResponse.Code == 1)
            {
                subsidyOrder.SettlementSubsidy.SubsidyDataStatus = SubsidyDataStatus.Complete;

                var account = await this.GetAccount(task.MallId, task.Channel);
                var result = await SubsidyCreate(task, account);
                subsidyOrder.PayChannelSubsidy.Code = result.Code;
                subsidyOrder.PayChannelSubsidy.CompleteTime = DateTime.Now;
                subsidyOrder.PayChannelSubsidy.CreateTime = DateTime.Now;
                subsidyOrder.PayChannelSubsidy.SubsidiesStatus = result.IsSuccess ? SubsidiesStatus.SUCCESS : SubsidiesStatus.FAIL;
                subsidyOrder.PayChannelSubsidy.Message = result.Message;
                subsidyOrder.SubsidyOrderNo = result.SubsidyNo;
                //这边补充相关逻辑
                if (result.IsSuccess)
                {
                    await settlementClientWrap.Ensure(subsidyOrder, true);
                    //将订单修改为可以进行完结
                    //await _OrderExtendRepository.CanFinishSharing(task.PayOrderId);

                    #region 商圈收付通调整逻辑
                    if (task.Channel == (int)PayChannel.WxBusinessCirclePay)
                    {
                        await _OrderExtendRepository.CanBeginSharing(task.PayOrderId);
                    }
                    else
                    {
                        //将订单修改为可以进行完结
                        await _OrderExtendRepository.CanFinishSharing(task.PayOrderId);
                    }
                    #endregion


                }
                else
                {
                    subsidyOrder.SettlementSubsidy.SubsidyDataStatus = SubsidyDataStatus.FundRoolBack;
                    subsidyOrder.SettlementSubsidy.Message = SubsidyDataStatus.FundRoolBack.Description();
                    await settlementClientWrap.Ensure(subsidyOrder, false);
                }
                await subsidyOrderRepository.UpdateById(subsidyOrder);
            }
            else //如果结算中心失败了，只记录结算中心的返回结果
            {
                subsidyOrder.SettlementSubsidy.SubsidyDataStatus = SubsidyDataStatus.Fail;
                await subsidyOrderRepository.UpdateById(subsidyOrder);
            }
            return true;
        }

        /// <summary>
        /// 请求补差
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected abstract Task<SubsidyCreatModel> SubsidyCreate(SubsidyOrderTask task, TAccount account);


        /// <summary>
        /// 补差回退
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> SubsidyReturn(SubsidyReturnOrderTask task)
        {
            var subsidyReturnOrder = await subsidyReturnOrderRepository.GetAsync(task.ID);
            var subsidyOrder = await subsidyOrderRepository.GetSubsidyOrderByPayOrderId(subsidyReturnOrder.PayOrderId);
            if (!subsidyOrder.IsCompleteSubsidy())
            {
                return false;
            }

            var account = await this.GetAccount(task.MallId, task.Channel);
            var response = await SubsidyReturn(task, account);
            //更新补差回退订单数据

            subsidyReturnOrder.ChannelSubsidyReturnOrderData = new ChannelSubsidyReturnOrderData()
            {
                Code = response.Code,
                ChannelSubsidyReturnOrderNo = response.SubsidyRefundNo,
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                Result = response.Result,
                SuccessTime = response.SuccessTime,
            };
            //如果系统异常，需要重试
            if (response.Code == "SYSTEM_ERROR" || response.Code == "NOT_ENOUGH")
            {
                subsidyReturnOrder.ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus = SubsidyReturnChannelStatus.Retry;
                await subsidyReturnOrderRepository.UpdateReturnData(subsidyReturnOrder);
                return false;
            }

            //如果执行成功，则进行补差退回
            if (response.IsSuccess)
            {
                subsidyReturnOrder.ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus = SubsidyReturnChannelStatus.Success;
                try
                {
                    //这边暂时不考虑退回的金额
                    var settleUseReturn = await settlementClientWrap.UseReturn(subsidyReturnOrder);
                    subsidyReturnOrder.SettlementUseReturnData = new SettlementUseReturnData()
                    {
                        Code = settleUseReturn.Code,
                        CreateTime = DateTime.Now,
                        Message = settleUseReturn.Message,
                        SubsidyBusiness = subsidyReturnOrder.SettlementUseReturnData.SubsidyBusiness,
                        SubsidyPlatform = subsidyReturnOrder.SettlementUseReturnData.SubsidyPlatform,
                    };
                    if (settleUseReturn.Code == 1)
                    {
                        subsidyReturnOrder.SettlementUseReturnData.SubsidyReturnSettlementStatus = SubsidyReturnSettlementStatus.Success;
                        subsidyReturnOrder.SettlementUseReturnData.CompleteTime = DateTime.Now;
                    }
                    else
                    {
                        subsidyReturnOrder.SettlementUseReturnData.SubsidyReturnSettlementStatus = SubsidyReturnSettlementStatus.Fail;
                        //如果是失败，记得重新插入更新任务
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
            }
            else
            {
                subsidyReturnOrder.ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus = SubsidyReturnChannelStatus.Fail;
            }
            await subsidyReturnOrderRepository.UpdateReturnData(subsidyReturnOrder);
            return true;
        }

        /// <summary>
        /// 补差退回
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected abstract Task<SubsidyReturnModel> SubsidyReturn(SubsidyReturnOrderTask task, TAccount account);

    }
}
