using Mc.InvoiceCenter.ClientApp.Repository;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Job
{
    public class SendAlarmMailJob : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        public void Execute(IJobExecutionContext context)
        {
            throw new NotImplementedException();
        }
        public async Task SendAlarmMail()
        {
            var now = DateTime.Now;
            DateTime start = new DateTime(now.Year, now.Month, now.Day);
            DateTime end = new DateTime(now.Year, now.Month, now.Day, 23, 59, 59);

            var orderList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.RetryCount >= 5 && e.CreateTime >= start && e.CreateTime <= end));
            if (orderList.Count == 0)
            {
                return;
            }
            bool alarmMail = false;
            if (orderList.Count > 50)
            {
                alarmMail = true;
            }
            foreach (var item in orderList.GroupBy(x => x.MallID))
            {
                if (item.Count() >= 10)
                {
                    alarmMail = true;
                    break;
                }
            }
        }
    }
}
