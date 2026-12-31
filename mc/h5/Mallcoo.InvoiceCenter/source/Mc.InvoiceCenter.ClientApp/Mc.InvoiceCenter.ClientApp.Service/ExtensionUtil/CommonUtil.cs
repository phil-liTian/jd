using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ExtensionUtil
{
    public static class CommonUtil
    {
        private static InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();

        private static string UploadUrl => ConfigurationManager.AppSettings["UploadUrl"];

        private static readonly HttpClient httpClient = null;

        static CommonUtil()
        {
            httpClient = new HttpClient()
            {
                Timeout = TimeSpan.FromSeconds(5)
            };
        }

        public static async Task<Tuple<int, string>> GetPdf(this InvoiceOrder order, long mid, string param)
        {
            try
            {
                var pdfResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = mid,
                    Method = "GetPDF",
                    Args = new List<string> { param }
                })).ConfigureAwait(false);
                if (pdfResult.Code != 1)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, pdfResult.Message, "SendEmail");
                    return new Tuple<int, string>(pdfResult.Code, pdfResult.Message);
                }
                return await order.UploadPDFBase64(pdfResult.Data);
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, ex.ToString(), "SendEmail");
                return new Tuple<int, string>(0, ex.Message);
            }
        }

        private static async Task<Tuple<int, string>> UploadOss(InvoiceOrder order, string path)
        {
            var result = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
            if (string.IsNullOrEmpty(result.Item1))
            {
                File.Delete(path);
                var url = result.Item2;
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcSuccess, "上传发票pdf成功," + url);
                return new Tuple<int, string>(1, url);
            }
            else
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, result.Item1);
                return new Tuple<int, string>(1, result.Item1);
            }
        }

        /// <summary>
        /// PDF文件先下载 再上传
        /// </summary>
        /// <param name="order"></param>
        /// <param name="pdfPath"></param>
        /// <returns></returns>
        public static async Task<Tuple<int, string>> DownloadAndUploadFile(this InvoiceOrder order, string pdfPath)
        {
            var filename = Guid.NewGuid() + ".pdf";
            string path = AppDomain.CurrentDomain.BaseDirectory + "//invoice";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            path = path + "//" + filename;
            try
            {
                try
                {
                    int readLength = 0;
                    if (!pdfPath.StartsWith("http"))
                    {
                        pdfPath = "http://" + pdfPath;
                    }
                    httpClient.DefaultRequestHeaders.Clear();
                    var stream = await httpClient.PostAsync(pdfPath, null);
                    if (stream.StatusCode == HttpStatusCode.Forbidden
                        || stream.StatusCode == HttpStatusCode.InternalServerError
                        || stream.StatusCode == HttpStatusCode.NotFound)
                    {
                        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/111.0.0.0 Safari/537.36");
                        stream = await httpClient.GetAsync(pdfPath);
                    }
                    if (stream.StatusCode == HttpStatusCode.MethodNotAllowed || stream.StatusCode == HttpStatusCode.BadRequest)
                    {
                        stream = await httpClient.GetAsync(pdfPath);
                    }
                    stream.EnsureSuccessStatusCode();
                    using (Stream st = await stream.Content.ReadAsStreamAsync())
                    {
                        using (FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate))
                        {
                            byte[] buffer = new byte[st.Length];

                            int length;
                            while ((length = await st.ReadAsync(buffer, 0, buffer.Length)) != 0)
                            {
                                readLength += length;
                                fileStream.Write(buffer, 0, length);
                            }
                        }
                    }
                    if (readLength == 0)
                    {
                        return new Tuple<int, string>(0, "上传文件至OSS异常");
                    }
                    // 上传至服务器
                    return await UploadOss(order, path);
                }
                catch (Exception ex)
                {
                    return new Tuple<int, string>(0, ex.Message);
                }
            }
            catch (Exception ex)
            {
                return new Tuple<int, string>(0, ex.Message);
            }

        }

        public static async Task<long> GetPDFLength(string pdfPath)
        {
            try
            {
                int readLength = 0;
                if (!pdfPath.StartsWith("http"))
                {
                    pdfPath = "http://" + pdfPath;
                }
                httpClient.DefaultRequestHeaders.Clear();
                var stream = await httpClient.PostAsync(pdfPath, null);
                if (stream.StatusCode == HttpStatusCode.Forbidden
                    || stream.StatusCode == HttpStatusCode.InternalServerError
                    || stream.StatusCode == HttpStatusCode.NotFound)
                {
                    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/111.0.0.0 Safari/537.36");
                    stream = await httpClient.GetAsync(pdfPath);
                }
                if (stream.StatusCode == HttpStatusCode.MethodNotAllowed || stream.StatusCode == HttpStatusCode.BadRequest)
                {
                    stream = await httpClient.GetAsync(pdfPath);
                }
                stream.EnsureSuccessStatusCode();
                using (Stream st = await stream.Content.ReadAsStreamAsync())
                {
                    return st.Length;
                }
            }
            catch (Exception ex)
            {
            }
            return 0;
        }


        public static async Task<Tuple<int, string>> UploadPDFBase64(this InvoiceOrder order, string pdfBase64)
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
                // 上传至服务器 invoicecenter/order/pdf
                var result = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
                if (string.IsNullOrEmpty(result.Item1))
                {
                    File.Delete(path);
                    var url = result.Item2;
                    await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcSuccess, "上传发票pdf成功," + url, "SendEmail");
                    return new Tuple<int, string>(1, url);
                }
                else
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, result.Item1, "SendEmail");
                    return new Tuple<int, string>(0, result.Item1);
                }
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, ex.StackTrace, "SendEmail");
                return new Tuple<int, string>(0, ex.Message);
            }
        }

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
