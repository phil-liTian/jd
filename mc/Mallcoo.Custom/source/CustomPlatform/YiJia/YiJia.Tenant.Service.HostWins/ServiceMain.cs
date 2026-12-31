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

namespace YiJia.Tenant.Service.HostWins
{
    public partial class ServiceMain : ServiceBase
    {
        List<IScheduler> schedulers = new List<IScheduler>();
        public ServiceMain()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //每天08:20执行
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Jobs.WeChatStatisticsJob>("0 20 8 * * ? *"));
            //每天08:25执行
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Jobs.WeChatArticleJob>("0 25 8 * * ? *"));
            //每天08:30执行
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Jobs.WeChatSourceChannelJob>("0 30 8 * * ? *"));
        }

        protected override void OnStop()
        {
        }
    }
}
