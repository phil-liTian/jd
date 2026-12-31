using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol.EventHandle;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.FundOverseaProvider
{

    /// <summary>
    /// 基类资金出境处理
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseFundOverseaProvider<TAccount> : IFundOverseaProvider where TAccount : BasePayAccount
    {
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;
        protected readonly IApplyAccountConfigRepository _applyAccountConfigRep;
        protected readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;
        protected readonly IFundOverseaRecordRepository _fundOverseaRecordRep;
        protected readonly IFundOverseaOrderQueryTaskRepository _fundOverseaOrderQueryTaskRep;
        protected readonly IShopAccountRepository _shopAccountRepository;
        private readonly IPaymentOrderRepository _paymentOrderRepository;
        readonly ICacheService _cacheService;

        public BaseFundOverseaProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);
            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);

            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);
            _fundOverseaRecordRep = ObjectFactory.GetInstance<IFundOverseaRecordRepository>(_services);
            _fundOverseaOrderQueryTaskRep = ObjectFactory.GetInstance<IFundOverseaOrderQueryTaskRepository>(_services);
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }


        /// <summary>
        /// 获取支付账号
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<TAccount> GetAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<TAccount>(mallId, channel, platformId);
        }

        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <returns></returns>
        public async Task<bool> ApplyFundOversea(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record)
        {
            //获取账号
            var account = await this.GetAccount(fundOverseaOrder.MallId, fundOverseaOrder.PayChannel) as TAccount;
            //执行资金出境
            var response = await this.OrderApplyFundOversea(fundOverseaOrder, record, account);

            switch (response.Status)
            {
                case CommonResultState.Waiting:

                    return false;
                case CommonResultState.Failed:
                    fundOverseaOrder.UpdateTime = DateTime.Now;
                    fundOverseaOrder.Status = Enum.FundOversea.FundOverseaOrderState.Fail;
                    fundOverseaOrder.FailReason = response.ErrMsg;
                    fundOverseaOrder.Result = response.ErrCode;
                    await _fundOverseaPayOrderRep.InsertOrUpdateAsync(fundOverseaOrder, false);

                    record.UpdateTime = DateTime.Now;
                    record.Status = Enum.FundOversea.FundOverseaOrderState.Fail;
                    record.FailReason = response.ErrMsg;
                    record.Result = response.ErrCode;
                    await _fundOverseaRecordRep.InsertOrUpdateAsync(record, false);
                    return true;

                case CommonResultState.Success:
                    fundOverseaOrder.UpdateTime = DateTime.Now;
                    fundOverseaOrder.Status = Enum.FundOversea.FundOverseaOrderState.Accept;
                    await _fundOverseaPayOrderRep.InsertOrUpdateAsync(fundOverseaOrder, false);

                    record.UpdateTime = DateTime.Now;
                    record.Status = Enum.FundOversea.FundOverseaOrderState.Accept;
                    await _fundOverseaRecordRep.InsertOrUpdateAsync(record, false);

                    //插入资金出境查询任务，6小时轮询
                    await _fundOverseaOrderQueryTaskRep.InsertAsync(new FundOverseaOrderQueryTask()
                    {
                        ID = record.ID,
                        Interval = 60 * 60 * 6,
                        NextExeTime = DateTime.Now.AddSeconds(10)
                    });
                    return true;
            }
            return true;
        }


        public abstract Task<ApplyFundOverseaOrderResult> OrderApplyFundOversea(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record, TAccount account);

        /// <summary>
        /// 剩余可出境金额查询
        /// </summary>
        /// <param name="customDeclareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<long> AvailableAbroadAmountQuery(ShopAccount shopAccount, BasePayAccount account, PaymentOrder paymentOrder)
        {
            var serviceAccount = account as TAccount;

            //这边验证订单的状态
            if (paymentOrder == null || paymentOrder.PayState != PayState.Success)
            {
                throw new McPayException(ResponseCode.PayOrderStateError);
            }
            return await QueryAvailableAbroadAmount(paymentOrder.TransactionId, paymentOrder.SellerId, serviceAccount);
        }



        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<long> QueryAvailableAbroadAmount(string transactionId, string mchNo, TAccount account);



        /// <summary>
        /// 资金出境查询
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <returns></returns>
        public async Task<bool> FundOverseaQuery(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record)
        {
            var account = await this.GetAccount(fundOverseaOrder.MallId, fundOverseaOrder.PayChannel) as TAccount;

            var response = await this.FundOverseaOrderQuery(fundOverseaOrder, record, account);


            FundOverseaResultNotify notify = FormFundOverseaResultNotify(fundOverseaOrder, record);

            fundOverseaOrder.UpdateTime = DateTime.Now;
            record.UpdateTime = DateTime.Now;

            string exchange = "pay.fundOversea.apply.result.notify";
            //发送结果
            var sendFlag = false;

            switch (response.Status)
            {
                case CommonResultState.Waiting:
                    return false;
                case CommonResultState.ACCEPT:
                    //通知内容
                    record.Status = Enum.FundOversea.FundOverseaOrderState.Accept;
                    record.Result = response.Result;
                    record.EstimateExchangeRateTime = response.EstimateExchangeRateTime;
                    await _fundOverseaRecordRep.InsertOrUpdateAsync(record, false);
                    return false;
                case CommonResultState.Failed:
                    fundOverseaOrder.Status = Enum.FundOversea.FundOverseaOrderState.Fail;
                    fundOverseaOrder.FailReason = response.ErrMsg;
                    fundOverseaOrder.ChargeMchNo = response.ChargeMchNo;
                    fundOverseaOrder.Fee = response.Fee;
                    fundOverseaOrder.ChargeAccountType = response.ChargeAccountType ?? "";
                    fundOverseaOrder.DepartureAmount = response.DepartureAmount;
                    fundOverseaOrder.Result = response.Result;
                    await _fundOverseaPayOrderRep.InsertOrUpdateAsync(fundOverseaOrder, false);

                    record.Status = Enum.FundOversea.FundOverseaOrderState.Fail;
                    record.FailReason = response.ErrMsg;
                    record.DepartureAmount = response.DepartureAmount;
                    record.ChargeMchNo = response.ChargeMchNo;
                    record.ChannelFundOverseaOrderId = response.ChannelOrderId;
                    record.Fee = response.Fee;
                    record.ChargeAccountType = response.ChargeAccountType ?? "";
                    record.Result = response.Result;

                    await _fundOverseaRecordRep.InsertOrUpdateAsync(record, false);

                    //通知内容
                    notify.ChannelFundOverseaOrderId = response.ChannelOrderId;
                    notify.FundOverseaState = Enum.FundOversea.FundOverseaOrderState.Fail;
                    sendFlag = SendFundOverseaResultMQMessage(notify, fundOverseaOrder.PayTarget.ToString(), exchange);

                    return true;

                case CommonResultState.Success:
                    fundOverseaOrder.UpdateTime = DateTime.Now;
                    fundOverseaOrder.Status = Enum.FundOversea.FundOverseaOrderState.Success;
                    fundOverseaOrder.ExchangeRateTime = response.ExchangeRateTime;
                    fundOverseaOrder.ChargeMchNo = response.ChargeMchNo;
                    fundOverseaOrder.ChannelFundOverseaId = response.ChannelOrderId;
                    fundOverseaOrder.Rate = response.Rate;
                    fundOverseaOrder.Fee = response.Fee;
                    fundOverseaOrder.ChargeAccountType = response.ChargeAccountType ?? "";
                    fundOverseaOrder.DepartureAmount = response.DepartureAmount;
                    fundOverseaOrder.ForeignAmount = response.ForeignAmount;
                    await _fundOverseaPayOrderRep.InsertOrUpdateAsync(fundOverseaOrder, false);

                    record.DepartureAmount = response.DepartureAmount;
                    record.ChargeMchNo = response.ChargeMchNo;
                    record.ChannelFundOverseaOrderId = response.ChannelOrderId;
                    record.Fee = response.Fee;
                    record.Rate = response.Rate;
                    record.ExchangeRateTime = response.ExchangeRateTime;
                    record.ForeignAmount = response.ForeignAmount;
                    record.ChargeAccountType = response.ChargeAccountType ?? "";

                    record.Status = Enum.FundOversea.FundOverseaOrderState.Success;
                    await _fundOverseaRecordRep.InsertOrUpdateAsync(record, false);

                    notify.DepartureAmount = response.DepartureAmount;
                    notify.ChannelFundOverseaOrderId = response.ChannelOrderId;
                    notify.Fee = response.Fee;
                    notify.Rate = response.Rate;
                    notify.ChargeMchNo = response.ChargeMchNo;
                    notify.ExchangeRateTime = response.ExchangeRateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    if (record.EstimateExchangeRateTime != null && record.EstimateExchangeRateTime > DateTime.MinValue)
                    {
                        notify.EstinmateExchangeRateTime = record.EstimateExchangeRateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    notify.ForeignAmount = response.ForeignAmount;
                    notify.FundOverseaState = Enum.FundOversea.FundOverseaOrderState.Success;
                    notify.ChargeAccountType = response.ChargeAccountType;

                    sendFlag = SendFundOverseaResultMQMessage(notify, fundOverseaOrder.PayTarget.ToString(), exchange);


                    return true;
            }
            return true;
        }

        public abstract Task<FundOverseaOrderQueryResult> FundOverseaOrderQuery(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record, TAccount account);

        /// <summary>
        /// 构建资金出境结果通知
        /// </summary>
        /// <param name="payOrder"></param>
        /// <param name="request"></param>
        /// <param name="payOrderFlowId"></param>
        /// <returns></returns>
        private FundOverseaResultNotify FormFundOverseaResultNotify(FundOverseaPayOrder order, FundOverseaRecord record)
        {
            return new FundOverseaResultNotify()
            {
                PayTargetId = order.PayTarget,
                FundOverseaOrderNo = order.FundOverseaOrderNo,
                PayFundOverseaOrderId = record.ID
            };
        }



        /// <summary>
        /// 发布资金出境队列消息
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="routeKey"></param>
        /// <param name="exchange"></param>
        /// <returns></returns>
        public bool SendFundOverseaResultMQMessage(FundOverseaResultNotify notify, string routeKey, string exchange)
        {
            bool success = false;
            //发布报关消息订阅
            try
            {
                //pay.customdeclare.declare.result.notify

                success = PayMQClient.Instance.MqClient.Publish(notify, routeKey, exchange);
            }
            catch (Exception ex)
            {
                //_log.Info("发布报关消息订阅异常,订单号:{0},异常原因：{1}", order.ID, ex.Message);
            }
            return success;
        }

    }
}
