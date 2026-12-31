using Senparc.Weixin.Entities;
using Senparc.Weixin.HttpUtility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Util
{
    public class UploadMediaUtil
    {
        public static async Task<T> UploadMedia<T>(string url, string pdfPath, string contentType = "application/pdf", string fileType = "pdf")
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Timeout = 10000;//单位毫秒
            var postStream = new MemoryStream();
            // 文件上传 请求结构构建
            string boundary = "----WebKitFormBoundary" + DateTime.Now.Ticks.ToString("x");
            // 请求报文开始
            string fileFormdataTemplate = "--" + boundary + "\r\nContent-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\nContent-Type: {2} \r\n\r\n";
            try
            {
                // 获取待上传的pdf信息流
                HttpWebRequest requestPdf = (HttpWebRequest)WebRequest.Create(pdfPath);
                var fileStream = (await requestPdf.GetResponseAsync()).GetResponseStream();
                // 数据体
                string formdata = string.Empty;
                if (fileStream != null)
                {
                    string fileName = "";
                    try
                    {
                        fileName = GetFileName(pdfPath);
                    }
                    catch (Exception)
                    {
                        fileName = Guid.NewGuid() + ".pdf";
                    }
                    if (string.IsNullOrWhiteSpace(fileName))
                    {
                        fileName = Guid.NewGuid() + ".pdf";
                    }
                    //存在文件
                    formdata = string.Format(fileFormdataTemplate, fileType, fileName, contentType);
                }
                else
                {
                    throw new Exception("POST的数据包为空");
                }
                // 写入 stream
                var formdataBytes = Encoding.UTF8.GetBytes(formdata);
                postStream.Write(formdataBytes, 0, formdataBytes.Length);
                //写入文件（pdf文件流）
                if (fileStream != null)
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead = 0;
                    while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
                    {
                        postStream.Write(buffer, 0, bytesRead);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            // 请求报文结尾
            var footer = Encoding.UTF8.GetBytes("\r\n--" + boundary + "\r\n");
            postStream.Write(footer, 0, footer.Length);
            request.ContentType = string.Format("multipart/form-data; boundary={0}", boundary);
            request.ContentLength = postStream.Length;
            // 请求流
            if (postStream != null && postStream.Length > 0)
            {
                postStream.Position = 0;
                //直接写入流
                Stream requestStream = request.GetRequestStream();
                byte[] buffer = new byte[1024];
                int bytesRead = 0;
                while ((bytesRead = postStream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    requestStream.Write(buffer, 0, bytesRead);
                }
                postStream.Close();//关闭内存流
            }

            HttpWebResponse response = (HttpWebResponse)(await request.GetResponseAsync());

            using (Stream responseStream = response.GetResponseStream())
            {
                using (StreamReader myStreamReader = new StreamReader(responseStream, Encoding.GetEncoding("utf-8")))
                {
                    string retString = await myStreamReader.ReadToEndAsync();
                    return Post.GetResult<T>(retString);
                }
            }
        }

        public static string GetFileName(string pdfPath)
        {
            List<string> fileExte = new List<string>() { ".pdf", ".jpg", ".png" };
            string exte = string.Empty;
            string fileName = string.Empty;
            try
            {
                exte = Path.GetExtension(pdfPath);
                fileName = Path.GetFileNameWithoutExtension(pdfPath);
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
            return fileName;
        }
    }
}
