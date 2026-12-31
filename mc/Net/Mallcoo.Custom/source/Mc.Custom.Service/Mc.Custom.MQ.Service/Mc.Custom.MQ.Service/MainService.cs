using Mc.Custom.MQ.Service.Job;
using Quartz;
using Raven.Message.RabbitMQ;
using System.Collections.Generic;
using System.ServiceProcess;

namespace Mc.Custom.MQ.Service
{
    public partial class MainService : ServiceBase
    {
        List<IScheduler> schedulers = new List<IScheduler>();
        public MainService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //Action ac = async () =>
            //{
            //    //await new MQ.Service.Job.WeiXinUserViewCardJob().ExecuteAsync();
            //    //await new MQ.Service.Job.WeiXinUserInvoiceAuthJob().ExecuteAsync();
            //    //await new MQ.Service.Job.MemberInviteJob().ExecuteAsync();
            //    //await new MQ.Service.Job.MemberQuestJob().ExecuteAsync();
            //};
            //ac.Invoke();
            //MQ.Service.Job.WeiXinUserViewCardJob.Start();

            //预发布环境不运行
            if (Util.Config.EnvironmentType == "1")
            {
                //MQ.Service.Job.ParkPayParkFeeJob.Init();
                //MQ.Service.Job.CouponSendNotifyJob.Init();
                //MQ.Service.Job.CouponExpireNotifyJob.Init();
                ////微信会员卡查看事件调试
                //MQ.Service.Job.WeiXinUserViewCardJob.Init();
                //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.WeiXinUserViewCardJob.GetInstance);
                //MQ.Service.Job.FaceBinduserFaceJob.Init();

                //Job.BIEvent.BIEvent401001Job.Init();
                //Job.BIEvent.BIEvent401001Job.GetInstance.RemoveQueue(0);
                //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Job.BIEvent.BIEvent401001Job.GetInstance);
                //Job.BIEvent.BIEvent504002Job.Init();
                //Job.BIEvent.BIEvent504002Job.GetInstance.RemoveQueue(0);
                //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Job.BIEvent.BIEvent504002Job.GetInstance);
                //定时维护 1分钟周期
                //schedulers.Add(MQ.Service.Util.ScheduleHelpler.ExcuteByCron<MQ.Service.Job.TaskManagerQuartzJob>("0 0/1 * * * ?"));

                //var _mqClient = new RabbitMQ.Client.ConnectionFactory()
                //{
                //    Uri = Util.Config.MasterMQConnectionString,
                //};
                //var _mqConnect = _mqClient.CreateConnection();
                //var channel = _mqConnect.CreateModel();
                //channel.QueueDelete("bi.events.11703.401001.CustomV2");
                //channel.QueueDelete("bi.events.11703.504002.CustomV2");
                //channel.Close();
                //_mqConnect.Close();

                return;
            }

            MQ.Service.Job.UserAgreementJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.UserAgreementJob.GetInstance);

