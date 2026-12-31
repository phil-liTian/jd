using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util
{
    public static class CommonData
    {
        public static readonly System.Globalization.CultureInfo CultureInfoEnUs;

        static CommonData()
        {
            CultureInfoEnUs = new System.Globalization.CultureInfo("en-US");
        }
    }
}