using Mc.PayCenter.JobService;
using Mc.PayCenter.JobService.NewJob;
using Mc.PayCenter.JobService.NewJob.CustomDeclare;
using Mc.PayCenter.JobService.NewJob.FundOversea;
using Mc.PayCenter.JobService.NewJob.Sharing;
using Mc.PayCenter.JobService.NewJob.Subsidy;
using Mc.PayCenter.Util.Cache;
using Quartz;
using Quartz.Impl;
using ConsumeBonusJob = Mc.PayCenter.JobService.NewJob.ConsumeBonusJob;
using RefundNotifyJob = Mc.PayCenter.JobService.NewJob.RefundNotifyJob;

namespace Mc.PayCenter.JobHost
{
    public class JobApplication
    {
        private static Mc.PayCenter.Util.Log _log = new Mc.PayCenter.Util.Log(nameof(JobApplication));
        IScheduler _sched;
        bool _isRunning = false;

        public bool IsRunning => _isRunning;

        readonly OrderQueryJob _orderQueryJob;
        readonly ConsumeBonusJob _consumeBonusJob;
        readonly OrderRefundJob _refundJob;
        readonly OrderCreateTaskJob _orderCreateTaskJob;
        readonly RefundQueryJob _refundQueryJob;
        readonly RefundNotifyJob _refndNotifyJob;
        readonly RefundMessageJob _refundMessageJob;
        readonly PayMessageJob _payMessageJob;
        readonly WxNosecRePayJob _wxNosecRePayJob;
        readonly CmbSignNotifyJob _cmbSignNotifyJob;
        readonly AliNoSecPayJob _aliNoSecPayJob;

        readonly PayAccountConfigExtUpdateJob _accountConfigExtJob;

        readonly FundWithdrawJob _fundWithdrawJob;
        readonly FinishOrderSharingJob _finishOrderSharingJob;
        readonly FinishOrderSharingStatusQueryJob _finishOrderSharingStatusQueryJob;


        readonly PayPlatformCertManualUpdateJob _payPlatformCertManualUpdateJob;
        readonly SyncShopApplyMentInfoJob _syncShopInfoJob;
        readonly AutoFinishSharingCombineOrderJob autoFinishSharingCombineOrderJob;

        #region 进件job
        readonly CreateApplyMentOrderJob _createApplyMentOrderJob;
        readonly SubmitApplyMentOrderJob _submitApplyMentOrderJob;
        readonly AddtionalOpenApplyMentJob _addtionalOpenApplyMentJob;
        readonly RelateShopApplyMentJob _relateApplyJob;
        readonly SyncAddtionalOpenOrderJob _syncAddtionalOpenOrderJob;
        #endregion

        readonly QueryUserAuthorizationsJob _queryUserAuthorizationsJob;


        #region 补差Job

        readonly SubsidyCombineOrderJob subsidyCombineOrderJob;
        readonly SubsidyCombineCheckOrderJob subsidyCombineCheckOrderJob;
        readonly SubsidyOrderJob subsidyOrderJob;
        readonly SubsidyOrderQueryJob subsidyOrderQueryJob;
        readonly SubsidyReturnOrderCreateJob subsidyReturnOrderCreateJob;
        readonly SubsidyReturnOrderJob subsidyReturnOrderJob;
        readonly ApplyMentModifySettlementJob _modifySettleMentJob;
        #endregion

        #region 支付完成后续处理任务
        readonly PayCompletedHandleTaskJob payCompletedHandleTaskJob;
        readonly PayCompletedMQTaskJob payCompletedMQTaskJob;

        #endregion

        #region 分账任务

        readonly SharingCombineOrderJob _sharingCombineOrderJob;
        readonly SharingCombineCheckOrderJob _sharingCombineCheckOrderJob;
        readonly SharingProfitOrderQueryJob _sharingProfitOrderQueryJob;
        readonly SharingProfitReturnQueryJob _sharingProfitReturnQueryJob;
        readonly SharingProfitReturnSplitJob _sharingProfitReturnSplitJob;
        readonly SharingProfitOrderReturnJob _sharingProfitOrderReturnJob;
        readonly SharingProfitFinishCheckTaskJob _sharingProfitFinishCheckTaskJob;
        readonly SharingProfitOrderJob _sharingProfitOrderJob;
        #endregion

        //微信服务商平台证书更新任务
        readonly WxServicePlatformCertRenewJob _wxServicePlatformCertRenewJob;

        readonly FundBillSingleGainJob fundBillSingleGainJob;

