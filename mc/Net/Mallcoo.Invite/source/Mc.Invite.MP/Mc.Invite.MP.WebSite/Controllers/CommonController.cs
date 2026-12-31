using Mc.Invite.Entity;
using Mc.Invite.Enum;
using Mc.Invite.MP.Business;
using Mc.Invite.MP.WebSite.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Invite.MP.WebSite.Controllers
{
    [RoutePrefix("Common")]
    public class CommonController : BaseController
    {
        [HttpPost]
        public async Task<string> MessageCenter(string path, string param)
        {
            var url = WebConfig.SiteDomain_MessageCenter_MP + path;
            //return param;
            var respose = await CorsMPData(url, param);
            return respose;
        }

        private async Task<string> CorsMPData(string url, string param, string method = "POST", string contentType = "application/x-www-form-urlencoded")
        {
            string result;
            WebRequest webRequest = HttpWebRequest.Create(url);
            webRequest.Method = method;
            webRequest.Timeout = 30000;
            webRequest.ContentType = contentType;
            webRequest.Headers.Add("cookie", Request.Headers.Get("cookie"));
            using (var requestStream = await webRequest.GetRequestStreamAsync())
            {
                byte[] requestBytes = Encoding.UTF8.GetBytes(param);
                await requestStream.WriteAsync(requestBytes, 0, requestBytes.Length);
            }
            using (var responseStream = (await webRequest.GetResponseAsync()).GetResponseStream())
            {
                using (var reader = new StreamReader(responseStream))
                {
                    result = await reader.ReadToEndAsync();
                }
            }
            return result;
        }
    }

}