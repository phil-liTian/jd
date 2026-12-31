using Mc.CacheEntity;
using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Util
{
    public static class CommonUtil
    {
        private static string UploadUrl = ConfigurationManager.AppSettings["UploadUrl"];

        private static readonly HttpClient httpClient = null;

        static CommonUtil()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            ServicePointManager.ServerCertificateValidationCallback += RemoteCertificateValidate;
            httpClient = new HttpClient()
            {
                Timeout = TimeSpan.FromSeconds(5)
            };
        }

        private static bool RemoteCertificateValidate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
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
                if(readLength == 0)
                {
                    return new Tuple<int, string>(0, "上传文件至OSS异常");
                }
                // 上传至服务器
                return await UploadOss(order, path, readLength);
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, ex.Message);
                return new Tuple<int, string>(0, ex.Message);
            }
            

        }

        /// <summary>
        /// PDF文件为base64
        /// </summary>
        /// <param name="order"></param>
        /// <param name="pdfBase64"></param>
        /// <returns></returns>
        public static async Task<Tuple<int, string>> UploadPDF(this InvoiceOrder order, string pdfBase64)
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
                var fileSize = fileStreams.Length;
                using (var mem = new MemoryStream(fileStreams))
                {
                    using (var file = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        mem.WriteTo(file);
                    }
                }
                // 上传至服务器
                return await UploadOss(order, path, fileSize);
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, ex.StackTrace);
                return new Tuple<int, string>(0, ex.Message);
            }

        }

        private static async Task<Tuple<int, string>> UploadOss(InvoiceOrder order, string path,int readLength = 0)
        {
            var result = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
            if (string.IsNullOrEmpty(result.Item1))
            {
                try
                {
                    File.Delete(path);
                }
                catch { }

                var url = result.Item2;
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcSuccess, $"上传发票pdf至OSS成功,{url},文件大小{readLength}");
                return new Tuple<int, string>(1, url);
            }
            else
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, result.Item1);
                return new Tuple<int, string>(1, result.Item1);
            }
        }

        /// <summary>
        /// 航信（上海）|百望云|中税UKEY|百望云（本地销项）
        /// </summary>
        public static List<InvoicePlatform> InvoicePlatformsGroup3 => new List<InvoicePlatform>()
        {
            InvoicePlatform.HXSH,
            InvoicePlatform.BWCloud,
            InvoicePlatform.ZSUKEY,
            InvoicePlatform.BWCloud_Local,
            InvoicePlatform.NN_Open,
            InvoicePlatform.HX51FP,
            InvoicePlatform.ZSESY,
            InvoicePlatform.BWCloudV6,
            InvoicePlatform.BWSHAEI,
            InvoicePlatform.JDY_XH,
            InvoicePlatform.SH_GZ,
            InvoicePlatform.NN_OpenAEI,
            InvoicePlatform.NSTAEI,
            InvoicePlatform.SGJTAEI,
            InvoicePlatform.LQFZAEI,
            InvoicePlatform.XTDAEI,
            InvoicePlatform.GDY
        };


        /// <summary>
        /// 开票超时渠道
        /// </summary>
        public static List<InvoicePlatform> InvoiceTimeOutPlatformsGroup => new List<InvoicePlatform>()
        {
            InvoicePlatform.SGJTAEI,
            InvoicePlatform.LQFZAEI
        };


        /// <summary>
        /// 百望云&中税ukey版
        /// </summary>
        public static List<InvoicePlatform> InvoicePlatformsGroup1 => new List<InvoicePlatform>()
        {
            InvoicePlatform.BWCloud,
            InvoicePlatform.ZSUKEY
        };

        /// <summary>
        /// 
        /// </summary>
        public static List<InvoicePlatform> InvoicePlatformsGroup2 => new List<InvoicePlatform>()
        {
            InvoicePlatform.ZS,
            //InvoicePlatform.BWJS,
            InvoicePlatform.BWSH,
            InvoicePlatform.HX,
        };

        private static InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();

        public static async Task AddInvoiceOrderLog(this InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string optor = "发票状态更新服务")
        {
            var log = new InvoiceOrderLog
            {
                InterfaceLog = thirdLog,
                LogEvent = evt,
                LogMsg = evt.GetDesc(),
                LogTime = DateTime.Now,
                Operator = optor,
                OrderID = order.ID,
                OrderNo = order.InvoiceOrderNo,
                OrderTime = order.CreateTime
            };
            InvoiceRabbitClient.MQClient.Publish(Newtonsoft.Json.JsonConvert.SerializeObject(log), $"AddInvoiceOrderLog.{order.MallID}", "InvoiceCenter");
            InvoiceRabbitClient.MQClient.Publish(Newtonsoft.Json.JsonConvert.SerializeObject(log), $"addInvoiceOrderLog.all", "InvoiceCenter");
            await invoiceOrderLogRepo.InsertAsync(log);
        }

        private static RedisCacheService redisCacheService = new RedisCacheService();

        private static InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        public static async Task<InvoiceConfig_CE> GetInvoiceConfig(this long mallID, string busnumber, BusinessType businessType = BusinessType.ParkingLot)
        {
            var cache_key = InvoiceConfig_CE.GetKey(mallID, (int)businessType, string.IsNullOrEmpty(busnumber) ? "" : busnumber);
            var configModel = await redisCacheService.GetAsync<InvoiceConfig_CE>(cache_key);
            if (configModel == null)
            {
                var invoceConfig = new InvoiceConfig();
                if (string.IsNullOrWhiteSpace(busnumber))
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == mallID && e.Status == Status.Normal && e.BusinessType == businessType);
                }
                else
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == mallID && e.Status == Status.Normal && e.BusinessType == businessType && e.BusinessNumber == busnumber);
                }
                if (invoceConfig == null || string.IsNullOrEmpty(invoceConfig.SalesTaxNo))
                {
                    return null;
                }
                if (invoceConfig != null)
                {
                    var company = invoceConfig.Company;
                    if (company == null)
                    {
                        company = new TaxCompany();
                    }
                    configModel = new InvoiceConfig_CE
                    {
                        Account = invoceConfig.Account,
                        MallID = invoceConfig.MallID,
                        SalesTaxName = invoceConfig.SalesTaxName,
                        SalesTaxNo = invoceConfig.SalesTaxNo,
                        Secret = invoceConfig.Secret,
                        DevAppKey = invoceConfig.Company.DevAppKey,
                        DevAppSecret = invoceConfig.Company.DevAppSecret,
                        BusinessType = (int)invoceConfig.BusinessType,
                        Platform = (int)invoceConfig.Platform,
                        MaxInvoiceAmount = invoceConfig.MaxInvoiceAmount,
                        Address = company.Address,
                        BankNo = company.BankNo,
                        DeviceNo = company.DeviceNo,
                        LinkMan = company.LinkMan,
                        LinkMobile = company.LinkMobile,
                        IsTimeLimited = invoceConfig.IsTimeLimited,
                        TimeLimitedType = invoceConfig.TimeLimitedType,
                        TimeLimitedValue = invoceConfig.TimeLimitedValue,
                        TaxControlType = invoceConfig.Company.TaxControlType,
                        TaxControlUrl = invoceConfig.Company.TaxControlUrl,
                        InvoiceDesc = invoceConfig.InvoiceDesc,
                        Busnumber = invoceConfig.BusinessNumber,
                        KprName = company.SkrName,
                        SkrName = company.SkrName,
                        FhrName = company.FhrName,
                        SaltValue = invoceConfig.SaltValue,
                        InvoiceTerminalCode = company.InvoiceTerminalCode,
                        InvoiceDeviceType = company.InvoiceDeviceType,
                        InvoiceTypeCode = company.InvoiceTypeCode,
                        PreferentialMark = company.PreferentialMark,
                        TaxDiskNo = company.TaxDiskNo,
                        OpenRemark = invoceConfig.OpenRemark,
                        Remark = invoceConfig.Remark,
                        TaxVersion = invoceConfig.TaxVersion,
                         OrgCode= company.OrgCode,
                    };
                    redisCacheService.Set<InvoiceConfig_CE>(cache_key, configModel, TimeSpan.FromMinutes(3));
                }
            }
            return configModel;
        }

        public static GetBillRequest SetBillRequest(this InvoiceConfig_CE invoceConfig, InvoiceOrder order)
        {
            return new GetBillRequest
            {
                appId = invoceConfig.Account,
                appSecret = invoceConfig.Secret,
                saltValue = invoceConfig.SaltValue,
                mid = order.MallID,
                Nsrsbh = order.SalesTaxNo,
                OrderNo = order.InvoiceOrderNo,
                InvoiceID = order.InvoiceID,
                devAppKey = invoceConfig.DevAppKey,
                devAppSecret = invoceConfig.DevAppSecret,
                OrgCode = invoceConfig.OrgCode,
                other = JsonConvert.SerializeObject(new { InvoiceTypeCode = invoceConfig.InvoiceTypeCode, TaxDiskNo = invoceConfig.TaxDiskNo }),
            };
        }

    }
}