        #region 线下消费任务
        readonly OffLineConsumeBonusTaskJob _offLineConsumeBonusTaskJob;
        readonly OffLineConsumeMQTaskJob _offLineConsumeMQTaskJob;
        #endregion

        //开票结果检查任务
        readonly InvoiceResultCheckJob invoiceResultCheckJob;

        //进件状态变更通知任务
        readonly ApplyMentStateChangeNotifyJob applyMentStateChangeNotifyJob;

        private readonly MqConsumeBonusSubJob mqConsumeBonusSubJob;

        private readonly MqParkingStateSubJob mqParkingStateSubJob;
        #region 资金出境相关任务

        //资金出境订单查询任务
        readonly FundOverseaOrderQueryJob fundOverseaOrderQueryJob ;
        //申请资金出境任务
        readonly FundOverseaOrderApplyJob fundOverseaOrderApplyJob;

        //报关查询任务
        readonly CustomDeclareQueryTaskJob customDeclareQueryTaskJob;
        //资金出境单填充任务
        readonly FundOverseaPayOrderFillJob fundOverseaPayOrderFillJob;
        //报关执行任务
        readonly CustomDeclareOrderTaskJob customDeclareOrderTaskJob;
        //资金出境查询可出境金额任务
        readonly FundOverseaAmountQueryJob fundOverseaAmountQueryJob;

        readonly GoodsTagEnjoyFavorRollbackJob goodsTagEnjoyFavorRollbackJob;


        #endregion


