using Quartz;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service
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
                return;
            }

            MQ.Service.Job.TaskManagerQuartzJob.AddJobAndRun(MQ.Service.Job.OpenOrBindingMallCard.GetInstance);

            schedulers.Add(MQ.Service.Util.ScheduleHelpler.ExcuteByCron<MQ.Service.Job.TaskManagerQuartzJob>("0 0/1 * * * ?"));
        }

        protected override void OnStop()
        {
            //停止所有队列
            MQ.Service.Job.TaskManagerQuartzJob.StopAllJob();

        }
    }
}
