using Mc.Custom.Service.HostWins.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Util
{
    public class HttpUtil
    {
        public static string ApiKey => "STANDARD";
        public static string GetShopExt(List<string> paras)
        {
            var timenow = DateTime.Now;
            Dictionary<string, string> dicdata = new Dictionary<string, string>()
            {
                { "timestamp",timenow.ToString("yyyyMMddHHmmss")},
                { "startDatetime",paras[0]},
                { "endDatetime",paras[1]},
            };
            string sign = "";
            foreach (var item in dicdata)
            {
                sign += item.Value;
            }
            dicdata.Add("apiKey", ApiKey);
            dicdata.Add("signature", ToMd532(sign));
            var webclient = new WebClient();
            webclient.Headers[HttpRequestHeader.ContentType] = "application/json";
            webclient.Encoding = System.Text.Encoding.GetEncoding("UTF-8");
            return webclient.UploadString("http://101.227.214.244:8084/SalesTrans/rest/MdMasterDownload/getItemMaster", Newtonsoft.Json.JsonConvert.SerializeObject(dicdata));
        }

        private static string ToMd532(string s, string encoder = "UTF-8", bool Upper = true)
        {
            if (s == null)
            {
                return string.Empty;
            }
            var encoding = Encoding.GetEncoding(encoder);
            MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(encoding.GetBytes(s));
            string mdsStr = string.Join("", bytes.Select(b => b.ToString("X2")));
            if (Upper == false)
            {
                return mdsStr.ToLower();
            }
            return mdsStr;
        }
    }


}
