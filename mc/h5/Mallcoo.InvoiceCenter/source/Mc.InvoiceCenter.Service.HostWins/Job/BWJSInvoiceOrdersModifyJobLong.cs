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
using System.Linq;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Job
{
    /// <summary>
    /// 
    /// </summary>
    public class BWJSInvoiceOrdersModifyJobLong : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        private InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();

        private InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        private static RedisCacheService redisCacheService = new RedisCacheService();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                await InvoiceStatusUpdate();
            };
            ac.Invoke();
        }

        /// <summary>
        /// 百旺（江苏）
        /// 更新开票状态
        /// </summary>
        /// <returns></returns>
        public async Task InvoiceStatusUpdate()
        {
            var platforms = new List<InvoicePlatform> { InvoicePlatform.BWJS, InvoicePlatform.BW_XC,InvoicePlatform.BWBJ };
            var needUpdateList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceOpening && platforms.Contains(e.Platform) && e.InvoiceTime >= DateTime.Now.AddMonths(-6) && e.InvoiceTime <= DateTime.Now.AddHours(-3)),
                sort: InvoiceOrderRepo.Sort.Ascending(e => e.RetryCount), limit: 20);
            if (needUpdateList.Count > 0)
            {

                foreach (var order in needUpdateList)
                {
                    if (order.RetryCount >= 10)
                    {
                        await invoiceOrderRepo.FindOneAndUpdateAsync(s => s.ID == order.ID, x => x.Set(f => f.InvoiceStatus, InvoiceStatus.InvoiceFail));
                        continue;
                    }
                    await invoiceOrderRepo.AddRetryCount(order);
                    try
                    {
                        var invoceConfig = await order.MallID.GetInvoiceConfig(order.BusinessNumber, order.BusinessType);
                        if (invoceConfig == null)
                        {
                            await AddInvoiceOrderLog(order, OrderLogEvent.InvalidInvoiceConfig);
                            continue;
                        }
                        // 查询发票开票状态
                        var queryParam = new QueryBillStatusRequest
                        {
                            appId = invoceConfig.Account,
                            appSecret = invoceConfig.Secret,
                            id = order.InvoiceID,
                            mid = order.MallID,
                            Nsrsbh = order.SalesTaxNo,
                            OrderNo = order.InvoiceOrderNo
                        };
                        var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                        var openResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = client_mid,
                            Method = "GetCreateBillStatus",
                            Args = new List<string> { queryParam.ToJson() }
                        })).ConfigureAwait(false);
                        if (openResult.Code != 1)
                        {
                            continue;
                        }
                        if (string.IsNullOrEmpty(openResult.Data))
                        {
                            continue;
                        }
                        // 开票结果
                        var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                        if (statusRes == null)
                        {
                            continue;
                        }
                        if (statusRes.code == 3)
                        {
                            // 开票成功
                            await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, openResult.Data);
                            order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                            order.InvoiceDetail = new InvoiceDetail
                            {
                                InvoiceCode = statusRes.@object.fpdm,
                                InvoiceNo = statusRes.@object.fphm,
                                Drawer = statusRes.@object.kpr,
                                DrawerID = statusRes.@object.kprId
                            };
                            // 查询发票地址
                            var queryInvoiceParam = new GetBillRequest
                            {
                                appId = invoceConfig.Account,
                                appSecret = invoceConfig.Secret,
                                mid = order.MallID,
                                fpdm = statusRes.@object.fpdm,
                                fphm = statusRes.@object.fphm,
                                Nsrsbh = order.SalesTaxNo,
                                OrderNo = order.InvoiceOrderNo,
                                InvoiceID = order.InvoiceID
                            };

                            var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = client_mid,
                                Method = "GetBillInfo",
                                Args = new List<string> { queryInvoiceParam.ToJson() }
                            })).ConfigureAwait(false);
                            if (invoiceResult.Code == 0)
                            {
                                await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, openResult.Message);
                                continue;
                            }
                            var bill = invoiceResult.Data.ToObject<Bill>();
                            if (bill == null)
                            {
                                await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, openResult.Message);
                                continue;
                            }
                            order.InvoiceUrl = bill.url;
                            if (bill.FileType == FileTypeEnum.PDFFileDownload)
                            {
                                var tuple = await order.DownloadAndUploadFile(bill.FileContent);
                                if (tuple.Item1 != 1)
                                {
                                    continue;
                                }
                                order.InvoiceUrl = tuple.Item2;
                            }
                            order.InvoiceTime = bill.kprq;
                            
                        }
                        else if (statusRes.code == 6)
                        {
                            // 开票失败
                            await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, openResult.Message);
                            order.InvoiceStatus = InvoiceStatus.InvoiceFail;
                        }
                        order.HasInvoiceUrl = true;
                        if (string.IsNullOrEmpty(order.InvoiceUrl))
                        {
                            order.HasInvoiceUrl = false;
                        }
                        // 更新订单
                        var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                        var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, order.InvoiceTime)
                            .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                            .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl).Set(e => e.RetryCount, order.RetryCount + 1);
                        await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                    }
                    catch (Exception ex)
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString());
                    }
                }
            }
        }

        public async Task AddInvoiceOrderLog(InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string job = "Job1")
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
