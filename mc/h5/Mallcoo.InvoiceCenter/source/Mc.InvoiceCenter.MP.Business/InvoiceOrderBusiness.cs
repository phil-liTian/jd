using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.MP.Business
{
    /// <summary>
    /// 开票订单
    /// </summary>
    public class InvoiceOrderBusiness
    {
        private static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        private static InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();


        public static async Task<Tuple<long, List<InvoiceOrder>>> GetInvoiceOrderList(long mallID,
            string businessOrderNo,
            BusinessType? businessType,
            string ratNo, string buyer,
            DateTime? startTime,
            DateTime? endTime,
            string invoiceOrderNo,
            InvoiceStatus? invoiceStatus,
            int pageIndex, int pageSize, string orderNo)
        {
            var filter = InvoiceOrderRepo.Filter.Where(e => e.MallID == mallID);
            if (!string.IsNullOrEmpty(businessOrderNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.BusinessOrderNo.Contains(businessOrderNo)));
            }
            if (!string.IsNullOrEmpty(invoiceOrderNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.InvoiceOrderNo.Contains(invoiceOrderNo)));
            }
            if (invoiceStatus.HasValue)
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == invoiceStatus));
            }
            if (businessType.HasValue)
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.BusinessType == businessType));
            }
            if (!string.IsNullOrEmpty(ratNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.Purchaser.TaxPayerNo.Contains(ratNo)));
            }
            if (!string.IsNullOrEmpty(buyer))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.Purchaser.InvoiceTitle.Contains(buyer)));
            }
            if (startTime.HasValue)
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                endTime = endTime.Value.AddDays(1);
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.CreateTime < endTime));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.OrderList.Any(s => s.OrderNo == orderNo)));
            }
            var count = await invoiceOrderRepo.CountAsync(filter);
            var list = await invoiceOrderRepo.GetListAsync(filter, sort: InvoiceOrderRepo.Sort.Descending(e => e.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<InvoiceOrder>>(count, list);
        }

        public static async Task<Tuple<long, List<InvoiceOrder>>> GetInvoiceOrderListNoPage(long mallID, string businessOrderNo, BusinessType? businessType, string ratNo, string buyer, DateTime? startTime, DateTime? endTime, string invoiceOrderNo, InvoiceStatus? invoiceStatus, string orderNo)
        {
            var filter = InvoiceOrderRepo.Filter.Where(e => e.MallID == mallID);
            if (!string.IsNullOrEmpty(businessOrderNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.BusinessOrderNo.Contains(businessOrderNo)));
            }
            if (!string.IsNullOrEmpty(invoiceOrderNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.InvoiceOrderNo.Contains(invoiceOrderNo)));
            }
            if (invoiceStatus.HasValue)
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == invoiceStatus));
            }
            if (businessType.HasValue)
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.BusinessType == businessType));
            }
            if (!string.IsNullOrEmpty(ratNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.Purchaser.TaxPayerNo.Contains(ratNo)));
            }
            if (!string.IsNullOrEmpty(buyer))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.Purchaser.InvoiceTitle.Contains(buyer)));
            }
            if (startTime.HasValue)
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                endTime = endTime.Value.AddDays(1);
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.CreateTime < endTime));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.OrderList.Any(s => s.OrderNo == orderNo)));
            }
            var count = await invoiceOrderRepo.CountAsync(filter);
            var list = await invoiceOrderRepo.GetListAsync(filter, sort: InvoiceOrderRepo.Sort.Descending(e => e.ID));
            return new Tuple<long, List<InvoiceOrder>>(count, list);
        }

        /// <summary>
        /// 查询订单logs
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static async Task<List<InvoiceOrderLog>> GetOrderLogList(long oid)
        {
            return await invoiceOrderLogRepo.GetListAsync(InvoiceOrderLogRepo.Filter.Where(e => e.OrderID == oid), sort: InvoiceOrderLogRepo.Sort.Ascending(e => e.ID));
        }

        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static async Task ChangeOrderStatus(long mallID, long oid, InvoiceStatus status)
        {
            await invoiceOrderRepo.ChangeOrderStatus(mallID, oid, status);
        }

        /// <summary>
        /// 获取最近一个月的开票中的订单
        /// e.InvoiceStatus == InvoiceStatus.InvoiceOpening || 
        /// </summary>
        /// <returns></returns>
        public static async Task<List<InvoiceOrder>> GetMonthOpeningOrders(long MallID)
        {
            var needUpdateList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.MallID == MallID && e.InvoiceStatus == InvoiceStatus.InvoiceOpening && e.InvoiceTime >= DateTime.Now.AddMonths(-1)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID));

            var orders = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.MallID == MallID && e.InvoiceStatus == InvoiceStatus.InvoiceSuccess && string.IsNullOrEmpty(e.InvoiceUrl) && e.InvoiceTime >= DateTime.Now.AddMonths(-1)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID));
            if (needUpdateList == null || !needUpdateList.Any())
            {
                needUpdateList = new List<InvoiceOrder>();
            }
            if (orders != null && orders.Any())
            {
                needUpdateList.AddRange(orders);
            }

            return needUpdateList;
        }

        public static async Task UpdateinvoiceOrderStatus(InvoiceOrder order)
        {
            var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, order.InvoiceTime)
                .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
            await invoiceOrderRepo.UpdateOneAsync(filter, updator);
        }
        /// <summary>
        /// 重置为开票中
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task UpdateinvoiceOrderStatusOpen(InvoiceOrder order)
        {
            var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, InvoiceStatus.InvoiceOpening);
            await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }

        public static async Task AddInvoiceOrderLog(InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string job = "手动刷新")
        {
            var log = new InvoiceOrderLog
            {
                InterfaceLog = thirdLog,
                LogEvent = evt,
                LogMsg = evt.GetDesc(),
                LogTime = DateTime.Now,
                Operator = job + ": 发票状态更新",
                OrderID = order.ID,
                OrderNo = order.InvoiceOrderNo,
                OrderTime = order.CreateTime
            };
            await invoiceOrderLogRepo.InsertAsync(log);
        }
    }
}
