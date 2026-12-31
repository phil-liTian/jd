using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel.O_;
using Mc.InvoiceCenter.ClientApp.Service.ExtensionUtil;
using Mc.InvoiceCenter.Code;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class InvoiceOpenService
    {
        private static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        /// <summary>
        /// O+ 发票回调
        /// </summary>
        /// <param name="invoiceBackParams"></param>
        public async static Task<InvoiceBackResponse> O_InvoiceOpenBack(List<InvoiceBackModel> invoiceBackParams)
        {
            InvoiceBackResponse response = new InvoiceBackResponse();
            InvoiceOrder order = null;
            if (invoiceBackParams != null && invoiceBackParams.Any())
            {
                foreach (var item in invoiceBackParams)
                {
                    InvoiceDetail detail = new InvoiceDetail()
                    {
                        InvoiceCode = item.receiptCode
                    };
                    order = await invoiceOrderRepo.FindOneAndUpdateAsync(s => s.InvoiceID == item.orderNo, x => x.Set(f => f.InvoiceStatus, Enum.InvoiceStatus.InvoiceSuccess)
                        .Set(f => f.HasInvoiceUrl, true).Set(f => f.InvoiceUrl, item.receiptImgUrl).Set(f => f.InvoiceDetail, detail));
                    if (order == null)
                    {
                        response.code = "001";
                        response.msg = "未查询到该订单";
                        return response;
                    }
                    
                    await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, new
                    {
                        orderNo = item.orderNo,
                        receiptImgUrl = item.receiptImgUrl,
                        receiptCode = item.receiptCode
                    }.ToJson(), "第三方回写状态");

                    if (!string.IsNullOrEmpty(item.receiptImgUrl) && item.receiptImgUrl.EndsWith("pdf",StringComparison.OrdinalIgnoreCase))
                    {
                        var tuple = await order.DownloadAndUploadFile(order.InvoiceUrl);
                        if (tuple.Item1 == 1)
                        {
                            await invoiceOrderRepo.FindOneAndUpdateAsync(s => s.ID == order.ID, x => x.Set(f => f.InvoiceUrl, tuple.Item2));
                        }
                        else
                        {
                            await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, "第三方回写状态", tuple.Item2);
                        }
                    }
                }
                
            }
            return response;
        }

        private static InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();

        public static async Task AddInvoiceOrderLog(InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string op = "")
        {
            var log = new InvoiceOrderLog
            {
                InterfaceLog = thirdLog,
                LogEvent = evt,
                LogMsg = evt.GetDesc(),
                LogTime = DateTime.Now,
                Operator = order.UID.ToString(),
                OrderID = order.ID,
                OrderNo = order.InvoiceOrderNo,
                OrderTime = order.CreateTime
            };
            if (!string.IsNullOrEmpty(op))
            {
                log.Operator = op;
            }
            await invoiceOrderLogRepo.InsertAsync(log);
        }
    }
}
