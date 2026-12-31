using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol.EventHandle;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;

namespace Mc.PayCenter.PaymentProvider.CustomDeclareProvider
{
    /// <summary>
    /// 报关能力
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseCustomDeclareProvider<TAccount> : ICustomDeclareProvider where TAccount : BasePayAccount
    {
        protected readonly ICacheService _cacheService;

        protected readonly IPlatformAccountService _platformAccountService;

        private readonly ICustomDeclareOrderRepository _customDeclareOrderRep;

        private readonly ICustomDeclareQueryTaskRepository _customDeclareQueryTaskRep;

        protected readonly IAppAccountService _accountService;
        protected readonly Log _log;

        private readonly ICustomDeclareOrderFlowRepository _customDeclareOrderFlowRep;

        protected readonly IPayOrderExtendRepository _orderExtendRepository;

        public BaseCustomDeclareProvider(Log log, Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _log = log;
            _customDeclareOrderRep = ObjectFactory.GetInstance<ICustomDeclareOrderRepository>(_services);
            _customDeclareQueryTaskRep = ObjectFactory.GetInstance<ICustomDeclareQueryTaskRepository>(_services);
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _customDeclareOrderFlowRep = ObjectFactory.GetInstance<ICustomDeclareOrderFlowRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
        }

        public async Task<TAccount> GetAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<TAccount>(mallId, channel, platformId);
        }

        /// <summary>
        /// 报关
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> OrderCustomDeclare(CustomDeclareOrder order, PaymentOrder paymentOrder)
        {
            var response = await this.DoOrderCustomDeclare(order, paymentOrder);

            order.DeclareResultCode = response?.ResultCode;
            order.DeclareResultMsg = response?.ResultMsg;
            order.UpdateTime = DateTime.Now;

            //生成分账流水
            var customDeclareFlow = await GenerateCustomDeclareFlow(order, response);

            switch (response.Status)
            {
                case CommonResultState.Waiting:
                case CommonResultState.Failed:

                    order.CustomDeclareFlowId = customDeclareFlow.ID;
                    order.CustomDeclareState = Enum.CustomDeclare.CustomDeclareOrderState.DeclareFail;
                    await _customDeclareOrderRep.InsertOrUpdateAsync(order, true);

                    //生成流水
                    customDeclareFlow.VerifyDepartmenTradeId = response.VerifyDepartmentTradeId;
                    customDeclareFlow.VerifyDepartmentType = response.VerifyDepartment;
                    await _customDeclareOrderFlowRep.InsertAsync(customDeclareFlow);

                    return false;

                case CommonResultState.Success:
                    order.UpdateTime = DateTime.Now;
                    order.CustomDeclareState = Enum.CustomDeclare.CustomDeclareOrderState.Declaring;
                    order.VerifyDepartmenTradeId = response.VerifyDepartmentTradeId;
                    order.VerifyDepartmentType = response.VerifyDepartment;
                    order.CustomDeclareFlowId = customDeclareFlow.ID;
                    await _customDeclareOrderRep.InsertOrUpdateAsync(order, true);

                    //生成流水
                    customDeclareFlow.ChannelCustomDeclareOrderId = response.ChannelCustomDeclareOrderId;
                    customDeclareFlow.VerifyDepartmenTradeId = response.VerifyDepartmentTradeId;
                    customDeclareFlow.VerifyDepartmentType = response.VerifyDepartment;
                    await _customDeclareOrderFlowRep.InsertAsync(customDeclareFlow);

                    //插入报关查询任务，6小时轮询
                    await _customDeclareQueryTaskRep.InsertAsync(new CustomDeclareQueryTask()
                    {
                        ID = order.ID,
                        Interval = 60 * 60 * 6,
                        NextExeTime = DateTime.Now.AddSeconds(15),
                        CreateTime = DateTime.Now
                    });
                    return true;
            }
            return true;
        }
        public abstract Task<CustomDeclareOrderResult> DoOrderCustomDeclare(CustomDeclareOrder customDeclareOrder, PaymentOrder paymentOrder);




