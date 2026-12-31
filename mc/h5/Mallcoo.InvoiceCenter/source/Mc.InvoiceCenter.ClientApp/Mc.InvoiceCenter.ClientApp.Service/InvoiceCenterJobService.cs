using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    /// <summary>
    /// 发票中心任务
    /// </summary>
    public class InvoiceCenterJobService : BaseService
    {
        /// <summary>
        /// 订单过期
        /// </summary>
        /// <returns></returns>
        public async Task InvoiceOrderExpired()
        {
            var expiredOrderList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.PreOrderSuccess
               && e.ExpireTime <= DateTime.Now), projection: InvoiceOrderRepo.Projection.Include(e => e.ID).Include(e => e.InvoiceOrderNo)
               .Include(e => e.CreateTime).Include(e => e.ExpireTime), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 30);
            if (expiredOrderList.Count > 0)
            {
                var logList = expiredOrderList.Select(e => new InvoiceOrderLog
                {
                    InterfaceLog = "",
                    LogEvent = Enum.OrderLogEvent.OrderTimeout,
                    LogMsg = Enum.OrderLogEvent.OrderTimeout.GetDesc(),
                    LogTime = DateTime.Now,
                    Operator = "订单过期服务",
                    OrderID = e.ID,
                    OrderNo = e.InvoiceOrderNo,
                    OrderTime = e.CreateTime
                });
                // 批量更新订单状态
                var oids = expiredOrderList.Select(e => e.ID).ToList();
                await invoiceOrderRepo.UpdateManyAsync(InvoiceOrderRepo.Filter.Where(e => oids.Contains(e.ID)), InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, InvoiceStatus.PreOrderTimeout));
                // 批量记录日志
                await invoiceOrderLogRepo.InsertBatchAsync(logList);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task InvoiceOrdersModifyHour()
        {
            var invoiceOrders = await GetInvoiceOrders_Hour();
            if (invoiceOrders != null && invoiceOrders.Any())
            {
                foreach (var order in invoiceOrders)
                {
                    await InvoiceOrdersModify(order);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task InvoiceOrdersModifyWeek()
        {
            var invoiceOrders = await GetInvoiceOrders_Week();
            if (invoiceOrders != null && invoiceOrders.Any())
            {
                foreach (var order in invoiceOrders)
                {
                    await InvoiceOrdersModify(order);
                }
            }
        }

    }
}
