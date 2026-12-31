using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty.Util
{
    /// <summary>
    /// Http采集帮助类
    /// </summary>
    public class WebRequestHelper
    {
        public CookieContainer myCookieContainer { get; set; }
        private HttpWebRequest request;
        private HttpWebResponse response;
        private Stream stream;
        private StreamReader streamReader;
        public Encoding encoding { get; set; }
        public string UserAgent { get; set; }
        public string ContentType { get; set; }
        public List<string> Headers { get; set; }
        public int Timeout { get; set; }

        /// <summary>
        /// 默认构造 UTF-8
        /// Mozilla/5.0 (Windows; U; Windows NT 6.0; en-US) AppleWebKit/534.16 (KHTML, like Gecko) Chrome/10.0.648.204 Safari/534.16
        /// </summary>
        public WebRequestHelper()
        {
            this.encoding = Encoding.UTF8;
            this.UserAgent = "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/534.30 (KHTML, like Gecko) Chrome/12.0.742.100 Safari/534.30";
            myCookieContainer = new CookieContainer();
            this.ContentType = "application/x-www-form-urlencoded";
            this.Headers = new List<string>();
        }

        public WebRequestHelper(Encoding enc)
            : this()
        {
            if (enc != null)
            {
                this.encoding = enc;
            }
        }

        public WebRequestHelper(Encoding enc, string UserAgent)
            : this()
        {
            if (enc != null)
            {
                this.encoding = enc;
            }
            if (UserAgent != null)
            {
                this.UserAgent = UserAgent;
            }

        }

        public WebRequestReturn PostRequest(string LoginUrl, string postdata = "")
        {
            var ret = new WebRequestReturn();
            try
            {
                request = (HttpWebRequest)WebRequest.Create(LoginUrl);
                request.ServicePoint.ConnectionLimit = 1024;
                if (this.Timeout > 0)
                {
                    request.Timeout = this.Timeout * 1000;
                }
                byte[] data = encoding.GetBytes(postdata);
                foreach (var header in this.Headers)
                {
                    request.Headers.Add(header);
                }
                request.Method = "POST";
                request.ContentType = this.ContentType;
                request.ContentLength = data.Length;
                request.KeepAlive = false;
                request.UserAgent = UserAgent;
                foreach (var cookie in cookies)
                {
                    myCookieContainer.Add(new Uri(LoginUrl), new System.Net.Cookie(cookie.Key, cookie.Value));
                }
                request.CookieContainer = myCookieContainer;
                stream = request.GetRequestStream();
                stream.Write(data, 0, data.Length);
                stream.Close();
                response = (HttpWebResponse)request.GetResponse();
                ret.StatusCode = (int)response.StatusCode;
                streamReader = new StreamReader(response.GetResponseStream(), encoding);
                ret.Return = streamReader.ReadToEnd();
            }
            catch (WebException ex)
            {
                HttpWebResponse response = (HttpWebResponse)ex.Response;
                ret.StatusCode = (int)response.StatusCode;
                try
                {
                    using (Stream data = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(data))
                        {
                            ret.Return = reader.ReadToEnd();
                        }
                    }
                }
                catch { };
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                }
                if (response != null)
                {
                    response.Close();
                }
                if (streamReader != null)
                {
                    streamReader.Close();
                }
                if (request != null)
                {
                    request.Abort();
                }
            }
            return ret;
        }

        public Dictionary<string, string> cookies = new Dictionary<string, string>();

    }

    public class WebRequestReturn
    {
        public int StatusCode { get; set; }

        public string Return { get; set; }
    }


    /// <summary>
    /// Http返回值
    /// </summary>
    public class HttpReturn
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 访问的接口
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 请求的URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 请求的消息
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回的消息
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 请求的参数
        /// </summary>
        public List<string> RequestObjs { get; set; }

        /// <summary>
        /// 访问方式
        /// </summary>
        public string HttpMethod { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public string Exception { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string ExceptionMessage { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public string HttpMessageType { get; set; }

        /// <summary>
        /// 待加解密信息
        /// </summary>
        public string ResponseEncrypt { get; set; }

        /// <summary>
        /// 待加解密信息
        /// </summary>
        public string RequestEncrypt { get; set; }

        /// <summary>
        /// 返回状态
        /// </summary>
        public int StatusCode { get; set; }

        public override string ToString()
        {
            StringBuilder __sb = new StringBuilder("HttpReturn(");
            __sb.Append(", MallID: ");
            __sb.Append(MallID);
            __sb.Append(", Method: ");
            __sb.Append(Method);
            __sb.Append(", Url: ");
            __sb.Append(Url);
            __sb.Append(", Request: ");
            __sb.Append(Request);
            __sb.Append(", Response: ");
            __sb.Append(Response);
            __sb.Append(", RequestObjs: ");
            __sb.Append(RequestObjs);
            __sb.Append(", HttpMethod: ");
            __sb.Append(HttpMethod);
            __sb.Append(", IsSuccess: ");
            __sb.Append(IsSuccess);
            __sb.Append(", Exception: ");
            __sb.Append(Exception);
            __sb.Append(", ExceptionMessage: ");
            __sb.Append(ExceptionMessage);
            __sb.Append(", HttpMessageType: ");
            __sb.Append(HttpMessageType);
            __sb.Append(", ResponseEncrypt: ");
            __sb.Append(ResponseEncrypt);
            __sb.Append(", RequestEncrypt: ");
            __sb.Append(RequestEncrypt);
            __sb.Append(", StatusCode: ");
            __sb.Append(StatusCode);
            __sb.Append(")");
            return __sb.ToString();
        }
    }

    public class BaseResponse
    {
        /// <summary>
        /// 接口访问结果(1/0)
        /// 1成功 0失败
        /// </summary>
        public int m { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string _e { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        public string d { get; set; }
    }
}
