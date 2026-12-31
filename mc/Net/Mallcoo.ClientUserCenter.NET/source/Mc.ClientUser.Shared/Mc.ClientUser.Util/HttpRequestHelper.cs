using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Mc.ClientUser.Util
{
    public static class HttpRequestHelper
    {
        public static string GetResponse(string urlPath, IDictionary<string, string> parameters, int? timeout = null, string userAgent = "", Encoding requestEncoding = null, CookieCollection cookies = null, Action<string> action = null)
        {
            if (string.IsNullOrEmpty(urlPath))
                throw new ArgumentNullException("urlPath");
            if (requestEncoding == null)
                requestEncoding = Encoding.UTF8;

            var res = string.Empty;
            var request = WebRequest.Create(urlPath) as HttpWebRequest;

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.UserAgent = userAgent;

            if (timeout.HasValue)
                request.Timeout = timeout.Value;

            if (cookies != null)
            {
                request.CookieContainer = new CookieContainer();
                request.CookieContainer.Add(cookies);
            }

            var buffer = new StringBuilder();
            int i = 0;
            foreach (string key in parameters.Keys)
            {
                if (i > 0)
                {
                    buffer.AppendFormat("&{0}={1}", key, parameters[key]);
                }
                else
                {
                    buffer.AppendFormat("{0}={1}", key, parameters[key]);
                }
                i++;
            }
            var bufferStr = buffer.ToString();

            if (action != null)
            {
                action(urlPath + "?" + bufferStr);
            }
            byte[] data = requestEncoding.GetBytes(bufferStr);
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
                stream.Close();
            }
            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    {
                        res = sr.ReadToEnd();
                        sr.Close();
                    }
                    response.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return res;
        }

    }
}
