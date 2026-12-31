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

namespace WuYue.WeChat.Service.HostWins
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
            //预发布不运行
            if (System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"] == "1")
            {
                return;
            }
            //每天08:20执行
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Jobs.WeChatStatisticsJob>("0 20 08 * * ? *"));
            //每天08:25执行
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Jobs.WeChatArticleJob>("0 25 08 * * ? *"));
            //每天08:30执行
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Jobs.WeChatSourceChannelJob>("0 30 08 * * ? *"));

            //每1分钟执行一次，检查并处理手动任务
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Jobs.WeChatAllSubDataEx>("1 1/0 * * * ? *"));
        }

        protected override void OnStop()
        {
        }
    }
}
