using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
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
    /// 预开票订单过期服务
    /// </summary>
    public class InvoiceOrderExpiredJob : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        private InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();


        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                await DoInvoiceOrderExpired();
            };
            ac.Invoke();
        }

        public async Task DoInvoiceOrderExpired()
        {
            // 1.查询已过期的订单
            var expiredOrderList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.PreOrderSuccess 
                    && e.ExpireTime <= DateTime.Now),projection: InvoiceOrderRepo.Projection.Include(e=>e.ID).Include(e => e.InvoiceOrderNo)
                    .Include(e => e.CreateTime).Include(e => e.ExpireTime), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 30);
            if(expiredOrderList.Count > 0)
            {
                
                foreach (var e in expiredOrderList)
                {
                    var log = new InvoiceOrderLog
                    {
                        InterfaceLog = "",
                        LogEvent = Enum.OrderLogEvent.OrderTimeout,
                        LogMsg = Enum.OrderLogEvent.OrderTimeout.GetDesc(),
                        LogTime = DateTime.Now,
                        Operator = "订单过期服务",
                        OrderID = e.ID,
                        OrderNo = e.InvoiceOrderNo,
                        OrderTime = e.CreateTime
                    };
                    await invoiceOrderLogRepo.InsertAsync(log);
                }
                // 批量更新订单状态
                var oids = expiredOrderList.Select(e => e.ID).ToList();
                await invoiceOrderRepo.UpdateManyAsync(InvoiceOrderRepo.Filter.Where(e=> oids.Contains(e.ID)), InvoiceOrderRepo.Update.Set(e=>e.InvoiceStatus, InvoiceStatus.PreOrderTimeout));
               
            }
        }
    }
}
