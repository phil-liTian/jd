using System.Collections.Specialized;
using System.Net;
using Mc.Mobile.WebSite.Util;

namespace Mc.ClientUser.WebAPP.Util
{
    public class UploadClient
    {
        private readonly static string BaseUrl = "http://upload.mallcoo.cn";
        private const string DefaultUserAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; SV1; .NET CLR 1.1.4322; .NET CLR 2.0.50727)";

        #region 创建单实例
        /// <summary>
        /// 锁
        /// </summary>
        private static readonly object syncRoot = new object();
        private static UploadClient client;

        /// <summary>
        /// 单例实例
        /// </summary>
        /// <returns></returns>
        public static UploadClient Instance()
        {
            if (client == null)
            {
                lock (syncRoot)
                {
                    if (client == null)
                    {
                        client = new UploadClient();
                    }
                }
            }
            return client;
        }
        #endregion
        public static string Upload(string[] files)
        {
            var urlPath = "/UpLoad/UpLoadFile";
            NameValueCollection parameters = new NameValueCollection();
            //[params setObject:@"mc" forKey:@"folder"];
            //[params setObject:@"1" forKey:@"UpLoadFileType"];
            parameters.Add("folder", BasicWebConfig.DynamicImgFolder);
            parameters.Add("UpLoadFileType", "1");
            var res = UploadFilesToRemoteUrl(urlPath, files, parameters);

            return res;
        }
        public static string UploadFilesToRemoteUrl(string url, string[] files, NameValueCollection nvc)
        {

            //long length = 0;
            string boundary = "----------------------------" +
            DateTime.Now.Ticks.ToString("x");
            url = BaseUrl + url;

            HttpWebRequest httpWebRequest2 = (HttpWebRequest)WebRequest.Create(url);
            httpWebRequest2.ContentType = "multipart/form-data; boundary=" +
            boundary;
            httpWebRequest2.Method = "POST";
            httpWebRequest2.KeepAlive = true;
            httpWebRequest2.Credentials =
            System.Net.CredentialCache.DefaultCredentials;

            Stream memStream = new System.IO.MemoryStream();

            byte[] boundarybytes = System.Text.Encoding.ASCII.GetBytes("\r\n--" +
            boundary + "\r\n");


            string formdataTemplate = "\r\n--" + boundary +
            "\r\nContent-Disposition: form-data; name=\"{0}\";\r\n\r\n{1}";

            foreach (string key in nvc.Keys)
            {
                string formitem = string.Format(formdataTemplate, key, nvc[key]);
                byte[] formitembytes = System.Text.Encoding.UTF8.GetBytes(formitem);
                memStream.Write(formitembytes, 0, formitembytes.Length);
            }

            memStream.Write(boundarybytes, 0, boundarybytes.Length);

            string headerTemplate = "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\n Content-Type: application/octet-stream\r\n\r\n";

            for (int i = 0; i < files.Length; i++)
            {

                string header = string.Format(headerTemplate, "uplTheFile", files[i]);

                byte[] headerbytes = System.Text.Encoding.UTF8.GetBytes(header);

                memStream.Write(headerbytes, 0, headerbytes.Length);

                FileStream fileStream = new FileStream(files[i], FileMode.Open,
                FileAccess.Read);
                byte[] buffer = new byte[1024];

                int bytesRead = 0;

                while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    memStream.Write(buffer, 0, bytesRead);
                }

                memStream.Write(boundarybytes, 0, boundarybytes.Length);

                fileStream.Close();
            }

            httpWebRequest2.ContentLength = memStream.Length;

            Stream requestStream = httpWebRequest2.GetRequestStream();

            memStream.Position = 0;
            byte[] tempBuffer = new byte[memStream.Length];
            memStream.Read(tempBuffer, 0, tempBuffer.Length);
            memStream.Close();
            requestStream.Write(tempBuffer, 0, tempBuffer.Length);
            requestStream.Close();

            WebResponse webResponse2 = httpWebRequest2.GetResponse();

            Stream stream2 = webResponse2.GetResponseStream();
            StreamReader reader2 = new StreamReader(stream2);

            var res = reader2.ReadToEnd();

            dynamic img = Newtonsoft.Json.JsonConvert.DeserializeObject(res);

            if (img.err == "")
            {
                res = res.Substring(0, res.Length - 2) + ",\"success\": true }";
            }
            else
            {
                res = res.Substring(0, res.Length - 2) + ",\"success\":false , \"message\":" + img.err + ",\"error:\"" + img.err + "}";
            }

            webResponse2.Close();
            httpWebRequest2 = null;
            webResponse2 = null;
            return res;
        }
    }
}