        public JobApplication(IServiceCollection _services,OrderQueryJob orderQueryJob, ConsumeBonusJob consumeBonusJob, OrderRefundJob refundJob, OrderCreateTaskJob orderCreateTaskJob,
            RefundQueryJob refundQueryJob, RefundNotifyJob refndNotifyJob, RefundMessageJob refundMessageJob, PayMessageJob payMessageJob,
            WxNosecRePayJob wxNosecRePayJob, CmbSignNotifyJob cmbSignNotifyJob, AliNoSecPayJob aliNoSecPayJob, PayAccountConfigExtUpdateJob accountConfigExtJob, FundWithdrawJob fundWithdrawJob,
            FinishOrderSharingJob finishOrderSharingJob, FinishOrderSharingStatusQueryJob finishOrderSharingStatusQueryJob, PayPlatformCertManualUpdateJob payPlatformCertManualUpdateJob,
            SyncShopApplyMentInfoJob syncShopInfoJob, AutoFinishSharingCombineOrderJob autoFinishSharingCombineOrderJob, CreateApplyMentOrderJob createApplyMentOrderJob, SubmitApplyMentOrderJob submitApplyMentOrderJob,
            AddtionalOpenApplyMentJob addtionalOpenApplyMentJob, RelateShopApplyMentJob relateApplyJob, SyncAddtionalOpenOrderJob syncAddtionalOpenOrderJob, QueryUserAuthorizationsJob queryUserAuthorizationsJob,
            SubsidyCombineOrderJob subsidyCombineOrderJob, SubsidyOrderJob subsidyOrderJob, SubsidyReturnOrderCreateJob subsidyReturnOrderCreateJob, SubsidyReturnOrderJob subsidyReturnOrderJob,
            ApplyMentModifySettlementJob modifySettleMentJob, PayCompletedHandleTaskJob payCompletedHandleTaskJob, PayCompletedMQTaskJob payCompletedMQTaskJob, SharingCombineOrderJob sharingCombineOrderJob,
            SharingProfitOrderQueryJob sharingProfitOrderQueryJob, SharingProfitReturnQueryJob sharingProfitReturnQueryJob, SharingProfitReturnSplitJob sharingProfitReturnSplitJob,
            SharingProfitOrderReturnJob sharingProfitOrderReturnJob, SharingProfitFinishCheckTaskJob sharingProfitFinishCheckTaskJob, SharingProfitOrderJob sharingProfitOrderJob,
            WxServicePlatformCertRenewJob wxServicePlatformCertRenewJob, FundBillSingleGainJob fundBillSingleGainJob, OffLineConsumeBonusTaskJob offLineConsumeBonusTaskJob,
            OffLineConsumeMQTaskJob offLineConsumeMQTaskJob, InvoiceResultCheckJob invoiceResultCheckJob, ApplyMentStateChangeNotifyJob applyMentStateChangeNotifyJob, FundOverseaOrderQueryJob fundOverseaOrderQueryJob,
            FundOverseaOrderApplyJob fundOverseaOrderApplyJob, CustomDeclareQueryTaskJob customDeclareQueryTaskJob, FundOverseaPayOrderFillJob fundOverseaPayOrderFillJob,
            CustomDeclareOrderTaskJob customDeclareOrderTaskJob, FundOverseaAmountQueryJob fundOverseaAmountQueryJob,MqConsumeBonusSubJob mqConsumeBonusSubJob,MqParkingStateSubJob mqParkingStateSubJob
            , GoodsTagEnjoyFavorRollbackJob goodsTagEnjoyFavorRollbackJob, SubsidyOrderQueryJob subsidyOrderQueryJob, SharingCombineCheckOrderJob sharingCombineCheckOrderJob, SubsidyCombineCheckOrderJob subsidyCombineCheckOrderJob)
        {
            _orderQueryJob = orderQueryJob;
            _consumeBonusJob = consumeBonusJob;
            _refundJob = refundJob;
            _orderCreateTaskJob = orderCreateTaskJob;
            _refundQueryJob = refundQueryJob;
            _refndNotifyJob = refndNotifyJob;
            _refundMessageJob = refundMessageJob;
            _payMessageJob = payMessageJob;
            _wxNosecRePayJob = wxNosecRePayJob;
            _cmbSignNotifyJob = cmbSignNotifyJob;
            _aliNoSecPayJob = aliNoSecPayJob;
            _accountConfigExtJob = accountConfigExtJob;
            _fundWithdrawJob = fundWithdrawJob;
            _finishOrderSharingJob = finishOrderSharingJob;
            _finishOrderSharingStatusQueryJob = finishOrderSharingStatusQueryJob;
            _payPlatformCertManualUpdateJob = payPlatformCertManualUpdateJob;
            _syncShopInfoJob = syncShopInfoJob;
            this.autoFinishSharingCombineOrderJob = autoFinishSharingCombineOrderJob;
            _createApplyMentOrderJob = createApplyMentOrderJob;
            _submitApplyMentOrderJob = submitApplyMentOrderJob;
            _addtionalOpenApplyMentJob = addtionalOpenApplyMentJob;
            _relateApplyJob = relateApplyJob;
            _syncAddtionalOpenOrderJob = syncAddtionalOpenOrderJob;
            _queryUserAuthorizationsJob = queryUserAuthorizationsJob;
            this.subsidyCombineOrderJob = subsidyCombineOrderJob;
            this.subsidyCombineCheckOrderJob = subsidyCombineCheckOrderJob;
            this.subsidyOrderJob = subsidyOrderJob;
            this.subsidyOrderQueryJob = subsidyOrderQueryJob;
            this.subsidyReturnOrderCreateJob = subsidyReturnOrderCreateJob;
            this.subsidyReturnOrderJob = subsidyReturnOrderJob;
            _modifySettleMentJob = modifySettleMentJob;
            this.payCompletedHandleTaskJob = payCompletedHandleTaskJob;
            this.payCompletedMQTaskJob = payCompletedMQTaskJob;
            _sharingCombineOrderJob = sharingCombineOrderJob;
            _sharingCombineCheckOrderJob = sharingCombineCheckOrderJob;
            _sharingProfitOrderQueryJob = sharingProfitOrderQueryJob;
            _sharingProfitReturnQueryJob = sharingProfitReturnQueryJob;
            _sharingProfitReturnSplitJob = sharingProfitReturnSplitJob;
            _sharingProfitOrderReturnJob = sharingProfitOrderReturnJob;
            _sharingProfitFinishCheckTaskJob = sharingProfitFinishCheckTaskJob;
            _sharingProfitOrderJob = sharingProfitOrderJob;
            _wxServicePlatformCertRenewJob = wxServicePlatformCertRenewJob;
            this.fundBillSingleGainJob = fundBillSingleGainJob;
            _offLineConsumeBonusTaskJob = offLineConsumeBonusTaskJob;
            _offLineConsumeMQTaskJob = offLineConsumeMQTaskJob;
            this.invoiceResultCheckJob = invoiceResultCheckJob;
            this.applyMentStateChangeNotifyJob = applyMentStateChangeNotifyJob;
            this.fundOverseaOrderQueryJob = fundOverseaOrderQueryJob;
            this.fundOverseaOrderApplyJob = fundOverseaOrderApplyJob;
            this.customDeclareQueryTaskJob = customDeclareQueryTaskJob;
            this.fundOverseaPayOrderFillJob = fundOverseaPayOrderFillJob;
            this.customDeclareOrderTaskJob = customDeclareOrderTaskJob;
            this.fundOverseaAmountQueryJob = fundOverseaAmountQueryJob;
            this.mqConsumeBonusSubJob = mqConsumeBonusSubJob;
            this.mqParkingStateSubJob = mqParkingStateSubJob;
            var serviceProvider = _services.BuildServiceProvider();
            this.goodsTagEnjoyFavorRollbackJob = goodsTagEnjoyFavorRollbackJob;
        }





