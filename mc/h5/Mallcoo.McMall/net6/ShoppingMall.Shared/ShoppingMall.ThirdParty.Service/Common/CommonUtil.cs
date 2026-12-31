using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Mysqlx.Session;

namespace ShoppingMall.ThirdParty.Service.Common
{
    public class CommonUtil
    {
        #region json object Convent

        public static string ToJson(object request)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            return JsonConvert.SerializeObject(request, settings);
        }

        public static T JsonToObject<T>(string jsonText)
        {
            //JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            //return jsSerializer.Deserialize<T>(jsonText);
            return JsonConvert.DeserializeObject<T>(jsonText);
        }

        public static Dictionary<string, object> JsonToDictionary(string jsonText)
        {
            Dictionary<string, object> dict = JsonToObject<Dictionary<string, object>>(jsonText);
            return ParseJsonContent(dict);
        }

        private static Dictionary<string, object> ParseJsonContent(object obj)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            if (obj is Dictionary<string, object>)
            {
                foreach (KeyValuePair<string, object> kvp in obj as Dictionary<string, object>)
                {
                    if (kvp.Value is Dictionary<string, object>)
                    {
                        dict.Add(kvp.Key, ParseJsonContent(kvp.Value));
                    }
                    else if (kvp.Value is object[])
                    {
                        dict.Add(kvp.Key, ParseJsonContentList(kvp.Value));
                    }
                    else if (kvp.Value is ArrayList)
                    {
                        dict.Add(kvp.Key, ParseJsonContentList(kvp.Value));
                    }
                    else
                    {
                        dict.Add(kvp.Key, kvp.Value);
                    }
                }
            }
            return dict;
        }

        private static List<Dictionary<string, object>> ParseJsonContentList(object obj)
        {
            List<Dictionary<string, object>> dictList = new List<Dictionary<string, object>>();
            if (obj is object[])
            {
                object[] arrayObj = obj as object[];
                foreach (object item in arrayObj)
                {
                    if (item is Dictionary<string, object>)
                    {
                        dictList.Add(ParseJsonContent(item));
                    }
                }
            }
            else if (obj is ArrayList)
            {
                ArrayList arrayList = obj as ArrayList;
                foreach (object item in arrayList)
                {
                    if (item is Dictionary<string, object>)
                    {
                        dictList.Add(ParseJsonContent(item));
                    }
                }
            }
            return dictList;
        }
        #endregion

        #region HttpRequest Methods
        

        #region  BaseMethod

        public static string PostRequestWithHeaders(string url, Dictionary<string, string> httpRequestHeaders, string requestJson)
        {
            HttpClient client = new HttpClient();
            foreach (var header in httpRequestHeaders)
            {
                client.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
            HttpContent stringContent = new StringContent(requestJson, Encoding.UTF8, "application/json");

            Task<HttpResponseMessage> response = client.PostAsync(url, stringContent);

            return response.Result.Content.ReadAsStringAsync().Result;
        }

        public static T PostRequestToWithHeader<T>(string url, Dictionary<string, string> httpRequestHeaders, object request, out string responseContent, bool blRequestLog = true) where T : class, new()
        {
            string requestContent = string.Empty;
            responseContent = string.Empty;
            try
            {
                requestContent =  CommonUtil.ToJson(request);

                responseContent = PostRequestWithHeaders(url, httpRequestHeaders, requestContent);

                if (typeof(T) == typeof(Dictionary<string, object>))
                {
                    return CommonUtil.JsonToDictionary(responseContent) as T;
                }
                else
                {
                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    };

                    return JsonConvert.DeserializeObject<T>(responseContent, settings) ?? Activator.CreateInstance<T>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static T PostRequestToWithHeader<T>(string url, Dictionary<string, string> httpRequestHeaders, string requestJson, out string responseContent, bool blRequestLog = true,bool slic=false) where T : class, new()
        {
            string requestContent = string.Empty;
            responseContent = string.Empty;
            try
            {
                responseContent = PostRequestWithHeaders(url, httpRequestHeaders, requestJson);

                if (typeof(T) == typeof(Dictionary<string, object>))
                {
                    return CommonUtil.JsonToDictionary(responseContent) as T;
                }
                else
                {
                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    };

                    var resContentSlic = responseContent;
                    if (slic)
                    {
                        //移除返回json的第一层级
                        //JavaScriptSerializer s = new JavaScriptSerializer();
                        //Dictionary<string, object> dictionary = (Dictionary<string, object>)s.DeserializeObject(responseContent);
                        Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(responseContent ?? "");
                        resContentSlic = "";
                        List<string> list = new List<string>();
                        foreach (var value in dictionary.Values)
                        {
                            list.Add(CommonUtil.ToJson(value));
                        }

                        resContentSlic = list[0];

                    }

                    return JsonConvert.DeserializeObject<T>(resContentSlic, settings) ?? Activator.CreateInstance<T>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static T PostRequestWithHeader<T>(string url, Dictionary<string, string> httpRequestHeaders, object request, out string responseContent, bool blRequestLog = true) where T : class, new()
        {
            return PostRequestToWithHeader<T>(url, httpRequestHeaders, request, out responseContent, blRequestLog);
        }

        public static T PostRequestWithHeader<T>(string url, Dictionary<string, string> httpRequestHeaders, string requestJson, out string responseContent, bool blRequestLog = true, bool slic = false) where T : class, new()
        {
            return PostRequestToWithHeader<T>(url, httpRequestHeaders, requestJson, out responseContent, blRequestLog, slic);
        }

        #endregion

        #region  BaseMethod Async

        public static async Task<string> PostRequestWithHeadersAsync(string url, Dictionary<string, string> httpRequestHeaders, string requestJson)
        {
            HttpClient client = new HttpClient();
            foreach (var header in httpRequestHeaders)
            {
                client.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
            HttpResponseMessage response = await client.PostAsync(url, new StringContent(requestJson, Encoding.UTF8, "application/json"));

            return response.Content.ReadAsStringAsync().Result;
        }

        public static async Task<T> PostRequestToWithHeaderAsync<T>(string url, Dictionary<string, string> httpRequestHeaders, object request, bool blRequestLog = true) where T : class, new()
        {
            string requestContent = string.Empty;
            try
            {
                requestContent = CommonUtil.ToJson(request);
                var responseContent = await PostRequestWithHeadersAsync(url, httpRequestHeaders, requestContent);

                if (typeof(T) == typeof(Dictionary<string, object>))
                {
                    return CommonUtil.JsonToDictionary(responseContent) as T;
                }
                else
                {
                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    };

                    return JsonConvert.DeserializeObject<T>(responseContent, settings) ?? Activator.CreateInstance<T>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static async Task<T> PostRequestWithHeaderAsync<T>(string url, Dictionary<string, string> httpRequestHeaders, object request, bool blRequestLog = true) where T : class, new()
        {
            return await PostRequestToWithHeaderAsync<T>(url, httpRequestHeaders, request,blRequestLog);
        }

        #endregion

        #endregion

        /// <summary>
        /// 获取本地服务器信息
        /// </summary>
        /// <returns></returns>
        public static Tuple<string, string> GetLocalServerInfo()
        {
            string hostName = Dns.GetHostName();   //获取本机名
            IPHostEntry localhost = Dns.GetHostEntry(hostName);   //获取IPv6地址
            IPAddress localaddr = localhost.AddressList[1];

            return new Tuple<string, string>(hostName, localaddr.ToString());
        }


        #region html 美化方法

        /// <summary>
        /// 重建JD Desc ，主要用于处理小程序无法识别的样式，如包含了style
        /// </summary>
        /// <param name="jdDesc"></param>
        /// <returns></returns>
        public static string rebuildJDDesc(string jdDesc)
        {
            try
            {
                string dataIdPattern = "(?<=data-id=\\\").*?(?=\\\">)";
                Regex aRegex = new Regex(dataIdPattern, RegexOptions.IgnoreCase);
                MatchCollection aMatchCollection = aRegex.Matches(jdDesc);

                if (aMatchCollection.Count > 0)
                {
                    List<string> imageUrls = new List<string>();
                    foreach (Match aMatch in aMatchCollection)
                    {
                        var dataId = aMatch.Groups[0].Value;

                        #region 匹配style样式

                        string dataIdStylePattern = "(?<=" + dataId + "{).*?(?=})";
                        Regex bRegex = new Regex(dataIdStylePattern, RegexOptions.IgnoreCase);
                        MatchCollection bMatchCollection = bRegex.Matches(jdDesc);

                        foreach (Match bMatch in bMatchCollection)
                        {
                            #region 匹配background-image中的url
                            string imgUrlPattern = "(?<=background-image:url\\().*?(?=\\);)";
                            Regex cRegex = new Regex(imgUrlPattern, RegexOptions.IgnoreCase);
                            MatchCollection imgUrlMatchCollection = cRegex.Matches(bMatch.Groups[0].Value);

                            foreach (Match cMatch in imgUrlMatchCollection)
                            {
                                imageUrls.Add(cMatch.Groups[0].Value);
                            }

                            #endregion
                        }

                        #endregion

                    }

                    #region 拼接成标准的desc

                    if (imageUrls.Count > 0)
                    {
                        jdDesc = "<p align='center'> <br /> ";

                        foreach (var imageUrl in imageUrls)
                        {
                            jdDesc += "<img width='640' id='1' src='" + imageUrl + "'/><br />";
                        }

                        jdDesc += "</p>";
                    }

                    #endregion
                }

                return jdDesc;
            }
            catch (Exception ex)
            {
                return jdDesc;
            }
            
        }

        public static string rebuildJDDesc(string cssContent, string htmlContent, string jdContent = "")
        {
            string jdDesc = "暂无简介";

            if (cssContent == "" || htmlContent == "")
            {
                return jdDesc;
            }

            try
            {
                //1. 通过htmlContent获取所有的data-id
                string dataIdPattern = "(?<=data-id=\\\").*?(?=\\\">)";
                Regex aRegex = new Regex(dataIdPattern, RegexOptions.IgnoreCase);
                MatchCollection aMatchCollection = aRegex.Matches(htmlContent);

                if (aMatchCollection.Count > 0)
                {
                    List<string> imageUrls = new List<string>();
                    foreach (Match aMatch in aMatchCollection)
                    {
                        var dataId = aMatch.Groups[0].Value;
                        #region 匹配style样式

                        string dataIdStylePattern = "(?<=" + dataId + "{).*?(?=})";
                        Regex bRegex = new Regex(dataIdStylePattern, RegexOptions.IgnoreCase);
                        MatchCollection bMatchCollection = bRegex.Matches(cssContent);

                        foreach (Match bMatch in bMatchCollection)
                        {
                            #region 匹配background-image中的url
                            string imgUrlPattern = "(?<=background-image:url\\().*?(?=\\);)";
                            Regex cRegex = new Regex(imgUrlPattern, RegexOptions.IgnoreCase);
                            MatchCollection imgUrlMatchCollection = cRegex.Matches(bMatch.Groups[0].Value);

                            foreach (Match cMatch in imgUrlMatchCollection)
                            {
                                imageUrls.Add(cMatch.Groups[0].Value);
                            }

                            #endregion
                        }

                        #endregion
                    }

                    #region 拼接成标准的desc

                    if (imageUrls.Count > 0)
                    {
                        jdDesc = "<p align='center'> <br /> ";

                        foreach (var imageUrl in imageUrls)
                        {
                            jdDesc += "<img width='640' id='1' src='" + imageUrl + "'/><br />";
                        }

                        jdDesc += "</p>";
                    }

                    #endregion
                }

                return jdDesc;
            }
            catch (Exception ex)
            {
                return jdDesc;
            }
        }

        #endregion
    }
}
