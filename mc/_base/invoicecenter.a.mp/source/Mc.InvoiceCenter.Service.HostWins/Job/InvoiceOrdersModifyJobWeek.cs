using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.Service.HostWins.Util;
using Mc.MallCardHelper;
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
    /// 发票订单状态更新任务，七天内
    /// </summary>
    public class InvoiceOrdersModifyJobWeek : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        public void Execute(IJobExecutionContext context)
        {
            Action action = async () =>
            {
                await InvoiceOrdersModifyStatus();
            };
            action.Invoke();
        }

        public async Task InvoiceOrdersModifyStatus()
        {
            var needUpdateList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceOpening 
            && CommonUtil.InvoicePlatformsGroup3.Contains(e.Platform)
                    && e.InvoiceTime <= DateTime.Now.AddHours(-3) && e.InvoiceTime >= DateTime.Now.AddDays(-7)), 
                    sort: InvoiceOrderRepo.Sort.Ascending(e => e.RetryCount), limit: 30);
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
                            await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InvalidInvoiceConfig);
                            continue;
                        }
                        // 查询PDF文件
                        var queryInvoiceParam = invoceConfig.SetBillRequest(order);
                        var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                        var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = client_mid,
                            Method = "GetBillInfo",
                            Args = new List<string> { queryInvoiceParam.ToJson() }
                        })).ConfigureAwait(false);
                        if (invoiceResult.Code != 1)
                        {
                            // 未实现该方法
                            if (invoiceResult.Message.Contains("不提供自定义接口服务"))
                            {
                                continue;
                            }
                            if (invoiceResult.Message.Contains("发票已经被退回") || invoiceResult.Message.Contains("开票失败"))
                            {
                                // 发票被退回，则开票失败
                                await invoiceOrderRepo.FindOneAndUpdateAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID),
                                    InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, InvoiceStatus.InvoiceFail));
                            }
                            await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                            continue;
                        }
                        var bill = invoiceResult.Data.ToObject<Bill>();
                        if (bill == null)
                        {
                            await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                            continue;
                        }
                        InvoiceDetail detail = new InvoiceDetail()
                        {
                            InvoiceNo = bill.fphm,
                            InvoiceCode = bill.fpdm
                        };
                        order.HasInvoiceUrl = true;
                        if (bill.FileType == FileTypeEnum.PDFFileUrl)
                        {
                            order.InvoiceUrl = bill.url;
                        }
                        if (bill.FileType == FileTypeEnum.PDFFileBase64)
                        {
                            var tuple = await order.UploadPDF(bill.FileContent);
                            if (tuple.Item1 != 1)
                            {
                                continue;
                            }
                            order.InvoiceUrl = tuple.Item2;
                        }
                        if (order.Platform == InvoicePlatform.BWCloud || bill.FileType == FileTypeEnum.PDFFileDownload)
                        {
                            if (order.Platform == InvoicePlatform.HX51FP)
                            {
                                bill.FileContent = invoceConfig.TaxControlUrl + bill.FileContent;
                            }
                            var tuple = await order.DownloadAndUploadFile(bill.FileContent);
                            if (tuple.Item1 != 1)
                            {
                                continue;
                            }
                            order.InvoiceUrl = tuple.Item2;
                        }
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
                        var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceUrl, order.InvoiceUrl).Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl).Set(e => e.RetryCount, order.RetryCount + 1);
                        if (order.InvoiceDetail == null || string.IsNullOrEmpty(order.InvoiceDetail.InvoiceNo) || string.IsNullOrEmpty(order.InvoiceDetail.InvoiceCode))
                        {
                            updator = updator.Set(s => s.InvoiceDetail, detail);
                        }
                        if (bill.IsUsekprq)
                        {
                            updator = updator.Set(s => s.InvoiceTime, bill.kprq);
                        }
                        await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                        await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess);
                    }
                    catch (Exception ex)
                    {
                        await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString());
                    }
                }
            }
        }
    }
}
