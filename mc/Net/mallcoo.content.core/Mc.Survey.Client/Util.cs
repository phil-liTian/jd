using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Web;
using System.Threading.Tasks;
using System.Configuration;
using Mc.Util;

namespace Mc.Survey.Business
{
    public class Util
    {
        public static string WenJuanDomain
        {
            get
            {
                //long mallid = 45;
                //return mallid.GetDefaultConfig("Survey_URL", "");
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Survey_URL"];
            }
        }

        public static string WenJuanKey
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Survey_Key"];
            }
        }

        public static string WenJuanSite
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Survey_Site"];
            }
        }

        public static string WenJuanClientDomain
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Survey_WebHost"];
            }
        }


        public static string GetUrl(string api, IDictionary<string, string> p)
        {
            if (p != null)
                p.Add("site", WenJuanSite);
            var data = p.OrderBy(k => k.Key);
            var values = new StringBuilder();
            var url = new StringBuilder();


            foreach (var pair in data)
            {
                values.Append(
                    //pair.Key.Equals("user", StringComparison.OrdinalIgnoreCase) ?
                    //HttpUtility.UrlEncode(pair.Value) :
                    pair.Value
                );
                url.Append(pair.Key);
                url.Append("=");
                url.Append(
                    pair.Key.Equals("redirect_uri", StringComparison.OrdinalIgnoreCase) ? 
                    HttpUtility.UrlEncode(pair.Value) : 
                    pair.Value
                );
                url.Append("&");
            }
            return Util.WenJuanDomain + api + url.ToString() + "md5=" + EncryptHelper.MD5EncryptTo32(values.ToString() + WenJuanKey);
        }

        public static async Task<string> GetResultAsync(string url, string method = "GET", string postData = "")
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            WebClient client = new WebClient();
            byte[] result = null;
            if (method.ToUpper() == "POST")
                result = await client.UploadDataTaskAsync(url, method, Encoding.UTF8.GetBytes(postData));
            if (method.ToUpper() == "GET")
                result = await client.DownloadDataTaskAsync(url);

            return result == null ? null : Encoding.UTF8.GetString(result);
        }

        public static string GetResult(string url, string method = "GET", string postData = "")
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            WebClient client = new WebClient();
            byte[] result = null;
            if (method.ToUpper() == "POST")
                result = client.UploadData(url, method, Encoding.UTF8.GetBytes(postData));
            if (method.ToUpper() == "GET")
                result = client.DownloadData(url);

            return result == null ? null : Encoding.UTF8.GetString(result);
        }

        public readonly static Dictionary<int, string> SurveyStatus = new Dictionary<int, string>()
        {
            {0,"未发布"},
            {1,"收集中"},
            {2,"已结束"},
            {3,"暂停中"},
            {99,"敏感词审核中"},
            {100,"敏感词审核不通过"},
            {-1,"永久删除"},
            {-2,"已删除"},
        };
    }
}