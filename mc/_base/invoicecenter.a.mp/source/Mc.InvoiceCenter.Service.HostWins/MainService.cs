using Mc.InvoiceCenter.Service.HostWins.Job;
using Mc.InvoiceCenter.Service.HostWins.Util;
using Quartz;
using System.Collections.Generic;
using System.ServiceProcess;

namespace Mc.InvoiceCenter.Service.HostWins
{
    public partial class MainService : ServiceBase
    {
        List<IScheduler> schedulers = new List<IScheduler>();

        public MainService()
        {
            this.ServiceName = "Mc.InvoiceCenter.Service.HostWinS";
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            Mc.Util.Loger.GetInstance.LogInfo("服务启动");

            // 订单过期服务，2分钟一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<InvoiceOrderExpiredJob>("0 0/2 * * * ?"));
            //
            schedulers.Add(ScheduleHelpler.ExcuteByCron<InvoiceOrdersModifyJobHour>("0 0/3 * * * ?"));
            schedulers.Add(ScheduleHelpler.ExcuteByCron<InvoiceOrdersModifyJobWeek>("0 0/60 * * * ?"));
            //3个小时以内，5分钟一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<InvoiceStatusUpdateJob>("0 0/5 * * * ?"));
            //3小时-7天 30分钟一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<InvoiceStatusUpdateJob2>("0 0/60 * * * ?"));
            //3个小时以内，3分钟一次 百望云单独处理
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<BWCloudInvoiceStatusUpdateJob>("0 0/3 * * * ?"));
            //3小时-7天 30分钟一次 百望云单独处理
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<BWCloudInvoiceStatusUpdateJob2>("0 0/60 * * * ?"));
            //百旺江苏
            schedulers.Add(ScheduleHelpler.ExcuteByCron<BWJSInvoiceOrdersModifyJob>("0 0/5 * * * ?"));
            //
            schedulers.Add(ScheduleHelpler.ExcuteByCron<BWJSInvoiceOrdersModifyJobLong>("0 0/30 * * * ?"));
            // 百旺发票状态服务，1分钟一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<InvoiceStatusUpdateAndDownLoadPDFJob>("0 0/5 * * * ?"));
            // 邮件插卡服务，2分钟一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<InvoiceInsertCardJob>("0 0/2 * * * ?"));
            // 邮件发送服务，一分钟一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<SendEmailJob>("0 0/5 * * * ?"));
            // 百望临时服务(5分钟每次)
            // schedulers.Add(ScheduleHelpler.ExcuteByCron<BWYInvoicePDFUploadToOSSTempJob>("0 0/5 * * * ?"));
            
        }

        protected override void OnStop()
        {
            foreach (var scheduler in schedulers)
            {
                scheduler.Shutdown();
            }
        }
    }
}
