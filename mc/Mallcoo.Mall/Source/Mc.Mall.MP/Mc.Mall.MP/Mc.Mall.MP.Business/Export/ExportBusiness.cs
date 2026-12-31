using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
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
        public void GetFileContent(HttpResponseBase responseBase, string downloadUrl ) {
            if (downloadUrl.StartsWith("//"))
            {
                downloadUrl = "https:" + downloadUrl;
            }

            Uri uri = new Uri(downloadUrl);
            if (uri.Host.Contains("mallcoo"))
            {
                //OSS客户端
                MultiMedia.OSS.Client.FW.PubUtil.Download(responseBase, downloadUrl);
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
                byte[] buffer = new byte[1024 * 100];
                int bytesRead;
                responseBase.ContentType = "application/octet-stream";
                responseBase.AppendHeader("Content-Disposition", "attachment;filename=" + fileName);
                responseBase.AddHeader("Content-Length", response.ContentLength.ToString());
                responseBase.Buffer = true;
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    responseBase.BinaryWrite(buffer.Take(bytesRead).ToArray());
                    responseBase.Flush();
                }


                responseBase.Close();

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