            MQ.Service.Job.GrouponOrderJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.GrouponOrderJob.GetInstance);

            MQ.Service.Job.ECommerceAddressChangeJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ECommerceAddressChangeJob.GetInstance);

            MQ.Service.Job.ReturnConsumeBonusJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ReturnConsumeBonusJob.GetInstance);

            MQ.Service.Job.MallCardChangeStatusJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.MallCardChangeStatusJob.GetInstance);

            //暂无商场使用
            MQ.Service.Job.UserChangeStatusJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.UserChangeStatusJob.GetInstance);

            MQ.Service.Job.UserLoginOffJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.UserLoginOffJob.GetInstance);

            //MQ.Service.Job.WeiXinUserViewCardJob.Init();
            //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.WeiXinUserViewCardJob.GetInstance);
            MQ.Service.Job.WeiXinUserViewCardAllMallJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.WeiXinUserViewCardAllMallJob.GetInstance);

            MQ.Service.Job.OpenOrBindingMallCard.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.OpenOrBindingMallCard.GetInstance);

            MQ.Service.Job.MarketingTaskJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.MarketingTaskJob.GetInstance);

            MQ.Service.Job.MarketingRulesJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.MarketingRulesJob.GetInstance);

            MQ.Service.Job.MemberProMemberPlusChangeStatusJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.MemberProMemberPlusChangeStatusJob.GetInstance);

            MQ.Service.Job.MallCardGradeChangeJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.MallCardGradeChangeJob.GetInstance);

            //MQ.Service.Job.MallCardBonusChangeJob.Init();
            //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.MallCardBonusChangeJob.GetInstance);

            MQ.Service.Job.FaceBinduserFaceJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.FaceBinduserFaceJob.GetInstance);

            #region 券

            //MQ.Service.Job.CouponSendNotifyJob.Init();
            //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.CouponSendNotifyJob.GetInstance);

            MQ.Service.Job.CouponUseNotifyJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.CouponUseNotifyJob.GetInstance);

            //MQ.Service.Job.CouponExpireNotifyJob.Init();
            //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.CouponExpireNotifyJob.GetInstance);

            MQ.Service.Job.CouponInvalidNotifyJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.CouponInvalidNotifyJob.GetInstance);

            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.CouponSyncErrorRetryJob.GetInstance);

            MQ.Service.Job.CouponUseCancelNotifyJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.CouponUseCancelNotifyJob.GetInstance);
            #endregion

            MQ.Service.Job.PerfectUserInfoJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.PerfectUserInfoJob.GetInstance);

            #region 开卡事件
            MQ.Service.Job.OpenMallCardJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.OpenMallCardJob.GetInstance);
            #endregion

            #region 消费卡升级事件
            MQ.Service.Job.ConsumeCardUpgradeJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ConsumeCardUpgradeJob.GetInstance);
            #endregion


            #region 消费积分事件
            MQ.Service.Job.ConsumeBonusChangeJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ConsumeBonusChangeJob.GetInstance);
            #endregion

            #region 人到场事件
            MQ.Service.Job.HumanPresenceChangeJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.HumanPresenceChangeJob.GetInstance);
            #endregion


            MQ.Service.Job.WeiXinUserInvoiceAuthJob.Start();
            #region Itc积分清零
            //MQ.Service.Job.ItcMallCardBonusChangeJob.Init();
            //MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ItcMallCardBonusChangeJob.GetInstance);
            MQ.Service.Job.ItcOpenCardJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ItcOpenCardJob.GetInstance);
            #endregion
            //MQ.Service.Job.WeiXinUserInvoiceAuthJob.Start();

            #region 金茂会员打卡签到扫码订阅服务
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Mc.Custom.MQ.Service.Job.JMJTMemberCheckJob.Instance);
            #endregion



            #region 会员积分超上限事件
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Mc.Custom.MQ.Service.Job.ConsumeUsertopicJob.Instance);
            #endregion

            #region 停车场
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ParkPayParkFeeJob.GetInstance);
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ParkingEnterOrExitNotifyJob.GetInstance);
            #endregion


            #region 变更手机号事件
            MQ.Service.Job.ChangeUserMobileJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.ChangeUserMobileJob.GetInstance);
            #endregion

            #region 电商订单支付成功与退款
            Job.EC.PayOrderSuccessNotifyJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Job.EC.PayOrderSuccessNotifyJob.GetInstance);
            Job.EC.PayOrderReturnNotifyJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Job.EC.PayOrderReturnNotifyJob.GetInstance);
            #endregion

            #region 会员保级成功事件
            MQ.Service.Job.MallCardGradeRetainJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.MallCardGradeRetainJob.GetInstance);
            #endregion

            #region BIEvent
            Job.BIEvent.BIEvent401001Job.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Job.BIEvent.BIEvent401001Job.GetInstance);
            Job.BIEvent.BIEvent504002Job.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(Job.BIEvent.BIEvent504002Job.GetInstance);
            #endregion



            //自动订阅服务
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.Event.AddMQEvent.Instance);


            //定时维护 1分钟周期
            schedulers.Add(MQ.Service.Util.ScheduleHelpler.ExcuteByCron<MQ.Service.Job.TaskManagerQuartzJob>("0 0/1 * * * ?"));

            #region  商圈积分通知
            MQ.Service.Job.OfflineConsumeJob.Init();
            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.OfflineConsumeJob.GetInstance);
            #endregion
        }

        protected override void OnStop()
        {
            //停止所有队列
            MQ.Service.Job.TaskManagerQuartzJob.StopAllJob();
            WeiXinUserInvoiceAuthJob.Stop();
            ClientFactory.CloseAll();
        }
    }
}
