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
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.InvoiceCenter.Service.HostWins.Job
{
    /// <summary>
    /// 发票状态自动更新服务(更新状态,下载pdf)
    /// </summary>
    public class InvoiceStatusUpdateAndDownLoadPDFJob : IJob
    {
        private static string UploadUrl = ConfigurationManager.AppSettings["UploadUrl"];
        //private static string OssUrl = ConfigurationManager.AppSettings["OssUrl"];


        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        private InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();

        private InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        private static RedisCacheService redisCacheService = new RedisCacheService();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                await InvoiceStatusUpdate();
                await InvoiceDownLoadPDF();
            };
            ac.Invoke();
        }

        /// <summary>
        /// 百旺（沪友）
        /// 更新开票状态
        /// </summary>
        /// <returns></returns>
        public async Task InvoiceStatusUpdate()
        {
            List<InvoiceStatus> invoiceStatuses = new List<InvoiceStatus>() { InvoiceStatus.InvoiceOpening, InvoiceStatus.InvoiceTimeout };
            // 1.查询1小时内的开票
            var needUpdateList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.Platform == InvoicePlatform.BW && invoiceStatuses.Contains(e.InvoiceStatus)
                && e.InvoiceTime >= DateTime.Now.AddDays(-7)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.RetryCount), limit: 20);

            var orders = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.Platform == InvoicePlatform.BW && e.InvoiceStatus == InvoiceStatus.InvoiceSuccess && string.IsNullOrEmpty(e.InvoiceUrl) && e.InvoiceTime >= DateTime.Now.AddDays(-7)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 20);

            if (needUpdateList == null || !needUpdateList.Any())
            {
                needUpdateList = new List<InvoiceOrder>();
            }

            if (orders != null && orders.Any())
            {
                needUpdateList.AddRange(orders);
            }
            if (needUpdateList.Count > 0)
            {
                foreach (var order in needUpdateList)
                {
                    await invoiceOrderRepo.AddRetryCount(order);
                    try
                    {
                        var invoceConfig = await order.MallID.GetInvoiceConfig(order.BusinessNumber, order.BusinessType);
                        if (invoceConfig == null)
                        {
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
                        if (openResult.Code == 0)
                        {
                            // 开票失败
                            await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, openResult.Message, "BWJob");
                            order.InvoiceStatus = InvoiceStatus.InvoiceFail;
                        }
                        else if (openResult.Code == -1)
                        {
                            continue;
                        }
                        else
                        {
                            // 开票结果
                            var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                            if (statusRes.code == 3)
                            {
                                // 开票成功
                                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, openResult.Data, "BWJob");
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
                                    await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, openResult.Message, "BWJob");
                                }
                                var bill = invoiceResult.Data.ToObject<Bill>();
                                if (!string.IsNullOrEmpty(bill.url) && (InvoicePlatform)invoceConfig.Platform == InvoicePlatform.BW)
                                {
                                    // 百旺需要单独提取发票
                                    var param = new
                                    {
                                        appId = invoceConfig.Account,
                                        appSecret = invoceConfig.Secret,
                                        mid = order.MallID,
                                        pdfKey = bill.url
                                    };
                                    var pdf = await GetPdf(order, client_mid, param.ToJson());
                                    order.InvoiceUrl = pdf;
                                }
                                order.InvoiceTime = bill.kprq;
                            }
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
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString(), "BWJob");
                    }
                }
            }
        }

        /// <summary>
        /// 票通
        /// 获取PDF单独处理
        /// url为PDF base64
        /// </summary>
        /// <returns></returns>
        public async Task InvoiceDownLoadPDF()
        {
            // 1.查询1小时内的开票
            var needUpdateList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => (e.Platform == InvoicePlatform.PT|| e.Platform == InvoicePlatform.PTAEI) && e.InvoiceStatus == InvoiceStatus.InvoiceOpening && e.InvoiceTime >= DateTime.Now.AddMinutes(-120)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 20);

            var orders = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => (e.Platform == InvoicePlatform.PT || e.Platform == InvoicePlatform.PTAEI) && e.InvoiceStatus == InvoiceStatus.InvoiceSuccess && string.IsNullOrEmpty(e.InvoiceUrl) && e.InvoiceTime >= DateTime.Now.AddMinutes(-120)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 20);

            if (needUpdateList == null || !needUpdateList.Any())
            {
                needUpdateList = new List<InvoiceOrder>();
            }
            if (orders != null && orders.Any())
            {
                needUpdateList.AddRange(orders);
            }

            if (needUpdateList.Count > 0)
            {
                foreach (var order in needUpdateList)
                {
                    try
                    {
                        var invoceConfig = await order.MallID.GetInvoiceConfig(order.BusinessNumber, order.BusinessType);
                        if (invoceConfig == null)
                        {
                            continue;
                        }
                        var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                        // 查询发票
                        var queryInvoiceParam = new GetBillRequest
                        {
                            mid = order.MallID,
                            Nsrsbh = order.SalesTaxNo,
                            OrderNo = order.InvoiceID,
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
                            await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message, "PTJob");
                            continue;
                        }
                        var bill = invoiceResult.Data.ToObject<Bill>();
                        if (!string.IsNullOrEmpty(bill.url))
                        {
                            var pdf = await uploadPDF(order, bill.url);
                            order.InvoiceUrl = pdf;
                            order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                        }
                        order.InvoiceTime = bill.kprq;
                        order.HasInvoiceUrl = true;
                        if (string.IsNullOrEmpty(order.InvoiceUrl))
                        {
                            order.HasInvoiceUrl = false;
                        }

                        // 更新订单
                        var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                        var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceTime, order.InvoiceTime).Set(e => e.InvoiceUrl, order.InvoiceUrl).Set(e => e.RetryCount, order.RetryCount + 1)
                            .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl).Set(e => e.InvoiceStatus, order.InvoiceStatus);
                        await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                    }
                    catch (Exception ex)
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString(), "PTJob");
                    }
                }
            }
        }

        public async Task<string> uploadPDF(InvoiceOrder order, string pdfBase64)
        {
            try
            {
                var fileStreams = Convert.FromBase64String(pdfBase64);
                var filename = order.InvoiceOrderNo + "-" + Guid.NewGuid() + ".pdf";
                string path = AppDomain.CurrentDomain.BaseDirectory + "//invoice";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                path = path + "//" + filename;
                using (var mem = new MemoryStream(fileStreams))
                {
                    using (var file = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        mem.WriteTo(file);
                    }
                }

                // 上传至服务器
                var result = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
                if (string.IsNullOrEmpty(result.Item1))
                {
                    File.Delete(path);
                    var url = result.Item2;
                    await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcSuccess, "上传发票pdf成功," + url);
                    return url;
                }
                else
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, result.Item1);
                }
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, ex.StackTrace);
            }
            return "";
        }

        public async Task<string> GetPdf(InvoiceOrder order, long mid, string param)
        {
            try
            {
                var pdfResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = mid,
                    Method = "GetPDF",
                    Args = new List<string> { param }
                })).ConfigureAwait(false);
                if (pdfResult.Code == 0)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, pdfResult.Message, "BWJob");
                    return "";
                }
                return await uploadPDF(order, pdfResult.Data);
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, ex.ToString(), "BWJob");
            }
            return "";
        }

        public async Task AddInvoiceOrderLog(InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string job = "")
        {
            var log = new InvoiceOrderLog
            {
                InterfaceLog = thirdLog,
                LogEvent = evt,
                LogMsg = evt.GetDesc(),
                LogTime = DateTime.Now,
                Operator = job + " 发票状态更新服务",
                OrderID = order.ID,
                OrderNo = order.InvoiceOrderNo,
                OrderTime = order.CreateTime
            };
            await invoiceOrderLogRepo.InsertAsync(log);
        }
    }
}
