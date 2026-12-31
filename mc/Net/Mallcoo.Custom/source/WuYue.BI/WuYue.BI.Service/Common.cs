using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.Service
{
    public static class Common
    {

        public static double ToDouble(this string str)
        {
            double result = 0;
            double.TryParse(str, out result);
            return result;
        }
        
        /// <summary>
        /// Url解码
        /// </summary>
        /// <param name="inString"></param>
        /// <returns></returns>
        public static string UrlDecode(this string inString)
        {
            return System.Web.HttpUtility.UrlDecode(inString);
        }
    }
}
