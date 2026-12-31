using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Util
{
    public static class AliyunAPIGatewayHelper
    {
        #region 常量

        public class HttpHeader
        {
            //请求Header Accept
            public const string HTTP_HEADER_ACCEPT = "Accept";
            //请求Body内容MD5 Header
            public const string HTTP_HEADER_CONTENT_MD5 = "Content-MD5";
            //请求Header Content-Type
            public const string HTTP_HEADER_CONTENT_TYPE = "Content-Type";
            //请求Header UserAgent
            public const string HTTP_HEADER_USER_AGENT = "User-Agent";
            //请求Header Date
            public const string HTTP_HEADER_DATE = "Date";
        }

        public class SystemHeader
        {
            //签名Header
            public const string X_CA_SIGNATURE = "X-Ca-Signature";
            //所有参与签名的Header
            public const string X_CA_SIGNATURE_HEADERS = "X-Ca-Signature-Headers";
            //请求时间戳
            public const string X_CA_TIMESTAMP = "X-Ca-Timestamp";
            //请求放重放Nonce,15分钟内保持唯一,建议使用UUID
            public const string X_CA_NONCE = "X-Ca-Nonce";
            //APP KEY
            public const string X_CA_KEY = "X-Ca-Key";
            //请求API所属Stage
            public const string X_CA_STAGE = "X-Ca-Stage";
        }

        public class ContentType
        {
            //表单类型Content-Type
            public const string CONTENT_TYPE_FORM = "application/x-www-form-urlencoded; charset=utf-8";
            // 流类型Content-Type
            public const string CONTENT_TYPE_STREAM = "application/octet-stream; charset=utf-8";
            //JSON类型Content-Type
            public const string CONTENT_TYPE_JSON = "application/json; charset=utf-8";
            //XML类型Content-Type
            public const string CONTENT_TYPE_XML = "application/xml; charset=utf-8";
            //文本类型Content-Type
            public const string CONTENT_TYPE_TEXT = "application/text; charset=utf-8";

        }

        public class Constants
        {
            //签名算法HmacSha256
            public const string HMAC_SHA256 = "HmacSHA256";
            //编码UTF-8
            public const string ENCODING = "UTF-8";
            //UserAgent
            public const string USER_AGENT = "demo/aliyun/net";
            //换行符
            public const string LF = "\n";
            //分隔符1
            public const string SPE1 = ",";
            //分隔符2
            public const string SPE2 = ":";

            //默认请求超时时间,单位毫秒
            public const int DEFAULT_TIMEOUT = 1000;

            //参与签名的系统Header前缀,只有指定前缀的Header才会参与到签名中
            public const string CA_HEADER_TO_SIGN_PREFIX_SYSTEM = "X-Ca-";
        }

        #endregion

        public static List<string> BuildTrdAnyParams(string path, string method, string stage, string appKey, string appSecret, Dictionary<string, string> headers, Dictionary<string, string> querys = null, Dictionary<string, string> bodys = null, List<string> signHeaderPrefixList = null, string contentType = null)
        {
            List<string> res;
            //var headers = new Dictionary<string, string>();
            string timestamp = DateTime.Now.ToUnixTimestampMillisecond().ToString();

            //res.Add(stage);
            //res.Add(timestamp);
            //res.Add(Guid.NewGuid().ToString());
            //res.Add(appKey);
            if (signHeaderPrefixList == null)
            {
                signHeaderPrefixList = new List<string>();
            }
            signHeaderPrefixList.Add(SystemHeader.X_CA_KEY);
            signHeaderPrefixList.Add(SystemHeader.X_CA_STAGE);
            signHeaderPrefixList.Add(SystemHeader.X_CA_NONCE);
            signHeaderPrefixList.Add(SystemHeader.X_CA_TIMESTAMP);
            if (method != "GET")
            {
                headers.Add(HttpHeader.HTTP_HEADER_CONTENT_TYPE, contentType ?? ContentType.CONTENT_TYPE_JSON);
            }
            //headers.Add(HttpHeader.HTTP_HEADER_ACCEPT, ContentType.CONTENT_TYPE_TEXT);
            headers.Add(SystemHeader.X_CA_KEY, appKey);
            headers.Add(SystemHeader.X_CA_STAGE, stage);
            //防重放，协议层不能进行重试，否则会报NONCE被使用；如果需要协议层重试，请注释此行
            headers.Add(SystemHeader.X_CA_NONCE, Guid.NewGuid().ToString());
            headers.Add(SystemHeader.X_CA_TIMESTAMP, timestamp);
            //signHeaderPrefixList.Add();
            string aliyunSign = SignUtil.Sign(path, method, appSecret, headers, querys, bodys, signHeaderPrefixList);
            headers.Add(SystemHeader.X_CA_SIGNATURE, aliyunSign);
            //res.Add(aliyunSign);
            headers.Remove(HttpHeader.HTTP_HEADER_CONTENT_TYPE);
            res = headers.Values.ToList();

            ////query拼接
            //if (querys != null)
            //{
            //    var query = string.Join("&", querys.Select(o => $"{o.Key}={o.Value}"));
            //    res.Add(query);
            //}
            return res;
        }



        public class SignUtil
        {
            public static string Sign(String path, String method, String secret, Dictionary<string, String> headers, Dictionary<string, String> querys, Dictionary<string, String> bodys, List<string> signHeaderPrefixList)
            {
                using (var algorithm = KeyedHashAlgorithm.Create("HMACSHA256"))
                {
                    algorithm.Key = Encoding.UTF8.GetBytes(secret.ToCharArray());
                    String signStr = BuildStringToSign(path, method, headers, querys, bodys, signHeaderPrefixList);
                    return Convert.ToBase64String(algorithm.ComputeHash(Encoding.UTF8.GetBytes(signStr.ToCharArray())));
                }
            }

            private static String BuildStringToSign(String path, String method, Dictionary<string, String> headers, Dictionary<string, String> querys, Dictionary<string, String> bodys, List<string> signHeaderPrefixList)
            {
                StringBuilder sb = new StringBuilder();

                sb.Append(method.ToUpper()).Append(Constants.LF);
                if (headers.ContainsKey(HttpHeader.HTTP_HEADER_ACCEPT) && headers[HttpHeader.HTTP_HEADER_ACCEPT] != null)
                {
                    sb.Append(headers[HttpHeader.HTTP_HEADER_ACCEPT]);
                }
                sb.Append(Constants.LF);
                if (headers.ContainsKey(HttpHeader.HTTP_HEADER_CONTENT_MD5) && headers[HttpHeader.HTTP_HEADER_CONTENT_MD5] != null)
                {
                    sb.Append(headers[HttpHeader.HTTP_HEADER_CONTENT_MD5]);
                }
                sb.Append(Constants.LF);
                if (headers.ContainsKey(HttpHeader.HTTP_HEADER_CONTENT_TYPE) && headers[HttpHeader.HTTP_HEADER_CONTENT_TYPE] != null)
                {
                    sb.Append(headers[HttpHeader.HTTP_HEADER_CONTENT_TYPE]);
                }
                sb.Append(Constants.LF);
                if (headers.ContainsKey(HttpHeader.HTTP_HEADER_DATE) && headers[HttpHeader.HTTP_HEADER_DATE] != null)
                {
                    sb.Append(headers[HttpHeader.HTTP_HEADER_DATE]);
                }
                sb.Append(Constants.LF);
                sb.Append(BuildHeaders(headers, signHeaderPrefixList));
                sb.Append(BuildResource(path, querys, bodys));

                return sb.ToString();
            }

            /**
             * 构建待签名Path+Query+FormParams
             *
             * @param url          Path+Query
             * @param formParamMap POST表单参数
             * @return 待签名Path+Query+FormParams
             */
            private static String BuildResource(String path, Dictionary<string, String> querys, Dictionary<string, String> bodys)
            {
                StringBuilder sb = new StringBuilder();
                if (null != path)
                {
                    sb.Append(path);
                }
                StringBuilder sbParam = new StringBuilder();
                IDictionary<string, String> sortParams = new SortedDictionary<string, String>(StringComparer.Ordinal);

                //query参与签名
                if (querys != null && querys.Count > 0)
                {
                    foreach (var param in querys)
                    {
                        if (0 < param.Key.Length)
                        {
                            sortParams.Add(param.Key, param.Value);
                        }
                    }
                }

                //body参与签名
                if (bodys != null && bodys.Count > 0)
                {
                    foreach (var param in bodys)
                    {
                        if (0 < param.Key.Length)
                        {
                            sortParams.Add(param.Key, param.Value);
                        }
                    }
                }
                //参数Key           
                foreach (var param in sortParams)
                {
                    if (0 < param.Key.Length)
                    {
                        if (0 < sbParam.Length)
                        {
                            sbParam.Append("&");
                        }
                        sbParam.Append(param.Key);
                        if (!String.IsNullOrEmpty(param.Value))
                        {
                            sbParam.Append("=").Append(param.Value);
                        }
                    }
                }
                if (0 < sbParam.Length)
                {
                    sb.Append("?").Append(sbParam);
                }

                return sb.ToString();
            }


            /**
            * 构建待签名Http头
            *
            * @param headers              请求中所有的Http头
            * @param signHeaderPrefixList 自定义参与签名Header前缀
            * @return 待签名Http头
            */
            private static String BuildHeaders(Dictionary<string, String> headers, List<string> signHeaderPrefixList)
            {
                StringBuilder sb = new StringBuilder();

                if (null != signHeaderPrefixList)
                {
                    //剔除X-Ca-Signature/X-Ca-Signature-Headers/Accept/Content-MD5/Content-Type/Date
                    signHeaderPrefixList.Remove("X-Ca-Signature");
                    signHeaderPrefixList.Remove("X-Ca-Signature-Headers");
                    signHeaderPrefixList.Remove("Accept");
                    signHeaderPrefixList.Remove("Content-MD5");
                    signHeaderPrefixList.Remove("Content-Type");
                    signHeaderPrefixList.Remove("Date");
                    signHeaderPrefixList.Sort(StringComparer.Ordinal);
                }

                //Dictionary<String, String> headersToSign = new Dictionary<String, String>();            
                if (null != headers)
                {
                    IDictionary<string, String> sortedParams = new SortedDictionary<string, String>(headers, StringComparer.Ordinal);
                    StringBuilder signHeadersStringBuilder = new StringBuilder();

                    foreach (var param in sortedParams)
                    {
                        if (IsHeaderToSign(param.Key, signHeaderPrefixList))
                        {
                            sb.Append(param.Key).Append(Constants.SPE2);
                            if (null != param.Value)
                            {
                                sb.Append(param.Value);
                            }
                            sb.Append(Constants.LF);
                            if (0 < signHeadersStringBuilder.Length)
                            {
                                signHeadersStringBuilder.Append(Constants.SPE1);
                            }
                            signHeadersStringBuilder.Append(param.Key);
                        }
                    }

                    headers.Add(SystemHeader.X_CA_SIGNATURE_HEADERS, signHeadersStringBuilder.ToString());
                }

                return sb.ToString();
            }


            /**
            * Http头是否参与签名
            * return
            */
            private static bool IsHeaderToSign(String headerName, List<string> signHeaderPrefixList)
            {
                if (String.IsNullOrEmpty(headerName))
                {
                    return false;
                }

                if (headerName.StartsWith(Constants.CA_HEADER_TO_SIGN_PREFIX_SYSTEM))
                {
                    return true;
                }

                if (signHeaderPrefixList != null)
                {
                    foreach (var signHeaderPrefix in signHeaderPrefixList)
                    {
                        if (headerName.StartsWith(signHeaderPrefix))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }
    }
}
