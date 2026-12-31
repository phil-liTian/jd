using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.InvoiceCenter.ClientApp.WebSite.Controllers
{
    public class CommonController : BaseController
    {
        /// <summary>
        /// 获取pdf文件流
        /// </summary>
        /// <param name="pdf"></param>
        /// <returns></returns>
        public async Task<FileStreamResult> PdfStream(string pdf)
        {
            try
            {
                pdf = HttpUtility.UrlDecode(pdf);
                // pdf
                string filename = DateTime.Now.ToString("yyyyMMddHHmmsss") + ".pdf";
                HttpWebRequest requestPdf = (HttpWebRequest)WebRequest.Create(pdf);
                requestPdf.Timeout = 3000;
                var response = await requestPdf.GetResponseAsync();
                if (response.ContentLength > 1048576 * 3)// 最大3M
                {
                    throw new Exception("pdf文件最大支持3M");
                }
                var stream = response.GetResponseStream();
                return File(stream, "application/pdf", filename);
            }
            catch (TimeoutException ex)
            {
                throw new Exception("文件下载超时");
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}