using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.Service.HostWins.Util;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Job
{
    /// <summary>
    /// 百望云发票上传至OSS服务-临时服务，下次发布删除
    /// </summary>
    public class BWYInvoicePDFUploadToOSSTempJob : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        public void Execute(IJobExecutionContext context)
        {
            Action action = async () =>
            {
                await BWYInvoicePDFUploadToOSS();
            };
            action.Invoke();
        }

        public async Task BWYInvoicePDFUploadToOSS()
        {
            var needUpdateList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceSuccess
                && e.Platform == InvoicePlatform.BWCloud && e.HasInvoiceUrl == true && e.RetryCount < 6),
                    sort: InvoiceOrderRepo.Sort.Ascending(e => e.RetryCount), limit: 50);
            if (needUpdateList.Count > 0)
            {
                foreach (var order in needUpdateList)
                {
                    try
                    {
                        await invoiceOrderRepo.AddRetryCount(order);
                        if (!order.InvoiceUrl.StartsWith("https"))
                        {
                            var tuple = await order.DownloadAndUploadFile(order.InvoiceUrl);
                            if (tuple.Item1 != 1)
                            {
                                continue;
                            }
                            order.InvoiceUrl = tuple.Item2;
                            // 更新订单
                            var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                            var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceUrl, order.InvoiceUrl)
                                .Set(e => e.RetryCount, order.RetryCount + 1);
                            await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
        }

    }
}
