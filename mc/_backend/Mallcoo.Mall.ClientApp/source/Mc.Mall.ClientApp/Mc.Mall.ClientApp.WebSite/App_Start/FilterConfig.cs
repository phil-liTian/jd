using Mc.Mall.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            //临时处理，为了微信网页支付，到时候会删掉
            filters.Add(new GlobalConfig_ls_Attribute());

            filters.Add(new GlobalConfigAttribute());
            filters.Add(new TracingLogAttribute());
            filters.Add(new CustomExceptionAttribute());
        }
    }
}