        public async Task Start()
        {

            TradeCache.Init(new TradeCacheConfig() { Region = "pay" });

            if (!_isRunning)
            {
                _isRunning = true;
                ISchedulerFactory sf = new StdSchedulerFactory();
                _sched = await sf.GetScheduler();
                await _sched.Start();
                try
                {
                    _orderQueryJob.Start();
                    _consumeBonusJob.Start();
                    _refundQueryJob.Start();
                    _refndNotifyJob.Start();
                    _refundJob.Start();
                    _payMessageJob.Start();
                    _refundMessageJob.Start();
                    _wxNosecRePayJob.Start();
                    _cmbSignNotifyJob.Start();
                    _aliNoSecPayJob.Start();
                    _orderCreateTaskJob.Start();

                    //创建进件订单任务-
                    _createApplyMentOrderJob.Start();

                    _accountConfigExtJob.Start();
                    //获取支付平台证书
                    _payPlatformCertManualUpdateJob.Start();

                    //提现任务的job
                    _fundWithdrawJob.Start();

                    //完结分账相关功能
                    _finishOrderSharingJob.Start();
                    _finishOrderSharingStatusQueryJob.Start();

                    //同步商户进件信息
                    _syncShopInfoJob.Start();

                    //结算信息任务
                    _modifySettleMentJob.Start();

                    #region 补差job

                    subsidyCombineOrderJob.Start();
                    subsidyCombineCheckOrderJob.Start();
                    subsidyOrderJob.Start();
                    subsidyOrderQueryJob.Start();
                    subsidyReturnOrderCreateJob.Start();
                    subsidyReturnOrderJob.Start();

                    #endregion


                    #region 自动解冻

                    autoFinishSharingCombineOrderJob.Start();

                    #endregion


                    //var refund = ObjectFactory.GetInstance<RefundJob>();
                    //RocketDefaultClient.OnSubscribe<RefundTask>(MqConfig.RefundConsumer, MqConfig.PushTopic, MqConfig.RefundTags, refund.OnRecived);
                    //var refundQuery = ObjectFactory.GetInstance<RefundQueryJob>();
                    //RocketDefaultClient.OnSubscribe<RefundQueryTask>(MqConfig.RefundQueryConsumer, MqConfig.PushTopic, MqConfig.RefundQueryTags, refundQuery.OnRecived);

                    //启动订阅
                    mqConsumeBonusSubJob.Run();
                    //停车状态消息队列启动订阅
                    mqParkingStateSubJob.Run();
                    //进件工单
                    _submitApplyMentOrderJob.Start();

                    //增开进件
                    _addtionalOpenApplyMentJob.Start();

                    //关联商户
                    _relateApplyJob.Start();

                    //同步进件工单
                    _syncAddtionalOpenOrderJob.Start();

                    //查询用户授权积分
                    _queryUserAuthorizationsJob.Start();

                    //支付完成后续处理任务
                    payCompletedMQTaskJob.Start();
                    payCompletedHandleTaskJob.Start();


                    #region 分账执行任务

                    _sharingCombineOrderJob.Start(); //分账拆分任务
                    _sharingCombineCheckOrderJob.Start();
                    _sharingProfitOrderQueryJob.Start(); //分账查询任务
                    _sharingProfitReturnQueryJob.Start();  //分账回退查询任务
                    _sharingProfitReturnSplitJob.Start();  //分账回退拆分任务
                    _sharingProfitOrderReturnJob.Start();   //分账回退任务
                    _sharingProfitFinishCheckTaskJob.Start();  //分账完结检查任务

                    _sharingProfitOrderJob.Start(); //分账执行任务

                    #endregion

                    #region 账单单次获取任务
                    fundBillSingleGainJob.Start();
                    #endregion

                    _wxServicePlatformCertRenewJob.Start();

                    //线下消费积分任务
                    _offLineConsumeBonusTaskJob.Start();
                    _offLineConsumeMQTaskJob.Start();

                    //开票结果检查任务
                    invoiceResultCheckJob.Start();

                    //进件状态变更通知任务
                    applyMentStateChangeNotifyJob.Start();



                    //资金出境任务
                    fundOverseaOrderQueryJob.Start();
                    fundOverseaOrderApplyJob.Start();
                    customDeclareQueryTaskJob.Start();
                    fundOverseaPayOrderFillJob.Start();
                    customDeclareOrderTaskJob.Start();
                    fundOverseaAmountQueryJob.Start();


                    goodsTagEnjoyFavorRollbackJob.Start();
                }
                catch (Exception ex)
                {
                    new Util.Log("JobApplication").Error(ex);
                }
            }

        }


