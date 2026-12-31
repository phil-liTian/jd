using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Park.ClientApp.WebSite.Util
{
    public class Redirect
    {

        public Redirect()
        {
        }

        public static string CreateRedirectUrl(long MallID, string actionName, string controllerName, object routeValues)
        {
            var list = routeValues.GetDictionary();
            var paras = "";
            foreach (var item in list.Keys)
            {
                paras += item + "=" + list[item] + "&";
            }
            paras = string.IsNullOrEmpty(paras) ? "" : ("?"+paras.TrimEnd('&'));

            string url = string.Format("{0}{1}/{2}/{3}{4}", WebConfig.SiteDomain_Park_WebSite, MallID, actionName,controllerName, paras);
            return url;
        }
    }
}