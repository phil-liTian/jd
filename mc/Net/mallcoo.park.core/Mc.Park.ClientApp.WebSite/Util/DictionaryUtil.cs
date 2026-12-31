using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Mc.Park.ClientApp.WebSite
{
    public static class DictionaryUtil
    {
        internal static IDictionary<string, string> GetDictionary(this object source)

        {
            if (source == null) { return new Dictionary<string, string>(); }
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(source);
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            for (int i = 0; i < properties.Count; i++)
            {
                dictionary.Add(properties[i].Name, properties[i].GetValue(source).ToString());
            }

            return dictionary;
        }

        public static string RemoveUrlQuery(this string url, string key)
        {
            var uri = new Uri(url);

            string query = uri.Query;
            if ((query.Length > 0) && (query[0] == '?'))
            {
                query = query.Substring(1);
            }
            var newQueryString = ParseQueryString(query);

            // this removes the key if exists
            newQueryString.Remove(key);

            // this gets the page path from root without QueryString
            string pagePathWithoutQueryString = uri.GetLeftPart(UriPartial.Path);

            return newQueryString.Count > 0
                ? String.Format("{0}?{1}", pagePathWithoutQueryString, NameValueToString(newQueryString))
                : pagePathWithoutQueryString;
        }

        public static NameValueCollection ParseQueryString(string query)
        {
            int num = (query != null) ? query.Length : 0;
            var nv = new NameValueCollection();
            for (int i = 0; i < num; i++)
            {
                int startIndex = i;
                int num4 = -1;
                while (i < num)
                {
                    char ch = query[i];
                    if (ch == '=')
                    {
                        if (num4 < 0)
                        {
                            num4 = i;
                        }
                    }
                    else if (ch == '&')
                    {
                        break;
                    }
                    i++;
                }
                string str = null;
                string str2 = null;
                if (num4 >= 0)
                {
                    str = query.Substring(startIndex, num4 - startIndex);
                    str2 = query.Substring(num4 + 1, (i - num4) - 1);
                }
                else
                {
                    str2 = query.Substring(startIndex, i - startIndex);
                }
                nv.Add(str, str2);
                if ((i == (num - 1)) && (query[i] == '&'))
                {
                    nv.Add(null, string.Empty);
                }
            }
            return nv;
        }

        public static string NameValueToString(NameValueCollection nv)
        {
            List<string> strList = new List<string>();
            foreach (var item in nv.Keys)
            {
                strList.Add(string.Format("{0}={1}", item, nv[item.ToString()]));
            }

            return string.Join("&", strList);
        }


        /// <summary>
        /// contains扩展
        /// </summary>
        /// <param name="source"></param>
        /// <param name="toCheck"></param>
        /// <param name="comp"></param>
        /// <returns></returns>
        public static bool Contains(this string source, string toCheck, StringComparison comp)
        {
            return source.IndexOf(toCheck, comp) >= 0;
        }

        public static Tuple<string,string> GetWXApp(bool isTest)
        {
            if (isTest)
            {
                //return new Tuple<string, string>(WebConfig.MCAppid, WebConfig.MCAppSecret);
                return new Tuple<string, string>(WebConfig.MCAppid_Test, WebConfig.MCAppSecret_Test);
            }
            else
            {
                return new Tuple<string, string>(WebConfig.MCAppid, WebConfig.MCAppSecret);
            }
        }
    }
}