        /// <summary>
        /// 查询报关
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> QueryCustomDeclare(CustomDeclareOrder order, PaymentOrder paymentOrder)
        {
            //查询报关
            var result = await this.DoCustomDeclareQuery(order, paymentOrder);

            CustomDeclareOrderResultNotify notify = new CustomDeclareOrderResultNotify()
            {
                PayTargetId = order.PayTarget,
                OrderNo = order.OrderNo,
                MallId = order.MallId,
                PayOrderId = order.PayOrderId,
                CustomDeclareOrderId = order.ID,
                PayTransactionId = order.TransactionId,
                MchCustomsNo = order.MchCustomNo,
                Customs = order.Customs,
                FeeType = order.FeeType,
                OrderFee = order.OrderFee,
                TransportFee = order.TransportFee,
                ProductFee = order.ProductFee,
                //关税todo 报单表中没设计
            };

            string exchange = "pay.customdeclare.declare.result.notify";
            order.NotifyRecord = new System.Collections.Generic.List<NotifyRecord>();

            NotifyRecord notifyRecord = new NotifyRecord()
            {
                HttpConfig = new Entity.Common.HttpConfig(),
                RabbitMqConfig = new Entity.Common.RabbitMqConfig()
                {
                    RabbitMqExchange = exchange,
                    RoutingKey = order.PayTarget.ToString()
                },
                NotifyType = Enum.Common.NotifyType.Mq
            };

            var sendFlag = false;

            switch (result.Status)
            {
                case CommonResultState.Waiting:
                    return false;
                case CommonResultState.Failed:

                    if (result.CustomDeclarSubOrders != null && result.CustomDeclarSubOrders.Count > 0)
                    {
                        var customDeclareResult = result.CustomDeclarSubOrders[result.CustomDeclarSubOrders.Count-1];
                        notify.CustomDeclareOrderState = Enum.CustomDeclare.CustomDeclareOrderState.DeclareFail;
                        notify.Explanation = customDeclareResult?.Explanation;
                        notify.ModifyTime = customDeclareResult?.ModifyTime;
                        notify.VerifyDepartment = customDeclareResult?.VerifyDepartment;
                        notify.VerifyDepartmentradeId = customDeclareResult?.VerifyDepartmentTradeId;
                        notify.CertCheckResultState = customDeclareResult.CertCheckResultState;

                        notifyRecord.NotifyTime = DateTime.Now;
                        sendFlag = SendCustomDeclareMQMessage(notify, order.PayTarget.ToString(), exchange);
                        notifyRecord.NotifySuccess = sendFlag;
                        order.NotifyRecord.Add(notifyRecord);
                        order.DeclareResultMsg = customDeclareResult?.Explanation;
                    }
                    order.UpdateTime = DateTime.Now;
                    order.CustomDeclareState = Enum.CustomDeclare.CustomDeclareOrderState.DeclareFail;
                    
                    await _customDeclareOrderRep.InsertOrUpdateAsync(order, false);
                    return true;
                case CommonResultState.Success:
                    if (result.CustomDeclarSubOrders != null && result.CustomDeclarSubOrders.Count > 0)
                    {
                        var customDeclareResult = result.CustomDeclarSubOrders[result.CustomDeclarSubOrders.Count - 1];
                        notify.CustomDeclareOrderState = Enum.CustomDeclare.CustomDeclareOrderState.DeclareSuccess;
                        notify.Explanation = customDeclareResult?.Explanation;
                        notify.ModifyTime = customDeclareResult?.ModifyTime;
                        notify.VerifyDepartment = customDeclareResult?.VerifyDepartment;
                        notify.VerifyDepartmentradeId = customDeclareResult?.VerifyDepartmentTradeId;
                        notify.CertCheckResultState = customDeclareResult.CertCheckResultState;

                        notifyRecord.NotifyTime = DateTime.Now;
                        sendFlag = SendCustomDeclareMQMessage(notify, order.PayTarget.ToString(), exchange);
                        notifyRecord.NotifySuccess = sendFlag;
                        order.NotifyRecord.Add(notifyRecord);
                    }
                    order.UpdateTime = DateTime.Now;
                    order.CustomDeclareState = Enum.CustomDeclare.CustomDeclareOrderState.DeclareSuccess;
                    await _customDeclareOrderRep.InsertOrUpdateAsync(order, false);
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 报关查询
        /// </summary>
        /// <param name="customDeclareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<CustomDeclareQueryResult> DoCustomDeclareQuery(CustomDeclareOrder customDeclareOrder, PaymentOrder paymentOrder);

        /// <summary>
        /// 发布报关队列消息
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="routeKey"></param>
        /// <param name="exchange"></param>
        /// <returns></returns>
        public bool SendCustomDeclareMQMessage(CustomDeclareOrderResultNotify notify, string routeKey, string exchange)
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

        /// <summary>
        /// 构建报关单流水表
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<CustomDeclareOrderFlow> GenerateCustomDeclareFlow(CustomDeclareOrder order, CustomDeclareOrderResult declareOrderResult)
        {

            var app = await _accountService.GetAccount(order.PayTarget);
            string appName = app?.IdPre ?? "";

            return new CustomDeclareOrderFlow()
            {
                ID = StringUtils.GenerateId(PayCenterConst.CustomDeclareOrderFlowPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                MchNo = order.MchNo ?? "",
                MallId = order.MallId,
                CombineOrderId = order.CombineOrderId,
                TransactionId = order.TransactionId,
                PayTarget = order.PayTarget,
                PayOrderId = order.PayOrderId,
                Channel = order.Channel,
                OrderNo = order.OrderNo,
                CustomDeclareOrderId = order.ID,
                Customs = order.Customs,
                MchCustomNo = order.MchCustomNo,
                FeeType = order.FeeType,
                OrderFee = order.OrderFee,
                TransportFee = order.TransportFee,
                ProductFee = order.ProductFee,
                CertType = order.CertType,
                CertId = order.CertId,
                Name = order.Name,
                RequestInfo = declareOrderResult.RequestInfo ?? "",
                ResponseInfo = declareOrderResult.ResponseInfo ?? "",
            };
        }
    }
}
