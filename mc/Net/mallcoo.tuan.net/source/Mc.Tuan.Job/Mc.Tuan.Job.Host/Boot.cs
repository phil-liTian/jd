using Mc.Tuan.Config;
using Mc.Tuan.Job.DbJobs;
using Mc.Tuan.Job.MqJobService;
using Mc.Tuan.Service;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Quartz;
using Quartz.Impl;

namespace Mc.Tuan.Job.Host
{
    public class Boot
    {
        IScheduler _sched = null;

        bool _isRunning = false;
        public bool IsRunning => _isRunning;
        TaskBoot _taskBoot = null;
        Log _log;
        readonly List<MongoDbJob> _jobs;

        private readonly MqUseCouponSubJob mqUseCouponSubJob;
        private readonly MqFundUnFreezeResultSubJob  mqFundUnFreezeResultSubJob;
        private readonly MqOrderShareProfitResultSubJob  mqOrderShareProfitResultSubJob;
        private readonly MQTuanCouponRuleJob mQTuanCouponRuleJob;
        public Boot()
        {
            _taskBoot = GlobalAppContext.ServiceProvider.GetRequiredService<TaskBoot>();
            mqUseCouponSubJob = GlobalAppContext.ServiceProvider.GetRequiredService<MqUseCouponSubJob>();
            mqFundUnFreezeResultSubJob = GlobalAppContext.ServiceProvider.GetRequiredService<MqFundUnFreezeResultSubJob>();
            mqOrderShareProfitResultSubJob = GlobalAppContext.ServiceProvider.GetRequiredService<MqOrderShareProfitResultSubJob>();
            mQTuanCouponRuleJob = GlobalAppContext.ServiceProvider.GetRequiredService<MQTuanCouponRuleJob>();

            _log = new Log(nameof(Boot));
            _jobs = new List<MongoDbJob>();
        }

        public async Task Start()
        {
            //Raven.Rpc.Tracing.NoContext.TracingConfig.UseTracingContext(
            //    new Raven.Rpc.Tracing.Record.TracingRecordKafka(ConfigContainer.TracingLogKafkaBroker),
            //    "TuanJob", "团购Job", ConfigContainer.Enviroment);
            //_log.Info("TuanJob started");


            if (!_isRunning)
            {
                _isRunning = true;
                ISchedulerFactory sf = new StdSchedulerFactory();
                _sched = await sf.GetScheduler();

                if (_sched != null)
                    await _sched.Start();
            }

                InitRpcClient();
            _taskBoot.Start();
            IOrderPayService payService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderPayService>();
            IOrderRefundService refundService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRefundService>();
            IOrderCommonService commonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
            ITuanActivityService activityService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityService>();


            _jobs.Add(new MongoDbJob(TaskConstant.DeliveryCouponTaskKey));
            _jobs.Add(new MongoDbJob(TaskConstant.ExpireOrderTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.ExpireFlushOrderTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.AutomatemarketTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.RefundFreezeCouponTaskKey, 10));
            _jobs.Add(new MongoDbJob(current: 30));

            //拼团任务
            _jobs.Add(new MongoDbJob(TaskConstant.ExpireFoundGroupTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.OfferedGroupSucceedTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.EnoughPeopleToFoundGroupTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.ClosedOrderAtOnceTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.DeductScoreTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.AddUserExtraBuyChanceTaskKey, 10));


            //营销活动任务
            _jobs.Add(new MongoDbJob(TaskConstant.RollbackActivityOrderTaskKey, 10));

            //批次发券任务
            _jobs.Add(new MongoDbJob(TaskConstant.BatchDeliveryCouponTaskKey));
            //卡券发放状态查询任务
            _jobs.Add(new MongoDbJob(TaskConstant.CouponDeliveryStatusTaskKey));
            //订单发券状态查询任务
            _jobs.Add(new MongoDbJob(TaskConstant.OrderSendCouponStatusTaskKey));


            _jobs.Add(new MongoDbJob(TaskConstant.OrderShareProfitTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.CouponAllUseddOrderShareTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.OrderShareRefundHandleTaskKey, 10));
            _jobs.Add(new MongoDbJob(TaskConstant.OrderShareDetailCouponStatusTaskKey, 10));

            
            foreach (var job in _jobs)
            {
                job.Start();
            }

            //消息队列开启
            mqUseCouponSubJob.Run();
            mqFundUnFreezeResultSubJob.Run();
            mqOrderShareProfitResultSubJob.Run();
            mQTuanCouponRuleJob.Run();
        }

        void InitRpcClient()
        {
            #region 客户端初始化


            var payRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_PayCenter);
            PayCenter.Client.PayService.Init(payRpc);

            //var msgRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_MsgCenter);
            //MessageCenter.Client.Std.TemplateMessageService.Init(msgRpc);

            var msg2Rpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_MsgCenter2);
            Mc.MessageCenter2.Client.Std.MessageService.Init(msg2Rpc);

            var couponRpc2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_Coupon_v2);
            Coupon.API.Client.V1.CouponAPIClient.Init(couponRpc2);
            var userRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_User);
            ClientUser.Service.Client.APIClient.Init(userRpc);

            var marketingRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_Marketing);
            Mc.Market.Client.McMarketServiceClient.Init(marketingRpc);

            var mpService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.MPUserService);
            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(mpService);

            //监听
            Mc.Tuan.AllClientService.RabbitMQClient.Init(ConfigContainer.RabbitMq_Connection_String);

            //
            Mc.Tuan.AllClientService.RMQ.TuanRabbitMQClient.Init(ConfigContainer.RabbitMq_Connection_String);

            #endregion
        }

        public void Stop()
        {
            try
            {
                _log.Info("TuanJob stopped");
                foreach (var job in _jobs)
                {
                    job.Stop();
                }
                //消息队列关闭
                mqUseCouponSubJob.Stop();
                mqFundUnFreezeResultSubJob.Stop();
                mqOrderShareProfitResultSubJob.Stop();
                mQTuanCouponRuleJob.Stop();

                if (_isRunning)
                {
                    _isRunning = false;
                    _sched?.Shutdown();
                }
                _taskBoot?.Stop();

            }
            catch { }
        }
    }
}
