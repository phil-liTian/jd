using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Util
{
    public static class StringHelper
    {
        public static string ConvertToBase64(string sourceString)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(sourceString);
            var base64 = Convert.ToBase64String(bytes);
            return base64;
        }
    }
}