        public void Stop()
        {
            _log.Info("支付中心任务开始关闭：" + DateTime.Now.ToString("yyyy-MM-dd HH:dd:ss"));
            if (_isRunning)
            {
                _isRunning = false;
                try
                {
                    _orderQueryJob.Stop();
                    _consumeBonusJob.Stop();
                    _refundQueryJob.Stop();
                    _refundJob.Stop();
                    _refndNotifyJob.Stop();
                    _payMessageJob.Stop();
                    _refundMessageJob.Stop();
                    _wxNosecRePayJob.Stop();
                    _accountConfigExtJob.Stop();
                    _aliNoSecPayJob.Stop();

                    _createApplyMentOrderJob.Stop();
                    _sched.Shutdown();
                    _payPlatformCertManualUpdateJob.Stop();

                    _orderCreateTaskJob.Stop();

                    #region 商户账号

                    //同步商户信息
                    _syncShopInfoJob.Stop();

                    #endregion


                    #region 资金管理

                    //提现任务的job
                    _fundWithdrawJob.Stop();

                    #endregion

                    #region 分账

                    //完结分账相关功能
                    _finishOrderSharingJob.Stop();
                    _finishOrderSharingStatusQueryJob.Stop();

                    #endregion

                    #region 补差Job

                    subsidyCombineOrderJob.Stop();
                    subsidyCombineCheckOrderJob.Stop();
                    subsidyOrderJob.Stop();
                    subsidyOrderQueryJob.Stop();
                    subsidyReturnOrderCreateJob.Stop();
                    subsidyReturnOrderJob.Stop();

                    #endregion

                    #region 自动解冻

                    autoFinishSharingCombineOrderJob.Stop();

                    #endregion
                    _modifySettleMentJob.Stop();

                    //同步商户信息
                    _syncShopInfoJob.Stop();
                    //结算信息任务
                    _modifySettleMentJob.Stop();

                    //停止消费积分订阅
                    mqConsumeBonusSubJob.Stop();
                    //停车状态消息队列停止订阅
                    mqParkingStateSubJob.Stop();
                    //停止提交进件工单任务
                    _submitApplyMentOrderJob.Stop();
                    //停止增开进件
                    _addtionalOpenApplyMentJob.Stop();
                    //关联商户进件
                    _relateApplyJob.Stop();
                    //同步进件工单
                    _syncAddtionalOpenOrderJob.Stop();

                    //查询用户授权积分
                    _queryUserAuthorizationsJob.Stop();

                    //支付完成后续处理任务
                    payCompletedMQTaskJob.Stop();
                    payCompletedHandleTaskJob.Stop();

                    #region 分账执行任务

                    _sharingCombineOrderJob.Stop();
                    _sharingCombineCheckOrderJob.Stop();
                    _sharingProfitOrderQueryJob.Stop();
                    _sharingProfitReturnQueryJob.Stop();
                    _sharingProfitReturnSplitJob.Stop();
                    _sharingProfitOrderReturnJob.Stop();
                    _sharingProfitFinishCheckTaskJob.Stop();

                    #endregion

                    //账单单次获取任务
                    fundBillSingleGainJob.Stop();

                    _wxServicePlatformCertRenewJob.Stop();

                    //线下消费积分任务
                    _offLineConsumeBonusTaskJob.Stop();
                    _offLineConsumeMQTaskJob.Stop();

                    //开票结果检查任务
                    invoiceResultCheckJob.Stop();

                    //进件状态变更通知任务
                    applyMentStateChangeNotifyJob.Stop();

                    //资金出境任务
                    fundOverseaOrderQueryJob.Stop();
                    fundOverseaOrderApplyJob.Stop();
                    customDeclareQueryTaskJob.Stop();

                    fundOverseaPayOrderFillJob.Stop();
                    customDeclareOrderTaskJob.Stop();
                    fundOverseaAmountQueryJob.Stop();

                    goodsTagEnjoyFavorRollbackJob.Stop();

                }
                catch
                { }
            }
            _log.Info("支付中心任务关闭成功：" + DateTime.Now.ToString("yyyy-MM-dd HH:dd:ss"));
        }
    }
}
