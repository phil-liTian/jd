using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using Newtonsoft.Json;

namespace Mc.Mall.MP.WebSite.Util
{
    public static class HttpClientUtil
    {
        public static T Get<T>(string url)
        {
            try
            {
                HttpWebRequest request = null;
                HttpWebResponse response = null;
                string strResult = string.Empty;
                request = (System.Net.HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.ContinueTimeout = 500;
                response = (HttpWebResponse)request.GetResponse();
                StreamReader srReader = new StreamReader(response.GetResponseStream(), Encoding.ASCII);
                strResult = srReader.ReadToEnd();
                srReader.Close();
                response.Close();
                return JsonConvert.DeserializeObject<T>(strResult);
            }
            catch (Exception e)
            {

                throw e;
            }


        }

        public static T Post<T>(string url, string jsonData)
        {
            try
            {
                if (url.StartsWith("https"))
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;

                HttpContent httpContent = new StringContent(jsonData);
                httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                httpContent.Headers.ContentType.CharSet = "utf-8";
                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response = httpClient.PostAsync(url, httpContent).Result;
                if (response.IsSuccessStatusCode)
                {
                    string result = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<T>(result);
                }

                return default(T);
            }
            catch (Exception e)
            {

                throw e;
            }

        }
    }
}