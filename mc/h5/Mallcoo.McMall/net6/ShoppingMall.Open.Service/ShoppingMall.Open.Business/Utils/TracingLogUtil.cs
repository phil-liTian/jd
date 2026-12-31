using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Utils
{
    /// <summary>
    /// 调用链日志帮助类
    /// </summary>
    public class TracingLogUtil
    {
        private readonly static string paramsKey = "Params";
        private readonly static int paramsSize = 500;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchKey"></param>
        /// <param name="extensions"></param>
        /// <returns></returns>
        public static string GetSearchKey(string searchKey, Dictionary<string, object> extensions)
        {
            if (!string.IsNullOrEmpty(searchKey) || extensions == null || !extensions.ContainsKey(paramsKey))
            {
                return null;
            }
            string param = string.Empty;
            try
            {
                var paramObj = extensions[paramsKey];
                if (paramObj == null)
                {
                    return null;
                }
                param = paramObj.ToString();
                if (param.Length > paramsSize)
                {
                    param = param.Substring(0, paramsSize);
                }
                param = param.Replace("\"", "").Replace("/", "").Replace("?", "").TrimStart('{').TrimEnd('}');
            }
            catch { }

            return param;
        }
    }
}
