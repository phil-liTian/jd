using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Util
{
    public static class FileStreamUitl
    {

        public static Result PostFileStream(string url, IFormFile files, string fileName = "上传文件"
            , IRequestCookieCollection cookies = null, Dictionary<string, string> postDict = null)
        {
            var result = new Result();
            byte[] fileContentByte = new byte[1024]; // 文件内容二进制
            #region 将文件转成流
            using (Stream fs = files.OpenReadStream())
            {

                fileContentByte = new byte[fs.Length]; // 二进制文件
                fs.Read(fileContentByte, 0, Convert.ToInt32(fs.Length));
                fs.Close();
                #endregion

                string boundary = "mallcoo";
                string Enter = "\r\n";
                string encrypt = Guid.NewGuid().ToString("N");
                string fileContentStr = "--" + boundary + Enter
                        + "Content-Type:application/octet-stream" + Enter
                        + "Content-Disposition: form-data; name=\"fileContent\"; filename=\"" + fileName + "\"" + Enter + Enter;
                string encryptStr = Enter + "--" + boundary + Enter
                        + "Content-Disposition: form-data; name=\"encrypt\"" + Enter + Enter
                        + encrypt + Enter + "--" + boundary;
                if (url.Contains("?"))
                {
                    url += "&_token=" + Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();
                }
                else
                {
                    url += "?_token=" + Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();
                }

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "multipart/form-data;boundary=" + boundary;


                //if (cookies != null)
                //{
                //    CookieContainer cookieContainer = new CookieContainer();
                //    string cookieStr = "";
                //    foreach (var cookie in cookies)
                //    {
                //        cookieStr += cookie.Key + "=" + cookie.Value;
                //    }

                //    request.Headers.Add("cookie", cookieStr);
                //}

                Stream myRequestStream = request.GetRequestStream();//定义请求流

                #region 将各个二进制 安顺序写入请求流 fileContentStr ->  fileContent -> encryptStr
                if (postDict == null || postDict.Count == 0)
                {
                    encryptStr += "--";
                }
                var fileContentStrByte = Encoding.UTF8.GetBytes(fileContentStr);//fileContent一些名称等信息的二进制（不包含文件本身）
                var encryptStrByte = Encoding.UTF8.GetBytes(encryptStr);//encrypt所有字符串二进制
                myRequestStream.Write(fileContentStrByte, 0, fileContentStrByte.Length);
                myRequestStream.Write(fileContentByte, 0, fileContentByte.Length);

                myRequestStream.Write(encryptStrByte, 0, encryptStrByte.Length);
                if (postDict != null && postDict.Count > 0)
                {
                    foreach (KeyValuePair<string, string> keyValuePair in postDict)
                    {
                        string parameterHeaderTemplate = Enter + "--" + boundary + Enter
                        + $"Content-Disposition: form-data; name=\"{keyValuePair.Key}\"" + Enter + Enter
                        + keyValuePair.Value + Enter + "--" + boundary;

                        //string.Format("Content-Disposition: form-data; name=\"{0}\"\r\n\r\n{1}\r\n{2}"
                        //    , keyValuePair.Key, keyValuePair.Value, "--" + boundary + Enter);
                        byte[] parameterHeaderBytes = Encoding.UTF8.GetBytes(parameterHeaderTemplate);
                        myRequestStream.Write(parameterHeaderBytes, 0, parameterHeaderBytes.Length);
                    }

                }
                #endregion



                HttpWebResponse response = (HttpWebResponse)request.GetResponse();//发送

                Stream myResponseStream = response.GetResponseStream();//获取返回值
                StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));

                string retString = myStreamReader.ReadToEnd();

                myStreamReader.Close();
                myResponseStream.Close();
                result = JsonConvert.DeserializeObject<Result>(retString);
                return result;
            }

        }

        public static async Task<Result> PostFileStreamAsync(string url, IFormFile file, string fileName = "uploadedFile", IRequestCookieCollection cookies = null, Dictionary<string, string> postDict = null)
        {
            var _httpClient = new HttpClient();
            var result = new Result();
            string boundary = "----CustomBoundary" + DateTime.Now.Ticks.ToString("x");

            using (var content = new MultipartFormDataContent(boundary))
            {
                // Add file content
                using (var fileStream = file.OpenReadStream())
                using (var fileContent = new StreamContent(fileStream))
                {
                    fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "file",
                        FileName = fileName
                    };
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                    content.Add(fileContent, "file", fileName);

                    // Add additional form data
                    if (postDict != null)
                    {
                        foreach (var item in postDict)
                        {
                            content.Add(new StringContent(item.Value), item.Key);
                        }
                    }

                    url += url.Contains("?") ? "&" : "?";
                    url += "_token=" + Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();

                    // Send the request
                    var response = await _httpClient.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    // Read and deserialize the response
                    var responseContent = await response.Content.ReadAsStringAsync();
                    result = JsonConvert.DeserializeObject<Result>(responseContent);
                }
            }

            return result;
        }


    }
}