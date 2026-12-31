using Mc.Custom.MP.WebSite.Util.BI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util
{
    public class BIApiEncrypt
    {
        public static string BuildApiUrl(Dictionary<string, string> queryString, string secretKey, string apiUrl)
        {
            if (queryString == null)
            {
                queryString = new Dictionary<string, string>();
            }
            queryString.Add("timestamp", GetTimeStamp().ToString());

            if (secretKey == null)
            {
                secretKey = string.Empty;
            }

            string signPlain = GetSignPlain(queryString);
            string sign = SHAEncrypt(secretKey, signPlain);
            queryString.Add("sign", sign);

            string url = BIGUtils.GetUrl(apiUrl, queryString);
            return url;
        }

        public static long GetTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds);
        }

        public static string GetSignPlain(IEnumerable<KeyValuePair<string, string>> queryString)
        {
            string signPlain = string.Join("&", queryString.OrderBy(x => x.Key).Select(x => string.Concat(x.Key, "=", x.Value)));

            return signPlain.ToUpper();
        }

        public static string SHAEncrypt(string secretKey, string plain)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plain);

            using (var hmacsha256 = new HMACSHA256(keyBytes))
            {
                StringBuilder sb = new StringBuilder();
                byte[] hashValue = hmacsha256.ComputeHash(plainBytes);
                foreach (byte x in hashValue)
                {
                    sb.Append(String.Format("{0:x2}", x));
                }
                return sb.ToString();
            }
        }

        public static PostResult<ResponseType> PostData<ResponseType>(string interfaceName, object data, int timeout = 30) where ResponseType : class
        {
            var response = BIGUtils.PostData<DataResponseModel<ResponseType>>(interfaceName, data, timeout);
            if (response.IsSuccess)
            {
                return new PostResult<ResponseType>()
                {
                    IsSuccess = true,
                    Result = response.Result.d,
                    ResponseString = response.ResponseString
                };
            }

            return new PostResult<ResponseType>()
            {
                IsSuccess = false,
                Exception = response.Exception,
                ResponseString = response.ResponseString
            };
        }
    }

    public class DataResponseModel<ResponseType>
    {
        public int m { get; set; }
        public ResponseType d { get; set; }
        public string e { get; set; }
    }
}