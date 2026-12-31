using Mc.Mall.MP.Repository;
using Mc.MessageCenter.Protocol.Std;
using Mc.MultiMedia.OSS.Client.Core;
using Mc.MultiMedia.OSS.Client.Core.Enum;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Mall.MP.Business.Export
{
    public class ExportBusiness
    {
        /* private readonly HttpClient client;
         public ExportBusiness() {
             client = new HttpClient();
         }*/
        private static BasicDataRepo basicDataRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BasicDataRepo>();
            }
        }

        static ExportBusiness()
        {
            PubUtil.AddHttpContextAccessor(RepositoryContainer.Resolve<IHttpContextAccessor>()) ;
        }
        public void GetFileContent(HttpResponse responseBase, string downloadUrl ) {
            if (downloadUrl.StartsWith("//"))
            {
                downloadUrl = "https:" + downloadUrl;
            }

            Uri uri = new Uri(downloadUrl);
            if (uri.Host.Contains("mallcoo"))
            {
                 MultiMedia.OSS.Client.Core.PubUtil.DownLoad(downloadUrl);
            }
            else
            {
               
                #region 获取文件名文件类型
                string fileName = uri.Segments[uri.Segments.Length - 1];
                string type = fileName.Substring(fileName.LastIndexOf("."), fileName.Length - fileName.LastIndexOf("."));
                string contentType = $"application/{type}";
                string alias = HttpUtility.ParseQueryString(uri.Query).Get("alias");
                if (!string.IsNullOrEmpty(alias))
                {
                    fileName = HttpUtility.UrlDecode(alias);
                }
                #endregion
                HttpWebRequest request = WebRequest.Create(downloadUrl) as HttpWebRequest;

                request.AllowAutoRedirect = true;
                request.Method = "GET";
                //发送请求并获取相应回应数据
                HttpWebResponse response = request.GetResponseAsync().ConfigureAwait(false).GetAwaiter().GetResult() as HttpWebResponse;
                Stream stream = response.GetResponseStream();
                responseBase.ContentType = "application/octet-stream";
                responseBase.Headers.Add("Content-Disposition", "attachment;filename=" + fileName);
                responseBase.Headers.Add("Content-Length", response.ContentLength.ToString());
                stream.CopyTo(responseBase.Body);

            }
        }
        public async Task<Dictionary<int, string>> GetExportExcelTypeDict() {
            Dictionary<int, string> dic = new Dictionary<int, string>();
            var list = await basicDataRepo.GetBasicDataList("19");
            if (list != null && list.Count > 0) {
                list = list.OrderBy(it=>it.SortNum).ToList();
                list.ForEach(it=> {
                    dic.Add(Convert.ToInt32(it.Code),it.Name);
                });
            }
            return dic;
        }
    }
}
