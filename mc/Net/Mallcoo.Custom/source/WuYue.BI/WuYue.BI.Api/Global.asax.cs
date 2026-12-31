using Quartz;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;
using WuYue.BI.Api.Config;

namespace WuYue.BI.Api
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        List<IScheduler> schedulers = new List<IScheduler>();
        protected void Application_Start()
        {
            FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters);
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(Util.Config.TracingLogKafkaBroker),
                Util.Config.SystemID,
                Util.Config.SystemName,
                Util.Config.EnvironmentType
            );
            ServiceConfig.Init();
            GlobalConfiguration.Configure(WebApiConfig.Register);

            //删除临时文件任务
            schedulers.Add(Util.ScheduleHelpler.ExcuteByCron<Util.Job.TempClearJob>("0 0 0 1/1 * ? "));
        }

        protected void Application_End()
        {
            foreach (var job in schedulers)
            {
                job.Shutdown().GetAwaiter().GetResult();
            }
        }
    }
}
