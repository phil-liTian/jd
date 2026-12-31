using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.Business;
using System.Threading.Tasks;
using Mc.Util;
using System.Net.Http.Headers;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using System.Diagnostics;
using System.Web.Routing;
using System.Web;
using System.Web.UI.WebControls;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.Entity;
using ShoppingMall.ClientApp.Business.JD;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    public class TestController : ApiController
    {
        [HttpPost]
        public ResponseModel<string> Add([FromBody] IDictionary<string, string> data)
        {
            return new ResponseModel<string>() { Data = "Add:" + data["a"] };
        }

        [CheckUserToken]
        public string GetCMSUserName()
        {
            return "陈卓杰ClientApp";
        }

        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public HttpResponseMessage Invoke()
        {
            HttpResponseMessage responseMessage = new HttpResponseMessage { Content = new StringContent("OK", Encoding.GetEncoding("UTF-8"), "text/plain") };

            return responseMessage;
        }

        [HttpGet]
        public HttpResponseMessage TestStream()
        {
            var res = Request.CreateResponse();
            var note = HttpUtility.HtmlEncode("给朋友的祝福,");
            var apiUrl = $"http://127.0.0.1:8080/test/jystream";
            var requestBody = new
            {
                literrary = 0,
                style = 0,
                content = "给朋友的祝福"
            };
            res.Content = new PushStreamContent(async (stream, httpContent, transportContext) =>
            {
                using (var writer = new StreamWriter(stream))
                {
                    using (var httpClient = new HttpClient())
                    {
                        //安全协议
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                        //证书问题
                        ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
                        var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
                        request.Content = new StringContent(
                       Newtonsoft.Json.JsonConvert.SerializeObject(requestBody),
                       System.Text.Encoding.UTF8,
                       "application/json");
                        httpClient.Timeout = TimeSpan.FromSeconds(90);
                        try
                        {
                            var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
                            using (var stream1 = await response.Content.ReadAsStreamAsync())
                            {
                                using (var reader = new StreamReader(stream1))
                                {
                                    while (!reader.EndOfStream)
                                    {
                                        var line = await reader.ReadLineAsync();
                                        writer.WriteLine(line);
                                        writer.Flush();
                                    }
                                }

                            }
                        }
                        catch (Exception ex)
                        {

                            throw ex;
                        }

                    }
                }

            }, "text/event-stream");

            return res;

        }

        [HttpGet]
        public async Task PayTest()
        {
            var userAgent = HttpContext.Current.Request.Headers["User-Agent"];
            await JDWorldwideService.GetInstance.PayTest();
        }
    }
}
