using Mc.CacheEntity;
using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.Service.HostWins.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Job
{
    /// <summary>
    /// 3个小时以内，5分钟一次 百望云单独处理
    /// </summary>
    public class BWCloudInvoiceStatusUpdateJob : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        private InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                await InvoiceStatusUpdate();
            };
            ac.Invoke();
        }

        /// <summary>
        /// 3个小时以内，5分钟一次
        /// 百望云
        /// 更新开票状态
        /// </summary>
        /// <returns></returns>
        public async Task InvoiceStatusUpdate()
        {
            // 1.查询3个小时未返回开票结果的订单(3个小时)
            var needUpdateList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceOpening && CommonUtil.InvoicePlatformsGroup1.Contains(e.Platform)
                    && e.InvoiceTime >= DateTime.Now.AddHours(-3) && e.InvoiceTime <= DateTime.Now.AddMinutes(-3)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 30);
            if (needUpdateList.Count > 0)
            {

                foreach (var order in needUpdateList)
                {
                    try
                    {
                        var invoceConfig = await order.MallID.GetInvoiceConfig(order.BusinessNumber, order.BusinessType);
                        if (invoceConfig == null)
                        {
                            await AddInvoiceOrderLog(order, OrderLogEvent.InvalidInvoiceConfig);
                            continue;
                        }
                        // 查询PDF文件
                        var queryInvoiceParam = new GetBillRequest
                        {
                            appId = invoceConfig.Account,
                            appSecret = invoceConfig.Secret,
                            saltValue = invoceConfig.SaltValue,
                            mid = order.MallID,
                            Nsrsbh = order.SalesTaxNo,
                            OrderNo = order.InvoiceOrderNo,
                            InvoiceID = order.InvoiceID,
                            devAppKey = invoceConfig.DevAppKey,
                            devAppSecret = invoceConfig.DevAppSecret
                        };
                        var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                        var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = client_mid,
                            Method = "GetBillInfo",
                            Args = new List<string> { queryInvoiceParam.ToJson() }
                        })).ConfigureAwait(false);
                        if (invoiceResult.Code != 1)
                        {
                            await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                            continue;
                        }
                        var bill = invoiceResult.Data.ToObject<Bill>();
                        if (bill == null)
                        {
                            await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                            continue;
                        }
                        order.InvoiceUrl = bill.url;
                        order.HasInvoiceUrl = true;
                        if (string.IsNullOrEmpty(order.InvoiceUrl))
                        {
                            order.HasInvoiceUrl = false;
                        }
                        else
                        {
                            order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                        }
                        // 更新订单
                        var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                        var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceUrl, order.InvoiceUrl).Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                        await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                        await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess);
                    }
                    catch (Exception ex)
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString());
                    }
                }
            }
        }

        public async Task AddInvoiceOrderLog(InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string job = "BWCloud&ZSUKEY")
        {
            var log = new InvoiceOrderLog
            {
                InterfaceLog = thirdLog,
                LogEvent = evt,
                LogMsg = evt.GetDesc(),
                LogTime = DateTime.Now,
                Operator = job + ": 发票状态更新服务",
                OrderID = order.ID,
                OrderNo = order.InvoiceOrderNo,
                OrderTime = order.CreateTime
            };
            await invoiceOrderLogRepo.InsertAsync(log);
        }

    }
}
