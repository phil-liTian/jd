using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Service.HostWins.Job;
using Mc.InvoiceCenter.Service.HostWins.Merchant;
using Mc.InvoiceCenter.Service.HostWins.Util;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace TestWinsConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            ServiceConfig.Init();
            // new InvoiceOrdersModifyJobHour().InvoiceOrdersModifyStatus().GetAwaiter().GetResult();
            // MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(""));
            //var ret = Mc.MallCardHelper.MallCardOutSideHelper.Any(new AnyParam
            //{
            //    MallID = 10000,
            //    Args = new List<string> { "测试邮件发送", "1", "49", $"猫酷电子发票", "672837311@qq.com" },
            //    Method = "SendEmail"
            //});
            var order = new InvoiceOrder();
            var tuple = order.DownloadAndUploadFile("https://etax.saas.cmsk1979.com/down/91440300576377054W/6551813e7892100001457a591").GetAwaiter().GetResult();
            order.DownloadAndUploadFile("https://etax.saas.cmsk1979.com/down/91440300576377054W/6551813e7892100001457a59").GetAwaiter().GetResult();
            order.DownloadAndUploadFile("https://etax.saas.cmsk1979.com/down/91440300576377054W/6551813e7892100001457a59").GetAwaiter().GetResult();

            Console.WriteLine("over");
            return;
            List<Test> tests = new List<Test>();
            for (int i = 0; i < 10; i++)
            {
                tests.Add(new Test() { MallID = i % 2 == 0 ? i : 7, MallName = "项目：" + i });
            }
            foreach (var item in tests.GroupBy(x => x.MallID))
            {
                Console.WriteLine($"Key:{item.Key},Count:{item.Count()}");
            }
            List<string> path = new List<string>()
            {
                "http://invoicefileservice.bjzsxx.com/310100/202107/19/91310101563076893Q/202108/17/1/03100170021185390309.pdf",
                "https://oss.mallcoo.cn/public/6fx1udce-771d-4fdc-815a-a5d74ef61b41.pdf",
                "https://oss.mallcoo.cn/public/61xcueb2-8b45-453e-9615-5ae70178a125.pdf",
                "https://inv.jss.com.cn/fp/_wBQz0YDPKsvCsiyzreqmcE_mOvABlCOWp-E9sEL-fY_Ln4GSI3kQUehMW2toHVidTiQf4DZE1X03LIhfFL7Kg.pdf",
                "http://xz.bwfapiao.com/91310000080066623K/031001900211/031001900211_42153912.pdf?Expires=1944526200&OSSAccessKeyId=LTAIB3SkRb2V8Vu1&Signature=quI74A3E0lDdU63vukNdAFYRsvQ%3D",
                "https://api.fp365.com.cn/getInvoice?fptqm=W6MY1R",
                "http://fp.baiwang.com/fp/d?d=E8262A83E77FCBE8D10A0F9A6910B13333A025A4C609000D19B95D882C7BECA0",
                "https://invoicefileservice.bjzsxx.com/2021/08/17/03100200041122873026.pdf",
                "https://oss.mallcoo.cn/public/61x9j573-1168-4b9b-886d-0f7623795419.pdf",
                "https://o-oss.oss-cn-shenzhen.aliyuncs.com//SUPER/FORMAL/IMAGE/RECEIPT/20210816/202108160836248510_INV2021081600099.jpg",
                "https://www-pre.baiwang.com/fp/d?d=3C3E3AE41A3E36F294E41368E1FAA4167527F94A4D32151B1C2B07FA142BEF14"
            };
            List<string> fileExte = new List<string>() { ".pdf", ".jpg" };
            foreach (var item in path)
            {
                string exte = string.Empty;
                string fileName = string.Empty;
                try
                {
                    exte = Path.GetExtension(item);
                    fileName = Path.GetFileNameWithoutExtension(item);
                }
                catch (Exception)
                {
                    exte = ".pdf";
                    fileName = Guid.NewGuid().ToString();
                }

                if (exte.IsNullOrWhiteSpace())
                {
                    exte = ".pdf";
                    fileName = Guid.NewGuid().ToString();
                }
                else
                {
                    int isExt = 0;
                    foreach (var ext in fileExte)
                    {
                        if (!exte.EndsWith(ext))
                        {
                            isExt++;
                        }
                    }
                    if (isExt == fileExte.Count)
                    {
                        exte = ".pdf";
                    }
                }
                if (fileName.IsNullOrWhiteSpace())
                {
                    fileName = Guid.NewGuid().ToString();
                }
                fileName += exte;
                Console.WriteLine("fileName:" + fileName);

            }
           
            string py = Mc.Web.Util.Common.ConvertChineseToPinyin("江苏百旺金赋信息科技有限公司", false, true);
            string opServiceUrl = ConfigurationManager.AppSettings["OpService"];
            var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl);
            Mc.OPService.Client.APIClient.Init(opService);
            // 项目服务
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MallService"]));
        }

        static readonly HttpClient client = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        static async Task UploadPdfFile()
        {
            string pdfPath = "https://www-pre.baiwang.com/fp/d?d=740B44F6A0D507D46429455713875BB198D0A330AA993D336E3FF3C45CAF4A75";
            var filename = Guid.NewGuid() + ".pdf";
            string path = AppDomain.CurrentDomain.BaseDirectory + "//invoice";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            path = path + "//" + filename;
            //client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/534.30 (KHTML, like Gecko) Chrome/12.0.742.100 Safari/534.30 ");
            var stream = await client.PostAsync(pdfPath, null);
            using (Stream st = await stream.Content.ReadAsStreamAsync())
            {
                using (FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate))
                {
                    byte[] buffer = new byte[st.Length];
                    int readLength = 0;
                    int length;
                    while ((length = await st.ReadAsync(buffer, 0, buffer.Length)) != 0)
                    {
                        readLength += length;
                        fileStream.Write(buffer, 0, length);
                    }
                }

            }
        }
    }

    public class Test
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
    }
}
